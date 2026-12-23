public class DlgEquipForge : DlgPanel
{
	public enum FORGE_CHILD
	{
		COMPOSE = 0,
		DECOMPOSE = 1,
		BAPTIZE = 2,
		INHERIT = 3,
		NUM = 4
	}

	public DlgSimpleTabView _tab;

	private DlgChild[] mChilds;

	public override void OnPostInit()
	{
		base.OnPostInit();
		mChilds = new DlgChild[4];
		if (_tab != null)
		{
			_tab.Init(TabSelect);
			_tab.UpdateView(0);
		}
	}

	private void TabSelect(DlgGridCell cell, int index)
	{
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (i != index && mChilds[i] != null)
			{
				mChilds[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquipCompose>();
			break;
		case 1:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquipDecompose>();
			break;
		case 2:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquipPolish>();
			break;
		case 3:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquipInherit>();
			break;
		}
	}

	public override void Hide()
	{
		base.Hide();
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (mChilds[i] != null)
			{
				mChilds[i].Hide();
			}
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (mChilds[i] != null)
			{
				mChilds[i].Close();
			}
		}
	}

	public void ShowCompose()
	{
		_tab.UpdateView(0);
	}

	public void ShowDecompose(UEIvtrEquip selectEquip = null)
	{
		_tab.UpdateView(1);
		if (1 < mChilds.Length && mChilds[1] != null)
		{
			DlgEquipDecompose dlgEquipDecompose = mChilds[1] as DlgEquipDecompose;
			if (selectEquip != null && dlgEquipDecompose != null)
			{
				dlgEquipDecompose.SelectEquip(selectEquip);
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		switch (int.Parse(str))
		{
		case 0:
			ShowCompose();
			break;
		case 1:
			ShowDecompose();
			break;
		case 2:
			_tab.UpdateView(2);
			break;
		case 3:
			_tab.UpdateView(3);
			break;
		}
	}

	public DlgGridCell GetTabCell(int index)
	{
		if (_tab != null)
		{
			return _tab.GetCell(index);
		}
		return null;
	}
}
