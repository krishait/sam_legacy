using System.Collections.Generic;
using UnityEngine;

public class DlgSkillPassive : DlgPanel
{
	public const int SKILL_CELL_COUNT = 12;

	public DlgSimpleGridView _gridViewSkill;

	public UILabel _desc;

	public UILabel _compDesc;

	public UILabel _name;

	public UILabel _lv;

	public DlgButton _upgradeBtn;

	public DlgButton _unlockSkillBtn;

	public UILabel _upgradeCostMoney;

	public UILabel _unlockLevel;

	public string _effectPath;

	public DlgButton _contributeUpgradeBtn;

	public UILabel _contributeNum;

	public GameObject TipFullObj;

	private DlgPassiveSkillCell[] mSkillCells;

	private UEPassiveSkillMan passiveSkillMan;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetHostUser() == null)
		{
			return;
		}
		passiveSkillMan = UEGlobal.GetHostUser().PassiveSkillMan;
		if (passiveSkillMan != null)
		{
			if (_upgradeBtn != null)
			{
				_upgradeBtn.SetOnClickCallback(OnUpgradeBtnClick);
			}
			if (_contributeUpgradeBtn != null)
			{
				_contributeUpgradeBtn.SetOnClickCallback(OnContributeUpgradeBtnClick);
			}
			if (_unlockSkillBtn != null)
			{
				_unlockSkillBtn.SetOnClickCallback(OnUnlockBtnClick);
			}
			mSkillCells = new DlgPassiveSkillCell[12];
			if (_gridViewSkill != null)
			{
				_gridViewSkill.Init(OnInitSkill, OnSelectSkill);
				_gridViewSkill.UpdateView();
			}
		}
	}

	public DlgPassiveSkillCell GetSkillCell(int skillId)
	{
		for (int i = 0; i < mSkillCells.Length; i++)
		{
			if (mSkillCells[i] != null && mSkillCells[i].SkillData != null && mSkillCells[i].SkillData.GetSkillID() == skillId)
			{
				return mSkillCells[i];
			}
		}
		return null;
	}

	public void UpdateShow()
	{
		if (passiveSkillMan == null)
		{
			return;
		}
		if (mSkillCells != null)
		{
			for (int i = 0; i < mSkillCells.Length; i++)
			{
				if (mSkillCells[i] != null)
				{
					mSkillCells[i].Init(passiveSkillMan.GetSkillByIndex(i));
				}
			}
		}
		if (_gridViewSkill != null)
		{
			_gridViewSkill.UpdateView();
		}
	}

	public void OnInitSkill(DlgGridCell cell, int index)
	{
		mSkillCells[index] = cell as DlgPassiveSkillCell;
	}

	private void OnSelectSkill(DlgGridCell cell, int index)
	{
		DlgPassiveSkillCell dlgPassiveSkillCell = cell as DlgPassiveSkillCell;
		if (dlgPassiveSkillCell == null)
		{
			if (_desc != null)
			{
				_desc.text = "Error";
			}
			return;
		}
		UESkillPassive skillData = dlgPassiveSkillCell.SkillData;
		if (skillData == null || skillData.GetSkillID() <= 0 || passiveSkillMan == null)
		{
			return;
		}
		if (_upgradeCostMoney != null && UEGlobal.GetHostTreasure() != null)
		{
			_upgradeCostMoney.text = skillData.GetUpgradeCostMoney().ToString();
			_upgradeCostMoney.color = ((!UEGlobal.GetHostTreasure().CheckMoney(skillData.GetUpgradeCostMoney())) ? Color.red : Color.white);
		}
		if (_contributeNum != null)
		{
			_contributeNum.text = skillData.GetUpgradeCostLeagueContribute().ToString();
			_contributeNum.color = ((skillData.GetUpgradeCostLeagueContribute() > UEGlobal.GetHostUsingContribute()) ? Color.red : Color.white);
		}
		string desc;
		string compDesc;
		string text;
		string attackType;
		string actionName;
		string postion;
		bool useDetail;
		string descDetail;
		skillData.GetDesc(out desc, out compDesc, out text, out attackType, out actionName, out postion, out useDetail, out descDetail);
		if (_desc != null)
		{
			_desc.text = desc;
		}
		if (_compDesc != null)
		{
			_compDesc.text = compDesc;
		}
		if (_name != null)
		{
			_name.text = text;
			UIUtility.AppendDebugID(_name, skillData.GetSkillID());
		}
		if (TipFullObj != null)
		{
			TipFullObj.SetActive(false);
		}
		if (_lv != null)
		{
			_lv.text = UIUtility.GetLevelText(skillData.GetSkillLevel());
		}
		if (skillData.IsInHerentSkills())
		{
			DlgPassiveSkillCell dlgPassiveSkillCell2 = _gridViewSkill.GetSelectedCell() as DlgPassiveSkillCell;
			if (dlgPassiveSkillCell2 != null)
			{
				if (dlgPassiveSkillCell2.SkillData != null)
				{
					TipFullObj.SetActive(true);
				}
				if (_unlockSkillBtn != null)
				{
					_unlockSkillBtn.Show(false);
				}
				if (_upgradeBtn != null)
				{
					_upgradeBtn.Show(false);
				}
				if (_contributeUpgradeBtn != null)
				{
					_contributeUpgradeBtn.Show(false);
				}
				if (_lv != null)
				{
					_lv.text = string.Empty;
				}
			}
			return;
		}
		if (skillData.IsLocked())
		{
			if (_unlockLevel != null)
			{
				if (skillData.GetUnlockLevel() > skillData.GetMaxLevelLimit())
				{
					_unlockLevel.text = string.Format(UEGlobal.GetString("UNLOCK_PASSIVE_SKILL_LIMIT"), skillData.GetUnlockLevel().ToString());
				}
				else
				{
					_unlockLevel.text = UEGlobal.GetString("UNLOCK_PASSIVE_SKILL");
				}
			}
			if (_unlockSkillBtn != null)
			{
				_unlockSkillBtn.Show(true);
			}
			if (_upgradeBtn != null)
			{
				_upgradeBtn.Show(false);
			}
			if (_contributeUpgradeBtn != null)
			{
				_contributeUpgradeBtn.Show(false);
			}
			return;
		}
		DlgPassiveSkillCell dlgPassiveSkillCell3 = _gridViewSkill.GetSelectedCell() as DlgPassiveSkillCell;
		if (dlgPassiveSkillCell3 != null)
		{
			if (dlgPassiveSkillCell3.SkillData != null && dlgPassiveSkillCell3.SkillData.GetUpgradeCostMoney() == 0)
			{
				TipFullObj.SetActive(true);
			}
			if (_unlockSkillBtn != null)
			{
				_unlockSkillBtn.Show(false);
			}
			if (_upgradeBtn != null)
			{
				_upgradeBtn.Show(true);
			}
			if (_contributeUpgradeBtn != null)
			{
				_contributeUpgradeBtn.Show(true);
			}
		}
	}

	private void OnUpgradeBtnClick()
	{
		if (passiveSkillMan == null)
		{
			return;
		}
		DlgPassiveSkillCell dlgPassiveSkillCell = _gridViewSkill.GetSelectedCell() as DlgPassiveSkillCell;
		if (!(dlgPassiveSkillCell != null))
		{
			return;
		}
		UESkillPassive skillData = dlgPassiveSkillCell.SkillData;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null && skillData != null && !skillData.IsInHerentSkills() && hostTreasure.CheckMoney(skillData.GetUpgradeCostMoney(), true))
		{
			if (skillData.GetSkillLevel() >= UEGlobal.GetHostPlayer().Level)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKILL_ACHIVE_MAX_LIMIT"));
			}
			else if (skillData.GetMaxLevelLimit() <= skillData.GetSkillLevel())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("RELEATED_SKILL_LIMIT"), DlgTipMan.MessageType.SUCCES);
			}
			else
			{
				UEC2SCmd.CmdLearnSkill(skillData.GetSkillID(), false, false);
			}
		}
	}

	private void OnContributeUpgradeBtnClick()
	{
		DlgPassiveSkillCell dlgPassiveSkillCell = _gridViewSkill.GetSelectedCell() as DlgPassiveSkillCell;
		if (!(dlgPassiveSkillCell != null) || dlgPassiveSkillCell.SkillData == null)
		{
			return;
		}
		UESkillPassive skillData = dlgPassiveSkillCell.SkillData;
		if (skillData != null && !skillData.IsInHerentSkills())
		{
			if (UEGlobal.GetHostUsingContribute() < dlgPassiveSkillCell.SkillData.GetUpgradeCostLeagueContribute())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_CONTRIBUTE_NOT_ENOUGH"));
			}
			else if (skillData.GetSkillLevel() >= UEGlobal.GetHostPlayer().Level)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKILL_ACHIVE_MAX_LIMIT"));
			}
			else if (skillData.GetMaxLevelLimit() <= skillData.GetSkillLevel())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("RELEATED_SKILL_LIMIT"), DlgTipMan.MessageType.SUCCES);
			}
			else
			{
				UEC2SCmd.CmdLearnSkill(skillData.GetSkillID(), false, true);
			}
		}
	}

	private void OnUnlockBtnClick()
	{
		DlgPassiveSkillCell dlgPassiveSkillCell = _gridViewSkill.GetSelectedCell() as DlgPassiveSkillCell;
		if (dlgPassiveSkillCell != null && dlgPassiveSkillCell.SkillData != null && !dlgPassiveSkillCell.SkillData.IsInHerentSkills())
		{
			if (dlgPassiveSkillCell.SkillData.GetNeedPreSkillLevel() > dlgPassiveSkillCell.SkillData.GetPreSkillLevel())
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("NOT_ENOUGH_PREMISE_LEVEL"), dlgPassiveSkillCell.SkillData.GetNeedPreSkillLevel()), DlgTipMan.MessageType.SUCCES);
			}
			else
			{
				UEC2SCmd.CmdLearnSkill(dlgPassiveSkillCell.SkillData.GetSkillID(), true, false);
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		List<DlgGridCell> cellList = _gridViewSkill.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			mSkillCells[i] = cellList[i] as DlgPassiveSkillCell;
		}
		UpdateShow();
		if (_gridViewSkill != null)
		{
			_gridViewSkill.SelectCell(0);
		}
	}

	public void PlayUpgradeEffect(int skillID)
	{
		DlgPassiveSkillCell skillCell = GetSkillCell(skillID);
		if (skillCell != null)
		{
			Transform transform = skillCell.transform.Find("EffectNode");
			if (transform != null && !string.IsNullOrEmpty(_effectPath))
			{
				UEGlobal.AddUIEffect(_effectPath, transform);
			}
		}
	}

	public void playUnlockSound()
	{
		UEUITools.PlayTween(base.gameObject, 3);
	}

	public void playLevelUpSound()
	{
		UEUITools.PlayTween(base.gameObject, 4);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSkillCells = null;
	}
}
