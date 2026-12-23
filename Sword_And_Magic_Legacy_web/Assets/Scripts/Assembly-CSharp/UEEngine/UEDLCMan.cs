using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEDLCMan
	{
		public bool HasInitialized;

		private UEDownLoading mFileDownLoading;

		private BUNDLE_FILE_LOAD_STATE mState;

		internal bool CompressedLoad { get; set; }

		public bool LoadAsync { get; set; }

		public uint Version { get; set; }

		public UECommonAssetMan AssetMan { get; private set; }

		public UESceneAssetMan SceneMan { get; private set; }

		public UEBundleInfoMap BundleMap { get; private set; }

		public UECompressedAssetMan CompressedAssetMan { get; private set; }

		public UECompressedSceneAssetMan CompressedSceneAssetMan { get; private set; }

		public UEBundlePretreatment Pretreatment { get; private set; }

		public int InitBundleCount { get; set; }

		public UEDLCMan()
		{
			LoadAsync = true;
			CompressedLoad = true;
			BundleMap = new UEBundleInfoMap();
			AssetMan = new UECommonAssetMan(this);
			SceneMan = new UESceneAssetMan(this);
			CompressedAssetMan = new UECompressedAssetMan(this);
			CompressedSceneAssetMan = new UECompressedSceneAssetMan(this);
			Pretreatment = new UEBundlePretreatment(this);
			mState = BUNDLE_FILE_LOAD_STATE.BEGIN;
		}

		internal void SetLoadingLevel(RESOURCE_LOADING_LEVEL level)
		{
			switch (level)
			{
			case RESOURCE_LOADING_LEVEL.FASTEST:
				CompressedAssetMan.UnLoadBundleDelayTime = 5f;
				break;
			case RESOURCE_LOADING_LEVEL.COMMONLY:
				CompressedAssetMan.UnLoadBundleDelayTime = 0f;
				break;
			default:
				CompressedAssetMan.UnLoadBundleDelayTime = 0f;
				break;
			}
		}

		public bool CanLoadBundleByCount(int maxCount)
		{
			return CompressedAssetMan.GetLoadedBundleCount() < maxCount;
		}

		public int GetLoadedAssetCount()
		{
			int num = 0;
			if (CompressedLoad)
			{
				return CompressedAssetMan.DicAsset.Count;
			}
			return AssetMan.DicAsset.Count;
		}

		public int GetLoadingAssetCount()
		{
			int num = 0;
			if (CompressedLoad)
			{
				return CompressedAssetMan.DicLoadingAsset.Count;
			}
			return AssetMan.DicLoadingAsset.Count;
		}

		public List<UEAsset> GetRefAssetLst()
		{
			if (CompressedLoad)
			{
				return CompressedAssetMan.GetRefAssetLst();
			}
			return AssetMan.GetRefAssetLst();
		}

		public void Release()
		{
			HasInitialized = false;
			Pretreatment.Release();
			AssetMan.Release();
			AssetMan = null;
			SceneMan.Release();
			SceneMan = null;
			CompressedAssetMan.Release();
			CompressedAssetMan = null;
			CompressedSceneAssetMan.Release();
			CompressedSceneAssetMan = null;
			BundleMap.Release();
			BundleMap = null;
			mState = BUNDLE_FILE_LOAD_STATE.END;
		}

		public void OnLeaveScene(bool skip = false)
		{
			AssetMan.OnLeaveScene(skip);
			SceneMan.OnLeaveScene(skip);
			CompressedAssetMan.OnLeaveScene(skip);
			CompressedSceneAssetMan.OnLeaveScene(skip);
		}

		internal bool OnSceneLevelLoaded()
		{
			return CompressedSceneAssetMan.OnSceneLevelLoaded();
		}

		internal bool InitialSuccess()
		{
			if (mState != BUNDLE_FILE_LOAD_STATE.END)
			{
				return false;
			}
			if (Pretreatment.IsError())
			{
				UEMainFrame.Get().OnDLCPretreatmentError();
				return false;
			}
			return Pretreatment.IsFinished();
		}

		public void GetBootLoadProgress(out int stage, out int loaded, out int total, out float progress01)
		{
			if (mState == BUNDLE_FILE_LOAD_STATE.BEGIN || mState == BUNDLE_FILE_LOAD_STATE.LOADING)
			{
				stage = 1;
				loaded = 0;
				total = 0;
				progress01 = (mFileDownLoading != null) ? Mathf.Clamp01(mFileDownLoading.Progress) : 0f;
				return;
			}
			stage = 2;
			if (Pretreatment != null)
			{
				Pretreatment.GetProgress(out loaded, out total, out progress01);
			}
			else
			{
				loaded = 0;
				total = 0;
				progress01 = 0f;
			}
		}

		public bool InitGameData()
		{
			bool result = true;
			InitBundleCount = 1;
			Pretreatment.BeginPretreatment();
			return result;
		}

		public bool HasAsset(string assetname)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			return GetBundleByAssetName(assetname) != null;
		}

		public bool HasAssetInLoadedDic(string assetname)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			if (CompressedAssetMan.HasAssetInLoadedDic(assetname))
			{
				return true;
			}
			if (CompressedSceneAssetMan.HasAssetInLoadedDic(assetname))
			{
				return true;
			}
			return false;
		}

		public UEBundle GetBundleByBundleName(string bundlename)
		{
			return BundleMap.GetBundle(bundlename);
		}

		public UEBundle GetBundleByAssetName(string assetname)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			return BundleMap.GetBundleByAssetName(assetname);
		}

		internal object GetAsset(string assetname)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			object obj = null;
			if (CompressedLoad)
			{
				return CompressedAssetMan.GetAssetInTime(assetname);
			}
			return AssetMan.GetAssetInTime(assetname);
		}

		internal bool GetAsset(string assetname, Action<string, object> callback, LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE, LOAD_ASYNC async = LOAD_ASYNC.ASYNC)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			UEAssetMan assetMan = GetAssetMan(assetname);
			if (assetMan != null)
			{
				return assetMan.GetAsset(assetname, callback, staytype, priority, async);
			}
			return false;
		}

		internal bool InitGameData(string bundlename)
		{
			if (CompressedLoad)
			{
				return CompressedAssetMan.LoadInitBundle(bundlename);
			}
			return false;
		}

		internal void PreloadBundle(string bundlename)
		{
			if (CompressedLoad)
			{
				CompressedAssetMan.PreloadBundleAssets(bundlename);
			}
			else
			{
				AssetMan.PreloadBundle(bundlename);
			}
		}

		internal bool GetScene(string name, Action callback = null)
		{
			if (CompressedLoad)
			{
				return CompressedSceneAssetMan.GetScene(name, callback);
			}
			return SceneMan.GetScene(name, callback);
		}

		internal void ReleaseAsset(string assetname, bool removeindic = false)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			UEAssetMan assetMan = GetAssetMan(assetname);
			if (assetMan != null)
			{
				assetMan.ReleaseAssetReference(assetname, removeindic);
			}
		}

		internal bool ReleaseAssetCallback(string assetname, Action<string, object> func)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			if (string.IsNullOrEmpty(assetname) || func == null)
			{
				return false;
			}
			UEAssetMan assetMan = GetAssetMan(assetname);
			if (assetMan != null)
			{
				return assetMan.ReleaseAssetCallback(assetname, func);
			}
			return false;
		}

		public UnityEngine.Object LoadAssetByAssetName(string assetname)
		{
			if (assetname.Contains("Assets&Resources&"))
			{
				assetname = UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			UEBundle bundleByAssetName = GetBundleByAssetName(assetname);
			if (bundleByAssetName == null)
			{
				return null;
			}
			return bundleByAssetName.LoadAsset(assetname);
		}

		public void Update()
		{
			if (mFileDownLoading != null)
			{
				if (mFileDownLoading.CanDestroy())
				{
					mFileDownLoading.Release();
					mFileDownLoading = null;
				}
				else
				{
					mFileDownLoading.Update();
				}
			}
			UpdateState();
			if (CompressedLoad)
			{
				CompressedAssetMan.Update();
				CompressedSceneAssetMan.Update();
			}
			else
			{
				AssetMan.Update();
				SceneMan.Update();
			}
		}

		protected UEAssetMan GetAssetMan(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return null;
			}
			if (CompressedLoad)
			{
				return CompressedAssetMan;
			}
			return AssetMan;
		}

		private void UpdateState()
		{
			if (mState == BUNDLE_FILE_LOAD_STATE.FAILED)
			{
				ReleaseStateInfo();
				UEMainFrame.Get().OnInitDLCError();
			}
			else if (mState == BUNDLE_FILE_LOAD_STATE.FINISHED)
			{
				ReleaseStateInfo();
				InitGameData();
			}
		}

		private void ReleaseStateInfo()
		{
			mState = BUNDLE_FILE_LOAD_STATE.END;
			if (mFileDownLoading != null)
			{
				mFileDownLoading.Release();
				mFileDownLoading = null;
			}
		}

		public bool InitDLCMan()
		{
			if (mState != BUNDLE_FILE_LOAD_STATE.BEGIN && mState != BUNDLE_FILE_LOAD_STATE.LOADING)
			{
				return true;
			}
			HasInitialized = BundleMap.LoadDLCFileFromPersist();
			if (!HasInitialized)
			{
				mState = BUNDLE_FILE_LOAD_STATE.LOADING;
				UELoadParam param = new UELoadParam
				{
					Name = UEBundleInfoMap.BUNDLE_INFO_NAME,
					CallAction = OnLoadDLCFile
				};
				if (mFileDownLoading == null)
				{
					mFileDownLoading = new UEDownLoading(param);
				}
				if (!mFileDownLoading.BeginLoad())
				{
					mState = BUNDLE_FILE_LOAD_STATE.FAILED;
					return true;
				}
				mFileDownLoading.Update();
			}
			else
			{
				mState = BUNDLE_FILE_LOAD_STATE.FINISHED;
			}
			return true;
		}

		private void OnLoadDLCFile(string name, UEDownLoading loading)
		{
			if (loading == null)
			{
				UELogMan.LogError("OnLoadDLCFile loading is error " + name);
				mState = BUNDLE_FILE_LOAD_STATE.FAILED;
				return;
			}
			string err = loading.GetError();
			if (!string.IsNullOrEmpty(err))
			{
				UELogMan.LogError("load bundle " + name + " error: " + err);
				mState = BUNDLE_FILE_LOAD_STATE.FAILED;
				return;
			}
			byte[] bytes = loading.GetBytes();
			if (bytes == null)
			{
				mState = BUNDLE_FILE_LOAD_STATE.FAILED;
			}
			else if (!BundleMap.LoadFromBytes(bytes))
			{
				mState = BUNDLE_FILE_LOAD_STATE.FAILED;
			}
			else
			{
				mState = BUNDLE_FILE_LOAD_STATE.FINISHED;
			}
		}

		internal void ReleaseBundleReference(string assetname, int hashcode)
		{
			CompressedAssetMan.ReleaseBundleReference(assetname, hashcode);
		}

		internal void AddLoadedBundle(UEBundle bundle)
		{
			CompressedAssetMan.AddLoadedBundle(bundle);
		}

		public string GetDebugStayAssetInfo()
		{
			string empty = string.Empty;
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			List<string> list5 = new List<string>();
			List<UEAsset> stayAssetLst = CompressedAssetMan.GetStayAssetLst();
			for (int i = 0; i < stayAssetLst.Count; i++)
			{
				UEBundle bundleByAssetName = GetBundleByAssetName(stayAssetLst[i].AssetName);
				if (bundleByAssetName != null)
				{
					if (bundleByAssetName.BundleName.Equals("Data.bundle"))
					{
						list.Add(stayAssetLst[i].AssetName);
					}
					else if (bundleByAssetName.BundleName.Equals("Config.bundle"))
					{
						list2.Add(stayAssetLst[i].AssetName);
					}
					else if (bundleByAssetName.BundleName.Equals("Interface.bundle"))
					{
						list3.Add(stayAssetLst[i].AssetName);
					}
					else if (bundleByAssetName.BundleName.Equals("Model&Player&base&male.bundle"))
					{
						list4.Add(stayAssetLst[i].AssetName);
					}
					else if (bundleByAssetName.BundleName.Equals("Model&Player&base&female.bundle"))
					{
						list5.Add(stayAssetLst[i].AssetName);
					}
				}
			}
			empty += "Data:";
			for (int j = 0; j < list.Count; j++)
			{
				empty = empty + " " + list[j];
			}
			empty += "\nConfig:";
			for (int k = 0; k < list2.Count; k++)
			{
				empty = empty + " " + list2[k];
			}
			empty += "\nmale:";
			for (int l = 0; l < list4.Count; l++)
			{
				empty = empty + " " + list4[l];
			}
			empty += "\nfemale:";
			for (int m = 0; m < list5.Count; m++)
			{
				empty = empty + " " + list5[m];
			}
			empty += "\ninterface:";
			for (int n = 0; n < list3.Count; n++)
			{
				empty = empty + " " + list3[n];
			}
			return empty;
		}

		public void SaveLoadedAssets()
		{
			string path = UEEngineRoot.PersistentDataPath + "/AssetInfo.txt";
			UETextFile uETextFile = new UETextFile();
			if (!uETextFile.OpenWrite(path, OPEN_MODE.OPEN_WRITE_CREATE))
			{
				uETextFile.Close();
				return;
			}
			if (CompressedLoad)
			{
				CompressedAssetMan.SaveLoadedAssets(uETextFile);
			}
			uETextFile.Close();
		}

		private static int SortDebugData(ResDebugData left, ResDebugData right)
		{
			if (left == null || right == null)
			{
				return 0;
			}
			if (left.Time > right.Time)
			{
				return -1;
			}
			return 1;
		}
	}
}
