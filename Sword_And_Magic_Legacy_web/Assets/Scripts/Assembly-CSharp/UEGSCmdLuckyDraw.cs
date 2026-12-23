public class UEGSCmdLuckyDraw
{
	private static int On_GSCmd_LuckyDrawData(UEGSCmd gsCmd)
	{
		UEGSS2CLuckyDrawData uEGSS2CLuckyDrawData = gsCmd as UEGSS2CLuckyDrawData;
		if (uEGSS2CLuckyDrawData == null || UEGlobal.GetLottery() == null)
		{
			return 0;
		}
		UELottery lottery = UEGlobal.GetLottery();
		if (lottery != null)
		{
			for (int i = 0; i < uEGSS2CLuckyDrawData.freeDatas.Length; i++)
			{
				UELottery.LotteryFreeInfo freeInfo = lottery.GetFreeInfo((UELottery.FUND_TYPE)i);
				if (freeInfo != null)
				{
					freeInfo.CoolTime = uEGSS2CLuckyDrawData.freeDatas[i].next_free_draw_timestamp;
					freeInfo.LeftFreeNum = uEGSS2CLuckyDrawData.freeDatas[i].free_draw_times;
				}
			}
		}
		DlgLottery dialog = UEGlobal.GetUIMan().GetDialog<DlgLottery>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		return 0;
	}

	private static int On_GSCmd_LuckyDrawResult(UEGSCmd gsCmd)
	{
		UEGSS2CLuckyDrawResult uEGSS2CLuckyDrawResult = gsCmd as UEGSS2CLuckyDrawResult;
		if (uEGSS2CLuckyDrawResult == null || UEGlobal.GetLottery() == null)
		{
			return 0;
		}
		UEGlobal.GetLottery().On_GSCmd_LuckyDrawResult(uEGSS2CLuckyDrawResult);
		return 0;
	}

	public static void RegisterPrtclLuckyDraw(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(146, On_GSCmd_LuckyDrawResult);
			handler.RegisterCmdHandler(145, On_GSCmd_LuckyDrawData);
		}
	}
}
