public class DlgSkinMain : DlgPanel
{
	public const int TAB_COUNT = 2;

	public DlgTabView _gridViewTab;

	public DlgButton HelpBtn;

	private DlgPanel[] mChildDlgs;

	private int mCurTabIndex;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("SKIN_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[2];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
	}

	public void FocusFlashTab()
	{
		_gridViewTab.SelectCell(1);
	}

	public DlgGridCell GetSkinTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(0);
		}
		return null;
	}

	public DlgGridCell GetFlashTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(1);
		}
		return null;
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
		switch (index)
		{
		case 0:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgSkinSecondTitle>();
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgFlashSecondTitle>();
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
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgSkinHelp>();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (_gridViewTab != null)
		{
			int defaultSelectedIndex = int.Parse(str);
			_gridViewTab.UpdateView(defaultSelectedIndex);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}
}
