public class UEGSCmdVIP
{
	public static void RegistGSCmdVIP(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(223, On_GSCmd_VIPINFO);
			handler.RegisterCmdHandler(230, On_GSCmd_MIDASINFO);
			handler.RegisterCmdHandler(231, On_GSCmd_GET_MONEY);
		}
	}

	public static int On_GSCmd_VIPINFO(UEGSCmd gsCmd)
	{
		UEGSS2CVIPInfo uEGSS2CVIPInfo = (UEGSS2CVIPInfo)gsCmd;
		UEHostVip vipInfo = UEGlobal.GetVipInfo();
		if (vipInfo != null)
		{
			vipInfo.UpdateInfo(uEGSS2CVIPInfo.viplevel, uEGSS2CVIPInfo.cash_add, uEGSS2CVIPInfo.vip_gift_received);
		}
		DlgVIPGift dialog = UEGlobal.GetUIMan().GetDialog<DlgVIPGift>();
		if (dialog != null)
		{
			dialog.UpDateUI();
		}
		DlgHostPlayer dialog2 = UEGlobal.GetUIMan().GetDialog<DlgHostPlayer>();
		if (dialog2 != null)
		{
			dialog2.UpdateVip();
		}
		return 0;
	}

	public static int On_GSCmd_MIDASINFO(UEGSCmd gsCmd)
	{
		UEGSS2CMidasInfo uEGSS2CMidasInfo = (UEGSS2CMidasInfo)gsCmd;
		DlgMidas dialog = UEGlobal.GetUIMan().GetDialog<DlgMidas>();
		if (dialog != null)
		{
			dialog.SetTimes(uEGSS2CMidasInfo.times_today);
		}
		return 0;
	}

	public static int On_GSCmd_GET_MONEY(UEGSCmd gsCmd)
	{
		UEGSS2CMidasGetMoney uEGSS2CMidasGetMoney = (UEGSS2CMidasGetMoney)gsCmd;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			hostTreasure.MoneyDeal(uEGSS2CMidasGetMoney.get_money);
		}
		DlgMidas dialog = UEGlobal.GetUIMan().GetDialog<DlgMidas>();
		if (dialog != null)
		{
			dialog.SetGetMoney(uEGSS2CMidasGetMoney.use_cash, uEGSS2CMidasGetMoney.use_bindcash, uEGSS2CMidasGetMoney.get_money, uEGSS2CMidasGetMoney.times_today);
		}
		DlgStrengthPoint dialog2 = UEGlobal.GetUIMan().GetDialog<DlgStrengthPoint>();
		if (dialog2 != null)
		{
			dialog2.DisplayMoney();
		}
		return 0;
	}
}
