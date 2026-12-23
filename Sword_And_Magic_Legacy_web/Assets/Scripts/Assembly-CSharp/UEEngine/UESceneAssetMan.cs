using System;
using UnityEngine;

namespace UEEngine
{
	public class UESceneAssetMan : UEAssetMan
	{
		private string mCurScene = string.Empty;

		private float mLoadTime;

		public UESceneAssetMan(UEDLCMan parent)
			: base(parent)
		{
		}

		internal bool GetScene(string assetname, Action callBack)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				UELogMan.LogError("can not find scene scenename is empty! ");
				return false;
			}
			UEBundle bundleByAssetName = mParent.GetBundleByAssetName(assetname);
			if (bundleByAssetName == null)
			{
				UELogMan.LogError("can not find scene: " + assetname + " in DLC Man!");
				return false;
			}
			if (mCurScene == assetname)
			{
				return false;
			}
			if (null == bundleByAssetName.LoadScene(assetname))
			{
				return false;
			}
			if (callBack != null)
			{
				callBack();
			}
			string name = assetname.Replace(".unity3d", string.Empty);
			LoadScene(name);
			return true;
		}

		private void LoadScene(string name)
		{
			mLoadTime = Time.realtimeSinceStartup;
			UELogMan.LogMsg("Begin load Scene: " + mLoadTime);
			mCurScene = name;
			UEScene sceneImp = UEEngineRoot.SceneImp;
			sceneImp.OnEnterScene = (Action)Delegate.Combine(sceneImp.OnEnterScene, new Action(OnLevelLoaded));
			Application.LoadLevelAsync(name);
		}

		private string mActiveSceneBundle = string.Empty;

		private void OnLevelLoaded()
		{
			UEScene sceneImp = UEEngineRoot.SceneImp;
			sceneImp.OnEnterScene = (Action)Delegate.Remove(sceneImp.OnEnterScene, new Action(OnLevelLoaded));
			string nextBundle = mCurScene + ".unity3d";
			if (!string.IsNullOrEmpty(mActiveSceneBundle) && mActiveSceneBundle != nextBundle)
			{
				UEBundle oldBundle = GetBundle(mActiveSceneBundle);
				if (oldBundle != null)
				{
					oldBundle.UnloadBundle();
				}
			}
			mActiveSceneBundle = nextBundle;
			int lmCount = LightmapSettings.lightmaps != null ? LightmapSettings.lightmaps.Length : 0;
			UELogMan.LogMsg(string.Format("[LightmapCheck] UESceneAssetMan Scene '{0}' loaded. Lightmaps count: {1}", mCurScene, lmCount));
			UELogMan.LogMsg("load Scene time: " + (Time.realtimeSinceStartup - mLoadTime));
		}

		public override bool HasAssetLoaded(string name)
		{
			return false;
		}
	}
}
