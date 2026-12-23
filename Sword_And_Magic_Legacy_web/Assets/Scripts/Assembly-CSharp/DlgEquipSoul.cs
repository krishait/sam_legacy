public class DlgEquipSoul : DlgPanel
{
	public enum CHILD_TYPE
	{
		EQUIP_SOUL_INLAY = 0,
		EQUIP_SOUL_REINFORCE = 1,
		EQUIP_SOUL_DECOMPOSE = 2,
		COUNT = 3
	}

	public DlgTabView TabView;

	private int mCurTabIndex = -1;

	private DlgPanel[] mChilds;

	public override void OnPostInit()
	{
		base.OnPostInit();
		mChilds = new DlgPanel[3];
		if (TabView != null)
		{
			TabView.Init(3, TabCellCreate, TabCellSelect);
			TabView.UpdateView(0);
		}
	}

	private void TabCellCreate(DlgGridCell cell, int index)
	{
		DlgTabCell dlgTabCell = cell as DlgTabCell;
		if (dlgTabCell != null)
		{
			dlgTabCell.Init(UEGlobal.GetString("EQUIP_SOUL_TAB_" + index));
		}
	}

	private void TabCellSelect(DlgGridCell cell, int index)
	{
		if (mChilds != null && mChilds.Length > index && (mCurTabIndex != index || !(mChilds[index] != null)))
		{
			if (mCurTabIndex >= 0 && mCurTabIndex < mChilds.Length && mChilds[mCurTabIndex] != null)
			{
				mChilds[mCurTabIndex].Close();
			}
			DlgPanel dlgPanel = null;
			switch ((CHILD_TYPE)index)
			{
			case CHILD_TYPE.EQUIP_SOUL_INLAY:
				dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgEquipSoulInlay>();
				break;
			case CHILD_TYPE.EQUIP_SOUL_DECOMPOSE:
				dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgEquipSoulDecompose>();
				break;
			case CHILD_TYPE.EQUIP_SOUL_REINFORCE:
				dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgEquipSoulReinforce>();
				break;
			}
			mChilds[index] = dlgPanel;
			mCurTabIndex = index;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (mChilds[i] != null)
			{
				mChilds[i].Close();
			}
		}
	}

	public DlgGridCell GetCell(CHILD_TYPE child_type)
	{
		if (TabView != null)
		{
			return TabView.GetCell((int)child_type);
		}
		return null;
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

	public void ShowChild(CHILD_TYPE childType)
	{
		if (TabView != null)
		{
			TabView.SelectCell((int)childType);
		}
	}
}
