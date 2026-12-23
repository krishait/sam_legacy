public class DlgTaskMain : DlgPanel
{
	public enum TaskTab
	{
		FeederTask = 0,
		DailyTask = 1,
		WeeklyTask = 2,
		FightPower = 3
	}

	public const int TAB_COUNT = 4;

	public DlgTabView _gridViewTab;

	public DlgButton HelpBtn;

	private DlgPanel[] mChildDlgs;

	private int mShowTabIndex;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		string[] array = new string[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("TASK_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[4];
		if (UEGlobal.GetConfig() != null)
		{
			mShowTabIndex = UEGlobal.GetConfig().GetDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGTASKMAIN);
		}
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(mShowTabIndex);
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		mShowTabIndex = index;
		for (int i = 0; i < 4; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			if (UEGlobal.GetRedPointMan() != null)
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.FeederTask, false);
			}
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgFeederTask>();
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgDailyTask>();
			break;
		case 2:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgWeeklyTask>();
			break;
		case 3:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgFightPoint>();
			break;
		}
	}

	public void ClickTab(TaskTab tabIndex)
	{
		_gridViewTab.SelectCell((int)tabIndex);
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 4; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgTaskHelp>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (UEGlobal.GetConfig() != null)
		{
			UEGlobal.GetConfig().SaveDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGTASKMAIN, mShowTabIndex);
		}
	}
}
