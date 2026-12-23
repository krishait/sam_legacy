using GNET;
using UEEngine;

public class UEGSCmdMisc
{
	public static int On_GSCmd_WORLD_STATUS(UEGSCmd gsCmd)
	{
		UEGSS2CWorldStatus uEGSS2CWorldStatus = gsCmd as UEGSS2CWorldStatus;
		switch (uEGSS2CWorldStatus.worldType)
		{
		case 16:
		{
			UEDungeon dungeon2 = UEGlobal.GetDungeon();
			if (dungeon2 != null)
			{
				dungeon2.OnEnterDungeon(0, 0u, 0u, 0u, true);
			}
			break;
		}
		case 1:
		{
			UEDungeon dungeon4 = UEGlobal.GetDungeon();
			if (dungeon4 != null)
			{
				dungeon4.OnEnterDungeon(0, 0u, 0u, 0u);
			}
			break;
		}
		case 2:
		{
			UEDungeon dungeon5 = UEGlobal.GetDungeon();
			if (dungeon5 != null)
			{
				dungeon5.OnEnterDungeon(uEGSS2CWorldStatus.param1, (uint)uEGSS2CWorldStatus.param2, (uint)uEGSS2CWorldStatus.param3, (uint)uEGSS2CWorldStatus.param4);
			}
			if (dungeon5.GetDungeonType() != UEDungeon.DUNGEON_TYPE.NEWBIE && dungeon5.GetDungeonType() != UEDungeon.DUNGEON_TYPE.LEAGUE && dungeon5.GetDungeonType() != UEDungeon.DUNGEON_TYPE.PVP && UEGlobal.GetHostPackSet() != null)
			{
				UEGlobal.GetHostPackSet().CheckPackRoom(1, 1, 1, true);
			}
			break;
		}
		case 3:
		{
			UEDungeon dungeon3 = UEGlobal.GetDungeon();
			if (dungeon3 != null)
			{
				dungeon3.OnEnterDungeon(uEGSS2CWorldStatus.param1, 0u, 0u, 0u);
			}
			break;
		}
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				dungeon.OnEnterDungeon(uEGSS2CWorldStatus.param1, (uint)uEGSS2CWorldStatus.param2, (uint)uEGSS2CWorldStatus.param3, (uint)uEGSS2CWorldStatus.param4);
			}
			break;
		}
		}
		UEMainFrame.Get().CreateMainUI();
		UEWaterMark.CreateWaterMarkFlex("Water Mark");
		UEWaterMark.CreateWaterMarkFixed();
		UEWaterMark.CreateWaterMarkShare();
		return 0;
	}

	public static int On_GSCmd_ERROR_MESSAGE(UEGSCmd gsCmd)
	{
		UEGSS2CErrorMessage uEGSS2CErrorMessage = gsCmd as UEGSS2CErrorMessage;
		GS_ERROR message = (GS_ERROR)uEGSS2CErrorMessage.message;
		if (message == GS_ERROR.ERR_FATAL_ERR)
		{
			UELogMan.LogError("ERR_FATAL_ERR");
		}
		UEGlobal.NotifyGSError(message, uEGSS2CErrorMessage.arrParam);
		return 0;
	}

	public static int On_GSCmd_SERVER_TIMESTAMP(UEGSCmd gsCmd)
	{
		UEGSS2CServerTimeStamp uEGSS2CServerTimeStamp = gsCmd as UEGSS2CServerTimeStamp;
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
			game.SetServerTime(uEGSS2CServerTimeStamp.time, uEGSS2CServerTimeStamp.timezone_bias, uEGSS2CServerTimeStamp.shutdown_time, uEGSS2CServerTimeStamp.open_timestamp, uEGSS2CServerTimeStamp.merage_timestamp);
		}
		return 0;
	}

	public static int On_GSCmd_DYN_REGION_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CDynRegionInfo uEGSS2CDynRegionInfo = gsCmd as UEGSS2CDynRegionInfo;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null && curWorld.InstanceID == uEGSS2CDynRegionInfo.mapid)
		{
			curWorld.ResetDynRegionInfo();
			for (int i = 0; i < uEGSS2CDynRegionInfo.valid_count; i++)
			{
				curWorld.SetDynRegionValid(uEGSS2CDynRegionInfo.valid_regions[i], true);
			}
		}
		return 0;
	}

	public static int On_GSCmd_DYN_REGION_CHG_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CDynRegionChgInfo uEGSS2CDynRegionChgInfo = gsCmd as UEGSS2CDynRegionChgInfo;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null && curWorld.InstanceID == uEGSS2CDynRegionChgInfo.mapid)
		{
			for (int i = 0; i < uEGSS2CDynRegionChgInfo.count; i++)
			{
				curWorld.SetDynRegionValid(uEGSS2CDynRegionChgInfo.regions[i], uEGSS2CDynRegionChgInfo.valid);
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_BIND_INVITE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerBindInvite uEGSS2CPlayerBindInvite = gsCmd as UEGSS2CPlayerBindInvite;
		DlgMsgBox.DelegateMsgBox msgBoxCallBack = (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				UEPlayer player = UEGlobal.GetPlayer((long)info1);
				if (player == null)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_NOT_FIND"));
				}
				else if (player.IsTransparent())
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_TRANS"));
				}
				else
				{
					UEC2SCmd.CmdBindPlayerInviteRe((long)info1, true);
				}
			}
			else
			{
				UEC2SCmd.CmdBindPlayerInviteRe((long)info1, false);
			}
		};
		if (!UEGlobal.IsInBlackList(uEGSS2CPlayerBindInvite.inviter))
		{
			string text = string.Format(UEGlobal.GetString("HUG_INVITE"), UEGlobal.GetPlayerName(uEGSS2CPlayerBindInvite.inviter, true));
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, string.Empty, msgBoxCallBack, uEGSS2CPlayerBindInvite.inviter);
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_BIND_INVITE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerBindInviteRe uEGSS2CPlayerBindInviteRe = gsCmd as UEGSS2CPlayerBindInviteRe;
		if (uEGSS2CPlayerBindInviteRe.param != 0)
		{
			string msg = string.Format(UEGlobal.GetString("HUG_INVITE_REFUSED"), UEGlobal.GetPlayerName(uEGSS2CPlayerBindInviteRe.invitee, true));
			UEGlobal.ShowNotify(msg);
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_BIND_START(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerBindStart uEGSS2CPlayerBindStart = gsCmd as UEGSS2CPlayerBindStart;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerBindStart.mover);
		if (player != null)
		{
			player.StartHug(uEGSS2CPlayerBindStart.mover, uEGSS2CPlayerBindStart.follower);
		}
		player = UEGlobal.GetPlayer(uEGSS2CPlayerBindStart.follower);
		if (player != null)
		{
			player.StartHug(uEGSS2CPlayerBindStart.mover, uEGSS2CPlayerBindStart.follower);
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_BIND_STOP(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerBindStop uEGSS2CPlayerBindStop = gsCmd as UEGSS2CPlayerBindStop;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerBindStop.who);
		if (player != null)
		{
			UEPlayer player2 = UEGlobal.GetPlayer(player.BindBuddyID);
			if (player2 != null)
			{
				player2.StopHug();
			}
			player.StopHug();
		}
		return 0;
	}

	public static int On_GSCmd_CAMERA_CTRL_START(UEGSCmd gsCmd)
	{
		UEGSS2CCameraCtrlStart uEGSS2CCameraCtrlStart = gsCmd as UEGSS2CCameraCtrlStart;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			curWorld.CameraLookAt((uint)uEGSS2CCameraCtrlStart.targetid, uEGSS2CCameraCtrlStart.pos, string.Empty, uEGSS2CCameraCtrlStart.durationsec);
		}
		return 0;
	}

	public static int On_GSCmd_TRANSPORT_RE(UEGSCmd gsCmd)
	{
		UEGSS2CTransport_RE uEGSS2CTransport_RE = gsCmd as UEGSS2CTransport_RE;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.SetTransporting(false);
		}
		return 0;
	}

	private static int On_GSCmd_SCENE_PK_MASK(UEGSCmd gsCmd)
	{
		UEGSS2CScenePKMask cmd = gsCmd as UEGSS2CScenePKMask;
		if (UEGlobal.GetSceneInfoMan() != null)
		{
			UEGlobal.GetSceneInfoMan().InitSceneInfo(cmd);
		}
		return 0;
	}

	private static int On_GSCmd_PLAYER_COMPETITION_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerCompetitionInfo uEGSS2CPlayerCompetitionInfo = gsCmd as UEGSS2CPlayerCompetitionInfo;
		return 0;
	}

	public static void RegistGSCmdMisc(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(1, On_GSCmd_WORLD_STATUS);
			handler.RegisterCmdHandler(20, On_GSCmd_ERROR_MESSAGE);
			handler.RegisterCmdHandler(39, On_GSCmd_SERVER_TIMESTAMP);
			handler.RegisterCmdHandler(95, On_GSCmd_DYN_REGION_INFO);
			handler.RegisterCmdHandler(96, On_GSCmd_DYN_REGION_CHG_INFO);
			handler.RegisterCmdHandler(232, On_GSCmd_PLAYER_BIND_INVITE);
			handler.RegisterCmdHandler(233, On_GSCmd_PLAYER_BIND_INVITE_RE);
			handler.RegisterCmdHandler(234, On_GSCmd_PLAYER_BIND_START);
			handler.RegisterCmdHandler(235, On_GSCmd_PLAYER_BIND_STOP);
			handler.RegisterCmdHandler(158, On_GSCmd_CAMERA_CTRL_START);
			handler.RegisterCmdHandler(159, On_GSCmd_TRANSPORT_RE);
			handler.RegisterCmdHandler(243, On_GSCmd_SCENE_PK_MASK);
			handler.RegisterCmdHandler(995, On_GSCmd_PLAYER_COMPETITION_INFO);
		}
	}
}
