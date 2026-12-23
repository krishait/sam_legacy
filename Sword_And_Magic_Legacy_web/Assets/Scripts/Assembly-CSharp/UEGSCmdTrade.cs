public class UEGSCmdTrade
{
	public static int On_GSCmd_PICKUP_MONEY(UEGSCmd gsCmd)
	{
		UEGSS2CPickupMoney uEGSS2CPickupMoney = gsCmd as UEGSS2CPickupMoney;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			hostTreasure.MoneyDeal(uEGSS2CPickupMoney.amount);
		}
		return 0;
	}

	public static int On_GSCmd_SPEND_MONEY(UEGSCmd gsCmd)
	{
		UEGSS2CSpendMoney uEGSS2CSpendMoney = gsCmd as UEGSS2CSpendMoney;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			hostTreasure.MoneyDeal(-uEGSS2CSpendMoney.cost);
		}
		string msg = "Spend Money: " + uEGSS2CSpendMoney.cost;
		UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.LOCAL, -1L, null, 0, 0, null, -1L);
		return 0;
	}

	public static void RegistGSCmdTrade(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(78, On_GSCmd_PICKUP_MONEY);
			handler.RegisterCmdHandler(84, On_GSCmd_SPEND_MONEY);
		}
	}
}
