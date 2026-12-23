using System;
using System.Net;
using System.Text;
using GNET.Rpcdata;
using LitJson;
using UEEngine;
using UEPlatform;
using UnityEngine;
using Update;
using YunvaIM;

public class UEMainFrame
{
	public enum CLIENT_STATE
	{
		LOGO = 0,
		UPDATE = 1,
		GAMEINIT = 2,
		GAMELOGIN = 3,
		GAMEGAME = 4,
		RECONNECT = 5,
		COUNT = 6
	}

	public enum LOGOUT_TYPE
	{
		NONE = 0,
		EXIT = 1,
		BACKLOGIN = 2,
		RESELROLE = 3,
		RECONNECT = 4,
		DATAMIGRATE = 5
	}

	public class GameStart
	{
		public int InstID;

		public Vector3 InitPos;
	}

	public bool isLockFrame = true;

	public bool mVideoFinished = true;

	public static int OldIosScreenHeight;

	public bool StartGameSent;

	private CLIENT_STATE mNewClientState;

	private static UEMainFrame mFramework;

	private long mRunMilliSecond;

	private string[] mLstSceneName = new string[6];

	private float mScreenScale = 1f;

	private GameStart mStartInfo = new GameStart();

	private UEPauseInfo mPauseInfo = new UEPauseInfo();

	private bool mShowedHealthyGameNotice;

	private DlgHealthyGameNotice healthynotice;

	private bool isScreenBright = true;

	private float lastTouchTime;

	private float lastTouchCheckTime = 180f;

	public UEGame Game { get; set; }

	public EasyTouch EsyTouch { get; set; }

	public CLIENT_STATE ClientState { get; private set; }

	public float ScreenScale
	{
		get
		{
			return mScreenScale;
		}
	}

	public LOGOUT_TYPE LogoutType { get; set; }

	public bool AppFocused { get; private set; }

	public bool AppPaused { get; private set; }

	public float ResolutionScale { get; set; }

	public UEMainFrame()
	{
		ResolutionScale = 1f;
		if (UEGlobal.IsUseChannelSDK())
		{
			mShowedHealthyGameNotice = true;
			mVideoFinished = true;
		}
	}

	private void LogMessageReceived(string condition, string stackTrace, LogType type)
	{
		if (type == LogType.Exception)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, stackTrace, condition);
		}
	}

	public static UEMainFrame Get()
	{
		if (mFramework == null)
		{
			UELogMan.LogError("mainframe is null!");
		}
		return mFramework;
	}

	public static void CreateInstance()
	{
		if (mFramework == null)
		{
			mFramework = new UEMainFrame();
		}
	}

	public void StartGame(int instid, Vector3 initpos)
	{
		mStartInfo.InstID = instid;
		mStartInfo.InitPos = initpos;
		SetClientState(CLIENT_STATE.GAMEGAME);
	}

	public void StartInit()
	{
		SetClientState(CLIENT_STATE.GAMEINIT);
	}

	public void StartLogin()
	{
		UELogin.Get().OnEndLoginState();
		SetClientState(CLIENT_STATE.GAMELOGIN);
	}

	public void LogoutGame(LOGOUT_TYPE type)
	{
		LogoutType = type;
		switch (type)
		{
		case LOGOUT_TYPE.EXIT:
			SDKMan.GetInstance().Reset();
			SetClientState(CLIENT_STATE.UPDATE);
			break;
		case LOGOUT_TYPE.BACKLOGIN:
			StartLogin();
			Game.LoadType = UEGame.LOADING_TYPE.BACK_TO_LOGIN;
			break;
		case LOGOUT_TYPE.RESELROLE:
			StartLogin();
			Game.LoadType = UEGame.LOADING_TYPE.BACK_SEL_ROLE;
			break;
		case LOGOUT_TYPE.RECONNECT:
			SetClientState(CLIENT_STATE.RECONNECT);
			break;
		case LOGOUT_TYPE.DATAMIGRATE:
			SetClientState(CLIENT_STATE.GAMELOGIN);
			Game.LoadType = UEGame.LOADING_TYPE.DATAMIGRATE;
			break;
		}
	}

	public static void SetUpResolution()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		return;
#else
		int[] obj = new int[4] { 2160, 1440, 1080, 720 };
		int height = Screen.currentResolution.height;
		int num = height;
		int[] array = obj;
		foreach (int num2 in array)
		{
			if (height >= num2)
			{
				num = num2;
				break;
			}
		}
		if (num != height)
		{
			Screen.SetResolution(Mathf.RoundToInt((float)Screen.currentResolution.width * (float)num / (float)height), num, true);
			Get().ResolutionScale = (float)num / (float)height;
		}
#endif
	}

	private void SetResourceLoadingLevel()
	{
		RESOURCE_LOADING_LEVEL resourceLoadLevel = GetResourceLoadLevel();
		UEEngineRoot.SetResourceLoadingLevel(resourceLoadLevel);
		SetEffectManCacheLevel(resourceLoadLevel);
	}

	private void SetEffectManCacheLevel(RESOURCE_LOADING_LEVEL level)
	{
		if (level >= RESOURCE_LOADING_LEVEL.COMMONLY)
		{
			UEEngineRoot.EffectMan.MaxCachCount = 80;
		}
	}

	public static RESOURCE_LOADING_LEVEL GetResourceLoadLevel()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		return RESOURCE_LOADING_LEVEL.FASTEST;
#else
		if (SystemInfo.systemMemorySize >= 1500)
		{
			return RESOURCE_LOADING_LEVEL.FASTEST;
		}
		return RESOURCE_LOADING_LEVEL.SLOW;
#endif
	}

	public void CalcScreenScale()
	{
		if (Screen.height <= 0)
		{
			mScreenScale = 1f;
		}
		else
		{
			mScreenScale = (float)Screen.height / 768f;
		}
	}

	public void SetClientState(CLIENT_STATE state)
	{
		if (mNewClientState != state)
		{
			mNewClientState = state;
		}
	}

	public void Awake()
	{
		if (!mShowedHealthyGameNotice)
		{
			SetUpResolution();
		}
		SDKMan.CreateInstance();
		UDPMan.CreateInstance();
		UEUITools.InitScreenWidthAndHeight();
		mLstSceneName[0] = "Main";
		mLstSceneName[1] = "Update";
		mLstSceneName[2] = "Init";
		mLstSceneName[3] = "Login";
		mLstSceneName[4] = "Game";
		mNewClientState = CLIENT_STATE.LOGO;
		ClientState = mNewClientState;
		Platform.LoadDebugInfo();
		RES_LOAD_TYPE resloadtype = RES_LOAD_TYPE.RESLOAD_FROM_RESOURCES_AND_BUNDLE;
		if (Platform.CurResLoadType != RES_LOAD_TYPE.RESLOAD_NONE)
		{
			resloadtype = Platform.CurResLoadType;
		}
		UEEngineRoot.InitRoot(resloadtype);
		InitUIMananger();
		CreateEasyTouchOjbects();
		CalcScreenScale();
		YunvaMan._instance.Init();
		SetTargetFrameRate();
		Application.backgroundLoadingPriority = ThreadPriority.Low;
		Screen.sleepTimeout = -1;
		UELocalNotify.Get().ClearAllNotifies();
	}

	public void Start()
	{
		
		if (UEGlobal.UseUDP())
		{
			UDPMan.Get().InitUDP();
		}
	}

	public void OnDestroy()
	{
		if (UEUpdate.Get().UpdateStarted)
		{
			UEUpdate.Get().EndUpdate();
		}
		if (Game != null)
		{
			Game.Release();
			Game = null;
		}
		mFramework = null;
		UELogMan.LogMsg("destroy main frame!");
		if (UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.OnDestory();
		}
		ResetScreenBrightness();
		SDKMan.GetInstance().StopGrowthy();
		AndroidQuit();
	}

	private void AndroidQuit()
	{
		if (YunvaIM.MonoSingleton<YunVaImInterface>.instance != null)
		{
			YunvaIM.MonoSingleton<YunVaImInterface>.instance.OnApplicationQuit();
		}
		if (YunvaIM.MonoSingleton<YunVaImSDK>.instance != null)
		{
			YunvaIM.MonoSingleton<YunVaImSDK>.instance.OnApplicationQuit();
		}
		if (MonoSingleton<EncodingHelper>.instance != null)
		{
			MonoSingleton<EncodingHelper>.instance.OnApplicationQuit();
		}
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					if (activity != null)
					{
						activity.Call("finish");
					}
				}
			}
		}
		catch {}
#endif
	}

	public void OnApplicationPause(bool paused)
	{
		UELogMan.LogMsg("OnApplicationPause: " + paused);
		if (paused && UEGlobal.GetClientSpecialConf() != null && UEGlobal.GetClientSpecialConf().CloseSkinDlgOnPause && UEGlobal.GetUIMan().GetDialog<DlgSkin>() != null)
		{
			UEGlobal.GetUIMan().CloseDialog<DlgSkinMain>();
		}
		if (UEGlobal.IsUseChannelSDK())
		{
			ResetScreenBrightness();
		}
		UEGlobal.StopRecordVoice();
		AppPaused = paused;
		if (AppPaused)
		{
			try
			{
				if (UEGlobal.GetConfig() != null)
				{
					UEGlobal.GetConfig().SaveSystemSetting();
				}
				PlayerPrefs.Save();
			}
			catch {}
			if (Game != null && Game.LocalInfo != null)
			{
				Game.LocalInfo.SetCalocPingState(false);
			}
			UELocalNotify.Get().RegistLocalNotifies();
			if (ClientState == CLIENT_STATE.GAMEGAME)
			{
				mPauseInfo.BeginPause();
			}
		}
		else
		{
			if (Game != null && Game.LocalInfo != null)
			{
				Game.LocalInfo.SetCalocPingState(true);
			}
			UELocalNotify.Get().ClearAllNotifies();
			ReturnToFrontDesk();
		}
		SetTargetFrameRate(AppPaused);
	}

	public void OnApplicationFocus(bool focus)
	{
		AppFocused = focus;
		SamClientSettings.OnFocusChanged(focus);
	}

	private void UpdateClientState()
	{
		if (ClientState != mNewClientState)
		{
			CLIENT_STATE targetState = mNewClientState;
			if (targetState == CLIENT_STATE.UPDATE)
			{
				if (Game != null)
				{
					Game.Release();
					Game = null;
					UELogMan.LogError("Game is null!");
				}
				UEEngineRoot.Reset();
				LogoutType = LOGOUT_TYPE.NONE;
				UEGlobal.GetUIMan().ChangeStage(UIStage.UIStageType.Update);
				if (!UEUpdate.Get().UpdateStarted && !UEUpdate.Get().StartUpdate())
				{
					UELogMan.LogError("Update Start Error!");
				}
			}
			else if (targetState == CLIENT_STATE.GAMEINIT)
			{
				if (Platform.ShowLoadDebugLog)
				{
					UELogMan.LogMsg("begin Init Resource man time: " + Time.realtimeSinceStartup);
				}
				if (!UEEngineRoot.ResMgr.InitResourceMan())
				{
					OnInitDLCError();
					return;
				}
				SetResourceLoadingLevel();
			}
			else if (targetState == CLIENT_STATE.GAMELOGIN)
			{
				if (Game == null)
				{
					Game = new UEGame();
					if (!Game.Init())
					{
						UELogMan.LogError("GameInitError");
						LogoutGame(LOGOUT_TYPE.EXIT);
						ClientState = mNewClientState;
						UEUpdate.Get().ShowInitGameErr();
						return;
					}
				}
				if (Game != null)
				{
					if (LogoutType == LOGOUT_TYPE.NONE)
					{
						Game.LoadType = UEGame.LOADING_TYPE.FIRST_LOGIN;
					}
					else
					{
						if (LogoutType == LOGOUT_TYPE.RESELROLE)
						{
							Game.LoadType = UEGame.LOADING_TYPE.BACK_SEL_ROLE;
						}
						else if (LogoutType == LOGOUT_TYPE.BACKLOGIN)
						{
							Game.LoadType = UEGame.LOADING_TYPE.BACK_TO_LOGIN;
						}
						else if (LogoutType == LOGOUT_TYPE.DATAMIGRATE)
						{
							Game.LoadType = UEGame.LOADING_TYPE.DATAMIGRATE;
						}
						Game.DoLogoutGame(LogoutType);
						LogoutType = LOGOUT_TYPE.NONE;
					}
					UELogin.Get().Init();
					Game.DoStartLogin(0, true);
				}
			}
			else if (targetState == CLIENT_STATE.GAMEGAME)
			{
				if (Game != null)
				{
					UEGlobal.GetUIMan().CloseDialog<DlgSelectRole>();
					Game.LoadType = UEGame.LOADING_TYPE.START_GAME;
					Game.DoStartGame(mStartInfo.InstID, mStartInfo.InitPos);
				}
			}
			else if (targetState == CLIENT_STATE.RECONNECT)
			{
				if (Game != null)
				{
					Game.DoLogoutGame(LogoutType);
				}
			}
			else
			{
				UELogMan.LogError("error condition!");
			}
			ClientState = targetState;
		}
		else if (ClientState == CLIENT_STATE.GAMELOGIN && LogoutType == LOGOUT_TYPE.BACKLOGIN && Game != null)
		{
			LogoutType = LOGOUT_TYPE.NONE;
			Game.DoStartLogin(0, false);
			UELogin.Get().SetLoginState(3);
		}
		else if (ClientState == CLIENT_STATE.GAMEINIT && UEEngineRoot.ResMgr.IsGameDataInit())
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (UEPlatform.SamWebBootProgress.ShouldYieldBeforeGameInit())
			{
				return;
			}
#endif
			if (Platform.ShowLoadDebugLog)
			{
				UELogMan.LogMsg("end Init Resource man: " + Time.realtimeSinceStartup);
			}
			StartLogin();
		}
	}

	public void Update()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		GNET.IO.PollIO.TickWebGL();
		if (mPauseInfo != null)
		{
			mPauseInfo.TickWebGL();
		}
#endif
		UpdateClientState();
		long num = (long)(Time.realtimeSinceStartup * 1000f + 0.5f);
		uint deltime = (uint)((mRunMilliSecond > 0) ? (num - mRunMilliSecond) : 0u);
		mRunMilliSecond = num;
		if (UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.Update();
		}
		if (ClientState == CLIENT_STATE.LOGO)
		{
			if (mShowedHealthyGameNotice)
			{
				if (mVideoFinished)
				{
					if (healthynotice == null)
					{
						healthynotice = DlgPanel.CreateFromResource<DlgHealthyGameNotice>("Update/DlgHealthyGameNotice");
						healthynotice.Show();
						SDKMan.GetInstance().InitSDK();
						SDKMan.GetInstance().DataBreakPoint("Game_Start_Game", string.Empty);
						SDKMan.GetInstance().LineSequentialEvent("SPLASH", "INFLOW_SEQUENTIAL");
					}
					mVideoFinished = false;
				}
			}
			else
			{
				SDKMan.GetInstance().InitSDK();
				SDKMan.GetInstance().DataBreakPoint("Game_Start_Game", string.Empty);
				SetClientState(CLIENT_STATE.UPDATE);
			}
		}
		else if (ClientState == CLIENT_STATE.UPDATE)
		{
			UEUpdate.Get().Tick(deltime);
		}
		else
		{
			if (ClientState == CLIENT_STATE.GAMEINIT)
			{
				UEUpdate.Get().Tick(deltime);
			}
			if (Game != null)
			{
				// An exception in the game tick must not skip the Back/Esc check below.
				try
				{
					Game.Tick(deltime);
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
			}
			if (ClientState == CLIENT_STATE.GAMEGAME && StartGameSent && UEGlobal.UseUDP() && UDPMan.Get() != null && UDPMan.Get().Initialized)
			{
				UDPMan.Get().CheckQueryOrders();
			}
		}
		try
		{
			UEGlobal.GetUIMan().Tick();
		}
		catch (Exception ex2)
		{
			Debug.LogException(ex2);
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		GNET.IO.PollIO.TickWebGL();
		UEPlatform.SamWebBootProgress.Tick(this);
#endif
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			UELogMan.LogError("input escape in mainframe!");
			if (UEGlobal.IsUseChannelSDK() && SDKMan.GetInstance().HasSDKExit())
			{
				SDKMan.GetInstance().ExitGame();
				return;
			}
			DlgHintCover dialog = UEGlobal.GetUIMan().GetDialog<DlgHintCover>();
			if (dialog != null && dialog.IsShow())
			{
				return;
			}
			// Target list (PC and touch): Esc / Back closes it before anything else.
			if (SamTargetList.IsOpen)
			{
				SamTargetList.Close();
				return;
			}
			// PC: Esc first closes slots / chat input / the top window / the target, quit dialog last.
			if (SamPcHotkeys.HandleEscape())
			{
				return;
			}
			UEGlobal.GetUIMan().OpenDialog<DlgQuitGame>();
		}
		if (!UEGlobal.IsUseChannelSDK())
		{
			return;
		}
		if (Input.touches != null && Input.touches.Length != 0)
		{
			if (!isScreenBright)
			{
				isScreenBright = true;
				UEPlatformUtil.Get().RecoverBrightness();
				Application.targetFrameRate = 144;
			}
			lastTouchTime = Time.realtimeSinceStartup;
		}
		if (Time.realtimeSinceStartup - lastTouchTime > lastTouchCheckTime && SDKMan.GetInstance().isLoginSuccess && isScreenBright)
		{
			UEPlatformUtil.Get().SetLowBrightness();
			Application.targetFrameRate = 60;
			isScreenBright = false;
		}
	}

	public void ResetScreenBrightness()
	{
		isScreenBright = true;
		UEPlatformUtil.Get().RecoverBrightness();
		Application.targetFrameRate = 120;
		lastTouchTime = Time.realtimeSinceStartup;
	}

	public void LateUpdate()
	{
		if (UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.LateUpdate();
		}
	}

	public void OnDLCPretreatmentError()
	{
		UEPlatform.SamWebBootProgress.ForceHide();
		LogoutGame(LOGOUT_TYPE.EXIT);
		ClientState = mNewClientState;
		UEUpdate.Get().ShowInitGameErr();
	}

	public void OnInitDLCError()
	{
		UEPlatform.SamWebBootProgress.ForceHide();
		UELogMan.LogError("InitResourceMan error: load bundlemap error! " + UEEngineFileUtil.BUNDLE_DIRECTORY);
		LogoutGame(LOGOUT_TYPE.EXIT);
		ClientState = mNewClientState;
		UEUpdate.Get().ShowInitResErr();
	}

	private void CreateEasyTouchOjbects()
	{
		GameObject gameObject = Resources.Load(UEEngineFileUtil.GetPathByName("EasyTouchRes&EasyTouch")) as GameObject;
		if (null == gameObject)
		{
			UELogMan.LogError("load easy touch res error: EasyTouchRes&EasyTouch");
			return;
		}
		GameObject gameObject2 = UEMonoTools.Instantiate(gameObject) as GameObject;
		UnityEngine.Object.DontDestroyOnLoad(gameObject2);
		EsyTouch = gameObject2.GetComponent<EasyTouch>();
		if (EsyTouch != null)
		{
			EsyTouch.enabledNGuiMode = true;
			EsyTouch.nGUILayers = DlgRoot.Instance.GetUILayerMask();
			Camera[] uiCameras = DlgRoot.Instance.GetUICameras();
			if (uiCameras != null)
			{
				EsyTouch.nGUICameras.AddRange(uiCameras);
			}
		}
	}

	private void InitUIMananger()
	{
		UIStage.InitUIStage();
		UIConfig.Register();
	}

	public void ResetEasyTouch()
	{
		EasyTouch.SetEnabled(false);
		EasyTouch.SetEnabled(true);
	}

	public void CreateMainUI()
	{
		if (UEGlobal.GetDungeon() == null)
		{
			return;
		}
		if ((UEPlayerUtil.IsHostInInstance() && (UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.TASK || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.LEAGUE)) || !Game.GameRun.ShowLoadingDlg)
		{
			UIUtility.ShowOrHideMainUI(true);
			return;
		}
		if (UEGlobal.GetInsanceConf() != null && UEGlobal.GetCurWorld() != null)
		{
			InstanceInfo instanceInfo = UEGlobal.GetInsanceConf().GetInstanceInfo(UEGlobal.GetCurWorld().InstanceID);
			if (instanceInfo != null && instanceInfo.NoSceneOpen)
			{
				UIUtility.ShowOrHideMainUI(true);
				return;
			}
		}
		UIUtility.ShowOrHideMainUI(false);
		DlgSceneOpen dialog = UEGlobal.GetUIMan().GetDialog<DlgSceneOpen>();
		if (dialog != null)
		{
			dialog.Replay();
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgSceneOpen>();
		}
	}

	public static bool IsGameState()
	{
		if (Get().ClientState != CLIENT_STATE.GAMEGAME)
		{
			return Get().ClientState == CLIENT_STATE.RECONNECT;
		}
		return true;
	}

	public void OnLevelWasLoaded()
	{
		if (UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.OnLevelWasLoaded();
		}
	}

	private void SetTargetFrameRate(bool pause = false)
	{
		SamClientSettings.ApplyFps();
	}

	private void ReturnToFrontDesk()
	{
		if (ClientState != CLIENT_STATE.GAMEGAME)
		{
			return;
		}
		UESession session = UEGlobal.GetSession();
		if (session != null && session.IsDisconnect())
		{
			UEGame game = UEGlobal.GetGame();
			if (game != null && game.VersionCheck != null)
			{
				game.VersionCheck.ReturnToFrontDesk = true;
				UELogMan.LogMsg("ReturnToFrontDesk: VersionCheck.ReturnToFrontDesk: true");
			}
		}
		mPauseInfo.Release();
		if (session != null)
		{
			session.DoReconnectWhenBackToGame();
		}
	}

	static UEMainFrame()
	{
	}
}
