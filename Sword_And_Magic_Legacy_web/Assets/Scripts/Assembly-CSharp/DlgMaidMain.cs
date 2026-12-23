public class DlgMaidMain : DlgPanel
{
	public enum ChildPanelEnum
	{
		SERVANT = 0,
		COUNT = 1
	}

	public DlgTabView _gridViewTab;

	public UILabel LabelMoney;

	public DlgButton ButtonMoneyAdd;

	public DlgButton HelpBtn;

	public DlgButton BackBtn;

	private DlgPanel[] _childDlgs;

	private int _curTabIndex { get; set; }

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (ButtonMoneyAdd != null)
		{
			ButtonMoneyAdd.SetOnClickCallback(MoneyAddOnClick);
		}
		string[] array = new string[1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("MAIDMAIN_TAB_" + i);
		}
		_childDlgs = new DlgPanel[1];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		if (BackBtn != null)
		{
			BackBtn.SetOnClickCallback(BackBtnOnClick);
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 1 && _gridViewTab != null)
		{
			_gridViewTab.SelectCell(num);
		}
	}

	private void BackBtnOnClick()
	{
		Close();
	}

	private void MoneyAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (_childDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 1; i++)
		{
			if (i != index && _childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		if (index == 0)
		{
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgMaid>();
		}
	}

	public void ShowChild(ChildPanelEnum childType)
	{
		if (_gridViewTab != null)
		{
			_gridViewTab.SelectCell((int)childType);
		}
	}

	public DlgPanel OpenChild(ChildPanelEnum childType)
	{
		_gridViewTab.SelectCell((int)childType);
		return _childDlgs[(int)childType];
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 1; i++)
		{
			if (_childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
	}

	public DlgGridCell GetTabCell(ChildPanelEnum type)
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell((int)type);
		}
		return null;
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMaidExplain>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_childDlgs = null;
	}
}
