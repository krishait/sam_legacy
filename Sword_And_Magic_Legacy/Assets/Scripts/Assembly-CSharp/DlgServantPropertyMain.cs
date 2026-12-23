public class DlgServantPropertyMain : DlgPanel
{
	public enum ServantTab
	{
		MAIN = 0,
		COLLECT = 1,
		EQUIP = 2,
		SHAPE = 3
	}

	public const int TAB_COUNT = 4;

	public DlgTabView _gridViewTab;

	public DlgButton HelpBtn;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnOnClick);
		}
		string[] array = new string[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("SERVANT_PROPERTY_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[4];
		_gridViewTab.NotSelectIfIndexSame = true;
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView();
		if (UEServantUitl.CheckCanActiveServant() || UEServantUitl.CheckCanUpgradeServant())
		{
			ShowCollect();
		}
		else
		{
			ShowMain();
		}
	}

	private void HelpBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgServantHelp>();
	}

	public void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgServantSkillInfo>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantInfo>();
		switch (index)
		{
		case 0:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgServantMain>();
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgServantCollection>();
			break;
		case 2:
		{
			UEHostServant hostServant = UEGlobal.GetHostServant();
			if (hostServant != null)
			{
				int curSummonNum = hostServant.GetCurSummonNum();
				if (curSummonNum <= 0)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("NO_SUMMON_SERVANT"));
				}
				else
				{
					mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgServantEquip>();
				}
			}
			break;
		}
		case 3:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgServantShape>();
			break;
		}
	}

	public void ShowMain()
	{
		_gridViewTab.SelectCell(0);
	}

	public void ShowEquip()
	{
		_gridViewTab.SelectCell(2);
	}

	public void ShowShape()
	{
		_gridViewTab.SelectCell(3);
	}

	public void ShowCollect()
	{
		_gridViewTab.SelectCell(1);
	}

	public DlgButton GetCollectTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(1);
		}
		return null;
	}

	public DlgButton GetShapeTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(3);
		}
		return null;
	}

	public DlgButton GetEquipTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(2);
		}
		return null;
	}

	public DlgButton GetFirstTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(0);
		}
		return null;
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 4; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgServantSkillInfo>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantInfo>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantExpStone>();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 4)
		{
			_gridViewTab.UpdateView(num);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}
}
