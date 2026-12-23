using System;
using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class UEPrtclMisc
{
	private static int On_Protocol_ErrorInfo(Protocol protocol)
	{
		UEGlobal.GetSession().OnPrtcErrorInfo(protocol);
		return 0;
	}

	private static int On_Protocol_PlayerLogout(Protocol protocol)
	{
		PlayerLogout playerLogout = protocol as PlayerLogout;
		if (playerLogout != null)
		{
			UEGlobal.LogOut((UENetDef.LOGOUT_TYPE)playerLogout.result);
		}
		return 0;
	}

	private static int On_Protocol_PlayerBaseInfo_Re(Protocol pProtocol)
	{
		GetPlayerBaseInfo_Re getPlayerBaseInfo_Re = pProtocol as GetPlayerBaseInfo_Re;
		ElsePlayerBaseInfo player = getPlayerBaseInfo_Re.player;
		if (player.id != UEGlobal.GetHostPlayerID())
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(player.id);
			if (elsePlayer != null)
			{
				elsePlayer.SetPlayerBaseInfo(player);
			}
			else if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerInfo(player);
			}
		}
		return 0;
	}

	public static int On_Protocol_PlayerBriefInfo_Re(Protocol protocol)
	{
		GetPlayerBriefInfo_Re getPlayerBriefInfo_Re = protocol as GetPlayerBriefInfo_Re;
		NET_ERROR retcode = (NET_ERROR)getPlayerBriefInfo_Re.retcode;
		if (retcode == NET_ERROR.ERR_SUCCESS)
		{
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerInfo(getPlayerBriefInfo_Re);
			}
		}
		else
		{
			UEGlobal.NotifyNetError(retcode);
		}
		return 0;
	}

	public static int On_Protocol_PlayerChangeLine_Re(Protocol protocol)
	{
		PlayerChangeLine_Re playerChangeLine_Re = protocol as PlayerChangeLine_Re;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (playerChangeLine_Re.retcode == 0)
		{
			UEGlobal.GetServerListMan().CurLineID = playerChangeLine_Re.line_id;
			UEGlobal.GetGame().LoadType = UEGame.LOADING_TYPE.CHANGE_LINE;
			Vector3 pos = new Vector3(playerChangeLine_Re.world_pos.x, playerChangeLine_Re.world_pos.y, playerChangeLine_Re.world_pos.z);
			UEGlobal.GetGameRun().JumpToInstance(playerChangeLine_Re.world_tid);
			if (UEPlayerUtil.IsDungeonInstanceId(playerChangeLine_Re.world_tid) || UEPlayerUtil.IsSpecialMapNeedToClearPlatformInfoOnJumpTo(playerChangeLine_Re.world_tid))
			{
				UEGlobal.ClearAllPlatformInfo();
			}
			if (hostPlayer != null)
			{
				hostPlayer.ResetSanctuary();
				hostPlayer.OnPlayerChangeLine_Re();
				hostPlayer.OnResetHostPosDir(pos, hostPlayer.GetDir());
			}
		}
		else if (hostPlayer != null)
		{
			hostPlayer.SetTransporting(false);
		}
		return 0;
	}

	public static int On_Protocol_HostRename_Re(Protocol protocol)
	{
		RenameRole_Re renameRole_Re = protocol as RenameRole_Re;
		if (renameRole_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)renameRole_Re.retcode));
		}
		else if (renameRole_Re.roleid == UEGlobal.GetHostPlayerID())
		{
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun != null)
			{
				gameRun.SelRoleInfo.name = renameRole_Re.new_name;
				gameRun.SelRoleInfo.rename_time++;
				if (UEGlobal.IsUseChannelSDK())
				{
					SDKMan.GetInstance().LoginRoleInfo(RoleInfoSendType.INFO_CHANGE, gameRun.SelRoleInfo.id, UEDataUtil.UnmarshalString(gameRun.SelRoleInfo.name), gameRun.SelRoleInfo.level, gameRun.SelRoleInfo.league_id, string.Empty, string.Empty);
				}
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.Name = renameRole_Re.new_name.getString("UNICODE");
				hostPlayer.RenameTime++;
				NetRoleInfo roleInfo = UELogin.Get().GetRoleInfo(hostPlayer.CID);
				if (roleInfo != null)
				{
					UELocalNotify.Get().AddRoleCreateTimeInfo(hostPlayer.CID, hostPlayer.Name, roleInfo.create_time);
				}
			}
			DlgHostRename dialog = UEGlobal.GetUIMan().GetDialog<DlgHostRename>();
			if (dialog != null)
			{
				dialog.Close();
			}
			DlgChangeName dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChangeName>();
			if (dialog2 != null)
			{
				dialog2.Close();
			}
		}
		return 0;
	}

	public static int On_Protocol_GetGameConfig_Re(Protocol protocol)
	{
		GetGameConfig_Re getGameConfig_Re = protocol as GetGameConfig_Re;
		if (getGameConfig_Re.game_config != null && getGameConfig_Re.game_config.size() > 0)
		{
			try
			{
				UEGlobal.GetConfig().UnMarshalGameConfig(getGameConfig_Re.game_config);
				if (UEDistrictConf.IsSouthEastMobileControl())
				{
					if (SDKMan.GetInstance().NoticePage != null && SDKMan.GetInstance().NoticePage.Count > 0 && UEPageNoticeUtil.IsAlwaysPopPageNotice() && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())
					{
						UEGlobal.GetUIMan().OpenDialog<DlgLineNoticePage>();
					}
					else
					{
						UELogMan.LogMsg("cant show DlgLineNoticePage is the same day!");
					}
				}
			}
			catch (Exception)
			{
				UELogMan.LogError("Game Setting UnMarshall Error!");
				UEGlobal.GetConfig().DefaultGameConfigs();
				UEGlobal.GetConfig().SetDefaultState(false);
			}
		}
		else
		{
			UEWorldEvent.EventRecord.DataReady = true;
			if (getGameConfig_Re.game_config != null && getGameConfig_Re.game_config.size() == 0)
			{
				UEGlobal.GetConfig().SetDefaultState(false);
			}
		}
		return 0;
	}

	public static int On_PROTOCOL_GETENEMYLIST_RE(Protocol protocol)
	{
		GetEnemyList_Re getEnemyList_Re = protocol as GetEnemyList_Re;
		if (getEnemyList_Re != null && getEnemyList_Re.retcode == 0)
		{
			DlgMap dialog = UEGlobal.GetUIMan().GetDialog<DlgMap>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.RefreshEnemy(getEnemyList_Re.value);
			}
			UEFriendMan friendMan = UEGlobal.GetFriendMan();
			if (friendMan != null)
			{
				friendMan.ResetEnemyList(getEnemyList_Re.value);
			}
			DlgChatFriend dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
			if (dialog2 != null)
			{
				dialog2.UpdateView();
			}
			DlgChatFoe dialog3 = UEGlobal.GetUIMan().GetDialog<DlgChatFoe>();
			if (dialog3 != null)
			{
				dialog3.UpdateView();
			}
		}
		return 0;
	}

	private static int On_Protocol_QueryNewNotify_Re(Protocol protocol)
	{
		QueryNewNotify_Re queryNewNotify_Re = protocol as QueryNewNotify_Re;
		if (queryNewNotify_Re != null && (queryNewNotify_Re.flag & NEW_NOTIFY_FLAG.FRIEND_CHAT_MSG) > 0)
		{
			UEChatMan chatMan = UEGlobal.GetChatMan();
			if (chatMan != null)
			{
				chatMan.HaveNewMsg = true;
			}
		}
		return 0;
	}

	private static int On_Protocol_QueryPVPTopSpec_Re(Protocol protocol)
	{
		GetPvpTopSpec_Re getPvpTopSpec_Re = protocol as GetPvpTopSpec_Re;
		if (getPvpTopSpec_Re != null)
		{
			DlgArenaOffLine dialog = UEGlobal.GetUIMan().GetDialog<DlgArenaOffLine>();
			if (dialog != null)
			{
				dialog.RefreshChallengePlayers(getPvpTopSpec_Re);
			}
		}
		return 0;
	}

	private static int On_Protocol_PVP_COMBAT_LOG_RE(Protocol protocol)
	{
		GetPvpladderRecord_Re getPvpladderRecord_Re = protocol as GetPvpladderRecord_Re;
		if (getPvpladderRecord_Re != null)
		{
			DlgArenaCombatLog dialog = UEGlobal.GetUIMan().GetDialog<DlgArenaCombatLog>();
			if (dialog != null)
			{
				dialog.RefreshUI(getPvpladderRecord_Re);
			}
		}
		return 0;
	}

	private static int On_Protocol_RANKLIST_CONTENT_RE(Protocol protocol)
	{
		GetIntimeTop_Re getIntimeTop_Re = protocol as GetIntimeTop_Re;
		if (getIntimeTop_Re != null)
		{
			if (getIntimeTop_Re.tid == 8001)
			{
				DlgArenaRankings dialog = UEGlobal.GetUIMan().GetDialog<DlgArenaRankings>();
				if (dialog != null)
				{
					dialog.HandleRankingData(getIntimeTop_Re);
				}
			}
			if (getIntimeTop_Re.tid == 8001)
			{
				DlgRankPlayerArena dialog2 = UEGlobal.GetUIMan().GetDialog<DlgRankPlayerArena>();
				if (dialog2 != null)
				{
					dialog2.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2002 || getIntimeTop_Re.tid == 2003 || getIntimeTop_Re.tid == 2004)
			{
				DlgRankPlayerFightPoint dialog3 = UEGlobal.GetUIMan().GetDialog<DlgRankPlayerFightPoint>();
				if (dialog3 != null)
				{
					dialog3.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2005)
			{
				DlgRankMountFightPoint dialog4 = UEGlobal.GetUIMan().GetDialog<DlgRankMountFightPoint>();
				if (dialog4 != null)
				{
					dialog4.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2006)
			{
				DlgRankWingFightPoint dialog5 = UEGlobal.GetUIMan().GetDialog<DlgRankWingFightPoint>();
				if (dialog5 != null)
				{
					dialog5.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2007)
			{
				DlgRankServentFightPoint dialog6 = UEGlobal.GetUIMan().GetDialog<DlgRankServentFightPoint>();
				if (dialog6 != null)
				{
					dialog6.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2101)
			{
				DlgRankLeague dialog7 = UEGlobal.GetUIMan().GetDialog<DlgRankLeague>();
				if (dialog7 != null)
				{
					dialog7.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2012)
			{
				DlgRankBadmen dialog8 = UEGlobal.GetUIMan().GetDialog<DlgRankBadmen>();
				if (dialog8 != null)
				{
					dialog8.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2013)
			{
				DlgRankFlower dialog9 = UEGlobal.GetUIMan().GetDialog<DlgRankFlower>();
				if (dialog9 != null)
				{
					dialog9.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2008 || getIntimeTop_Re.tid == 2009 || getIntimeTop_Re.tid == 2010 || getIntimeTop_Re.tid == 2011 || getIntimeTop_Re.tid == 2016 || getIntimeTop_Re.tid == 2024)
			{
				DlgRankOccupationLevel dialog10 = UEGlobal.GetUIMan().GetDialog<DlgRankOccupationLevel>();
				if (dialog10 != null)
				{
					dialog10.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2001)
			{
				DlgRankPlayerlevel dialog11 = UEGlobal.GetUIMan().GetDialog<DlgRankPlayerlevel>();
				if (dialog11 != null)
				{
					dialog11.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 8002)
			{
				DlgRank3V3 dialog12 = UEGlobal.GetUIMan().GetDialog<DlgRank3V3>();
				if (dialog12 != null)
				{
					dialog12.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 13 || getIntimeTop_Re.tid == 6013)
			{
				DlgRankFlower dialog13 = UEGlobal.GetUIMan().GetDialog<DlgRankFlower>();
				if (dialog13 != null)
				{
					dialog13.HandleRankingData(getIntimeTop_Re);
				}
				UEChatMan.SetTopRankData(getIntimeTop_Re);
			}
			else if (getIntimeTop_Re.tid == 2014)
			{
				DlgRankAchievement dialog14 = UEGlobal.GetUIMan().GetDialog<DlgRankAchievement>();
				if (dialog14 != null)
				{
					dialog14.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2015)
			{
				DlgRankPretige dialog15 = UEGlobal.GetUIMan().GetDialog<DlgRankPretige>();
				if (dialog15 != null)
				{
					dialog15.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 102 || getIntimeTop_Re.tid == 103)
			{
				DlgRankCampLeague dialog16 = UEGlobal.GetUIMan().GetDialog<DlgRankCampLeague>();
				if (dialog16 != null)
				{
					dialog16.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2017)
			{
				DlgRankHomePoint dialog17 = UEGlobal.GetUIMan().GetDialog<DlgRankHomePoint>();
				if (dialog17 != null)
				{
					dialog17.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2018)
			{
				DlgRankCampPersonal dialog18 = UEGlobal.GetUIMan().GetDialog<DlgRankCampPersonal>();
				if (dialog18 != null)
				{
					dialog18.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid >= 19 && getIntimeTop_Re.tid <= 25)
			{
				DlgRankHundredTower dialog19 = UEGlobal.GetUIMan().GetDialog<DlgRankHundredTower>();
				if (dialog19 != null)
				{
					dialog19.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2026)
			{
				DlgRankHorcruxFightPoint dialog20 = UEGlobal.GetUIMan().GetDialog<DlgRankHorcruxFightPoint>();
				if (dialog20 != null)
				{
					dialog20.HandleRankingData(getIntimeTop_Re);
				}
			}
			else if (getIntimeTop_Re.tid == 2027)
			{
				DlgRankMilitaryTitleFightPoint dialog21 = UEGlobal.GetUIMan().GetDialog<DlgRankMilitaryTitleFightPoint>();
				if (dialog21 != null)
				{
					dialog21.HandleRankingData(getIntimeTop_Re);
				}
			}
		}
		return 0;
	}

	private static int On_Protocol_PING_CONTENT(Protocol protocol)
	{
		return 0;
	}

	private static int On_Protocol_FunctionSwitchNotify(Protocol protocol)
	{
		FunctionSwitchNotify functionSwitchNotify = protocol as FunctionSwitchNotify;
		UEFunctionSwtich.Get().FuncMask = (ulong)functionSwitchNotify.func_mask;
		return 0;
	}

	private static int On_Protocol_AnnounceForbidInfo(Protocol pProtocol)
	{
		AnnounceForbidInfo announceForbidInfo = (AnnounceForbidInfo)pProtocol;
		RoleForbid forbid = announceForbidInfo.forbid;
		if (forbid.type == 104)
		{
			return 0;
		}
		bool flag = true;
		string text = string.Empty;
		switch ((Forbid.FORBID_TYPE)forbid.type)
		{
		case Forbid.FORBID_TYPE.FBD_FORBID_LOGIN:
			text = UEGlobal.GetString("FORBID_LOGIN");
			break;
		case Forbid.FORBID_TYPE.FBD_FORBID_TALK:
			flag = false;
			text = UEGlobal.GetString("FORBID_TALK");
			break;
		case Forbid.FORBID_TYPE.FBD_FORBID_TRADE:
			text = UEGlobal.GetString("FORBID_TRADE");
			break;
		case Forbid.FORBID_TYPE.FBD_FORBID_SELL:
			text = UEGlobal.GetString("FORBID_SELL");
			break;
		}
		string text2 = text + ",";
		string text3;
		string arg;
		if (forbid.reason.size() != 0)
		{
			arg = UEDataUtil.UnmarshalString(forbid.reason);
			text3 = string.Format(UEGlobal.GetString("FORBID_REASON"), arg) + ",";
		}
		else
		{
			text3 = string.Empty;
		}
		int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
		int num = forbid.time - (servGMTTime - forbid.create_time);
		string text4 = string.Format(UEGlobal.GetString("FORBID_TIME"), (num + 59) / 60);
		arg = text2 + text3 + text4;
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.Close();
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, arg, string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (session != null)
			{
				session.DoBackToLogin();
			}
		}, null, null, null, false, true);
		return 0;
	}

	private static int On_Protocol_ChargeAwardNotify(Protocol protocol)
	{
		ChargeAwardNotify chargeAwardNotify = (ChargeAwardNotify)protocol;
		if (chargeAwardNotify != null && chargeAwardNotify.award != null)
		{
			UEWelfareActivity.ServerDataInfo[] array = new UEWelfareActivity.ServerDataInfo[chargeAwardNotify.award.Count];
			for (int i = 0; i < chargeAwardNotify.award.Count; i++)
			{
				ChargeAwardInfo chargeAwardInfo = chargeAwardNotify.award[i] as ChargeAwardInfo;
				if (chargeAwardInfo != null)
				{
					array[i] = new UEWelfareActivity.ServerDataInfo();
					array[i].tid = (uint)chargeAwardInfo.tid;
					array[i].award_qualification = 1;
					array[i].award_value = chargeAwardInfo.award_value;
					array[i].award_idx = chargeAwardInfo.award_idx;
					array[i].award_mask = chargeAwardInfo.award_mask;
					array[i].last_award_time = chargeAwardInfo.last_award_time;
					array[i].award_cur_finish_state = chargeAwardInfo.award_cur_finish_state;
				}
				if (UEGlobal.GetWelfareMan() != null)
				{
					UEGlobal.GetWelfareMan().OnReceiveServerData(true, array, false);
				}
			}
		}
		return 0;
	}

	private static int On_Protocol_SendFlowers_Re(Protocol protocol)
	{
		SendFlowers_Re sendFlowers_Re = (SendFlowers_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)sendFlowers_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		string arg = UEDataUtil.UnmarshalString(sendFlowers_Re.name);
		int send_flowers = sendFlowers_Re.send_flowers;
		DlgFlowerGive dialog = UEGlobal.GetUIMan().GetDialog<DlgFlowerGive>();
		if (dialog != null)
		{
			dialog.PlaySuccessTween();
		}
		DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
		if (dlgTipMan != null)
		{
			dlgTipMan.ShowMoneyTip(sendFlowers_Re.money);
			dlgTipMan.ShowFlowerTip(string.Format(UEGlobal.GetString("SEND_FLOWER_SUCCESS"), arg, send_flowers));
		}
		DlgRankFlower dialog2 = UEGlobal.GetUIMan().GetDialog<DlgRankFlower>();
		if (dialog2 != null)
		{
			dialog2.RequestCurPageData();
		}
		return 0;
	}

	private static int On_Protocol_GetSpreadInfo_Re(Protocol protocol)
	{
		GetSpreadInfo_Re getSpreadInfo_Re = (GetSpreadInfo_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getSpreadInfo_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UeHostSpread spreadInfo = UEGlobal.GetSpreadInfo();
		if (spreadInfo != null)
		{
			spreadInfo.UpdateInfo(getSpreadInfo_Re.info, getSpreadInfo_Re.online_members);
		}
		DlgGeneralizeBind dialog = UEGlobal.GetUIMan().GetDialog<DlgGeneralizeBind>();
		if (dialog != null)
		{
			dialog.UpdateUI();
		}
		return 0;
	}

	private static int On_Protocol_GetLineShopOrderID_Re(Protocol protocol)
	{
		UELogMan.LogError("On_Protocol_GetLineShopOrderID_Re!!");
		GetLineShopOrderID_Re getLineShopOrderID_Re = (GetLineShopOrderID_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getLineShopOrderID_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UELogMan.LogError("On_Protocol_GetLineShopOrderID_Re! error: " + retcode);
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		if (null != SDKMan.GetInstance())
		{
			UELogMan.LogError(string.Concat("On_Protocol_GetLineShopOrderID_Re! SDKMan.GetInstance().DoPurchase: ", retcode, " goodsid: ", UEDataUtil.UnmarshalString(getLineShopOrderID_Re.goods_id), " shopid: ", UEDataUtil.UnmarshalStringByUTF8(getLineShopOrderID_Re.order_id)));
			SDKMan.GetInstance().DoPurchase(UEDataUtil.UnmarshalString(getLineShopOrderID_Re.goods_id), UEDataUtil.UnmarshalStringByUTF8(getLineShopOrderID_Re.order_id));
		}
		else
		{
			UELogMan.LogError("On_Protocol_GetLineShopOrderID_Re! SDKMan.GetInstance() == null: " + retcode);
		}
		return 0;
	}

	private static int On_Protocol_GetRandomRolename_Re(Protocol protocol)
	{
		GetRandomRoleName_Re getRandomRoleName_Re = protocol as GetRandomRoleName_Re;
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
			if (game.CacheRoleName != null)
			{
				game.CacheRoleName.Clear();
			}
			if (game.CacheRoleName == null)
			{
				game.CacheRoleName = new Queue<string>();
			}
			for (int i = 0; i < getRandomRoleName_Re.names.Count; i++)
			{
				RandomRoleName randomRoleName = (RandomRoleName)getRandomRoleName_Re.names[i];
				game.CacheRoleName.Enqueue(randomRoleName.name.getString("UNICODE"));
			}
		}
		return 0;
	}

	public static void RegisterPrtclMisc(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(95, new HandlerStub(On_Protocol_ErrorInfo, 3));
			handler.RegisterHandler(23, new HandlerStub(On_Protocol_PlayerLogout, 2));
			handler.RegisterHandler(130, new HandlerStub(On_Protocol_PlayerBaseInfo_Re, 2));
			handler.RegisterHandler(134, new HandlerStub(On_Protocol_PlayerBriefInfo_Re, 2));
			handler.RegisterHandler(141, new HandlerStub(On_Protocol_PlayerChangeLine_Re, 2));
			handler.RegisterHandler(148, new HandlerStub(On_Protocol_HostRename_Re, 2));
			handler.RegisterHandler(89, new HandlerStub(On_Protocol_GetGameConfig_Re, 2));
			handler.RegisterHandler(831, new HandlerStub(On_PROTOCOL_GETENEMYLIST_RE, 2));
			handler.RegisterHandler(441, new HandlerStub(On_Protocol_QueryNewNotify_Re, 2));
			handler.RegisterHandler(859, new HandlerStub(On_Protocol_QueryPVPTopSpec_Re, 2));
			handler.RegisterHandler(862, new HandlerStub(On_Protocol_PVP_COMBAT_LOG_RE, 2));
			handler.RegisterHandler(853, new HandlerStub(On_Protocol_RANKLIST_CONTENT_RE, 2));
			handler.RegisterHandler(34, new HandlerStub(On_Protocol_FunctionSwitchNotify, 3));
			handler.RegisterHandler(152, new HandlerStub(On_Protocol_AnnounceForbidInfo, 3));
			handler.RegisterHandler(225, new HandlerStub(On_Protocol_ChargeAwardNotify, 2));
			handler.RegisterHandler(155, new HandlerStub(On_Protocol_SendFlowers_Re, 2));
			handler.RegisterHandler(2007, new HandlerStub(On_Protocol_GetSpreadInfo_Re, 2));
			handler.RegisterHandler(509, new HandlerStub(On_Protocol_GetLineShopOrderID_Re, 2));
			handler.RegisterHandler(1569, new HandlerStub(On_Protocol_GetRandomRolename_Re, 2));
		}
	}
}
