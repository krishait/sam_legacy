public class UEGSCmdLeagueActivity
{
	private static int On_GSCmd_LEAGUE_FREE_WAR_INFO(UEGSCmd gsCmd)
	{
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().On_GSCmd_LEAGUE_ACTIVITY_INFO(UELeagueActivityMan.LeagueActivityType.War, gsCmd);
		}
		return 0;
	}

	private static int On_GSCmd_LEAGUE_FREE_WAR_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CLeagueFreeWarResult result = gsCmd as UEGSS2CLeagueFreeWarResult;
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().OnLeagueActivityEnd(UELeagueActivityMan.LeagueActivityType.War);
		}
		DlgLeagueWarResult dlgLeagueWarResult = UEGlobal.GetUIMan().OpenDialog<DlgLeagueWarResult>();
		if (dlgLeagueWarResult != null)
		{
			dlgLeagueWarResult.SetResult(result);
		}
		return 0;
	}

	private static int On_GSCmd_LEAGUE_ACTIVITY_EXP(UEGSCmd gsCmd)
	{
		UEGSS2CLEAGUE_ACTIVITY_EXP uEGSS2CLEAGUE_ACTIVITY_EXP = gsCmd as UEGSS2CLEAGUE_ACTIVITY_EXP;
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().OnReceiveTaskExp(uEGSS2CLEAGUE_ACTIVITY_EXP.exp, (UELeagueActivityMan.LeagueActivityType)uEGSS2CLEAGUE_ACTIVITY_EXP.type);
		}
		return 0;
	}

	private static int On_GSCmd_FREEWAR_SELF(UEGSCmd gsCmd)
	{
		UEGSS2CLEAGUE_FREEWAR_SELF selfScore = gsCmd as UEGSS2CLEAGUE_FREEWAR_SELF;
		if (UEGlobal.GetLeagueActivityMan() != null && UEGlobal.GetLeagueActivityMan().GetLeagueWar() != null)
		{
			UEGlobal.GetLeagueActivityMan().GetLeagueWar().SetSelfScore(selfScore);
		}
		return 0;
	}

	private static int On_GSCmd_LEAGUE_DINNER_INFO(UEGSCmd gsCmd)
	{
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().On_GSCmd_LEAGUE_ACTIVITY_INFO(UELeagueActivityMan.LeagueActivityType.Dinner, gsCmd);
		}
		return 0;
	}

	private static int On_GSCmd_League_Killer_Top_List(UEGSCmd gsCmd)
	{
		UEGSS2CLeagueKillerTopList info = gsCmd as UEGSS2CLeagueKillerTopList;
		DlgLeagueRank dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueRank>();
		if (dialog != null)
		{
			dialog.RefreshInfo(info);
		}
		return 0;
	}

	private static int On_GSCmd_LEAGUE_BOSS_ACTIVITY_INFO(UEGSCmd gsCmd)
	{
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().On_GSCmd_LEAGUE_ACTIVITY_INFO(UELeagueActivityMan.LeagueActivityType.Boss, gsCmd);
		}
		return 0;
	}

	private static int On_GSCmd_LEAGUE_BOSS_ACTIVITY_RESULT(UEGSCmd gsCmd)
	{
		return 0;
	}

	private static int On_GSCmd_SACRIFICE_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CSacrifiteData uEGSS2CSacrifiteData = gsCmd as UEGSS2CSacrifiteData;
		if (UEGlobal.GetChaorsWarMan() != null)
		{
			UEChaorsWarMan chaorsWarMan = UEGlobal.GetChaorsWarMan();
			if (chaorsWarMan != null)
			{
				for (int i = 0; i < uEGSS2CSacrifiteData.ChaosWarInfo.Length; i++)
				{
					chaorsWarMan.SetTodayCommonAward((uint)uEGSS2CSacrifiteData.ChaosWarInfo[i].ChaosWarTid, uEGSS2CSacrifiteData.ChaosWarInfo[i].CommonItemNum);
				}
			}
			DlgChaosBattleAward dialog = UEGlobal.GetUIMan().GetDialog<DlgChaosBattleAward>();
			if (dialog != null)
			{
				dialog.setMainRemainLabel();
			}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.HelpSacrificeTime = uEGSS2CSacrifiteData.HelpTime;
		}
		if (UEGlobal.GetSacrificeMan() != null)
		{
			UEGlobal.GetSacrificeMan().mRefreshTime = uEGSS2CSacrifiteData.Refresh_timestamp;
			UEGlobal.GetSacrificeMan().AltarInfo = uEGSS2CSacrifiteData.Infos;
		}
		DlgLeagueSacrifice dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLeagueSacrifice>();
		if (dialog2 != null)
		{
			dialog2.RefreshInfo();
		}
		DlgLeagueSacrificeAssist dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLeagueSacrificeAssist>();
		if (dialog3 != null)
		{
			dialog3.RefreshHelpTime();
		}
		return 0;
	}

	private static int On_GSCmd_SACRIFICE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CSacrifiteRe uEGSS2CSacrifiteRe = gsCmd as UEGSS2CSacrifiteRe;
		UESacrificeMan.SacrificeState sacrificeState;
		if (uEGSS2CSacrifiteRe.helper_id == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_RE_OK"));
			sacrificeState = UESacrificeMan.SacrificeState.Complete_Selt;
		}
		else
		{
			string playerName = UEGlobal.GetPlayerName(uEGSS2CSacrifiteRe.helper_id, false);
			if (string.IsNullOrEmpty(playerName))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_RE_LEAGUE_OK"));
			}
			else
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("SACRIFICE_RE_OTHER_OK"), playerName));
			}
			sacrificeState = UESacrificeMan.SacrificeState.Complete_Other;
		}
		UESacrificeMan sacrificeMan = UEGlobal.GetSacrificeMan();
		if (sacrificeMan != null && uEGSS2CSacrifiteRe.altar_id >= 0 && uEGSS2CSacrifiteRe.altar_id < sacrificeMan.AltarInfo.Length)
		{
			sacrificeMan.AltarInfo[uEGSS2CSacrifiteRe.altar_id].status = (byte)sacrificeState;
			sacrificeMan.AltarInfo[uEGSS2CSacrifiteRe.altar_id].helper = uEGSS2CSacrifiteRe.helper_id;
		}
		DlgLeagueSacrifice dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueSacrifice>();
		if (dialog != null)
		{
			dialog.CompleteAltar(uEGSS2CSacrifiteRe.altar_id, uEGSS2CSacrifiteRe.helper_id, sacrificeState);
		}
		return 0;
	}

	public static void RegistGSCmdLeagueActivity(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(163, On_GSCmd_LEAGUE_FREE_WAR_INFO);
			handler.RegisterCmdHandler(164, On_GSCmd_LEAGUE_FREE_WAR_RESULT);
			handler.RegisterCmdHandler(167, On_GSCmd_LEAGUE_ACTIVITY_EXP);
			handler.RegisterCmdHandler(165, On_GSCmd_FREEWAR_SELF);
			handler.RegisterCmdHandler(168, On_GSCmd_LEAGUE_DINNER_INFO);
			handler.RegisterCmdHandler(177, On_GSCmd_League_Killer_Top_List);
			handler.RegisterCmdHandler(182, On_GSCmd_LEAGUE_BOSS_ACTIVITY_INFO);
			handler.RegisterCmdHandler(183, On_GSCmd_LEAGUE_BOSS_ACTIVITY_RESULT);
			handler.RegisterCmdHandler(178, On_GSCmd_SACRIFICE_DATA);
			handler.RegisterCmdHandler(179, On_GSCmd_SACRIFICE_RE);
		}
	}
}
