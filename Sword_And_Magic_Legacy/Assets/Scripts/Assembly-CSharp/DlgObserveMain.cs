internal class DlgObserveMain : DlgPanel
{
	public enum ChildPanelEnum
	{
		equip = 0
	}

	public const int TAB_COUNT = 1;

	public DlgTabView _gridViewTab;

	public UILabel _fatigue;

	private DlgPanel[] _childDlgs;

	public long mElsePlayerID;

	private int _curTabIndex { get; set; }

	public override void OnPostInit()
	{
		base.OnPostInit();
		setFatigue();
		mElsePlayerID = UEObserveMan.Get().ObservePlayerId;
		string[] array = new string[1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("EQUIP_TAB" + (i + 1));
		}
		_childDlgs = new DlgPanel[1];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
	}

	public override void OnShow()
	{
		base.OnShow();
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

	protected override void Tick()
	{
		base.Tick();
	}

	public void OnSelectTab(DlgGridCell item, int index)
	{
		if (_childDlgs != null)
		{
			ShowChild((ChildPanelEnum)index);
		}
	}

	private void ShowChild(ChildPanelEnum childType)
	{
		for (int i = 0; i < 1; i++)
		{
			if (i != (int)childType && _childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		if (childType == ChildPanelEnum.equip)
		{
			_childDlgs[(int)childType] = UEGlobal.GetUIMan().OpenDialog<DlgObserve>();
		}
	}

	public DlgPanel OpenChild(ChildPanelEnum childType)
	{
		_gridViewTab.UpdateView((int)childType);
		return _childDlgs[(int)childType];
	}

	public override void OnClose()
	{
		UEObserveMan.Get().Release();
		for (int i = 0; i < 1; i++)
		{
			if (_childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		base.OnClose();
	}

	public void setFatigue()
	{
		_fatigue.text = ((int)UEObserveMan.Get().fatigue/*cast due to constrained. prefix*/).ToString();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_childDlgs = null;
	}
}
