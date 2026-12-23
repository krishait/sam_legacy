using System;
using System.Collections.Generic;
using System.Text;
using GNET.Common;
using UEEngine;
using UEPlatform;
using UnityEngine;
using Update;

public class UEGame
{
	public enum LOADING_TYPE
	{
		ERROR = -1,
		NORMAL = 0,
		FIRST_LOGIN = 1,
		BACK_SEL_ROLE = 2,
		BACK_TO_LOGIN = 3,
		HOST_GOTO = 4,
		START_GAME = 5,
		CHANGE_LINE = 6,
		DATAMIGRATE = 7
	}

	public enum ONLINE_TYPE
	{
		NORMAL_LOCAL = 0,
		CS_TO_CENTRALCS = 1,
		CENTRALCS_TO_CS = 2,
		DIRECT_TO_CENTRAILCS = 3
	}

	public class ReconnectInfo
	{
		public long roleId;

		public byte flag;

		public int platform_type;

		public Octets random;

		public int dst_cluster_id;

		public UEServerInfo changeServerInfo;
	}

	public static uint gameVersion = 250u;

	public Queue<string> CacheRoleName;

	private int mSyncTimeStamp;

	private int mSevTimeStamp;

	private int mSevOpenStamp;

	private int mSevMerageStamp;

	private const uint MAX_COUNTER_TIME = 10000u;

	private bool haveShownLowMemoryNotice;

	private UECounter mCleaningUpCounter = new UECounter();

	private UECounter mCntTimeCheck = new UECounter();

	public uint TickTime { get; set; }

	public uint RealTickTime { get; set; }

	public LOADING_TYPE LoadType { get; set; }

	public ONLINE_TYPE OnlineType { get; set; }

	public ONLINE_TYPE PlayerOnlineType { get; set; }

	public bool InLoadingUI { get; set; }

	public int TimeError { get; set; }

	public int TimeZonebias { get; set; }

	public UESession GameSession { get; private set; }

	public UEGameRun GameRun { get; private set; }

	public UEConfig Config { get; private set; }

	public DataMan DataMan { get; private set; }

	public UIDataMan UIDataMan { get; private set; }

	public SkillsMan SkillDataMan { get; private set; }

	public UETaskMan TaskMan { get; private set; }

	public StringsMap GlobalStrMap { get; private set; }

	public StringsMap NetErrorMsgMap { get; private set; }

	public StringsMap GSErrorMsgMap { get; private set; }

	public StringsMap LuaTableMap { get; private set; }

	public StringsMap HtmlDecodeMap { get; private set; }

	public UEActionNames ActionNames { get; private set; }

	public List<string> LstBadNames { get; private set; }

	public List<string> LstBadWords { get; private set; }

	public UEMusic MusicMan { get; private set; }

	public ReconnectInfo reconnectInfo { get; set; }

	public UELocalInfo LocalInfo { get; private set; }

	public UECheckVersion VersionCheck { get; private set; }

	public bool SyncedServerTime { get; set; }

	public UEGame()
	{
		GameSession = new UESession();
		DataMan = new DataMan();
		GameRun = new UEGameRun();
		Config = new UEConfig();
		SkillDataMan = new SkillsMan();
		TaskMan = new UETaskMan();
		UIDataMan = new UIDataMan();
		GlobalStrMap = new StringsMap();
		NetErrorMsgMap = new StringsMap();
		GSErrorMsgMap = new StringsMap();
		LuaTableMap = new StringsMap();
		HtmlDecodeMap = new StringsMap();
		ActionNames = new UEActionNames();
		LstBadNames = new List<string>();
		LstBadWords = new List<string>();
		MusicMan = new UEMusic();
		reconnectInfo = new ReconnectInfo();
		LocalInfo = new UELocalInfo();
		VersionCheck = new UECheckVersion();
		mCleaningUpCounter.period = 10000u;
		mCleaningUpCounter.Reset();
		mCntTimeCheck.period = 1000u;
		mCntTimeCheck.Reset();
	}

	public bool Init()
	{
		OnlineType = ONLINE_TYPE.NORMAL_LOCAL;
		UELogMan.LogMsg("uegame init onlieType=" + OnlineType);
		PlayerOnlineType = ONLINE_TYPE.NORMAL_LOCAL;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		DataMan = new DataMan();
		if (!DataMan.LoadData("Data"))
		{
			UELogMan.LogError("Data load error!");
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init Data man cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		if (!UIDataMan.Init("Config&UIData", "Config&Language&", "uidata_text"))
		{
			UELogMan.LogError("UI init error!");
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init UI data man cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		if (!GameRun.Init())
		{
			UELogMan.LogError("GameRun init error!");
			return false;
		}
		if (!SkillDataMan.LoadData("Data&skills"))
		{
			UELogMan.LogError("SkillData init error!");
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init SkillDataMan cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		if (!TaskMan.LoadData("Data"))
		{
			UELogMan.LogError("taskData init error!");
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init TaskMan cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&global_text");
		if (!GlobalStrMap.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&lua_table_text");
		if (!LuaTableMap.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&html_decode_text");
		if (!HtmlDecodeMap.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init GlobalStrMap cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&net_error");
		if (!NetErrorMsgMap.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&gs_error");
		if (!GSErrorMsgMap.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init net error cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		string text = null;
		LstBadNames.Clear();
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&bad_names");
		TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(localizeFilePath) as TextAsset;
		if (textAsset != null)
		{
			UETextFile uETextFile = new UETextFile(Encoding.UTF8);
			if (uETextFile.OpenRead(textAsset.bytes))
			{
				do
				{
					if (!string.IsNullOrEmpty(text))
					{
						LstBadNames.Add(text);
					}
					text = uETextFile.Reader.ReadLine();
				}
				while (text != null);
			}
			uETextFile.Close();
			uETextFile = null;
		}
		textAsset = null;
		UEEngineRoot.ResMgr.ReleaseAsset(localizeFilePath, true);
		LstBadWords.Clear();
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&bad_words");
		textAsset = UEEngineRoot.ResMgr.GetAsset(localizeFilePath) as TextAsset;
		if (textAsset != null)
		{
			UETextFile uETextFile2 = new UETextFile(Encoding.UTF8);
			if (uETextFile2.OpenRead(textAsset.bytes))
			{
				do
				{
					if (!string.IsNullOrEmpty(text))
					{
						LstBadWords.Add(text);
					}
					text = uETextFile2.Reader.ReadLine();
				}
				while (text != null);
			}
			uETextFile2.Close();
			uETextFile2 = null;
		}
		textAsset = null;
		UEEngineRoot.ResMgr.ReleaseAsset(localizeFilePath, true);
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("load badword data man cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		if (!UEXmlConfigMan.GetInstance().LoadAll())
		{
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("InitXmlConfig cost time cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		UEGlobal.GetUIMan().Init();
		ActionNames.LoadActionIDMaps();
		SkillExpressionMan.InitData();
		UIUnlockMan.GetInstance().InitData();
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init skillexpress cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		if (!Config.Init())
		{
			return false;
		}
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("Init configs cost time: " + (Time.realtimeSinceStartup - realtimeSinceStartup));
			realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		DlgLoading.PreloadLoadTexture();
		GC.Collect();
		Resources.UnloadUnusedAssets();
		return true;
	}

	public void Release()
	{
		if (VersionCheck != null)
		{
			VersionCheck.Release();
			VersionCheck = null;
		}
		Config.SaveGameConfigs(true);
		if (GameSession != null)
		{
			GameSession.Close();
			GameSession = null;
		}
		if (GameRun != null)
		{
			GameRun.Release();
			GameRun = null;
		}
		DlgTouchScreen.HideTouch();
		UIManager.ReleaseInstance();
		UEHeadDlgManPool.GetInstance().Release();
		UEBubbleDecalMan.GetInstance().Release();
		if (UEDistrictConf.StopUpdateAudio())
		{
			UEUpdateAudio.Get().Destroy();
		}
	}

	public void DoStartGame(int instid, Vector3 initpos)
	{
		if (GameRun != null)
		{
			SDKMan.GetInstance().LineSequentialEvent("TUTORIAL_E", "INFLOW_SEQUENTIAL");
			GameRun.OnEndLoginState();
			GameRun.JumpToInstance(instid);
			UEGlobal.GetUIMan().ChangeStage(UIStage.UIStageType.Game);
		}
	}

	public void DoStartLogin(int instid, bool statechanged)
	{
		if (GameRun != null)
		{
			if (statechanged)
			{
				GameRun.OnEndGameState();
			}
			GameRun.JumpToInstance(instid);
		}
	}

	public void DoLogoutGame(UEMainFrame.LOGOUT_TYPE type)
	{
		if (GameRun != null)
		{
			GameRun.OnEndGameState(type);
			switch (type)
			{
			case UEMainFrame.LOGOUT_TYPE.RECONNECT:
				break;
			case UEMainFrame.LOGOUT_TYPE.BACKLOGIN:
				UELogin.Get().ClearRoleInfo();
				UELogin.Get().SetLoginState(3);
				UEC2SDlv.ReLogin(false);
				break;
			default:
				UELogin.Get().ClearRoleInfo();
				UELogin.Get().SetLoginState(5);
				UEC2SDlv.ReLogin(true);
				break;
			}
		}
	}

	public void Tick(uint deltime)
	{
		RealTickTime = deltime;
		TickTime = RealTickTime;
		if (TickTime > 200)
		{
			TickTime = 200u;
		}
		if (LocalInfo != null)
		{
			LocalInfo.Update(deltime);
		}
		if (UEMainFrame.Get().LogoutType != UEMainFrame.LOGOUT_TYPE.EXIT)
		{
			GameSession.ProcessProtocols();
		}
		if (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMELOGIN)
		{
			UELogin.Get().Tick(deltime);
		}
		UEHeadDlgManPool.GetInstance().Tick(TickTime);
		UEMsgBoxMan.Instance.Tick(deltime);
		UETipMan.Instance.Tick(deltime);
		GameRun.Tick(TickTime);
		Config.Tick(TickTime);
		GameSession.Tick(RealTickTime);
		MusicMan.Tick(TickTime);
		UETitleMan.Get().Tick(TickTime);
		UEUploadLog.Get().Tick(TickTime);
		YunvaMan._instance.Tick(TickTime);
		VersionCheck.Tick();
		if (mCleaningUpCounter != null)
		{
			mCleaningUpCounter.IncCounter(RealTickTime);
		}
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_TIME_CHECK) && mCntTimeCheck != null && mCntTimeCheck.IncCounter(RealTickTime))
		{
			mCntTimeCheck.Reset();
			if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().InstanceID != 0)
			{
				UEC2SCmd.CmdTimeCheck();
			}
		}
	}

	public bool OnLoadingFinished()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		switch (LoadType)
		{
		case LOADING_TYPE.FIRST_LOGIN:
			UEUpdate.Get().EndUpdate();
			GameRun.CamCtrlMan.SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.LOGIN);
			UELogin.Get().SetLoginState(1);
			UEPlatform.SamWebBootProgress.MarkFirstLoginFinished();
			break;
		case LOADING_TYPE.BACK_SEL_ROLE:
		{
			DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.DelayClose(1f);
			}
			GameRun.CamCtrlMan.SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.LOGIN, true);
			UEC2SDlv.ReLogin(true);
			break;
		}
		case LOADING_TYPE.BACK_TO_LOGIN:
		{
			DlgLoading dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
			if (dialog2 != null && dialog2.IsShow())
			{
				dialog2.DelayClose(1f);
			}
			GameRun.CamCtrlMan.SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.LOGIN, true);
			UEC2SDlv.ReLogin(false);
			break;
		}
		case LOADING_TYPE.DATAMIGRATE:
		{
			DlgLoading dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
			if (dialog3 != null && dialog3.IsShow())
			{
				dialog3.DelayClose(1f);
			}
			GameRun.CamCtrlMan.SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.LOGIN, true);
			UELogin.Get().SetLoginState(3);
			if (UEDistrictConf.CanBindThirdPartyAccount())
			{
				DlgLogin dialog4 = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
				if (dialog4 != null)
				{
					dialog4.ShowAfterLoginNode(false);
				}
				SDKMan.GetInstance().BindLineAccount();
				if (dialog4 != null)
				{
					dialog4.ShowAfterLoginNode(true);
				}
			}
			else
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("CANNOT_BIND_LINE_CHECKFAIL"), string.Empty);
			}
			break;
		}
		case LOADING_TYPE.START_GAME:
			if (GameRun != null)
			{
				GameRun.OnLoadingFinished();
				GameRun.CamCtrlMan.SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME);
				UEGame game = UEGlobal.GetGame();
				if (VersionCheck.ReturnToFrontDesk)
				{
					CheckUpdate();
				}
				else
				{
					UELogMan.LogMsg("uegame  START_GAME: VersionCheck.ReturnToFrontDesk: " + VersionCheck.ReturnToFrontDesk);
				}
			}
			if (UEDistrictConf.StopUpdateAudio())
			{
				UEUpdateAudio.Get().Destroy();
			}
			if (UEDistrictConf.IsJapanBreakPoint())
			{
				UEJapanUtil.ReportGameJoinAppFlyer();
			}
			UEC2SDlv.StartGame();
			UEMainFrame.Get().StartGameSent = true;
			UELogMan.LogMsg("Start game 2 ...");
			break;
		case LOADING_TYPE.CHANGE_LINE:
			if (GameRun != null)
			{
				GameRun.OnLoadingFinished();
				GameRun.CamCtrlMan.SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME);
			}
			UEC2SDlv.StartGame();
			UEMainFrame.Get().StartGameSent = true;
			UELogMan.LogMsg("Start game 2 ...");
			break;
		case LOADING_TYPE.HOST_GOTO:
			if (GameRun != null)
			{
				GameRun.OnLoadingFinished();
				GameRun.CamCtrlMan.SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME);
			}
			break;
		}
		LoadType = LOADING_TYPE.NORMAL;
		return true;
	}

	public void SetServerTime(int sevTime, int zoneBias, int shutdownTime, int severOpenTimeStamp, int severMerageTimeStamp)
	{
		mSyncTimeStamp = (int)UETimeUtil.GetMilliSecond();
		mSevTimeStamp = sevTime;
		TimeError = sevTime - UETimeUtil.GetTime();
		TimeZonebias = zoneBias;
		mSevOpenStamp = severOpenTimeStamp;
		mSevMerageStamp = severMerageTimeStamp;
		SyncedServerTime = true;
	}

	public int GetServGMTTime()
	{
		return UETimeUtil.GetTime() + TimeError;
	}

	public int GetServOpenStampTime()
	{
		return mSevOpenStamp;
	}

	public int GetServerMerageStampTime()
	{
		return mSevMerageStamp;
	}

	public DateTime GetServLocalTime()
	{
		int servGMTTime = GetServGMTTime();
		servGMTTime -= TimeZonebias * 60;
		return UETimeUtil.MakeTime(servGMTTime);
	}

	public DateTime GetServDateTime(int time)
	{
		time -= TimeZonebias * 60;
		return UETimeUtil.MakeTime(time);
	}

	public int GetCurServStampTime()
	{
		if (mSyncTimeStamp <= 0)
		{
			return 0;
		}
		int num = ((int)UETimeUtil.GetMilliSecond() - mSyncTimeStamp) / 1000;
		return mSevTimeStamp + num;
	}

	public void CheckUpdate(Action<bool> action = null)
	{
		UELogMan.LogMsg("beign CheckUpdate:!");
		VersionCheck.Start(OnCheckUpdate);
	}

	private void OnCheckUpdate(bool needupdate, bool mandatoryupdate)
	{
		if (needupdate)
		{
			if (mandatoryupdate)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("CHECK_FORCE_UPDATE_TEXT"), UEGlobal.GetString("CHECK_UPDATE_TITLE"), CallbackUpdate);
			}
			else
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("CHECK_UPDATE_TEXT"), UEGlobal.GetString("CHECK_UPDATE_TITLE"), CallbackUpdate);
			}
		}
	}

	private void CallbackUpdate(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.LogOut(UENetDef.LOGOUT_TYPE.LOGOUT_CLIENT_FORCE);
		}
	}

	public void OnReceiveLowMemoryWarning()
	{
		UELogMan.LogWarning("OnReceiveLowMemoryWarning ~~~~~~");
		if (mCleaningUpCounter != null && mCleaningUpCounter.IsFull())
		{
			mCleaningUpCounter.Reset();
			UEEngineRoot.Root.CleaningUpMemory();
		}
		if (!haveShownLowMemoryNotice)
		{
			haveShownLowMemoryNotice = true;
			UEGlobal.GetUIMan().OpenDialog<DlgMemoryWarning>();
		}
	}
}
