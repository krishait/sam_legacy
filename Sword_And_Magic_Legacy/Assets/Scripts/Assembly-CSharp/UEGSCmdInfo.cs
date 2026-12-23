using System.Collections.Generic;
using GNET.Common;

public class UEGSCmdInfo
{
	public static int On_GSCmd_PLAYER_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInfo uEGSS2CPlayerInfo = gsCmd as UEGSS2CPlayerInfo;
		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
		if (playerMan == null)
		{
			return 0;
		}
		if (uEGSS2CPlayerInfo.info.cid != UEGlobal.GetHostPlayerID())
		{
			UEElsePlayer uEElsePlayer = playerMan.ElsePlayerEnter(uEGSS2CPlayerInfo.info, false);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.CampMask = uEGSS2CPlayerInfo.info.faction;
				if (!uEElsePlayer.BaseInfoReady)
				{
					LongVector longVector = new LongVector();
					longVector.Add(uEElsePlayer.CID);
					UEC2SDlv.GetPlayerBaseInfo(longVector);
				}
				if (!uEElsePlayer.EquipInfoReady)
				{
					List<long> list = new List<long>();
					list.Add(uEElsePlayer.CID);
					UEC2SCmd.CmdGetElsePlayerEquip(list);
				}
				if (uEGSS2CPlayerInfo.info.infoState.show_title > 0)
				{
					uEElsePlayer.mTitleInfo = UETitleMan.Get().getTitleInfo(uEGSS2CPlayerInfo.info.infoState.show_title);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_INFO_LIST(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInfoList uEGSS2CPlayerInfoList = gsCmd as UEGSS2CPlayerInfoList;
		if (uEGSS2CPlayerInfoList.count == 0)
		{
			return 0;
		}
		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
		if (playerMan == null)
		{
			return 0;
		}
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		for (int i = 0; i < uEGSS2CPlayerInfoList.count; i++)
		{
			if (UEGlobal.GetHostPlayerID() == uEGSS2CPlayerInfoList.infoList[i].cid)
			{
				continue;
			}
			UEElsePlayer uEElsePlayer = playerMan.ElsePlayerEnter(uEGSS2CPlayerInfoList.infoList[i], false);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.CampMask = uEGSS2CPlayerInfoList.infoList[i].faction;
				if (!uEElsePlayer.BaseInfoReady)
				{
					list2.Add(uEGSS2CPlayerInfoList.infoList[i].cid);
				}
				if (!uEElsePlayer.EquipInfoReady)
				{
					list.Add(uEGSS2CPlayerInfoList.infoList[i].cid);
				}
				if (uEGSS2CPlayerInfoList.infoList[i].infoState.show_title > 0)
				{
					uEElsePlayer.mTitleInfo = UETitleMan.Get().getTitleInfo(uEGSS2CPlayerInfoList.infoList[i].infoState.show_title);
				}
				if (uEGSS2CPlayerInfoList.infoList[i].infoState.bindType == 1)
				{
					uEElsePlayer.StartHug(uEElsePlayer.CID, uEGSS2CPlayerInfoList.infoList[i].infoState.idBuddy);
				}
				if (uEGSS2CPlayerInfoList.infoList[i].infoState.bindType == 2)
				{
					uEElsePlayer.StartHug(uEGSS2CPlayerInfoList.infoList[i].infoState.idBuddy, uEElsePlayer.CID);
				}
			}
		}
		if (list2.Count > 0)
		{
			LongVector longVector = new LongVector();
			longVector.AddRange(list2);
			UEC2SDlv.GetPlayerBaseInfo(longVector);
		}
		if (list.Count > 0)
		{
			UEC2SCmd.CmdGetElsePlayerEquip(list);
		}
		return 0;
	}

	public static int On_GSCmd_SERVER_STAGE_CHANGE(UEGSCmd gsCmd)
	{
		UEGSS2CServerStageChange uEGSS2CServerStageChange = gsCmd as UEGSS2CServerStageChange;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.ServerStage != uEGSS2CServerStageChange.new_server_stage)
			{
				hostPlayer.ServerStage = uEGSS2CServerStageChange.new_server_stage;
				if (uEGSS2CServerStageChange.online_change > 0)
				{
					UEGlobal.AddChatMessage(UEGlobal.GetString("SERVER_LEVEL_UPDATE"), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
					UEGlobal.GetTipTweenMan().AddTween(UETipTweenMan.TipTweenType.ServerLevelChange);
					UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.ServerLevel, true);
				}
			}
			if (hostPlayer.ServerExpRatio != uEGSS2CServerStageChange.exp_enhance_ratio)
			{
				hostPlayer.ServerExpRatio = uEGSS2CServerStageChange.exp_enhance_ratio;
			}
		}
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.CheckExpSpeedUp();
		}
		return 0;
	}

	public static int On_GSCmd_SELF_INFO(UEGSCmd gsCmd)
	{
		UEGlobal.GetSession().DoOvertimeCheck(false, 1, 0u);
		UEGSS2CSelfInfo uEGSS2CSelfInfo = gsCmd as UEGSS2CSelfInfo;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.Init(uEGSS2CSelfInfo);
		}
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.CheckExpSpeedUp();
		}
		UEGlobal.GetGame().reconnectInfo.roleId = uEGSS2CSelfInfo.cid;
		UEGlobal.GetSession().ReconnectTimes = 0u;
		return 0;
	}

	public static int On_GSCmd_PLAYER_ENTER_WORLD(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerEnterWorld uEGSS2CPlayerEnterWorld = gsCmd as UEGSS2CPlayerEnterWorld;
		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
		if (playerMan == null)
		{
			return 0;
		}
		if (uEGSS2CPlayerEnterWorld.playerInfo.cid != UEGlobal.GetHostPlayerID())
		{
			UEElsePlayer uEElsePlayer = playerMan.ElsePlayerEnter(uEGSS2CPlayerEnterWorld.playerInfo, true);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.CampMask = uEGSS2CPlayerEnterWorld.playerInfo.faction;
				if (!uEElsePlayer.BaseInfoReady)
				{
					LongVector longVector = new LongVector();
					longVector.Add(uEElsePlayer.CID);
					UEC2SDlv.GetPlayerBaseInfo(longVector);
				}
				if (!uEElsePlayer.EquipInfoReady)
				{
					List<long> list = new List<long>();
					list.Add(uEElsePlayer.CID);
					UEC2SCmd.CmdGetElsePlayerEquip(list);
				}
				if (uEGSS2CPlayerEnterWorld.playerInfo.infoState.show_title > 0)
				{
					uEElsePlayer.mTitleInfo = UETitleMan.Get().getTitleInfo(uEGSS2CPlayerEnterWorld.playerInfo.infoState.show_title);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_INFO_0(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInfo0 uEGSS2CPlayerInfo = gsCmd as UEGSS2CPlayerInfo0;
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(uEGSS2CPlayerInfo.idPlayer);
		if (elsePlayer != null)
		{
			elsePlayer.Level = uEGSS2CPlayerInfo.sLevel;
			elsePlayer.CurHP = uEGSS2CPlayerInfo.hp;
			elsePlayer.MaxHP = uEGSS2CPlayerInfo.maxHp;
			elsePlayer.CurMP = uEGSS2CPlayerInfo.mp;
			elsePlayer.MaxMP = uEGSS2CPlayerInfo.maxMp;
			if (!elsePlayer.IsInRageState || !uEGSS2CPlayerInfo.rage_state)
			{
				elsePlayer.MaxRage = uEGSS2CPlayerInfo.max_rage;
				elsePlayer.CurRage = uEGSS2CPlayerInfo.rage;
				elsePlayer.IsInRageState = uEGSS2CPlayerInfo.rage_state;
			}
			elsePlayer.SetSelTarget(uEGSS2CPlayerInfo.target);
		}
		return 0;
	}

	public static int On_GSCmd_NPC_INFO_0(UEGSCmd gsCmd)
	{
		UEGSS2CNPCInfo0 uEGSS2CNPCInfo = gsCmd as UEGSS2CNPCInfo0;
		UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CNPCInfo.idNPC);
		if (uENPC != null)
		{
			uENPC.SetNPCInfo0(uEGSS2CNPCInfo);
		}
		return 0;
	}

	public static int On_GSCmd_SELF_INFO_0(UEGSCmd gsCmd)
	{
		UEGSS2CSelfInfo0 uEGSS2CSelfInfo = gsCmd as UEGSS2CSelfInfo0;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		DlgMainSkill dialog = UEGlobal.GetUIMan().GetDialog<DlgMainSkill>();
		if (hostPlayer != null && hostPlayer.ExtProp != null)
		{
			hostPlayer.Level = uEGSS2CSelfInfo.level;
			hostPlayer.CurHP = uEGSS2CSelfInfo.hp;
			hostPlayer.MaxHP = uEGSS2CSelfInfo.maxHp;
			hostPlayer.CurMP = uEGSS2CSelfInfo.mp;
			hostPlayer.MaxMP = uEGSS2CSelfInfo.maxMp;
			if (!hostPlayer.IsInRageState || !uEGSS2CSelfInfo.rage_state)
			{
				hostPlayer.MaxRage = uEGSS2CSelfInfo.max_rage;
				hostPlayer.CurRage = uEGSS2CSelfInfo.rage;
				hostPlayer.IsInRageState = uEGSS2CSelfInfo.rage_state;
			}
			hostPlayer.ExtProp.curXP = uEGSS2CSelfInfo.xp;
			hostPlayer.ExtProp.maxXP = uEGSS2CSelfInfo.maxXp;
			bool fighting = hostPlayer.Fighting;
			hostPlayer.Fighting = uEGSS2CSelfInfo.fight != 0;
			if (fighting != hostPlayer.Fighting)
			{
				if (hostPlayer.Fighting)
				{
					hostPlayer.CntOutOfFighting.Reset();
					hostPlayer.CntPrepareFighting.pause = true;
					hostPlayer.EnterPrepareFighting();
				}
				else
				{
					hostPlayer.CntOutOfFighting.Reset();
					hostPlayer.CntOutOfFighting.pause = false;
				}
			}
			UEFightPowerMan fightPowerMan = UEGlobal.GetFightPowerMan();
			if (fightPowerMan != null)
			{
				fightPowerMan.SetCoolDownFightPower();
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_ENTER_SLICE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerEnterSlice uEGSS2CPlayerEnterSlice = gsCmd as UEGSS2CPlayerEnterSlice;
		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
		if (playerMan == null)
		{
			return 0;
		}
		if (uEGSS2CPlayerEnterSlice.info.cid != UEGlobal.GetHostPlayerID())
		{
			UEElsePlayer uEElsePlayer = playerMan.ElsePlayerEnter(uEGSS2CPlayerEnterSlice.info, false);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.CampMask = uEGSS2CPlayerEnterSlice.info.faction;
				if (!uEElsePlayer.BaseInfoReady)
				{
					LongVector longVector = new LongVector();
					longVector.Add(uEElsePlayer.CID);
					UEC2SDlv.GetPlayerBaseInfo(longVector);
				}
				if (!uEElsePlayer.EquipInfoReady)
				{
					List<long> list = new List<long>();
					list.Add(uEElsePlayer.CID);
					UEC2SCmd.CmdGetElsePlayerEquip(list);
				}
				if (uEGSS2CPlayerEnterSlice.info.infoState.show_title > 0)
				{
					uEElsePlayer.mTitleInfo = UETitleMan.Get().getTitleInfo(uEGSS2CPlayerEnterSlice.info.infoState.show_title);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_HOST_MONEY(UEGSCmd gsCmd)
	{
		UEGSS2CGetHostMoney uEGSS2CGetHostMoney = gsCmd as UEGSS2CGetHostMoney;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			hostTreasure.Money = uEGSS2CGetHostMoney.amount;
			hostTreasure.MoneyCapacity = uEGSS2CGetHostMoney.capacity;
		}
		return 0;
	}

	public static int On_GSCmd_HOST_EXP(UEGSCmd gsCmd)
	{
		UEGSS2CHostExp uEGSS2CHostExp = gsCmd as UEGSS2CHostExp;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null && !hostTaskMan.canRefreshTaskUI)
		{
			return 2;
		}
		if (hostPlayer != null && hostPlayer.ExtProp != null)
		{
			hostPlayer.ExtProp.exp = uEGSS2CHostExp.exp;
			hostPlayer.StoreExp = uEGSS2CHostExp.storeExp;
		}
		DlgMainMenu dialog = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.DisplayExp();
		}
		return 0;
	}

	public static void RegistGSCmdInfo(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(0, On_GSCmd_PLAYER_INFO);
			handler.RegisterCmdHandler(2, On_GSCmd_PLAYER_INFO_LIST);
			handler.RegisterCmdHandler(3, On_GSCmd_SELF_INFO);
			handler.RegisterCmdHandler(7, On_GSCmd_PLAYER_ENTER_SLICE);
			handler.RegisterCmdHandler(12, On_GSCmd_PLAYER_ENTER_WORLD);
			handler.RegisterCmdHandler(27, On_GSCmd_PLAYER_INFO_0);
			handler.RegisterCmdHandler(28, On_GSCmd_NPC_INFO_0);
			handler.RegisterCmdHandler(34, On_GSCmd_SELF_INFO_0);
			handler.RegisterCmdHandler(126, On_GSCmd_HOST_MONEY);
			handler.RegisterCmdHandler(32, On_GSCmd_HOST_EXP);
			handler.RegisterCmdHandler(274, On_GSCmd_SERVER_STAGE_CHANGE);
		}
	}
}
