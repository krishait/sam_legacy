using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UEEngine
{
	public class UECompressedSceneAssetMan : UEAssetMan
	{
		private string mNewScene = string.Empty;

		private string mCurScene = string.Empty;

		private string mCurSceneBundleName = string.Empty;

		private string mActiveSceneBundleName = string.Empty;

		private SCENE_LOADING_STATE mState;

		public UECompressedSceneAssetMan(UEDLCMan parent)
			: base(parent)
		{
			mState = SCENE_LOADING_STATE.NONE;
		}

		internal bool GetScene(string assetname, Action callBack)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				UELogMan.LogError(string.Concat("SceneMan: can not find scene scenename is empty!  state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				return false;
			}
			if (mCurScene.Equals(assetname) || mNewScene.Equals(assetname))
			{
				UELogMan.LogError(string.Concat("SceneMan: load the same scene of ", assetname, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				return false;
			}
			UEBundle bundle = GetBundle(assetname);
			if (bundle == null)
			{
				UELogMan.LogError(string.Concat("can not find scene in bundlemap of ", assetname, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				if (callBack != null)
				{
					callBack();
				}
				return false;
			}
			mNewScene = assetname;
			if (bundle.IsLoaded)
			{
				UELogMan.LogError(string.Concat("GetScene of bundle is loaded", bundle.BundleName, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				if (mState == SCENE_LOADING_STATE.SCENE_LOADING)
				{
					mState = SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGE_LOADED;
				}
				LoadScene();
				return true;
			}
			if (mState == SCENE_LOADING_STATE.SCENE_LOADING)
			{
				mState = SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGED_LOADING;
			}
			else
			{
				mState = SCENE_LOADING_STATE.SCENE_BUNDLE_LOADING;
			}
			bundle.AddAssetCallBack(bundle.BundleName, null);
			UEBundleLoadParam param = new UEBundleLoadParam
			{
				Name = bundle.BundleName,
				CallAction = OnLoadBundle,
				Priority = LOADPRIORITY.HIGHEST,
				AsyncType = LOAD_ASYNC.SYNC
			};
			UELogMan.LogMsg(string.Concat("GetScene of load scenebundle ", bundle.BundleName, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
			UEEngineRoot.ResMgrImp.LoadingMan.AddLoader(param);
			if (mDicLoadingBundle.ContainsKey(bundle.BundleName))
			{
				UELogMan.LogError(string.Concat("UECompressedSceneAssetMan GetScene() is already loading bundle ", bundle.BundleName, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
			}
			else
			{
				mDicLoadingBundle.Add(bundle.BundleName, bundle);
			}
			return true;
		}

		private void ReleaseInLoading()
		{
			if (string.IsNullOrEmpty(mNewScene))
			{
				UELogMan.LogMsg("ReleaseInLoading curscene is null! curscene: " + mCurScene + " newscene: " + mNewScene);
				return;
			}
			UEBundle bundle = GetBundle(mCurScene);
			if (bundle == null)
			{
				UELogMan.LogMsg(string.Concat("ReleaseInLoading bundle is null!", mCurScene, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
			}
			else if (mState == SCENE_LOADING_STATE.SCENE_BUNDLE_LOADING)
			{
				UEBundleLoading loadingInMan = UEEngineRoot.ResMgrImp.LoadingMan.GetLoadingInMan(bundle.BundleName);
				if (loadingInMan != null)
				{
					loadingInMan.Release();
					UELogMan.LogError(string.Concat("ReleaseInLoading of load scenebundle ", bundle.BundleName, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				}
				else
				{
					UELogMan.LogMsg(string.Concat("ReleaseInLoading downloading is null!", bundle.BundleName, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				}
				if (mDicLoadingBundle.ContainsKey(bundle.BundleName))
				{
					mDicLoadingBundle[bundle.BundleName].Release();
					mDicLoadingBundle.Remove(bundle.BundleName);
				}
			}
			else if (mState == SCENE_LOADING_STATE.SCENE_LOADING)
			{
				mState = SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGE_LOADED;
				UELogMan.LogMsg(string.Concat("ReleaseInLoading of scene loading change: ", bundle.BundleName, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
			}
		}

		protected void OnLoadBundle(string name, UEBundleLoading loading)
		{
			UEBundle loadingBundle = GetLoadingBundle(name);
			if (loadingBundle == null)
			{
				UELogMan.LogMsg("UECompressedSceneAssetMan OnLoadBundle of null: " + name + " state: " + mState);
			}
			else if (loading != null && loading.IsDone)
			{
				loadingBundle.SetAssetBundle(loading.GetAssetBundle());
				mDicLoadingBundle.Remove(name);
				mDicBundle.Add(name, loadingBundle);
				if (mState == SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGED_LOADING)
				{
					mState = SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGE_LOADED;
				}
				else if (mState == SCENE_LOADING_STATE.SCENE_BUNDLE_LOADING)
				{
					mState = SCENE_LOADING_STATE.SCENE_BUNDLE_LOADED;
				}
				UELogMan.LogMsg(string.Concat("OnLoadBundle of set bundle begin load scene: ", name, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				loadingBundle.AddAssetReference(name, name.GetHashCode());
				LoadScene();
			}
			else
			{
				string text = ((loading != null) ? loading.IsDone.ToString() : string.Empty);
				UELogMan.LogMsg(string.Concat("OnLoadBundle of loading bundle failed: ", name, " isdone: ", text, " state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				mDicLoadingBundle.Remove(name);
			}
		}

		private void LoadScene()
		{
			if (mState != SCENE_LOADING_STATE.SCENE_BUNDLE_LOADED && mState != SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGE_LOADED)
			{
				UELogMan.LogError(string.Concat("LoadScene error: ", mNewScene, " load state: ", mState, " curscene: ", mCurScene, " newscene: ", mNewScene));
				return;
			}
			UELogMan.LogMsg(string.Concat("LoadScene curstate: ", mState, " begin load scene: ", mNewScene));
			mCurScene = mNewScene;
			mState = SCENE_LOADING_STATE.SCENE_LOADING;
			string fileNameWithoutExtentByPathName = UEEngineFileUtil.GetFileNameWithoutExtentByPathName(mCurScene);
			SceneManager.LoadSceneAsync(fileNameWithoutExtentByPathName);
			UEBundle bundle = GetBundle(mCurScene);
			if (bundle != null)
			{
				mCurSceneBundleName = bundle.BundleName;
			}
		}

		public bool OnSceneLevelLoaded()
		{
			if (mState == SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGE_LOADED && !string.IsNullOrEmpty(mNewScene) && mNewScene != mCurScene)
			{
				LoadScene();
				UELogMan.LogMsg("OnSceneLevelLoaded mNewScene: " + mNewScene + " Cur scene: " + mCurScene + " load state: " + mState);
				return false;
			}
			if (mState == SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGED_LOADING)
			{
				UELogMan.LogMsg(string.Concat("OnSceneLevelLoaded curstate: ", mState, " mNewScene: ", mNewScene, " mCurScene: ", mCurScene));
				UnloadBundle(mCurScene + ".unity3d");
				return false;
			}
			UELogMan.LogMsg(string.Concat("OnSceneLevelLoaded curstate: ", mState, " mNewScene: ", mNewScene, " mCurScene: ", mCurScene));
			if (mState == SCENE_LOADING_STATE.SCENE_LOADING)
			{
				mState = SCENE_LOADING_STATE.SCENE_LOADED;
			}
			if (!string.IsNullOrEmpty(mActiveSceneBundleName) && mActiveSceneBundleName != mCurSceneBundleName)
			{
				UnloadBundle(mActiveSceneBundleName);
			}
			mActiveSceneBundleName = mCurSceneBundleName;
			int lmCount = LightmapSettings.lightmaps != null ? LightmapSettings.lightmaps.Length : 0;
			UELogMan.LogMsg(string.Format("[LightmapCheck] Scene '{0}' loaded. Lightmaps count: {1}", mCurScene, lmCount));
			return true;
		}

		public float GetSceneLoadProgress()
		{
			if (mState == SCENE_LOADING_STATE.SCENE_LOADED)
			{
				return 1f;
			}
			if (mState == SCENE_LOADING_STATE.SCENE_LOADING)
			{
				return 0.90f;
			}
			if (mState == SCENE_LOADING_STATE.SCENE_BUNDLE_LOADING || mState == SCENE_LOADING_STATE.SCENE_BUNDLE_CHANGED_LOADING)
			{
				if (mDicLoadingBundle != null && UEEngineRoot.ResMgrImp != null && UEEngineRoot.ResMgrImp.LoadingMan != null)
				{
					foreach (KeyValuePair<string, UEBundle> kv in mDicLoadingBundle)
					{
						UEBundleLoading loading = UEEngineRoot.ResMgrImp.LoadingMan.GetLoadingInMan(kv.Key);
						if (loading != null)
						{
							return Mathf.Clamp01(loading.Progress) * 0.85f;
						}
					}
				}
				return 0f;
			}
			return 0f;
		}

		internal override void Release()
		{
			base.Release();
			UELogMan.LogMsg(string.Concat("Release: ", mState, " mNewScene: ", mNewScene, " mCurScene: ", mCurScene));
			if (!string.IsNullOrEmpty(mActiveSceneBundleName))
			{
				UnloadBundle(mActiveSceneBundleName);
				mActiveSceneBundleName = string.Empty;
			}
			mNewScene = string.Empty;
			mCurScene = string.Empty;
			mCurSceneBundleName = string.Empty;
			mState = SCENE_LOADING_STATE.NONE;
		}

		public override bool HasAssetLoaded(string name)
		{
			return false;
		}
	}
}
