using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace UEEngine
{
	public class UEDownLoading
	{
		internal static int MaxLoadTime = 30;

		private UELoadParam mParam;

		private float mBeginLoadTime;

		private UnityWebRequest mLoad;

		public float LoadTime { get; set; }

		public LoadState State { get; set; }

		public UELoadParam Param
		{
			get
			{
				return mParam;
			}
			set
			{
				mParam = value;
			}
		}

		public bool IsDone
		{
			get
			{
				return State == LoadState.Done;
			}
		}

		public float Progress
		{
			get
			{
				return GetProgerss();
			}
		}

		public UEDownLoading(UELoadParam param)
		{
			mParam = param;
		}

		public bool IsValid()
		{
			return mLoad != null && mLoad.result == UnityWebRequest.Result.Success && string.IsNullOrEmpty(mLoad.error);
		}

		public byte[] GetBytes()
		{
			return (mLoad != null && mLoad.downloadHandler != null) ? mLoad.downloadHandler.data : null;
		}

		public string GetError()
		{
			if (mLoad == null) return "request is null";
			return mLoad.result == UnityWebRequest.Result.Success ? null : mLoad.error;
		}

		public bool CanDestroy()
		{
			return State == LoadState.Delete || State == LoadState.Dead;
		}

		public bool IsLoading(string name)
		{
			return mParam.Name == name;
		}

		private bool IsFinished()
		{
			if (State != LoadState.Done)
			{
				return false;
			}
			return true;
		}

		private float GetProgerss()
		{
			return mLoad != null ? mLoad.downloadProgress : 0f;
		}

		public bool BeginLoad()
		{
			if (string.IsNullOrEmpty(mParam.Name))
			{
				UELogMan.LogMsg("load www BeginLoad " + mParam.Name + " name is null ");
				mParam.CallBack(this);
				State = LoadState.Delete;
				return false;
			}
			if (mParam.Priority == LOADPRIORITY.HIGHEST)
			{
				UELogMan.LogMsg("load www BeginLoad " + mParam.Name + " use time: " + LoadTime);
			}
			LoadTime = Time.realtimeSinceStartup;
			string url = UEWWWUtil.GetBundleFilePathForWWWLoad(mParam.Name, mParam.FromStreamingAssets);
			mLoad = UnityWebRequest.Get(url);
			mLoad.SendWebRequest();
			mBeginLoadTime = 0f;
			State = LoadState.Loading;
			return true;
		}

		private bool SaveAssetBundle()
		{
			if (!mParam.SaveBundle)
			{
				return true;
			}
#if UNITY_WEBGL && !UNITY_EDITOR
			return true;
#else
			byte[] bytes = GetBytes();
			if (bytes == null)
			{
				State = LoadState.Delete;
				return false;
			}
			string fileName = Path.GetFileName(mParam.Name);
			string fileName2 = UEEngineRoot.PersistentDataPath + "//" + fileName;
			Stream stream = new FileInfo(fileName2).Create();
			stream.Write(bytes, 0, bytes.Length);
			stream.Close();
			stream.Dispose();
			UELogMan.LogMsg("save bundle: " + fileName);
			return true;
#endif
		}

		public void Update()
		{
			if (mLoad == null || State == LoadState.Done)
			{
				return;
			}
			if (mLoad.isDone)
			{
				mParam.LoadTime = Time.realtimeSinceStartup - LoadTime;
				State = LoadState.Done;
				if (!mParam.SaveBundle)
				{
					mParam.CallBack(this);
				}
				else if (SaveAssetBundle())
				{
					mParam.CallBack(this);
				}
			}
			else
			{
				mBeginLoadTime += Time.deltaTime;
				if (mBeginLoadTime >= (float)MaxLoadTime)
				{
					mParam.CallBack(this);
					State = LoadState.Dead;
					UELogMan.LogError("dead link: " + mParam.Name);
				}
			}
		}

		public void Release()
		{
			if (mLoad != null)
			{
				mLoad.Dispose();
				mLoad = null;
			}
			State = LoadState.None;
			mParam.ReleaseReferenceLoading();
		}
	}
}
