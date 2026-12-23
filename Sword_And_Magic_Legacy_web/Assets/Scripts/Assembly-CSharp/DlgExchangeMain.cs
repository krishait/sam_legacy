public class DlgExchangeMain : DlgPanel
{
	public enum ExchangeTab
	{
		EXCHANGE_NORMAL = 0,
		EXCHANGE_RANDOM = 1
	}

	public const int TAB_COUNT = 2;

	public DlgTabView _gridViewTab;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("EXCHANGE_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[2];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
	}

	private void ShowTab(ExchangeTab tab, bool isShow)
	{
		if (_gridViewTab != null)
		{
			DlgGridCell cell = _gridViewTab.GetCell((int)tab);
			if (cell != null)
			{
				cell.Show(isShow);
			}
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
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
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgExchange>();
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgExchangeRandom>();
			break;
		}
	}

	public void ClickTab(ExchangeTab tabIndex)
	{
		if (_gridViewTab != null)
		{
			_gridViewTab.SelectCell((int)tabIndex);
		}
	}

	public DlgGridCell GetCell(ExchangeTab tabIndex)
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell((int)tabIndex);
		}
		return null;
	}

	public override void Close()
	{
		base.Close();
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 2 && _gridViewTab != null)
		{
			_gridViewTab.SelectCell(num);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}
}
