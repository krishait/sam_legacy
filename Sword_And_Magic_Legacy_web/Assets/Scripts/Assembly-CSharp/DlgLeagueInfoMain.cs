public class DlgLeagueInfoMain : DlgPanel
{
	public const int TAB_COUNT = 2;

	public DlgTabView _gridViewTab;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("LEAGUE_INFO_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[2];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
	}

	public void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgLeagueWelfare>();
		switch (index)
		{
		case 0:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeague>();
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueSkill>();
			break;
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 2; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgLeagueWelfare>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}

	public DlgButton GetSkillTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(1);
		}
		return null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && _gridViewTab != null)
		{
			_gridViewTab.SelectCell(result);
		}
	}
}
