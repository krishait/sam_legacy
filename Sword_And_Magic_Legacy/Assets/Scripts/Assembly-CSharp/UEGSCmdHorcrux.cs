public class UEGSCmdHorcrux
{
	public static int On_GSCmd_Horcrux_Info(UEGSCmd gsCmd)
	{
		UEGSS2CHorcruxInfo uEGSS2CHorcruxInfo = (UEGSS2CHorcruxInfo)gsCmd;
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (uEGSS2CHorcruxInfo.attrs != null && hostHorcruxMan != null)
		{
			for (int i = 0; i < uEGSS2CHorcruxInfo.attrs.Length; i++)
			{
				UnlockHorInfo unlockHorInfo = hostHorcruxMan.GetUnlockHorInfoById(uEGSS2CHorcruxInfo.attrs[i].HorcruxID);
				if (unlockHorInfo == null)
				{
					unlockHorInfo = hostHorcruxMan.UnlockHorcrux(uEGSS2CHorcruxInfo.attrs[i].HorcruxID);
				}
				unlockHorInfo.HorcruxId = uEGSS2CHorcruxInfo.attrs[i].HorcruxID;
				unlockHorInfo.HorcruxStage = uEGSS2CHorcruxInfo.attrs[i].HorcruxLevel;
				unlockHorInfo.HorcruxStars = uEGSS2CHorcruxInfo.attrs[i].HorcruxStar;
				unlockHorInfo.breakPro = uEGSS2CHorcruxInfo.attrs[i].breakPro;
			}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.HorcruxId = uEGSS2CHorcruxInfo.tid;
		}
		return 0;
	}

	public static int On_GSCmd_Horcrux_Unlock_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHorcruxUnlockRe uEGSS2CHorcruxUnlockRe = (UEGSS2CHorcruxUnlockRe)gsCmd;
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (uEGSS2CHorcruxUnlockRe != null && hostHorcruxMan != null)
		{
			hostHorcruxMan.UnlockHorcrux(uEGSS2CHorcruxUnlockRe.horcruxId);
			DlgHorcrux dialog = UEGlobal.GetUIMan().GetDialog<DlgHorcrux>();
			if (dialog != null)
			{
				dialog.UnlockHorcrux(uEGSS2CHorcruxUnlockRe.horcruxId);
			}
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_UNLOCK"), DlgTipMan.MessageType.SPECIAL);
		return 0;
	}

	public static int On_GSCmd_Horcrux_Upgrade(UEGSCmd gsCmd)
	{
		UEGSS2CHorcruxUpgrade uEGSS2CHorcruxUpgrade = (UEGSS2CHorcruxUpgrade)gsCmd;
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan != null)
		{
			UnlockHorInfo unlockHorInfoById = hostHorcruxMan.GetUnlockHorInfoById(uEGSS2CHorcruxUpgrade.horcruxId);
			unlockHorInfoById.HorcruxStars = uEGSS2CHorcruxUpgrade.horcruxStar;
		}
		DlgHorcrux dialog = UEGlobal.GetUIMan().GetDialog<DlgHorcrux>();
		if (dialog != null)
		{
			dialog.HorcruxUpgradeRe(uEGSS2CHorcruxUpgrade.horcruxId, uEGSS2CHorcruxUpgrade.slot);
		}
		return 0;
	}

	public static int On_GSCmd_Horcrux_Break(UEGSCmd gsCmd)
	{
		UEGSS2CHorcruxBreak uEGSS2CHorcruxBreak = (UEGSS2CHorcruxBreak)gsCmd;
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan != null)
		{
			UnlockHorInfo unlockHorInfoById = hostHorcruxMan.GetUnlockHorInfoById(uEGSS2CHorcruxBreak.horcruxId);
			unlockHorInfoById.breakPro = uEGSS2CHorcruxBreak.bless;
			unlockHorInfoById.HorcruxStars = uEGSS2CHorcruxBreak.horcruxStar;
			unlockHorInfoById.HorcruxStage = uEGSS2CHorcruxBreak.level;
		}
		bool flag = uEGSS2CHorcruxBreak.result == 0;
		if (!flag)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_BREAK_FAIL"));
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_BREAK_SUC"), DlgTipMan.MessageType.SPECIAL);
		}
		DlgHorcrux dialog = UEGlobal.GetUIMan().GetDialog<DlgHorcrux>();
		if (dialog != null)
		{
			dialog.HorcruxBreakRe(uEGSS2CHorcruxBreak.horcruxId, flag);
		}
		return 0;
	}

	public static int On_GSCmd_Horcrux_Active(UEGSCmd gsCmd)
	{
		UEGSS2CHorcruxActiveRe uEGSS2CHorcruxActiveRe = gsCmd as UEGSS2CHorcruxActiveRe;
		uint oldHorcurxId = 0u;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CHorcruxActiveRe.playerId);
		if (player != null)
		{
			oldHorcurxId = player.HorcruxId;
			if (uEGSS2CHorcruxActiveRe.activeType == 1)
			{
				player.HorcruxId = uEGSS2CHorcruxActiveRe.horcruxId;
			}
			else
			{
				player.HorcruxId = 0u;
			}
		}
		if (uEGSS2CHorcruxActiveRe.playerId == UEGlobal.GetHostPlayerID())
		{
			DlgHorcrux dialog = UEGlobal.GetUIMan().GetDialog<DlgHorcrux>();
			if (dialog != null)
			{
				dialog.ActiveWeaponRe(oldHorcurxId, player.HorcruxId);
			}
		}
		return 0;
	}

	public static void RegistGSCmdHost(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(316, On_GSCmd_Horcrux_Info);
			handler.RegisterCmdHandler(317, On_GSCmd_Horcrux_Unlock_Re);
			handler.RegisterCmdHandler(318, On_GSCmd_Horcrux_Upgrade);
			handler.RegisterCmdHandler(319, On_GSCmd_Horcrux_Break);
			handler.RegisterCmdHandler(320, On_GSCmd_Horcrux_Active);
		}
	}
}
