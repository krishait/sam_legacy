using System.Collections.Generic;

public class DlgSkillMain : DlgPanel
{
	public const int ADVENTURE_LEVEL_DIVIDE = 3;

	public DlgSimpleTabView _gridViewTab;

	public UILabel _moneyLabel;

	private long mPreMoney = -1L;

	public DlgButton _goldButton;

	public DlgButton HelpBtn;

	public UILabel _leagueContributeNum;

	public DlgButton LeagueContributeBtn;

	public DlgButton ChangeBranchBtn;

	public DlgButton ChangeProfessionHelpBtn;

	public override void OnPostInit()
	{
		base.OnPostInit();
		UEGlobal.GetUIMan().OpenDialog<DlgSkillActive>();
		UEGlobal.GetUIMan().HideDialog<DlgSkillPassive>();
		UEGlobal.GetUIMan().HideDialog<DlgChangeProfession>();
		UEGlobal.GetUIMan().HideDialog<DlgSkillPerfusionTab>();
		if (_goldButton != null)
		{
			_goldButton.SetOnClickCallback(OnGoldBtnClick);
		}
		_gridViewTab.Init(OnSelectTab);
		List<DlgGridCell> cellList = _gridViewTab.GetCellList();
		_gridViewTab.SelectCell(0);
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		if (LeagueContributeBtn != null)
		{
			LeagueContributeBtn.SetOnClickCallback(LeagueContributeBtnOnClick);
		}
		if (ChangeBranchBtn != null)
		{
			ChangeBranchBtn.SetOnClickCallback(ChangeBranchBtnOnClick);
		}
		if (ChangeProfessionHelpBtn != null)
		{
			ChangeProfessionHelpBtn.SetOnClickCallback(ChangeProfessionHelpBtnOnClick);
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		switch (index)
		{
		case 0:
			UEGlobal.GetUIMan().HideDialog<DlgSkillPerfusionTab>();
			UEGlobal.GetUIMan().HideDialog<DlgChangeProfession>();
			UEGlobal.GetUIMan().HideDialog<DlgSkillPassive>();
			if (LeagueContributeBtn != null)
			{
				LeagueContributeBtn.Show(false);
			}
			if (_goldButton != null)
			{
				_goldButton.Show(true);
			}
			if (ChangeBranchBtn != null)
			{
				ChangeBranchBtn.Show(UEGlobal.CanChangeBranch());
			}
			if (ChangeProfessionHelpBtn != null)
			{
				ChangeProfessionHelpBtn.Show(false);
			}
			UEGlobal.GetUIMan().OpenDialog<DlgSkillActive>();
			break;
		case 1:
			UEGlobal.GetUIMan().HideDialog<DlgSkillActive>();
			UEGlobal.GetUIMan().HideDialog<DlgSkillPerfusionTab>();
			UEGlobal.GetUIMan().HideDialog<DlgChangeProfession>();
			if (LeagueContributeBtn != null)
			{
				LeagueContributeBtn.Show(true);
			}
			if (_goldButton != null)
			{
				_goldButton.Show(true);
			}
			if (ChangeBranchBtn != null)
			{
				ChangeBranchBtn.Show(false);
			}
			if (ChangeProfessionHelpBtn != null)
			{
				ChangeProfessionHelpBtn.Show(false);
			}
			UEGlobal.GetUIMan().OpenDialog<DlgSkillPassive>();
			break;
		case 2:
			UEGlobal.GetUIMan().HideDialog<DlgSkillActive>();
			UEGlobal.GetUIMan().HideDialog<DlgSkillPassive>();
			UEGlobal.GetUIMan().HideDialog<DlgChangeProfession>();
			if (LeagueContributeBtn != null)
			{
				LeagueContributeBtn.Show(true);
			}
			if (_goldButton != null)
			{
				_goldButton.Show(true);
			}
			if (ChangeBranchBtn != null)
			{
				ChangeBranchBtn.Show(false);
			}
			if (ChangeProfessionHelpBtn != null)
			{
				ChangeProfessionHelpBtn.Show(false);
			}
			UEGlobal.GetUIMan().OpenDialog<DlgSkillPerfusionTab>();
			break;
		case 3:
			UEGlobal.GetUIMan().HideDialog<DlgSkillActive>();
			UEGlobal.GetUIMan().HideDialog<DlgSkillPassive>();
			UEGlobal.GetUIMan().HideDialog<DlgSkillPerfusionTab>();
			if (LeagueContributeBtn != null)
			{
				LeagueContributeBtn.Show(false);
			}
			if (_goldButton != null)
			{
				_goldButton.Show(false);
			}
			if (ChangeBranchBtn != null)
			{
				ChangeBranchBtn.Show(false);
			}
			if (ChangeProfessionHelpBtn != null)
			{
				ChangeProfessionHelpBtn.Show(true);
			}
			UEGlobal.GetUIMan().OpenDialog<DlgChangeProfession>();
			break;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostPlayer == null || hostTreasure == null)
		{
			return;
		}
		if (mPreMoney != hostTreasure.Money)
		{
			mPreMoney = hostTreasure.Money;
			if (_moneyLabel != null)
			{
				_moneyLabel.text = hostTreasure.GetMoneyStr();
			}
		}
		if (_leagueContributeNum != null)
		{
			_leagueContributeNum.text = UEGlobal.GetHostUsingContribute().ToString();
		}
	}

	public DlgGridCell GetActiveSkillTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(0);
		}
		return null;
	}

	public DlgGridCell GetPassiveSkillTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(1);
		}
		return null;
	}

	public DlgGridCell GetBloodSkillTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(2);
		}
		return null;
	}

	public DlgGridCell GetChangeProfTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(3);
		}
		return null;
	}

	public void OnGoldBtnClick()
	{
		Close();
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	public override void OnHide()
	{
		base.OnHide();
		UEGlobal.GetUIMan().HideDialog<DlgSkillActive>();
		UEGlobal.GetUIMan().HideDialog<DlgSkillPassive>();
		UEGlobal.GetUIMan().HideDialog<DlgSkillPerfusionTab>();
		UEGlobal.GetUIMan().HideDialog<DlgChangeProfession>();
	}

	public override void OnClose()
	{
		base.OnClose();
		UEGlobal.GetUIMan().CloseDialog<DlgSkillActive>();
		UEGlobal.GetUIMan().CloseDialog<DlgSkillPassive>();
		UEGlobal.GetUIMan().CloseDialog<DlgSkillPerfusionTab>();
		UEGlobal.GetUIMan().CloseDialog<DlgChangeProfession>();
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgSkillHelp>();
	}

	private void LeagueContributeBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueHelp>();
	}

	private void ChangeBranchBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgSwitchProf>();
	}

	private void ChangeProfessionHelpBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgChangeProfessionHelp>();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (!string.IsNullOrEmpty(str) && !(_gridViewTab == null))
		{
			int result = 0;
			int.TryParse(str, out result);
			_gridViewTab.SelectCell(result);
		}
	}
}
