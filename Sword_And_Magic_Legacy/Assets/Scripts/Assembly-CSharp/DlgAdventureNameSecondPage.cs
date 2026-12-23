public class DlgAdventureNameSecondPage : DlgPanel
{
	public enum ChildPanelEnum
	{
		ADVENTURENAME = 0,
		COMMON_CULTIVATE_ADVENTURENAME = 1,
		COUNT = 2
	}

	public DlgTabView _tabView;

	private DlgPanel[] childs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("ADVENTURE_SECOND_TITLE" + i);
		}
		childs = new DlgPanel[2];
		if (_tabView != null)
		{
			_tabView.Init(array, OnTabCellSelect);
			_tabView.UpdateView(0);
		}
	}

	public void TabSelect(int index)
	{
		if (_tabView != null)
		{
			_tabView.SelectCell(index);
		}
	}

	private void OnTabCellSelect(DlgGridCell item, int index)
	{
		for (int i = 0; i < childs.Length; i++)
		{
			if (index != i && childs[i] != null)
			{
				childs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgAdventureName>();
			break;
		case 1:
		{
			DlgCommonCultivate dlgCommonCultivate = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
			dlgCommonCultivate.Init(UECommonCultivateDef.CultivateStorageType.TITLE);
			childs[index] = dlgCommonCultivate;
			break;
		}
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < childs.Length; i++)
		{
			if (childs[i] != null)
			{
				childs[i].Close();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		childs = null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 2 && _tabView != null)
		{
			_tabView.SelectCell(num);
		}
	}

	public DlgGridCell GetTabCell(ChildPanelEnum type)
	{
		if (_tabView != null)
		{
			return _tabView.GetCell((int)type);
		}
		return null;
	}
}
