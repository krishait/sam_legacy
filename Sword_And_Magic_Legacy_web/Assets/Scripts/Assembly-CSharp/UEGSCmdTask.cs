public class UEGSCmdTask
{
	public static int On_GSCmd_ACTIVE_TASK_LIST(UEGSCmd gsCmd)
	{
		UEGSS2CTaskList cmd = gsCmd as UEGSS2CTaskList;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			hostTaskMan.OnCmdActiveTaskList(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_TASK_DELIVER_EXP(UEGSCmd gsCmd)
	{
		UEGSS2CTaskDeliverExp uEGSS2CTaskDeliverExp = gsCmd as UEGSS2CTaskDeliverExp;
		return 0;
	}

	public static int On_GSCmd_DELIVER_MONEY(UEGSCmd gsCmd)
	{
		UEGSS2CDeliverMoney uEGSS2CDeliverMoney = gsCmd as UEGSS2CDeliverMoney;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			hostTreasure.MoneyDeal(uEGSS2CDeliverMoney.amount);
			hostTreasure.Money = uEGSS2CDeliverMoney.curMoney;
		}
		if (uEGSS2CDeliverMoney.amount > 0)
		{
			UENetDef.MoneyChangeReason reason = (UENetDef.MoneyChangeReason)uEGSS2CDeliverMoney.reason;
			if (reason == UENetDef.MoneyChangeReason.MONEY_CHANGE_REASON_TASK || reason == UENetDef.MoneyChangeReason.MONEY_CHANGE_REASON_MAIL || reason == UENetDef.MoneyChangeReason.MONEY_CHANGE_REASON_INSTANCE_WIPEOUT || reason == UENetDef.MoneyChangeReason.MONEY_CHANGE_REASON_GIFT_CARD)
			{
				DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
				if (dlgTipMan != null)
				{
					dlgTipMan.ShowMoneyTip(uEGSS2CDeliverMoney.amount);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_TASK_DELIVER_REPUTATION(UEGSCmd gsCmd)
	{
		UEGSS2CTaskDeliverReputation uEGSS2CTaskDeliverReputation = gsCmd as UEGSS2CTaskDeliverReputation;
		return 0;
	}

	public static int On_GSCmd_TASK_VAR_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CTaskVARData cmd = gsCmd as UEGSS2CTaskVARData;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			hostTaskMan.OnCmdVARTaskData(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_WIPEOUT_WEEK_TASK(UEGSCmd gsCmd)
	{
		UEGSS2CWIPEOUTTASKINFO uEGSS2CWIPEOUTTASKINFO = gsCmd as UEGSS2CWIPEOUTTASKINFO;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			hostTaskMan.WipeoutWeekTaskTime = uEGSS2CWIPEOUTTASKINFO.week_wipeout_times;
		}
		DlgWeeklyTask dialog = UEGlobal.GetUIMan().GetDialog<DlgWeeklyTask>();
		if (dialog != null)
		{
			dialog.RefreshData(UETaskUIMan.TASK_DATELY_TYPE.Weekly);
			dialog.RefreshWipeoutInfo();
		}
		return 0;
	}

	public static void RegistGSCmdTask(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(115, On_GSCmd_ACTIVE_TASK_LIST);
			handler.RegisterCmdHandler(117, On_GSCmd_TASK_DELIVER_EXP);
			handler.RegisterCmdHandler(118, On_GSCmd_DELIVER_MONEY);
			handler.RegisterCmdHandler(119, On_GSCmd_TASK_DELIVER_REPUTATION);
			handler.RegisterCmdHandler(116, On_GSCmd_TASK_VAR_DATA);
			handler.RegisterCmdHandler(323, On_GSCmd_WIPEOUT_WEEK_TASK);
		}
	}
}
