public class DlgAdventureMain : DlgPanel
{
	public enum TabType
	{
		ADVENTURE = 0,
		ACHIEVEMENT = 1,
		COUNT = 2
	}

	public DlgSimpleTabView _tabView;

	public UILabel _achievementPoint;

	private DlgPanel[] _childDlgs;

	private int mShowTabIndex;

	public override void OnPostInit()
	{
		base.OnPostInit();
		_childDlgs = new DlgPanel[2];
		if (UEGlobal.GetConfig() != null)
		{
			mShowTabIndex = UEGlobal.GetConfig().GetDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGADVENTUREMAIN);
		}
		_tabView.Init(SelectCellBack);
		_tabView.UpdateView(mShowTabIndex);
		RefreshAchievementPoint();
	}

	private void SelectCellBack(DlgGridCell cell, int index)
	{
		for (int i = 0; i < 2; i++)
		{
			if (_childDlgs[i] != null && i != index)
			{
				_childDlgs[i].Hide();
			}
		}
		switch (index)
		{
		case 0:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgAdventureLevel>();
			break;
		case 1:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgAdventureAchieve>();
			break;
		}
		mShowTabIndex = index;
	}

	public override void OnClose()
	{
		for (int i = 0; i < 2; i++)
		{
			if (_childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		base.OnClose();
		if (UEGlobal.GetConfig() != null)
		{
			UEGlobal.GetConfig().SaveDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGADVENTUREMAIN, mShowTabIndex);
		}
	}

	public void RefreshAchievementPoint()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			_achievementPoint.text = hostPlayer.Achievement.ToString();
		}
		else
		{
			_achievementPoint.text = string.Empty;
		}
	}

	public void OpenSubPanel(TabType tabType)
	{
		_tabView.UpdateView((int)tabType);
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result))
		{
			OpenSubPanel((TabType)result);
		}
	}

	public DlgGridCell GetTab(TabType tab)
	{
		if (_tabView != null)
		{
			return _tabView.GetCell((int)tab);
		}
		return null;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_childDlgs = null;
	}
}
