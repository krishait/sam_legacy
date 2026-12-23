public class UEGSCmdNPC
{
	public static int On_GSCmd_NPC_INFO_LIST(UEGSCmd gsCmd)
	{
		UEGSS2CNPCInfoList uEGSS2CNPCInfoList = gsCmd as UEGSS2CNPCInfoList;
		UENPCMan nPCMan = UEGlobal.GetNPCMan();
		if (nPCMan == null)
		{
			return 1;
		}
		for (int i = 0; i < uEGSS2CNPCInfoList.count; i++)
		{
			InfoNPC info = uEGSS2CNPCInfoList.infoList[i];
			nPCMan.NPCEnter(info, false);
		}
		return 0;
	}

	public static int On_GSCmd_NPC_ENTER_SLICE(UEGSCmd gsCmd)
	{
		UEGSS2CNPCEnterSlice uEGSS2CNPCEnterSlice = gsCmd as UEGSS2CNPCEnterSlice;
		UENPCMan nPCMan = UEGlobal.GetNPCMan();
		if (nPCMan == null)
		{
			return 1;
		}
		nPCMan.NPCEnter(uEGSS2CNPCEnterSlice.npcInfo, false);
		return 0;
	}

	public static int On_GSCmd_NPC_ENTER_WORLD(UEGSCmd gsCmd)
	{
		UEGSS2CNPCEnterWorld uEGSS2CNPCEnterWorld = (UEGSS2CNPCEnterWorld)gsCmd;
		UENPCMan nPCMan = UEGlobal.GetNPCMan();
		if (nPCMan == null)
		{
			return 1;
		}
		InfoNPC npcInfo = uEGSS2CNPCEnterWorld.npcInfo;
		if (npcInfo.stand_action != 0)
		{
			nPCMan.NPCEnter(npcInfo, false);
		}
		else
		{
			nPCMan.NPCEnter(npcInfo, true);
		}
		return 0;
	}

	public static int On_GSCmd_NPC_DIED(UEGSCmd gsCmd)
	{
		UEGSS2CNPCDied uEGSS2CNPCDied = gsCmd as UEGSS2CNPCDied;
		if (!UENetDef.IsNPCID(uEGSS2CNPCDied.idNPC))
		{
			return 1;
		}
		UENPC nPC = UEGlobal.GetNPC(uEGSS2CNPCDied.idNPC);
		if (nPC != null)
		{
			nPC.Killed(uEGSS2CNPCDied.idKiller, uEGSS2CNPCDied.corpse_delay, uEGSS2CNPCDied.knockBack);
		}
		if (UEGlobal.GetHostPlayer() == null || uEGSS2CNPCDied.idKiller == UEGlobal.GetHostPlayer().CID)
		{
		}
		return 0;
	}

	public static int On_GSCmd_AGGGRESSIVE_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CAggressiveNotify uEGSS2CAggressiveNotify = gsCmd as UEGSS2CAggressiveNotify;
		UENPC nPC = UEGlobal.GetNPC(uEGSS2CAggressiveNotify.id);
		if (nPC != null)
		{
			nPC.Aggreessive = uEGSS2CAggressiveNotify.isAggressive;
		}
		return 0;
	}

	public static int On_GSCmd_NPC_INFO_CHANGE(UEGSCmd gsCmd)
	{
		UEGSS2CNpcInfoChange uEGSS2CNpcInfoChange = gsCmd as UEGSS2CNpcInfoChange;
		UENPCMan nPCMan = UEGlobal.GetNPCMan();
		if (nPCMan == null)
		{
			return 1;
		}
		nPCMan.NPCEnter(uEGSS2CNpcInfoChange.npcInfo, false, true);
		return 0;
	}

	public static int On_GSCmd_NPC_INFO_CHANGE_2(UEGSCmd gsCmd)
	{
		UEGSS2CNpcInfoChange2 uEGSS2CNpcInfoChange = gsCmd as UEGSS2CNpcInfoChange2;
		UENPC nPC = UEGlobal.GetNPC(uEGSS2CNpcInfoChange.npcInfo.nid);
		if (nPC == null)
		{
			return 1;
		}
		nPC.OnNPCInfoChange(uEGSS2CNpcInfoChange.npcInfo);
		return 0;
	}

	public static int On_GSCmd_BOSS_BREAK_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CBossBreakNotify uEGSS2CBossBreakNotify = gsCmd as UEGSS2CBossBreakNotify;
		UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CBossBreakNotify.bossId);
		if (uENPC != null)
		{
			uENPC.SetBossBreak(uEGSS2CBossBreakNotify);
		}
		return 0;
	}

	public static int On_GSCmd_NPC_STRONG_FACTOR_CHANGE(UEGSCmd gsCmd)
	{
		UEGSS2CNpcStrongFactorChange uEGSS2CNpcStrongFactorChange = gsCmd as UEGSS2CNpcStrongFactorChange;
		UENPC nPC = UEGlobal.GetNPC(uEGSS2CNpcStrongFactorChange.nid);
		if (nPC != null)
		{
			nPC.SetDestStrongFactor(uEGSS2CNpcStrongFactorChange.strong_factor, uEGSS2CNpcStrongFactorChange.time_cnt);
			if (nPC.IsMonsterNPC())
			{
				UENPCMonster uENPCMonster = nPC as UENPCMonster;
				if (uENPCMonster != null)
				{
					uENPCMonster.UpdateTouchRadius(uEGSS2CNpcStrongFactorChange.strong_factor);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_NPC_PLAYER_PORTRAIT(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerPortraitInfo uEGSS2CPlayerPortraitInfo = gsCmd as UEGSS2CPlayerPortraitInfo;
		UENPC nPC = UEGlobal.GetNPC(uEGSS2CPlayerPortraitInfo.npcid);
		if (nPC != null)
		{
			nPC.SetPlayerShadowInfo(uEGSS2CPlayerPortraitInfo);
		}
		return 0;
	}

	public static void RegistGSCmdNPC(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(4, On_GSCmd_NPC_INFO_LIST);
			handler.RegisterCmdHandler(6, On_GSCmd_NPC_ENTER_SLICE);
			handler.RegisterCmdHandler(11, On_GSCmd_NPC_ENTER_WORLD);
			handler.RegisterCmdHandler(15, On_GSCmd_NPC_DIED);
			handler.RegisterCmdHandler(19, On_GSCmd_AGGGRESSIVE_NOTIFY);
			handler.RegisterCmdHandler(63, On_GSCmd_NPC_INFO_CHANGE);
			handler.RegisterCmdHandler(64, On_GSCmd_NPC_INFO_CHANGE_2);
			handler.RegisterCmdHandler(203, On_GSCmd_BOSS_BREAK_NOTIFY);
			handler.RegisterCmdHandler(65, On_GSCmd_NPC_STRONG_FACTOR_CHANGE);
			handler.RegisterCmdHandler(239, On_GSCmd_NPC_PLAYER_PORTRAIT);
		}
	}
}
