using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEAssetMan
	{
		protected Dictionary<string, UEAsset> mDicAsset = new Dictionary<string, UEAsset>(StringComparer.OrdinalIgnoreCase);
		protected Dictionary<string, UEAsset> mDicLoadingAsset = new Dictionary<string, UEAsset>(StringComparer.OrdinalIgnoreCase);
		protected Dictionary<string, UEBundle> mDicBundle = new Dictionary<string, UEBundle>(StringComparer.OrdinalIgnoreCase);
		protected Dictionary<string, UEBundle> mDicLoadingBundle = new Dictionary<string, UEBundle>(StringComparer.OrdinalIgnoreCase);

		protected UEDLCMan mParent;

		protected List<string> mLstDelKey = new List<string>();

		private List<string> mLstDelBundleKey = new List<string>();

		protected float mLastClearTime;

		protected float mUnLoadBundleTime;

		public float MaxAssetReleaseCount { get; set; }

		protected float ReleaseAssetTime { get; set; }

		public float UnLoadBundleDelayTime { get; set; }

		public Dictionary<string, UEAsset> DicAsset
		{
			get
			{
				return mDicAsset;
			}
		}

		public Dictionary<string, UEAsset> DicLoadingAsset
		{
			get
			{
				return mDicLoadingAsset;
			}
		}

		public UEAssetMan(UEDLCMan parent)
		{
			mParent = parent;
			UnLoadBundleDelayTime = 180f;
			MaxAssetReleaseCount = 1300f;
			ReleaseAssetTime = 40f;
		}

		public int GetLoadedBundleCount()
		{
			return mDicBundle.Count;
		}

		public List<UEAsset> GetRefAssetLst()
		{
			List<UEAsset> list = new List<UEAsset>();
			Dictionary<string, UEAsset>.Enumerator enumerator = mDicAsset.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Reference > 0)
				{
					list.Add(enumerator.Current.Value);
				}
			}
			return list;
		}

		internal List<UEAsset> GetStayAssetLst()
		{
			List<UEAsset> list = new List<UEAsset>();
			Dictionary<string, UEAsset>.Enumerator enumerator = mDicAsset.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.AssetStayType == ASSET_STAY_TYPE.GAME_LIFE)
				{
					list.Add(enumerator.Current.Value);
				}
			}
			return list;
		}

		internal virtual bool GetAsset(string name, Action<string, object> callback, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE, LOADPRIORITY priority = LOADPRIORITY.NORMAL, LOAD_ASYNC async = LOAD_ASYNC.ASYNC)
		{
			return false;
		}

		internal virtual void Release()
		{
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicLoadingBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Release();
			}
			mDicLoadingBundle.Clear();
			enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Release();
			}
			mDicBundle.Clear();
			Dictionary<string, UEAsset>.Enumerator enumerator2 = mDicLoadingAsset.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Value.Release();
			}
			mDicLoadingAsset.Clear();
			enumerator2 = mDicAsset.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Value.Release();
			}
			mDicAsset.Clear();
			Resources.UnloadUnusedAssets();
		}

		internal bool HasAssetInLoadedDic(string assetname)
		{
			return mDicAsset.ContainsKey(assetname);
		}

		internal UEBundle GetBundleByBundleName(string bundlename)
		{
			if (string.IsNullOrEmpty(bundlename))
			{
				return null;
			}
			return mParent.BundleMap.GetBundle(bundlename);
		}

		internal UEBundle GetBundle(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return null;
			}
			return mParent.GetBundleByAssetName(assetname);
		}

		internal void UnloadBundle(string bundlename, bool allasset = false)
		{
			UEBundle loadedBundle = GetLoadedBundle(bundlename);
			if (loadedBundle != null)
			{
				if (loadedBundle.IsNotUnLoadPackage())
				{
					return;
				}
				loadedBundle.ReleaseAssetReference(bundlename, bundlename.GetHashCode());
				loadedBundle.UnloadBundle(allasset);
				mDicBundle.Remove(loadedBundle.BundleName);
			}
		}

		internal virtual bool ReleaseAssetCallback(string assetname, Action<string, object> func)
		{
			UEAsset value = null;
			if (mDicLoadingAsset.TryGetValue(assetname, out value))
			{
				value.DelCallBack(func);
				return true;
			}
			return false;
		}

		public UEAsset GetLoadedAsset(string assetname)
		{
			UEAsset value;
			mDicAsset.TryGetValue(assetname, out value);
			return value;
		}

		public UEAsset GetLoadingAsset(string assetname)
		{
			UEAsset value;
			mDicLoadingAsset.TryGetValue(assetname, out value);
			return value;
		}

		public virtual bool HasAssetLoaded(string assetname)
		{
			return mDicAsset.ContainsKey(assetname);
		}

		public bool InLoadedDic(string bundlename)
		{
			return mDicBundle.ContainsKey(bundlename);
		}

		public bool InLoadingBundle(string bundlename)
		{
			return mDicLoadingBundle.ContainsKey(bundlename);
		}

		public UEBundle GetLoadedBundleByAssetName(string assetname)
		{
			UEBundle bundle = GetBundle(assetname);
			if (bundle == null)
			{
				return null;
			}
			if (!mDicBundle.ContainsKey(bundle.BundleName))
			{
				return null;
			}
			return bundle;
		}

		public UEBundle GetLoadingBundleByAssetName(string assetname)
		{
			UEBundle bundle = GetBundle(assetname);
			if (bundle == null)
			{
				return null;
			}
			if (!mDicLoadingBundle.ContainsKey(bundle.BundleName))
			{
				return null;
			}
			return bundle;
		}

		public UEBundle GetLoadedBundle(string bundlename)
		{
			UEBundle value;
			mDicBundle.TryGetValue(bundlename, out value);
			return value;
		}

		public UEBundle GetLoadingBundle(string bundlename)
		{
			UEBundle value;
			mDicLoadingBundle.TryGetValue(bundlename, out value);
			return value;
		}

		internal void AddLoadingBundle(string bundlename)
		{
			if (!mDicLoadingBundle.ContainsKey(bundlename))
			{
				mDicLoadingBundle.Add(bundlename, GetBundleByBundleName(bundlename));
			}
			else
			{
				UELogMan.LogError("add loading bundle double: " + bundlename);
			}
		}

		internal void AddLoadedBundle(UEBundle bundle)
		{
			if (bundle != null && !mDicBundle.ContainsKey(bundle.BundleName))
			{
				mDicBundle.Add(bundle.BundleName, bundle);
			}
		}

		internal virtual UEAsset AddAsset(string assetname, UnityEngine.Object asset)
		{
			if (null == asset)
			{
				return null;
			}
			if (mDicAsset.ContainsKey(assetname))
			{
				return mDicAsset[assetname];
			}
			UEAsset uEAsset = new UEAsset(assetname, asset);
			mDicAsset.Add(assetname, uEAsset);
			return uEAsset;
		}

		internal object GetAssetInTime(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return null;
			}
			if (HasAssetLoaded(assetname))
			{
				return mDicAsset[assetname].GetAsset();
			}
			UEBundle bundle = GetBundle(assetname);
			if (bundle == null)
			{
				UELogMan.LogError("GetAssetInTime of get bundle error: " + assetname);
				return null;
			}
			bundle.MaxStayTime = UnLoadBundleDelayTime;
			if (InLoadingBundle(bundle.BundleName))
			{
				UELogMan.LogMsg("GetAssetInTime of get bundle error: is bundle in loading! bundlename: " + bundle.BundleName + " assetname: " + assetname);
				return null;
			}
			UnityEngine.Object obj = bundle.LoadAsset(assetname);
			if (null == obj)
			{
				UELogMan.LogMsg("GetAssetInTime of get asset from bundle error! bundlename: " + bundle.BundleName + " assetname: " + assetname);
				return obj;
			}
			UEAsset uEAsset = AddAsset(assetname, obj);
			uEAsset.SetStayType(bundle.StayType);
			AddLoadedBundle(bundle);
			return uEAsset.GetAsset();
		}

		internal virtual void ReleaseBundleReference(string assetname, int hashcode)
		{
		}

		internal bool ReleaseAssetReference(string assetname, bool removeindic = false)
		{
			UEAsset value;
			if (mDicAsset.TryGetValue(assetname, out value))
			{
				value.ReleaseAssetReference();
				return true;
			}
			return false;
		}

		protected virtual void ReleaseAsset(bool forceOnlevel = false, bool UnloadAsset = true)
		{
			RESOURCE_LOADING_LEVEL loadingLevel = UEEngineRoot.ResMgrImp.LoadingLevel;
			if (mDicAsset.Count <= 0)
			{
				return;
			}
			Dictionary<string, UEAsset>.Enumerator enumerator = mDicAsset.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.CanRelease(forceOnlevel, loadingLevel))
				{
					enumerator.Current.Value.ReleaseAsset();
					mLstDelKey.Add(enumerator.Current.Key);
				}
			}
			if (mLstDelKey.Count > 0)
			{
				for (int i = 0; i < mLstDelKey.Count; i++)
				{
					mDicAsset[mLstDelKey[i]].Release();
					mDicAsset.Remove(mLstDelKey[i]);
				}
				if (UnloadAsset)
				{
					UEAsset.UnLoadUnUsedAssets();
				}
				mLstDelKey.Clear();
			}
		}

		internal bool AsyncLoadAsset(UEBundle bundle)
		{
			if (bundle == null)
			{
				return false;
			}
			for (int i = 0; i < bundle.LstCallBack.Count; i++)
			{
				AssetCallBack assetCallBack = bundle.LstCallBack[i];
				if (mDicAsset.ContainsKey(assetCallBack.AssetName))
				{
					mDicAsset[assetCallBack.AssetName].SetStayType(assetCallBack.StayType);
					if (assetCallBack.Callback != null)
					{
						assetCallBack.Callback(assetCallBack.AssetName, mDicAsset[assetCallBack.AssetName].GetAsset());
						assetCallBack.Callback = null;
					}
				}
				else
				{
					UEAssetLoadParam param = new UEAssetLoadParam
					{
						Bundle = bundle,
						AssetMan = this,
						Name = assetCallBack.AssetName,
						CallAction = assetCallBack.Callback,
						Priority = assetCallBack.Priority,
						StayType = assetCallBack.StayType,
						AsyncType = assetCallBack.AsyncType
					};
					UEEngineRoot.ResMgrImp.AssetLoadingMan.LoadAsset(param);
				}
			}
			bundle.LstCallBack.Clear();
			return true;
		}

		protected bool LoadAsset(string assetname, Action<string, object> callback, bool basync, UEBundle bundle)
		{
			if (bundle == null)
			{
				return false;
			}
			if (mDicAsset.ContainsKey(assetname))
			{
				if (callback != null)
				{
					callback(assetname, mDicAsset[assetname].GetAsset());
					callback = null;
				}
				return true;
			}
			if (!basync)
			{
				UEAsset uEAsset = new UEAsset(assetname, bundle.LoadAsset(assetname));
				mDicAsset.Add(assetname, uEAsset);
				if (callback != null)
				{
					callback(assetname, uEAsset.GetAsset());
					callback = null;
				}
				return true;
			}
			AssetBundleRequest assetBundleRequest = bundle.LoadAssetAsync(assetname);
			if (assetBundleRequest == null)
			{
				UELogMan.LogError("load asset async error: " + assetname + " bundlename: " + bundle.BundleName);
				return false;
			}
			UEAsset uEAsset2 = new UEAsset(assetname, bundle);
			uEAsset2.AddCallBack(callback);
			mDicLoadingAsset.Add(assetname, uEAsset2);
			return true;
		}

		internal virtual void OnLeaveScene(bool skip = false)
		{
			if (skip)
			{
				return;
			}
			ReleaseAsset(true);
			mLstDelBundleKey.Clear();
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.CanUnLoad())
				{
					mLstDelBundleKey.Add(enumerator.Current.Key);
				}
			}
			if (mLstDelBundleKey.Count > 0)
			{
				for (int i = 0; i < mLstDelBundleKey.Count; i++)
				{
					mDicBundle[mLstDelBundleKey[i]].UnloadBundle();
					mDicBundle.Remove(mLstDelBundleKey[i]);
				}
				mLstDelBundleKey.Clear();
			}
		}

		internal virtual void Update()
		{
			UnLoadBundle();
		}

		private void UpdateAsset()
		{
			if (mLastClearTime == 0f)
			{
				mLastClearTime = Time.realtimeSinceStartup;
			}
			float num = Time.realtimeSinceStartup - mLastClearTime;
			if (!(num < ReleaseAssetTime))
			{
				mLastClearTime = Time.realtimeSinceStartup;
				if ((float)mDicAsset.Count > MaxAssetReleaseCount)
				{
					ReleaseAsset();
				}
			}
		}

		protected virtual void ReleaseInLoadBundleError(UEBundle bundle)
		{
			if (bundle != null)
			{
				bundle.Release();
				mDicLoadingBundle.Remove(bundle.BundleName);
			}
		}

		public void ReleaseBundleFromDic(string bundlename)
		{
			UEBundle value = null;
			mDicBundle.TryGetValue(bundlename, out value);
			if (value != null)
			{
				value.Release(false);
				mDicBundle.Remove(bundlename);
			}
		}

		protected virtual void UnLoadBundle()
		{
			if (UEEngineRoot.ResMgr != null && UEEngineRoot.ResMgr.AssetLoadingMan != null && UEEngineRoot.ResMgr.AssetLoadingMan.HasAssetsLoading())
			{
				return;
			}
			UEBundle uEBundle = null;
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.CanUnLoad())
				{
					if (uEBundle == null)
					{
						uEBundle = enumerator.Current.Value;
					}
					else if (uEBundle.FreeTime < enumerator.Current.Value.FreeTime)
					{
						uEBundle = enumerator.Current.Value;
					}
					else if (uEBundle.Priority > enumerator.Current.Value.Priority)
					{
						uEBundle = enumerator.Current.Value;
					}
				}
			}
			if (uEBundle != null)
			{
				mDicBundle.Remove(uEBundle.BundleName);
				uEBundle.UnloadBundle();
			}
		}

		internal bool HasUnloadBundle()
		{
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.CanUnLoad())
				{
					return true;
				}
			}
			return false;
		}

		public void SaveLoadedAssets(UETextFile file)
		{
			if (file == null)
			{
				return;
			}
			Dictionary<string, UEAsset>.Enumerator enumerator = mDicAsset.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Asset != null)
				{
					file.WriteLine(string.Concat(enumerator.Current.Value.AssetName, " ref: ", enumerator.Current.Value.Reference, " type: ", enumerator.Current.Value.AssetStayType, " bunle: ", enumerator.Current.Value.GetBundleName()));
				}
			}
		}
	}
}
