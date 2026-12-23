using System;
using System.Collections.Generic;
using UEPlatform;
using UnityEngine;

namespace UEEngine
{
	public class UECompressedAssetMan : UEAssetMan
	{
		public UECompressedAssetMan(UEDLCMan parent)
			: base(parent)
		{
		}

		internal UEAssetLoading GetAssetLoading(string assetname)
		{
			return UEEngineRoot.ResMgrImp.AssetLoadingMan.GetLoadAsset(assetname);
		}

		internal override bool GetAsset(string name, Action<string, object> callback, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE, LOADPRIORITY priority = LOADPRIORITY.NORMAL, LOAD_ASYNC async = LOAD_ASYNC.ASYNC)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			if (HasAssetLoaded(name))
			{
				UEAsset uEAsset = mDicAsset[name];
				uEAsset.SetStayType(staytype);
				if (callback != null)
				{
					callback(name, uEAsset.GetAsset());
				}
				return true;
			}
			UEAssetLoading assetLoading = GetAssetLoading(name);
			if (assetLoading != null)
			{
				assetLoading.ResetCallBackAndStayType(callback, staytype);
				return true;
			}
			UEBundle bundle = GetBundle(name);
			if (bundle == null)
			{
				if (callback != null)
				{
					callback(name, null);
				}
				UELogMan.LogError("cant find bundle of asset: " + name);
				return false;
			}
			bundle.MaxStayTime = base.UnLoadBundleDelayTime;
			if (InLoadedDic(bundle.BundleName))
			{
				UEAssetLoadParam param = new UEAssetLoadParam
				{
					Name = name,
					Bundle = bundle,
					AssetMan = this,
					CallAction = callback,
					Priority = priority,
					StayType = staytype,
					AsyncType = async
				};
				UEEngineRoot.ResMgrImp.AssetLoadingMan.LoadAsset(param);
				return true;
			}
			bundle.AddAssetCallBack(name, callback, null, priority, staytype, async);
			if (InLoadingBundle(bundle.BundleName))
			{
				return true;
			}
			UEBundleLoadParam param2 = new UEBundleLoadParam
			{
				Name = bundle.BundleName,
				CallAction = OnLoadBundle,
				Priority = priority
			};
			UEEngineRoot.ResMgrImp.LoadingMan.AddLoader(param2);
			mDicLoadingBundle.Add(bundle.BundleName, bundle);
			return true;
		}

		internal bool PreloadBundleAssets(string bundleName)
		{
			UEBundle bundleByBundleName = GetBundleByBundleName(bundleName);
			if (bundleByBundleName == null)
			{
				return false;
			}
			if (bundleByBundleName.IsLoaded)
			{
				return true;
			}
			if (InLoadingBundle(bundleName))
			{
				return true;
			}
			UEBundleLoadParam param = new UEBundleLoadParam
			{
				Name = bundleByBundleName.BundleName,
				CallAction = OnPreLoadBundleAssets
			};
			UEEngineRoot.ResMgrImp.LoadingMan.AddLoader(param);
			mDicLoadingBundle.Add(bundleByBundleName.BundleName, bundleByBundleName);
			return true;
		}

		private void OnPreLoadBundleAssets(string name, UEBundleLoading loading)
		{
			UEBundle loadingBundle = GetLoadingBundle(name);
			if (loadingBundle == null)
			{
				return;
			}
			if (loading == null || !loading.IsDone)
			{
				UELogMan.LogError("load bundle error: www is null! " + name);
				return;
			}
			loadingBundle.SetAssetBundle(loading.GetAssetBundle());
			mDicLoadingBundle.Remove(name);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			List<string>.Enumerator enumerator = loadingBundle.SetFile.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!mDicAsset.ContainsKey(enumerator.Current))
				{
					UnityEngine.Object obj = loadingBundle.LoadAsset(enumerator.Current);
					if (null != obj)
					{
						UEAsset uEAsset = new UEAsset(enumerator.Current, obj);
						uEAsset.SetStayType(ASSET_STAY_TYPE.SCENE_LIEF);
						mDicAsset.Add(enumerator.Current, uEAsset);
					}
				}
			}
			for (int i = 0; i < loadingBundle.LstCallBack.Count; i++)
			{
				LoadAsset(loadingBundle.LstCallBack[i].AssetName, loadingBundle.LstCallBack[i].Callback, mParent.LoadAsync, loadingBundle);
			}
			loadingBundle.LstCallBack.Clear();
			loadingBundle.Release(false);
		}

		internal bool LoadInitBundle(string bundlename)
		{
			UEBundle bundleByBundleName = GetBundleByBundleName(bundlename);
			if (bundleByBundleName == null)
			{
				return false;
			}
			if (bundleByBundleName.IsLoaded)
			{
				return true;
			}
			if (InLoadingBundle(bundlename))
			{
				return true;
			}
			UEBundleLoadParam param = new UEBundleLoadParam
			{
				Name = bundleByBundleName.BundleName,
				CallAction = OnLoadInitBundle
			};
			UEEngineRoot.ResMgrImp.LoadingMan.AddLoader(param);
			mDicLoadingBundle.Add(bundleByBundleName.BundleName, bundleByBundleName);
			return true;
		}

		protected void OnLoadInitBundle(string name, UEBundleLoading loading)
		{
			UEBundle loadingBundle = GetLoadingBundle(name);
			if (loadingBundle == null)
			{
				UELogMan.LogError("load bundle error: cant find uebundle in game! " + name);
				return;
			}
			if (loading == null || !loading.IsDone)
			{
				UELogMan.LogError("load bundle error: www is null! " + name);
				return;
			}
			loadingBundle.SetAssetBundle(loading.GetAssetBundle());
			mDicLoadingBundle.Remove(name);
			if (loadingBundle.BundleState == BUNDLE_STATE.NOT_UNLOAD_DEPENDENT_PACKAGE || loadingBundle.BundleState == BUNDLE_STATE.NOT_UNLOAD_AND_LOADASSET_DEPENDENT_PACKAGE)
			{
				mParent.InitBundleCount--;
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			List<string>.Enumerator enumerator = loadingBundle.SetFile.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (mDicAsset.ContainsKey(enumerator.Current))
				{
					continue;
				}
				UnityEngine.Object obj = loadingBundle.LoadAsset(enumerator.Current);
				if (null != obj)
				{
					UEAsset uEAsset = new UEAsset(enumerator.Current, obj);
					uEAsset.SetStayType(loadingBundle.StayType);
					mDicAsset.Add(enumerator.Current, uEAsset);
					if (Platform.ShowLoadDebugLog)
					{
						UELogMan.LogMsg("OnInitAsset: " + enumerator.Current + " bundle:" + loadingBundle.BundleName);
					}
				}
			}
			loadingBundle.Release(false);
			mParent.InitBundleCount--;
		}

		internal override bool ReleaseAssetCallback(string assetname, Action<string, object> func)
		{
			if (UEEngineRoot.ResMgrImp.AssetLoadingMan.ReleaseAssetCallback(assetname, func))
			{
				return true;
			}
			UEBundle loadingBundleByAssetName = GetLoadingBundleByAssetName(assetname);
			if (loadingBundleByAssetName == null)
			{
				return false;
			}
			loadingBundleByAssetName.ReleaseAssetCallBack(assetname, func);
			return true;
		}

		protected void OnLoadBundle(string name, UEBundleLoading loading)
		{
			UEBundle loadingBundle = GetLoadingBundle(name);
			if (loadingBundle == null)
			{
				UELogMan.LogError("onloadbundle but not in loading map! " + name);
				return;
			}
			if (!loadingBundle.SetAssetBundle(loading.GetAssetBundle()))
			{
				SendLoadBundleErrorCallBack(loadingBundle);
				ReleaseInLoadBundleError(loadingBundle);
				return;
			}
			mDicLoadingBundle.Remove(name);
			if (mDicBundle.ContainsKey(name))
			{
				UELogMan.LogError("add bundle error: " + name);
			}
			else
			{
				mDicBundle.Add(name, loadingBundle);
			}
			AsyncLoadAsset(loadingBundle);
		}

		private void SendLoadBundleErrorCallBack(UEBundle bundle)
		{
			if (bundle == null || bundle.LstCallBack == null)
			{
				return;
			}
			for (int i = 0; i < bundle.LstCallBack.Count; i++)
			{
				AssetCallBack assetCallBack = bundle.LstCallBack[i];
				if (assetCallBack.Callback != null)
				{
					assetCallBack.Callback(assetCallBack.AssetName, null);
					assetCallBack.Callback = null;
				}
			}
			bundle.LstCallBack.Clear();
		}

		protected void LoadAssetFromBundle(UEBundle bundle)
		{
			for (int i = 0; i < bundle.LstCallBack.Count; i++)
			{
				LoadAsset(bundle.LstCallBack[i].AssetName, bundle.LstCallBack[i].Callback, mParent.LoadAsync, bundle);
			}
		}
	}
}
