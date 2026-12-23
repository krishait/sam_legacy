using UEPlatform;
using UnityEngine;

namespace UEEngine
{
	public class UEEngineRoot
	{
		private static UEEngineRoot mSystem = null;

		private UEResourceMan mResMgr;

		private UERealtime mRealTime;

		private UEScene mScene;

		private UECamera mCamera;

		private UEAudioMan mSoundMan;

		private UEAttackActionMan mAttackActionModule;

		private UEEffectMan mEffectMan;

		private RES_LOAD_TYPE mResLoadType = RES_LOAD_TYPE.RESLOAD_FROM_RESOURCES_AND_BUNDLE;

		private float LogTime;

		private bool mbEditor;

		private static string mPersistentDataPath = Application.persistentDataPath;

		public static string PersistentDataPath
		{
			get
			{
				return mPersistentDataPath;
			}
			set
			{
				mPersistentDataPath = value;
			}
		}

		public static UEEngineRoot Root
		{
			get
			{
				return mSystem;
			}
		}

		public static UEResourceMan ResMgr
		{
			get
			{
				return (mSystem != null) ? mSystem.mResMgr : null;
			}
		}

		public static UERealtime RealTime
		{
			get
			{
				return mSystem.mRealTime;
			}
		}

		public static UEEffectMan EffectMan
		{
			get
			{
				if (mSystem == null) return null;
				return mSystem.mEffectMan;
			}
		}

		public static UEScene Scene
		{
			get
			{
				if (mSystem != null)
				{
					return mSystem.mScene;
				}
				return null;
			}
		}

		public static UECamera UECamera
		{
			get
			{
				if (mSystem == null) return null;
				return mSystem.mCamera;
			}
		}

		public static UEAudioMan SoundMan
		{
			get
			{
				if (mSystem == null) return null;
				return mSystem.mSoundMan;
			}
		}

		public static UEAttackActionMan UEAttackActionMan
		{
			get
			{
				if (mSystem == null) return null;
				return mSystem.mAttackActionModule;
			}
		}

		public static bool IsEditor
		{
			get
			{
				if (mSystem == null)
				{
					return true;
				}
				return mSystem.mbEditor;
			}
		}

		public static bool IsRunning
		{
			get
			{
				return null != mSystem;
			}
		}

		public static bool LoadFromResource
		{
			get
			{
				if (mSystem == null) return false;
				return mSystem.mResLoadType == RES_LOAD_TYPE.RESLOAD_FROM_RESOURCES;
			}
		}

		public static bool LoadFromBundle
		{
			get
			{
				return true;
			}
		}

		public static bool LoadFromBundleAndRes
		{
			get
			{
				return mSystem.mResLoadType == RES_LOAD_TYPE.RESLOAD_FROM_RESOURCES_AND_BUNDLE;
			}
		}

		public static RES_LOAD_TYPE ResLoadType
		{
			get
			{
				return mSystem.mResLoadType;
			}
			set
			{
				mSystem.mResLoadType = value;
			}
		}

		internal static UEResourceMan ResMgrImp
		{
			get
			{
				if (mSystem != null)
				{
					return mSystem.mResMgr;
				}
				return null;
			}
		}

		internal static UEScene SceneImp
		{
			get
			{
				return mSystem.mScene;
			}
			set
			{
				mSystem.mScene = value;
			}
		}

		public static void InitRoot(RES_LOAD_TYPE resloadtype = RES_LOAD_TYPE.RESLOAD_FROM_RESOURCES_AND_BUNDLE, bool beditor = false)
		{
			UEJsonUtil.InitJson();
			mSystem = new UEEngineRoot();
			mSystem.mbEditor = beditor;
			mSystem.mResLoadType = resloadtype;
			mSystem.Init();
		}

		internal static void SetResourceLoadingLevel(RESOURCE_LOADING_LEVEL level)
		{
			if (mSystem != null && mSystem.mResMgr != null)
			{
				mSystem.mResMgr.SetLoadingLevel(level);
			}
		}

		public static void Reset()
		{
			RES_LOAD_TYPE resloadtype = RES_LOAD_TYPE.RESLOAD_FROM_BUNDLE;
			if (mSystem != null)
			{
				resloadtype = mSystem.mResLoadType;
				mSystem.Destroy();
				mSystem = null;
			}
			InitRoot(resloadtype);
		}

		public static void DestroyRoot()
		{
			if (mSystem != null)
			{
				mSystem.OnDestory();
			}
		}

		private void Init()
		{
			mResMgr = new UEResourceMan();
			mResMgr.Start();
			mRealTime = new UERealtime();
			mScene = new UEScene();
			mSoundMan = new UEAudioMan();
			mSoundMan.Mute(Platform.SoundMute);
			mAttackActionModule = new UEAttackActionMan();
			mEffectMan = new UEEffectMan();
			mCamera = new UECamera();
		}

		public void OnDestory()
		{
			mSystem.Destroy();
			mSystem = null;
		}

		public void Update()
		{
			mRealTime.Update();
			if (mResMgr != null)
			{
				mResMgr.Update();
			}
			mScene.Update();
			mCamera.Update();
			mEffectMan.Update();
			mAttackActionModule.Update();
			mSoundMan.Update();
		}

		public void LateUpdate()
		{
			if (mScene != null)
			{
				mScene.LateUpdate();
			}
		}

		public void OnLevelWasLoaded()
		{
			mSystem.mResMgr.OnEnterScene();
			mSystem.mCamera.Enter();
			mSystem.mScene.OnEnter();
		}

		public void CleaningUpMemory(bool CleanAll = false)
		{
			if (EffectMan != null)
			{
				EffectMan.CleaningUpMemory(CleanAll);
			}
			if (ResMgr != null)
			{
				ResMgr.OnLeaveScene();
			}
		}

		private void Destroy()
		{
			LogTime = 0f;
			UEObjectAnimation.Destroy();
			mSoundMan.Destroy();
			mSoundMan = null;
			mAttackActionModule.Destroy();
			mAttackActionModule = null;
			mScene.Destroy();
			mScene = null;
			mEffectMan.Destroy();
			mEffectMan = null;
			mCamera.Destroy();
			mCamera = null;
			mResMgr.Release();
			mResMgr = null;
			mRealTime = null;
			if (null != UEModelAttach.msAttachHelper)
			{
				UEGameObjectUtil.Destroy(UEModelAttach.msAttachHelper);
			}
		}

		private void UpdateLogTime()
		{
			if (LoadFromBundle)
			{
				if (LogTime == 0f)
				{
					LogTime = Time.realtimeSinceStartup;
				}
				if (Time.realtimeSinceStartup - LogTime >= 5f)
				{
					UELogMan.CreateOutLog();
					LogTime = Time.realtimeSinceStartup;
				}
			}
		}
	}
}
