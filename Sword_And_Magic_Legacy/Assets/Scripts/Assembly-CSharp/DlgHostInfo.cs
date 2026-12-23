using UnityEngine;

public class DlgHostInfo : DlgPanel
{
	public UISprite _icon;

	public UILabel _nameLabel;

	public UILabel _professionLabel;

	public UISprite _prpfessionSp;

	public UILabel _powerLabel;

	public UILabel _vipLabel;

	public UILabel _hpLabel;

	public UILabel _dmgLabel;

	public UILabel _defLabel;

	public UILabel _attackLabel;

	public UILabel _armerLabel;

	public UILabel _luckDmgLabel;

	public UILabel _critRateLabel;

	public UILabel _impairLabel;

	public UILabel _critDmgLabel;

	public UILabel _impairCritDmgLabel;

	public UILabel CoolTimeLabel;

	public UISprite CoolTimeFlag;

	public UILabel PKValueLabel;

	public UILabel PKLevelLabel;

	public UILabel PKDetailLabel;

	public GameObject _peaceMode;

	public GameObject _killMode;

	public DlgButton _peaceChangeBtn;

	public DlgButton _killChangeBtn;

	public DlgButton _detailBtn;

	public DlgButton _adventureBtn;

	public DlgButton PKValueReduceBtn;

	public DlgButton FatigueReduceBtn;

	public DlgButton ChangeNameBtn;

	public DlgButton _fightPowerUpBtn;

	public DlgButton VipBtn;

	public UISprite VipInfoIco;

	public GameObject[] FatigueLevel;

	public UILabel[] FatigueValue;

	public DlgGridView _adventureStarGrid;

	public string grayStar;

	public string whiteStar;

	public string goldStar;

	public UILabel FlowerNum;

	public DlgButton FlowerBtn;

	public GameObject FlowerTipObj;

	public UILabel MilitaryLevelDesc;

	public DlgButton MilitaryBtn;

	public UISprite MilitarySprite;

	private int mCoolTime = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (_peaceChangeBtn != null)
		{
			_peaceChangeBtn.SetOnClickCallback(OnPeaceChange);
		}
		if (_killChangeBtn != null)
		{
			_killChangeBtn.SetOnClickCallback(OnKillChange);
		}
		if (_detailBtn != null)
		{
			_detailBtn.SetOnClickCallback(OnDetailClick);
		}
		if (_adventureBtn != null)
		{
			_adventureBtn.SetOnClickCallback(OnAdventureClick);
		}
		if (PKValueReduceBtn != null)
		{
			PKValueReduceBtn.SetOnClickCallback(OnPKValueReduceClick);
		}
		if (FatigueReduceBtn != null)
		{
			FatigueReduceBtn.SetOnClickCallback(OnFatigueReduceClick);
		}
		if (ChangeNameBtn != null)
		{
			ChangeNameBtn.SetOnClickCallback(OnChangeNameClick);
		}
		if (_fightPowerUpBtn != null)
		{
			_fightPowerUpBtn.SetOnClickCallback(FightPowerUpBtnClick);
		}
		if (VipBtn != null)
		{
			VipBtn.SetOnClickCallback(VipBtnClick);
		}
		if (FlowerBtn != null)
		{
			FlowerBtn.SetOnPressDownCallback(FlowerBtnOnPressDown);
			FlowerBtn.SetOnPressUpCallback(FlowerBtnOnPressUp);
			ShowFlowerTip(false);
		}
		if (MilitaryBtn != null)
		{
			MilitaryBtn.SetOnClickCallback(OnClickMilitaryBtn);
		}
	}

	private void FlowerBtnOnPressDown()
	{
		ShowFlowerTip(true);
	}

	private void FlowerBtnOnPressUp()
	{
		ShowFlowerTip(false);
	}

	private void OnClickMilitaryBtn()
	{
		DlgHostMedalPropPreview dlgHostMedalPropPreview = UEGlobal.GetUIMan().OpenDialog<DlgHostMedalPropPreview>();
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null && dlgHostMedalPropPreview != null)
		{
			dlgHostMedalPropPreview.ShowProp(militaryTitleMan.GetHostMedalProps());
		}
	}

	private void ShowFlowerTip(bool isShow)
	{
		if (FlowerTipObj != null)
		{
			FlowerTipObj.SetActive(isShow);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (hostPlayer == null || hostPlayer.ExtProp == null || militaryTitleMan == null)
		{
			return;
		}
		if (_icon != null)
		{
			UEUITools.SetSpriteName(_icon, UEPlayerUtil.GetHeadIcon(hostPlayer.Profession, hostPlayer.Gender));
		}
		if (_nameLabel != null)
		{
			_nameLabel.text = hostPlayer.Name;
		}
		if (_professionLabel != null)
		{
			_professionLabel.text = UEPlayerUtil.GetProfessionName(hostPlayer.Profession);
		}
		if (_prpfessionSp != null)
		{
			UEUITools.SetSpriteName(_prpfessionSp, UEPlayerUtil.GetProfIcon(hostPlayer.Profession));
		}
		if (_powerLabel != null)
		{
			_powerLabel.text = hostPlayer.FightPower.ToString();
		}
		if ((bool)_vipLabel)
		{
			int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
			_vipLabel.text = UIUtility.FormatVipText(num.ToString());
		}
		if (_hpLabel != null)
		{
			_hpLabel.text = hostPlayer.MaxHP.ToString();
		}
		if (_dmgLabel != null)
		{
			_dmgLabel.text = hostPlayer.ExtProp.dmgHigh.ToString();
		}
		if (_defLabel != null)
		{
			_defLabel.text = hostPlayer.ExtProp.def.ToString();
		}
		if (_attackLabel != null)
		{
			_attackLabel.text = hostPlayer.ExtProp.attack.ToString();
		}
		if (_armerLabel != null)
		{
			_armerLabel.text = hostPlayer.ExtProp.armor.ToString();
		}
		if (_luckDmgLabel != null)
		{
			_luckDmgLabel.text = hostPlayer.ExtProp.luckDmgRate.ToString();
		}
		if (_critRateLabel != null)
		{
			_critRateLabel.text = hostPlayer.ExtProp.critRate.ToString();
		}
		if (_impairLabel != null)
		{
			_impairLabel.text = hostPlayer.ExtProp.impairCritRate.ToString();
		}
		if (_critDmgLabel != null)
		{
			_critDmgLabel.text = hostPlayer.ExtProp.critDmgRatio * 100f + "%";
		}
		if (_impairCritDmgLabel != null)
		{
			_impairCritDmgLabel.text = hostPlayer.ExtProp.impairCritDmgRatio * 100f + "%";
		}
		RefreshPVPModel();
		ShowFatigueInfo(UEPlayerUtil.GetFatigueLevel(hostPlayer.Fatigue), hostPlayer.Fatigue);
		if (_adventureStarGrid != null)
		{
			int[] adventureLVFinishedStates = UEGlobal.GetAdventureLVFinishedStates();
			int num2 = 0;
			for (int i = 0; i < adventureLVFinishedStates.Length; i++)
			{
				num2 += adventureLVFinishedStates[i];
			}
			_adventureStarGrid.Init(num2, CreateAdventureStars);
			_adventureStarGrid.UpdateView();
		}
		if (FlowerNum != null)
		{
			FlowerNum.text = hostPlayer.Flowers.ToString();
		}
		if (VipBtn != null)
		{
			if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_VIP))
			{
				VipBtn.Show();
			}
			else
			{
				VipBtn.Hide();
			}
		}
		if (VipInfoIco != null)
		{
			VipInfoIco.gameObject.SetActive(UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_VIP));
		}
		if (MilitarySprite != null)
		{
			UEUITools.SetSpriteName(MilitarySprite, militaryTitleMan.GetIconName(hostPlayer.MilitaryTitleBigLevel, hostPlayer.MilitaryTitleSmallLevel));
		}
		if (MilitaryLevelDesc != null)
		{
			MilitaryLevelDesc.text = militaryTitleMan.GetStageLevelDesc(hostPlayer.MilitaryTitleBigLevel, hostPlayer.MilitaryTitleSmallLevel);
		}
	}

	private void CreateAdventureStars(DlgGridCell cell, int index)
	{
		UISprite componentInChildren = cell.GetComponentInChildren<UISprite>();
		if (componentInChildren == null)
		{
			return;
		}
		int[] adventureLVFinishedStates = UEGlobal.GetAdventureLVFinishedStates();
		if (adventureLVFinishedStates.Length >= 3)
		{
			if (index < adventureLVFinishedStates[0])
			{
				UEUITools.SetSpriteName(componentInChildren, goldStar);
			}
			else if (index < adventureLVFinishedStates[0] + adventureLVFinishedStates[1])
			{
				UEUITools.SetSpriteName(componentInChildren, whiteStar);
			}
			else
			{
				UEUITools.SetSpriteName(componentInChildren, grayStar);
			}
		}
	}

	public void RefreshPVPModel()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			sbyte curPKMask = hostPlayer.GetCurPKMask();
			if (curPKMask == UENetDef.PVP_ATTACK_MODEL.PVPMODEL_JUSTICE)
			{
				_peaceMode.SetActive(true);
				_killMode.SetActive(false);
			}
			else if (curPKMask == UENetDef.PVP_ATTACK_MODEL.PVPMODEL_CONSORTIA)
			{
				_peaceMode.SetActive(false);
				_killMode.SetActive(true);
			}
		}
	}

	public void ShowFatigueInfo(int level, int fatigue)
	{
		if (FatigueLevel == null || FatigueValue == null)
		{
			return;
		}
		for (int i = 0; i <= 2; i++)
		{
			GameObject gameObject = ((i >= FatigueLevel.Length) ? null : FatigueLevel[i]);
			if (gameObject != null)
			{
				gameObject.SetActive(i == level);
			}
		}
		UILabel uILabel = ((level >= FatigueValue.Length) ? null : FatigueValue[level]);
		if (uILabel != null)
		{
			uILabel.text = fatigue.ToString();
		}
	}

	private void FightPowerUpBtnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			DlgFightPointTip dlgFightPointTip = UEGlobal.GetUIMan().OpenDialog<DlgFightPointTip>();
		}
	}

	private void VipBtnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
		if (dlgChargeMain != null)
		{
			dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.VIP);
		}
	}

	private void OnPeaceChange()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Level < 30)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOST_CHANGE_PVPMODEL_ENOUGH_LV"), 30.ToString()));
		}
		else
		{
			UEC2SCmd.CmdSetPvPModel(UENetDef.PVP_ATTACK_MODEL.PVPMODEL_CONSORTIA);
		}
	}

	private void OnKillChange()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Level < 30)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOST_CHANGE_PVPMODEL_ENOUGH_LV"), 30.ToString()));
			return;
		}
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(9);
			if (coolTime != null && coolTime.CurTime > 0)
			{
				int second = coolTime.CurTime / 1000;
				string arg = UIUtility.TimeToString(second);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("PK_MODEL_CD"), arg));
				return;
			}
		}
		UEC2SCmd.CmdSetPvPModel(UENetDef.PVP_ATTACK_MODEL.PVPMODEL_JUSTICE);
	}

	private void OnDetailClick()
	{
		DlgPlayerProp dlgPlayerProp = UEGlobal.GetUIMan().OpenDialog<DlgPlayerProp>();
		if (dlgPlayerProp != null)
		{
			dlgPlayerProp.SetDisplayMode(DlgPlayerProp.PropDisplayMode.Host);
		}
	}

	private void OnChangeNameClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgChangeName>();
		}
	}

	private void OnAdventureClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		UEGlobal.GetUIMan().CloseDialog<DlgHostMain>();
		UEGlobal.GetUIMan().CloseDialog<DlgHostInfo>();
		DlgAdventureMain dlgAdventureMain = UEGlobal.GetUIMan().OpenDialog<DlgAdventureMain>();
		if (dlgAdventureMain != null && dlgAdventureMain.IsShow())
		{
			dlgAdventureMain.OpenSubPanel(DlgAdventureMain.TabType.ADVENTURE);
		}
	}

	private void OnPKValueReduceClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.PKValue > 0)
		{
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null)
			{
				long unbindcost = 0L;
				if (hostTreasure.CheckCash(specialIDConfig.cost_per_pk_point * hostPlayer.PKValue, ref unbindcost, false, true))
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("PK_VALUE_CLEAR_NEED_CASH"), hostPlayer.PKValue, specialIDConfig.cost_per_pk_point * hostPlayer.PKValue), string.Empty, CallbackClear);
				}
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("PK_VALUE_NO"));
		}
	}

	public void CallbackClear(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.CmdClearPKValue();
		}
	}

	private void OnFatigueReduceClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		UEGlobal.GetUIMan().CloseDialog<DlgHostMain>();
		UEGlobal.GetUIMan().CloseDialog<DlgHostInfo>();
		UEGlobal.GetUIMan().OpenDialog<DlgFatigueClear>();
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (PKValueLabel != null)
		{
			PKValueLabel.text = hostPlayer.PKValue.ToString();
		}
		if (PKDetailLabel != null)
		{
			if (hostPlayer.PKValue > 0)
			{
				PKDetailLabel.text = UEGlobal.GetString("PK_VALUE_HAVE");
			}
			else
			{
				PKDetailLabel.text = UEGlobal.GetString("PK_VALUE_NOT_HAVE");
			}
		}
		if (!_killMode.activeInHierarchy)
		{
			return;
		}
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan == null)
		{
			return;
		}
		bool flag = false;
		UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(9);
		if (coolTime != null && coolTime.CurTime == 0)
		{
			flag = true;
		}
		if (CoolTimeFlag != null && CoolTimeFlag.gameObject.activeSelf != flag)
		{
			CoolTimeFlag.gameObject.SetActive(flag);
		}
		if (CoolTimeLabel.gameObject.activeSelf == flag)
		{
			CoolTimeLabel.gameObject.SetActive(!flag);
		}
		if (!flag && CoolTimeLabel != null)
		{
			int num = coolTime.CurTime / 1000;
			if (mCoolTime != num)
			{
				mCoolTime = num;
				CoolTimeLabel.text = UIUtility.TimeToString(mCoolTime);
			}
		}
	}

	public void RefreshPkValue()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && PKValueLabel != null)
		{
			PKValueLabel.text = hostPlayer.PKValue.ToString();
		}
	}
}
