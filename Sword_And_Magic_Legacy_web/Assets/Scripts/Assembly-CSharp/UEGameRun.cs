using System.Collections.Generic;
using GNET.Rpcdata;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEGameRun
{
	public Dictionary<int, MapOwnerLeague> MapIDLeagugeOccupationID = new Dictionary<int, MapOwnerLeague>();

	private UEKeybordInput KeyboardInput = new UEKeybordInput();

	public NetRoleInfo SelRoleInfo { get; set; }

	public UEHostPlayer HostPlayer { get; set; }

	public UEMessageManager MessageMan { get; set; }

	public UEInputHandlers InputHandler { get; set; }

	public UEHostUser HostUser { get; set; }

	public UECamCtrlMan CamCtrlMan { get; set; }

	public bool ShowLoadingDlg { get; set; }

	public UEWorld GameWorld { get; set; }

	public DlgConsole ConsoleUI { get; private set; }

	public UEDialogMan DialogMan { get; private set; }

	public UEGameRun()
	{
		InputHandler = new UEInputHandlers();
		CamCtrlMan = new UECamCtrlMan();
		DialogMan = new UEDialogMan();
		MessageMan = new UEMessageManager(this);
	}

	public bool Init()
	{
		InputHandler.Register();
		return true;
	}

	public void Release()
	{
		OnEndGameState();
		OnEndLoginState();
		InputHandler.UnRegister();
		ReleaseGameWorld(0, false);
	}

	public void Tick(uint deltime)
	{
		if (MessageMan != null)
		{
			MessageMan.Tick(deltime);
		}
		TickGameWorld(deltime);
		if (CamCtrlMan != null)
		{
			CamCtrlMan.Tick(deltime);
		}
		if (HostUser != null)
		{
			HostUser.Tick(deltime);
		}
		if (DialogMan != null)
		{
			DialogMan.Tick(deltime);
		}
		if (KeyboardInput != null)
		{
			KeyboardInput.Tick(deltime);
		}
	}

	public void OnEndLoginState()
	{
		UELogin.Get().OnEndLoginState();
	}

	public void OnEndGameState(UEMainFrame.LOGOUT_TYPE type = UEMainFrame.LOGOUT_TYPE.NONE)
	{
		UEGlobal.GetConfig().DefaultGameConfigs();
		if (HostPlayer != null)
		{
			HostPlayer.Release();
			HostPlayer = null;
		}
		if (HostUser != null)
		{
			HostUser.Release();
			HostUser = null;
		}
		if (GameWorld != null)
		{
			ReleaseEffectMan(type);
		}
	}

	public bool JumpToInstance(int instid)
	{
		UEChaorsWarMan.DestorylineRender();
		if (GameWorld != null && GameWorld.InstanceID == instid && HostPlayer != null && UEGlobal.GetGame().LoadType != UEGame.LOADING_TYPE.CHANGE_LINE)
		{
			HostPlayer.OnJumpToInst(false);
			return true;
		}
		bool flag = false;
		bool flag2 = (ShowLoadingDlg = true);
		if (GameWorld != null)
		{
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(instid));
			if (instanceInfo != null && GameWorld.InstInfo != null && string.Equals(instanceInfo.Path, GameWorld.InstInfo.Path))
			{
				flag = true;
			}
			if (flag && (GameWorld.InstInfo.NoLoading || instanceInfo.NoLoading || UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.RECONNECT))
			{
				flag2 = (ShowLoadingDlg = false);
			}
			if (flag2)
			{
				DlgLoading dlgLoading = UEGlobal.GetUIMan().OpenDialog<DlgLoading>();
				if (dlgLoading != null)
				{
					dlgLoading.ResetDelayClose();
				}
				flag2 = false;
			}
			ReleaseGameWorld(instid, flag);
			UEHeadDlgManPool.GetInstance().OnLoadNewLevel();
		}
		DoCleanJob();
		if (HostPlayer != null)
		{
			HostPlayer.OnJumpToInst(true);
		}
		if (!CreateGameWorld(instid, flag, flag2))
		{
			UELogMan.LogError("JumpToInstance error, instanceId = " + instid);
			return false;
		}
		return true;
	}

	private void DoCleanJob()
	{
		UEMainFrame.Get().ResetEasyTouch();
		if (UEGlobal.GetCamCtrlMan() != null)
		{
			UEGlobal.GetCamCtrlMan().OnJumpToInstance();
		}
		UERobot robot = UEGlobal.GetRobot();
		if (robot != null)
		{
			robot.SetRun(false);
		}
		UEGlobal.GetUIMan().CloseAllDialogBut(UIDataUtil.GetDlgsSavedOnLoad(UEGlobal.GetHostPlayerLevel()));
		if (UEGlobal.GetGameRun() != null && UEGlobal.GetGameRun().DialogMan != null)
		{
			UEGlobal.GetGameRun().DialogMan.OnJumpToInstance();
		}
		UEGlobal.StopRecordVoice();
	}

	private void ReleaseEffectMan(UEMainFrame.LOGOUT_TYPE type)
	{
		if (type == UEMainFrame.LOGOUT_TYPE.RESELROLE || type == UEMainFrame.LOGOUT_TYPE.BACKLOGIN)
		{
			UEEngineRoot.EffectMan.Release();
		}
		UEPreCacheMan.ReleaseGamePreCache();
	}

	private void ReleaseGameWorld(int instid, bool resetdata)
	{
		if (GameWorld != null)
		{
			GameWorld.Release(resetdata);
			GameWorld = null;
		}
	}

	private bool CreateGameWorld(int instid, bool resetdata, bool needShowloadingdlg)
	{
		if (needShowloadingdlg)
		{
			DlgLoading dlgLoading = UEGlobal.GetUIMan().OpenDialog<DlgLoading>();
			if (dlgLoading != null)
			{
				dlgLoading.ResetDelayClose();
			}
		}
		GameWorld = new UEWorld(WorldType.WORLD_TYPE_GAME, this);
		if (!GameWorld.Init(instid))
		{
			UELogMan.LogError("init world error!");
			return false;
		}
		if (!GameWorld.LoadWorld(resetdata))
		{
			UELogMan.LogError("load world res error!");
			return false;
		}
		return true;
	}

	public UEMsg CreateMsg(int id, int subID, int p1 = 0, int p2 = 0, int p3 = 0, int p4 = 0)
	{
		UEMsg uEMsg = new UEMsg();
		uEMsg.id = id;
		uEMsg.subID = subID;
		uEMsg.param1 = p1;
		uEMsg.param2 = p2;
		uEMsg.param3 = p3;
		uEMsg.param4 = p4;
		return uEMsg;
	}

	public bool PostMessage(int id, int subID, int p1 = 0, int p2 = 0, int p3 = 0, int p4 = 0)
	{
		UEMsg msg = CreateMsg(id, subID, p1, p2, p3, p4);
		if (MessageMan != null)
		{
			MessageMan.AddMessage(msg);
		}
		return true;
	}

	public bool ProcessMessage(UEMsg msg)
	{
		bool flag = false;
		switch (msg.id)
		{
		case 100:
			if (Platform.UseDebugSet)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgConsole>();
			}
			break;
		case 101:
			flag = true;
			break;
		case 102:
			flag = true;
			break;
		case 301:
		case 302:
		case 303:
		case 304:
			if (CamCtrlMan != null)
			{
				flag = CamCtrlMan.ProcessMessage(msg);
			}
			break;
		case 300:
			if (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMELOGIN)
			{
				flag = UELogin.Get().ProcessMessage(msg);
			}
			else if (CamCtrlMan != null)
			{
				flag = CamCtrlMan.ProcessMessage(msg);
			}
			break;
		case 400:
		{
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun == null)
			{
				break;
			}
			if (UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
			{
				UEHomeCellMan homeCellMan2 = UEGlobal.GetHomeCellMan();
				if (homeCellMan2 != null)
				{
					flag = homeCellMan2.ProcessMessage(msg);
				}
			}
			else if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
			{
				UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
				if (furnitureMan != null)
				{
					furnitureMan.ProcessMessage(msg);
				}
			}
			break;
		}
		case 401:
		case 402:
		case 403:
		{
			UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
			if (homeCellMan != null)
			{
				flag = homeCellMan.ProcessMessage(msg);
			}
			break;
		}
		}
		if (!flag && HostPlayer != null)
		{
			flag = HostPlayer.ProcessMessage(msg);
		}
		return flag;
	}

	private bool CreateHostPlayer()
	{
		bool flag = false;
		if (HostUser == null)
		{
			HostUser = new UEHostUser();
			HostUser.Init();
		}
		else
		{
			flag = true;
		}
		if (HostPlayer != null)
		{
			HostPlayer.PlayerMan = UEGlobal.GetPlayerMan();
		}
		else
		{
			UEPlayerMan playerMan = GameWorld.GetPlayerMan();
			HostPlayer = new UEHostPlayer(playerMan);
			HostPlayer.CID = UEGlobal.GetSession().CharacterID;
		}
		if (flag && HostUser.AutoMoveAgent != null)
		{
			HostUser.AutoMoveAgent.FinishedOnLoadWorld();
		}
		return true;
	}

	private bool TickGameWorld(uint deltime)
	{
		if (GameWorld == null || !GameWorld.WorldLoaded)
		{
			return true;
		}
		if (HostPlayer != null)
		{
			HostPlayer.Tick(deltime);
		}
		GameWorld.Tick(deltime);
		UEWaterMark.CheckScreenShot(deltime);
		return true;
	}

	public bool OnLoadingFinished()
	{
		if (!CreateHostPlayer())
		{
			UELogMan.LogError("Failed to create hostplayer!");
			return false;
		}
		if (HostPlayer.mFirstInited)
		{
			DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.DelayClose(1f);
			}
			else if (HostPlayer != null)
			{
				HostPlayer.OnEnterWorld();
			}
		}
		return true;
	}

	public void OnCmdHstGoto(UEGSS2CNotifyHostPos cmd)
	{
		if (HostPlayer != null)
		{
			if (cmd.reason == 2)
			{
			}
			UEGame.LOADING_TYPE loadType = UEGlobal.GetGame().LoadType;
			UEGlobal.GetGame().LoadType = UEGame.LOADING_TYPE.HOST_GOTO;
			if (!JumpToInstance(cmd.inst_id))
			{
				UEGlobal.GetGame().LoadType = loadType;
				UELogMan.LogError("UEGameRun.OnCmdHstGoto failed to jump to inst: " + cmd.inst_id);
			}
			else
			{
				Vector3 dir = UEMathUtil.DecompressDirH(cmd.dir);
				HostPlayer.OnResetHostPosDir(cmd.pos, dir, cmd.reason != 3);
			}
		}
	}
}
