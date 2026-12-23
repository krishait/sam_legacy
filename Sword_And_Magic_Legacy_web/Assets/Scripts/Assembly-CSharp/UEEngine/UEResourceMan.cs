using System;
using UnityEngine;

namespace UEEngine
{
	public class UEResourceMan
	{
		public const int FASTEST_BUNDLE_COUNT = 3;

		public const int COMMENLY_BUNDLE_COUNT = 2;

		public const int SLOW_BUNDLE_COUNT = 1;

		public const int FASTEST_UNLOADBUNDLE_TIME = 5;

		public const int COMMENLY_UNLOADBUNDLE_TIME = 0;

		public const int SLOW_UNLOADBUNDLE_TIME = 0;

		protected bool IsResReady;

		public bool IsDebug { get; set; }

		public UEDLCMan DLCMan { get; set; }

		public UEEditLoadMan EditLoadMan { get; set; }

		public UEBundleLoadingMan LoadingMan { get; private set; }

		public UEAssetLoadingMan AssetLoadingMan { get; private set; }

		public UELoadLocalResMan LocalLoadingMan { get; private set; }

		internal bool IsReady
		{
			get
			{
				if (!UEEngineRoot.LoadFromBundle)
				{
					return true;
				}
				return IsResReady;
			}
			set
			{
				IsResReady = value;
			}
		}

		internal RESOURCE_LOADING_LEVEL LoadingLevel { get; set; }

		internal bool CompressedLoad
		{
			get
			{
				return DLCMan.CompressedLoad;
			}
			set
			{
				DLCMan.CompressedLoad = value;
			}
		}

		internal bool LoadAsync
		{
			get
			{
				return DLCMan.LoadAsync;
			}
			set
			{
				DLCMan.LoadAsync = value;
			}
		}

		internal void Start()
		{
			DLCMan = new UEDLCMan();
			EditLoadMan = new UEEditLoadMan();
			LoadingMan = new UEBundleLoadingMan();
			AssetLoadingMan = new UEAssetLoadingMan();
			LocalLoadingMan = new UELoadLocalResMan();
		}

		internal void SetLoadingLevel(RESOURCE_LOADING_LEVEL level)
		{
			LoadingLevel = level;
			switch (level)
			{
			case RESOURCE_LOADING_LEVEL.FASTEST:
				LoadingMan.MaxLoadingNum = 3;
				break;
			case RESOURCE_LOADING_LEVEL.COMMONLY:
				LoadingMan.MaxLoadingNum = 2;
				break;
			default:
				LoadingMan.MaxLoadingNum = 1;
				break;
			}
			DLCMan.SetLoadingLevel(level);
		}

		internal void Release()
		{
			IsResReady = false;
			LoadingMan.Release();
			LoadingMan = null;
			AssetLoadingMan.Release();
			AssetLoadingMan = null;
			DLCMan.Release();
			DLCMan = null;
			EditLoadMan.Release();
			EditLoadMan = null;
			LocalLoadingMan.Release();
			LocalLoadingMan = null;
		}

		internal void Update()
		{
			AssetLoadingMan.Update();
			LoadingMan.Update();
			DLCMan.Update();
		}

		internal void OnEnterScene()
		{
		}

		internal void OnLeaveScene(bool skip = false)
		{
			DLCMan.OnLeaveScene(skip);
		}

		internal bool OnSceneLevelLoaded()
		{
			if (!UEEngineRoot.LoadFromBundle)
			{
				return true;
			}
			return DLCMan.OnSceneLevelLoaded();
		}

		public bool CanLoadBundleByCount(int maxCount)
		{
			if (LoadingLevel >= RESOURCE_LOADING_LEVEL.COMMONLY)
			{
				return DLCMan.CanLoadBundleByCount(maxCount);
			}
			return true;
		}

		public void GCCollect()
		{
			GC.Collect();
		}

		public string GetBundleName(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return string.Empty;
			}
			UEBundle bundleByAssetName = DLCMan.GetBundleByAssetName(assetname);
			if (bundleByAssetName != null)
			{
				return bundleByAssetName.BundleName;
			}
			return string.Empty;
		}

		public bool IsDLCLatestVersion(uint version)
		{
			if (!DLCMan.HasInitialized)
			{
				return false;
			}
			return DLCMan.Version >= version;
		}

		public bool InitResourceMan()
		{
			if (IsResReady)
			{
				return true;
			}
			if (!UEEngineRoot.LoadFromBundle)
			{
				if (UEDistrictConf.IsMultiLanguage())
				{
					IsResReady = EditLoadMan.InitEditLoad();
					return IsResReady;
				}
				IsResReady = true;
				return true;
			}
			IsResReady = true;
			if (!DLCMan.InitDLCMan())
			{
				UELogMan.LogError("init res man error load bundlemap error!");
			}
			return IsResReady;
		}

		public bool IsGameDataInit()
		{
			if (!UEEngineRoot.LoadFromBundle)
			{
				return true;
			}
			return DLCMan.InitialSuccess();
		}

		public bool InitGameData()
		{
			return DLCMan.InitGameData();
		}

		public object GetAsset(string assetname)
		{
			object obj = null;
			bool flag = false;
			if (string.IsNullOrEmpty(assetname))
			{
				return null;
			}
			return DLCMan.GetAsset(assetname);
		}

		public virtual bool GetAsset(string assetname, Action<string, object> callback, LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE, LOAD_ASYNC async = LOAD_ASYNC.ASYNC)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return false;
			}
			bool flag = false;
			return DLCMan.GetAsset(assetname, callback, priority, staytype, async);
		}

		public virtual bool PreloadAsset(string assetname, Action<string, object> callback = null, LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return false;
			}
			if (!assetname.Contains("Assets&Resources&"))
			{
				assetname = "Assets&Resources&" + assetname;
			}
			if (!UEEngineRoot.LoadFromBundle)
			{
				return false;
			}
			return DLCMan.GetAsset(assetname, callback, priority, staytype);
		}

		public virtual void PreloadBundle(string bundlename)
		{
			if (UEEngineRoot.LoadFromBundle)
			{
				DLCMan.PreloadBundle(bundlename);
			}
		}

		public bool GetScene(string name, Action callback = null)
		{
			bool flag = false;
			return DLCMan.GetScene(name, callback);
		}

		public void ReleaseAsset(string assetname, bool removeindic = false)
		{
			if (!string.IsNullOrEmpty(assetname))
			{
				DLCMan.ReleaseAsset(assetname, removeindic);
			}
		}

		public bool ReleaseAssetCallback(string assetname, Action<string, object> func)
		{
			if (string.IsNullOrEmpty(assetname) || func == null)
			{
				return false;
			}
			return DLCMan.ReleaseAssetCallback(assetname, func);
		}

		public UnityEngine.Object GetObjectInResources(string name)
		{
			if (!UEEngineRoot.IsEditor)
			{
				return null;
			}
			return EditLoadMan.GetObjectInResources(name) as UnityEngine.Object;
		}

		public bool HasAsset(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return false;
			}
			bool flag = false;
			return DLCMan.HasAsset(assetname);
		}

		public string GetDebugLoadLevelInfo()
		{
			string text = "内存：" + SystemInfo.systemMemorySize + " MB";
			if (LoadingLevel == RESOURCE_LOADING_LEVEL.SLOW)
			{
				return text + " 用的是低配机的加载配置！";
			}
			return text + " 用的是高配机的加载配置！";
		}
	}
}
