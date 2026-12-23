public class DlgFlashSecondTitle : DlgPanel
{
	public enum FlashTab
	{
		FLASH = 0,
		FLASHCOMMONCULTIVATE = 1,
		COUNT = 2
	}

	public DlgTabView GridViewTab;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("FLASH_SECOND_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[2];
		GridViewTab.NotSelectIfIndexSame = true;
		GridViewTab.Init(array, OnSelectTab);
		GridViewTab.UpdateView(0);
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
		UEGlobal.GetUIMan().CloseDialog<DlgServantInfo>();
		switch (index)
		{
		case 0:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgFlash>();
			break;
		case 1:
		{
			DlgCommonCultivate dlgCommonCultivate = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
			if (dlgCommonCultivate != null)
			{
				dlgCommonCultivate.Init(UECommonCultivateDef.CultivateStorageType.FLASH);
			}
			mChildDlgs[index] = dlgCommonCultivate;
			break;
		}
		}
	}

	public DlgGridCell GetFlashTab()
	{
		if (GridViewTab != null)
		{
			return GridViewTab.GetCell(0);
		}
		return null;
	}

	public DlgGridCell GetFlashCommonCultivateTab()
	{
		if (GridViewTab != null)
		{
			return GridViewTab.GetCell(1);
		}
		return null;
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

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 2)
		{
			GridViewTab.UpdateView(num);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}
}
