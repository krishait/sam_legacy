using System;
using UnityEngine;

namespace UEEngine
{
	public class UEAssetLoading
	{
		internal static int MaxLoadTime = 4;

		private const int MAX_LOAD_COUNT = 50;

		private UEAssetMan mAssetMan;

		private UEAssetLoadParam mParam;

		private float mBeginLoadTime;

		private AssetBundleRequest mLoadRequest;

		private int mLoadCount;

		public UEAssetLoadParam Param
		{
			get
			{
				return mParam;
			}
		}

		public float LoadTime { get; set; }

		public LoadState State { get; set; }

		public AssetBundleRequest LoadRequest
		{
			get
			{
				return mLoadRequest;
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

		public UEAssetLoading(UEAssetLoadParam param)
		{
			mParam = param;
			mAssetMan = mParam.AssetMan;
			if (mParam.Bundle != null)
			{
				mParam.Bundle.AddAssetReference(mParam.Name, GetHashCode());
			}
			mLoadCount = 0;
		}

		public void DecBundleReference()
		{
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
			return mLoadRequest.progress;
		}

		public void ResetCallBackAndStayType(Action<string, object> callback, ASSET_STAY_TYPE type)
		{
			ResetStayType(type);
			RegisterCallBack(callback);
		}

		public void ResetStayType(ASSET_STAY_TYPE type)
		{
			if (type > mParam.StayType)
			{
				mParam.StayType = type;
			}
		}

		public void ResetParamInfo(UEAssetLoadParam param)
		{
			mParam.Priority = param.Priority;
			ResetCallBackAndStayType(param.CallAction, param.StayType);
			ResetPriority();
		}

		public void ResetPriority()
		{
			if (mLoadRequest != null && mLoadRequest.priority < (int)mParam.Priority)
			{
				mLoadRequest.priority = (int)mParam.Priority;
			}
		}

		public bool BeginLoad()
		{
			if (string.IsNullOrEmpty(mParam.Name) || mParam.Bundle == null)
			{
				State = LoadState.Delete;
				return false;
			}
			LoadTime = Time.realtimeSinceStartup;
			if (mParam.AsyncType == LOAD_ASYNC.ASYNC)
			{
				try
				{
					mLoadRequest = mParam.Bundle.LoadAssetAsync(mParam.Name);
				}
				catch (Exception ex)
				{
					mLoadRequest = null;
					UELogMan.LogException(ex);
				}
				if (mLoadRequest == null)
				{
					CallBack();
					State = LoadState.Delete;
					return false;
				}
				mLoadRequest.priority = (int)mParam.Priority;
				mBeginLoadTime = 0f;
				State = LoadState.Loading;
			}
			else
			{
				CallBack(mParam.Bundle.LoadAsset(mParam.Name));
				State = LoadState.Delete;
			}
			return true;
		}

		public void Update()
		{
			if (mLoadRequest == null || State == LoadState.Done || State == LoadState.Dead)
			{
				if (mLoadRequest == null)
				{
					State = LoadState.Dead;
				}
				return;
			}
			if (mLoadRequest.isDone)
			{
				State = LoadState.Done;
				if (!mParam.Bundle.IsLoaded)
				{
					CallBack();
					State = LoadState.Delete;
					UELogMan.LogError("loading asset " + mParam.Name + " bundle is null: " + mParam.Bundle.BundleName);
				}
				else
				{
					CallBack();
					State = LoadState.Delete;
				}
				return;
			}
			mBeginLoadTime += Time.deltaTime;
			if (!(mBeginLoadTime >= (float)MaxLoadTime))
			{
				return;
			}
			mLoadCount++;
			if (mLoadCount > 50)
			{
				CallBack();
				State = LoadState.Dead;
			}
			else
			{
				if (mLoadRequest != null)
				{
					mParam.Bundle.Request = null;
					mLoadRequest = null;
				}
				BeginLoad();
			}
			string text = ((mLoadRequest == null) ? "null" : mLoadRequest.isDone.ToString());
			string text2 = ((mLoadRequest == null) ? "null" : mLoadRequest.progress.ToString());
			UELogMan.LogMsg("asest loading dead link: " + mParam.Name + " is done: " + text + " progress: " + text2 + " loadcount: " + mLoadCount + " loadtime; " + mBeginLoadTime);
		}

		public void RegisterCallBack(Action<string, object> callback)
		{
			if (callback != null)
			{
				mParam.CallAction = (Action<string, object>)Delegate.Remove(mParam.CallAction, callback);
				mParam.CallAction = (Action<string, object>)Delegate.Combine(mParam.CallAction, callback);
			}
		}

		public bool ReleaseCallBack(Action<string, object> callback)
		{
			if (callback == null)
			{
				return false;
			}
			mParam.CallAction = (Action<string, object>)Delegate.Remove(mParam.CallAction, callback);
			if (mParam.CallAction == null)
			{
				return true;
			}
			return false;
		}

		private void CallBack()
		{
			UnityEngine.Object asset = null;
			if (mLoadRequest != null)
			{
				asset = mLoadRequest.asset;
			}
			UEAsset uEAsset = mAssetMan.AddAsset(mParam.Name, asset);
			if (uEAsset == null)
			{
				if (mParam.CallAction != null)
				{
					mParam.CallAction(mParam.Name, null);
					mParam.CallAction = null;
				}
				return;
			}
			uEAsset.SetStayType(mParam.StayType);
			if (mParam.CallAction != null)
			{
				mParam.CallAction(mParam.Name, uEAsset.GetAsset());
				mParam.CallAction = null;
			}
		}

		private void CallBack(UnityEngine.Object obj)
		{
			UEAsset uEAsset = mAssetMan.AddAsset(mParam.Name, obj);
			if (uEAsset == null)
			{
				if (mParam.CallAction != null)
				{
					mParam.CallAction(mParam.Name, null);
					mParam.CallAction = null;
				}
				return;
			}
			uEAsset.SetStayType(mParam.StayType);
			if (mParam.CallAction != null)
			{
				mParam.CallAction(mParam.Name, uEAsset.GetAsset());
				mParam.CallAction = null;
			}
		}

		public void Release()
		{
			if (mParam.Bundle != null)
			{
				mParam.Bundle.ReleaseAssetReference(mParam.Name, GetHashCode());
			}
			if (mLoadRequest != null)
			{
				mParam.Bundle.Request = null;
				mLoadRequest = null;
			}
			mParam.Bundle = null;
			mAssetMan = null;
			State = LoadState.None;
			mLoadCount = 0;
			mBeginLoadTime = 0f;
		}
	}
}
