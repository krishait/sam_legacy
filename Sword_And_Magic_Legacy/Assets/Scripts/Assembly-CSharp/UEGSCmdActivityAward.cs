public class UEGSCmdActivityAward
{
	public static int On_GSCmd_ACTIVITY_AWARD_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CActivityAwardInfo uEGSS2CActivityAwardInfo = gsCmd as UEGSS2CActivityAwardInfo;
		if (UEGlobal.GetWelfareMan() != null && uEGSS2CActivityAwardInfo != null && uEGSS2CActivityAwardInfo.info != null)
		{
			UEWelfareActivity.ServerDataInfo[] array = new UEWelfareActivity.ServerDataInfo[uEGSS2CActivityAwardInfo.info.Length];
			for (int i = 0; i < uEGSS2CActivityAwardInfo.info.Length; i++)
			{
				array[i] = new UEWelfareActivity.ServerDataInfo();
				UEWelfareActivity.ServerDataInfo serverDataInfo = array[i];
				serverDataInfo.tid = uEGSS2CActivityAwardInfo.info[i].tid;
				serverDataInfo.award_qualification = uEGSS2CActivityAwardInfo.info[i].award_qualification;
				serverDataInfo.award_value = uEGSS2CActivityAwardInfo.info[i].award_value;
				serverDataInfo.award_idx = uEGSS2CActivityAwardInfo.info[i].award_idx;
				serverDataInfo.award_mask = uEGSS2CActivityAwardInfo.info[i].award_mask;
				serverDataInfo.last_award_time = uEGSS2CActivityAwardInfo.info[i].last_award_time;
				if (uEGSS2CActivityAwardInfo.number_infos == null || uEGSS2CActivityAwardInfo.number_infos.Length <= 0)
				{
					continue;
				}
				for (int j = 0; j < uEGSS2CActivityAwardInfo.number_infos.Length; j++)
				{
					UEGSS2CActivityAwardInfo.NumberInfo numberInfo = uEGSS2CActivityAwardInfo.number_infos[j];
					if (numberInfo.tid == serverDataInfo.tid && numberInfo.idx_infos != null && numberInfo.idx_infos.Length > 0)
					{
						serverDataInfo.idxInfos = new UEWelfareActivity.ServerDataInfo.IndexInfo[numberInfo.idx_infos.Length];
						for (int k = 0; k < serverDataInfo.idxInfos.Length; k++)
						{
							serverDataInfo.idxInfos[k] = new UEWelfareActivity.ServerDataInfo.IndexInfo();
							serverDataInfo.idxInfos[k].idx = numberInfo.idx_infos[k].index;
							serverDataInfo.idxInfos[k].number = numberInfo.idx_infos[k].number;
						}
						break;
					}
				}
			}
			UEGlobal.GetWelfareMan().OnReceiveServerData(uEGSS2CActivityAwardInfo.all > 0, array, true);
		}
		return 0;
	}

	private static int On_GSCmd_ACCEPT_CHARGE_AWARD_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CAcceptChargeAwardResult uEGSS2CAcceptChargeAwardResult = gsCmd as UEGSS2CAcceptChargeAwardResult;
		if (uEGSS2CAcceptChargeAwardResult != null && uEGSS2CAcceptChargeAwardResult.objs != null)
		{
			for (int i = 0; i < uEGSS2CAcceptChargeAwardResult.objs.Length; i++)
			{
				UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(uEGSS2CAcceptChargeAwardResult.objs[i].tid, 0u, uEGSS2CAcceptChargeAwardResult.objs[i].count);
				if (uEIvtrItem != null)
				{
					UEGlobal.NotifyGetItem(uEIvtrItem, uEGSS2CAcceptChargeAwardResult.objs[i].count);
				}
			}
		}
		return 0;
	}

	private static int On_GSCmd_BUY_BACK_ACTIVITY_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CBuyBackActivityInfo uEGSS2CBuyBackActivityInfo = gsCmd as UEGSS2CBuyBackActivityInfo;
		if (UEGlobal.GetWelfareMan() != null && uEGSS2CBuyBackActivityInfo != null && uEGSS2CBuyBackActivityInfo.infos != null)
		{
			UEWelfareActivityBuyBack buyBackActivity = UEGlobal.GetWelfareMan().GetBuyBackActivity();
			if (buyBackActivity != null)
			{
				buyBackActivity.OnReceiveServerBuyBackActivityData(uEGSS2CBuyBackActivityInfo);
			}
		}
		return 0;
	}

	private static int On_GSCmd_RETURN_HONOR_INOF(UEGSCmd gsCmd)
	{
		UEGSS2CReturnHonorInfo uEGSS2CReturnHonorInfo = gsCmd as UEGSS2CReturnHonorInfo;
		UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
		welfareMan.RefreshReturnHonor(uEGSS2CReturnHonorInfo.HonorInfoLst, uEGSS2CReturnHonorInfo.isRefreshAll);
		DlgWelfareReturnHonor dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfareReturnHonor>();
		if (dialog != null)
		{
			dialog.RefreshHonorInfo();
		}
		return 0;
	}

	private static int On_GSCmd_RETURN_INTEGRAL(UEGSCmd gsCmd)
	{
		UEGSS2CReturnIntegral uEGSS2CReturnIntegral = gsCmd as UEGSS2CReturnIntegral;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			hostTreasure.ReturnIntegral = uEGSS2CReturnIntegral.value;
		}
		DlgWelfareReturnHonor dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfareReturnHonor>();
		if (dialog != null)
		{
			dialog.RefreshHonorInfo();
		}
		return 0;
	}

	private static int On_GSCmd_Return_Status(UEGSCmd gsCmd)
	{
		UEGSS2CReturnStatus uEGSS2CReturnStatus = gsCmd as UEGSS2CReturnStatus;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.is_return_role = uEGSS2CReturnStatus.is_return_role;
			hostPlayer.last_return_time = uEGSS2CReturnStatus.last_return_time;
		}
		return 0;
	}

	public static void RegistGSCmdActivityAward(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(160, On_GSCmd_ACTIVITY_AWARD_INFO);
			handler.RegisterCmdHandler(172, On_GSCmd_ACCEPT_CHARGE_AWARD_RESULT);
			handler.RegisterCmdHandler(295, On_GSCmd_BUY_BACK_ACTIVITY_INFO);
			handler.RegisterCmdHandler(356, On_GSCmd_RETURN_HONOR_INOF);
			handler.RegisterCmdHandler(357, On_GSCmd_RETURN_INTEGRAL);
			handler.RegisterCmdHandler(360, On_GSCmd_Return_Status);
		}
	}
}
