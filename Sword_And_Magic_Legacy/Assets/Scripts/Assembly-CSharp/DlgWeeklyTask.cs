public class DlgWeeklyTask : DlgDatelyTaskBase
{
	public UILabel HomeMoneyLabel;

	public UILabel WipeoutLabel;

	public DlgButton CoinBtn;

	public override void OnInit()
	{
		base.OnInit();
		RefreshData(UETaskUIMan.TASK_DATELY_TYPE.Weekly);
		if (CoinBtn != null)
		{
			CoinBtn.SetOnClickCallback(CoinBtnOnClick);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshData(UETaskUIMan.TASK_DATELY_TYPE.Weekly);
		RefreshWipeoutInfo();
	}

	public void RefreshWipeoutInfo()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (homelandMan != null && hostTaskMan != null)
		{
			if (!homelandMan.IsHostHaveLandMark() || !homelandMan.GetHostHomeInfo().ishavemaid)
			{
				if (WipeoutLabel != null)
				{
					WipeoutLabel.text = UEGlobal.GetString("WIPEOUT_WEEK_TIP_NO_HOME");
				}
			}
			else
			{
				HOME_LIVABLE_LEVEL_CONFIG.livable_info livableInfo = default(HOME_LIVABLE_LEVEL_CONFIG.livable_info);
				int livabilityLv = homelandMan.GetLivabilityLv(ref livableInfo);
				if (WipeoutLabel != null)
				{
					WipeoutLabel.text = string.Format(UEGlobal.GetString("WIPEOUT_WEEK_ITEMS"), livabilityLv, hostTaskMan.WipeoutWeekTaskTime, livableInfo.wipeout_week_task_max_num);
				}
			}
		}
		int num = 0;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			num = hostPackSet.GetItemNum(2523u);
		}
		if (HomeMoneyLabel != null)
		{
			HomeMoneyLabel.text = num.ToString();
		}
	}

	private void CoinBtnOnClick()
	{
		UEGlobal.GetLinkOperateMan().LinkOperate(UELinkOperateMan.LinkID.HomeWelfare);
	}
}
