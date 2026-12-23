public class DlgMinionMain : DlgPanel
{
	public const int TAB_COUNT = 4;

	private DlgPanel[] childs;

	public DlgTabView _gridViewTab;

	public UILabel GoldLabel;

	public DlgButton GoldButton;

	public override void OnPostInit()
	{
		base.OnPostInit();
		childs = new DlgPanel[4];
		string[] array = new string[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("MINION_TAB" + (i + 1));
		}
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
		GoldButton.SetOnClickCallback(MoneyAddOnClick);
		RefreshGold();
	}

	private void MoneyAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	public void OnSelectTab(DlgGridCell item, int index)
	{
		DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
		if (dialog != null && dialog.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.MinionTab))
		{
			if (_gridViewTab != null)
			{
				_gridViewTab.SelectCell(2, false);
			}
			return;
		}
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
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgServantPropertyMain>();
			break;
		case 1:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgMountSecondPage>();
			break;
		case 2:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgWingMain>();
			break;
		case 3:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgHorcruxMain>();
			if (UEGlobal.GetRedPointMan() != null)
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Horcrux, false);
			}
			break;
		}
	}

	protected override void BackButtonOnClick()
	{
		DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
		if (!(dialog != null) || !dialog.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.MinionBack))
		{
			base.BackButtonOnClick();
			CloseOther();
		}
	}

	public void ForceClickBakcButton()
	{
		base.BackButtonOnClick();
		CloseOther();
	}

	protected override void CloseButtonOnClick()
	{
		DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
		if (!(dialog != null) || !dialog.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.MinionClose))
		{
			base.CloseButtonOnClick();
		}
	}

	public void ForceClickCloseButton()
	{
		base.CloseButtonOnClick();
	}

	private void CloseOther()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgMountSecondPage>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantMain>();
		UEGlobal.GetUIMan().CloseDialog<DlgMount>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantInfo>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantPropertyMain>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantCollection>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantExpStone>();
		UEGlobal.GetUIMan().CloseDialog<DlgHorcrux>();
		UEGlobal.GetUIMan().CloseDialog<DlgHorcruxLattice>();
		UEGlobal.GetUIMan().CloseDialog<DlgHorcruxMain>();
		UEGlobal.GetUIMan().CloseDialog<DlgWingMain>();
		UEGlobal.GetUIMan().CloseDialog<DlgWingRefinement>();
		UEGlobal.GetUIMan().CloseDialog<DlgWing>();
		UEGlobal.GetUIMan().CloseDialog<DlgServantEquip>();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result;
		if (int.TryParse(str, out result) && result >= 0 && result < 4 && _gridViewTab != null)
		{
			_gridViewTab.UpdateView(result);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		RefreshGold();
	}

	public void RefreshGold()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (GoldLabel != null && hostTreasure != null)
		{
			GoldLabel.text = hostTreasure.GetMoneyStr();
		}
	}

	public DlgButton GetServantTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(0);
		}
		return null;
	}

	public DlgButton GetMountTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(1);
		}
		return null;
	}

	public DlgButton GetWingTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(2);
		}
		return null;
	}

	public DlgButton GetHorcruxTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(3);
		}
		return null;
	}
}
