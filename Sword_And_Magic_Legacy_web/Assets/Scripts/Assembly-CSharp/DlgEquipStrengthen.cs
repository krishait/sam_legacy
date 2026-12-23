public class DlgEquipStrengthen : DlgPanel
{
	public enum ChildPanelEnum
	{
		reinfore = 0,
		upgrade = 1,
		recast = 2,
		Advance = 3,
		count = 4
	}

	public DlgSimpleTabView TabView;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		mChildDlgs = new DlgPanel[4];
		if (TabView != null)
		{
			TabView.Init(TabCellCreate, TabCellSelect);
			TabView.UpdateView(0);
		}
	}

	private void TabCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			switch ((ChildPanelEnum)index)
			{
			case ChildPanelEnum.reinfore:
				cellComponent.text = UEGlobal.GetString("REINFORCE_TAB1");
				break;
			case ChildPanelEnum.upgrade:
				cellComponent.text = UEGlobal.GetString("REINFORCE_TAB2");
				break;
			case ChildPanelEnum.recast:
				cellComponent.text = UEGlobal.GetString("REINFORCE_TAB3");
				break;
			case ChildPanelEnum.Advance:
				cellComponent.text = UEGlobal.GetString("REINFORCE_TAB4");
				break;
			}
		}
	}

	private void TabCellSelect(DlgGridCell cell, int index)
	{
		ShowChild((ChildPanelEnum)index);
	}

	private void ShowChild(ChildPanelEnum type)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < mChildDlgs.Length; i++)
		{
			if (i != (int)type && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
			if (i == (int)type && mChildDlgs[i] == null)
			{
				switch (type)
				{
				case ChildPanelEnum.reinfore:
					mChildDlgs[i] = UEGlobal.GetUIMan().OpenDialog<DlgEquipReinforce>();
					break;
				case ChildPanelEnum.upgrade:
					mChildDlgs[i] = UEGlobal.GetUIMan().OpenDialog<DlgEquipUpgrade>();
					break;
				case ChildPanelEnum.recast:
					mChildDlgs[i] = UEGlobal.GetUIMan().OpenDialog<DlgEquipRecast>();
					break;
				case ChildPanelEnum.Advance:
					mChildDlgs[i] = UEGlobal.GetUIMan().OpenDialog<DlgEquipAdvance>();
					break;
				}
			}
		}
	}

	public override void Close()
	{
		if (mChildDlgs != null)
		{
			for (int i = 0; i < mChildDlgs.Length; i++)
			{
				if (mChildDlgs[i] != null)
				{
					mChildDlgs[i].Close();
				}
			}
		}
		base.Close();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && TabView != null)
		{
			TabView.SelectCell(result);
		}
	}
}
