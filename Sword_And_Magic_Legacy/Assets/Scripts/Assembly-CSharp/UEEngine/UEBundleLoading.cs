using UnityEngine;

namespace UEEngine
{
	public class UEBundleLoading
	{
		internal static int MaxLoadTime = 15;

		private float mBeginLoadTime;

		private AssetBundleCreateRequest mLoadRequest;

		private AssetBundle mAssetBundle;

		public float LoadTime { get; set; }

		public LoadState State { get; set; }

		public UEBundleLoadParam Param { get; set; }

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

		public UEBundleLoading(UEBundleLoadParam param)
		{
			Param = param;
		}

		public AssetBundle GetAssetBundle()
		{
			return mAssetBundle;
		}

		public bool IsValid()
		{
			return mAssetBundle != null;
		}

		public bool CanDestroy()
		{
			return State == LoadState.Delete || State == LoadState.Dead;
		}

		public bool IsLoading(string name)
		{
			return Param.Name == name;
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
			if (mLoadRequest == null)
			{
				return 1f;
			}
			return mLoadRequest.progress;
		}

		public bool BeginLoad()
		{
			if (string.IsNullOrEmpty(Param.Name))
			{
				UELogMan.LogMsg("load www BeginLoad " + Param.Name + " name is null ");
				Param.CallBack(this);
				State = LoadState.Delete;
				return false;
			}
			UEBundle bundleByBundleName = UEEngineRoot.ResMgr.DLCMan.GetBundleByBundleName(Param.Name);
			if (bundleByBundleName != null && bundleByBundleName.IsLoaded)
			{
				Param.CallBack(this);
				State = LoadState.Delete;
				return true;
			}
			LoadTime = Time.realtimeSinceStartup;
			mBeginLoadTime = 0f;
			State = LoadState.Loading;
			string bundleFilePathForLoadFromFile = UEWWWUtil.GetBundleFilePathForLoadFromFile(Param.Name, Param.FromStreamingAssets);
			if (Param.AsyncType == LOAD_ASYNC.SYNC)
			{
				mAssetBundle = AssetBundle.LoadFromFile(bundleFilePathForLoadFromFile);
				State = LoadState.Done;
				Param.CallBack(this);
				return true;
			}
			mLoadRequest = AssetBundle.LoadFromFileAsync(bundleFilePathForLoadFromFile);
			return true;
		}

		public void Update()
		{
			if (mLoadRequest == null || State == LoadState.Done)
			{
				return;
			}
			if (mLoadRequest.isDone)
			{
				mAssetBundle = mLoadRequest.assetBundle;
				State = LoadState.Done;
				Param.CallBack(this);
				return;
			}
			mBeginLoadTime += Time.deltaTime;
			if (mBeginLoadTime >= (float)MaxLoadTime)
			{
				Param.CallBack(this);
				State = LoadState.Dead;
				UELogMan.LogError("dead link: " + Param.Name);
			}
		}

		public void Release()
		{
			mAssetBundle = null;
			if (mLoadRequest != null)
			{
				mLoadRequest = null;
			}
			State = LoadState.None;
		}
	}
}
