using System.Collections.Generic;
using UnityEngine;

public class DlgLeagueSkill : DlgPanel
{
	public DlgSimpleGridView SkillView;

	public UILabel _desc;

	public UILabel _compDesc;

	public UILabel _name;

	public UILabel _lv;

	public UILabel _validLv;

	public GameObject _validLvObj;

	public GameObject _unlockObj;

	public GameObject _lockObj;

	public GameObject TipFullObj;

	public GameObject _upgradeObj;

	public GameObject _breakObj;

	public UILabel _breakCostLeagueRepu;

	public UILabel _breakCostItemNum;

	public DlgInventoryItem _breakCostItem;

	public DlgButton _breakCostItemButton;

	public DlgButton BreakBtn;

	public UILabel _upgradeCostLeagueRepu;

	public DlgButton UpgradeBtn;

	public UILabel _lockLabel;

	public string _effectPath;

	public int BreakTweenID = 3;

	public int UpgradeTweenID = 4;

	public DlgButton GetLeagueWelfareBtn;

	private DlgLeagueSkillCell[] mSkillCells;

	public override void OnInit()
	{
		base.OnInit();
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(OnUpgradeOrBreakBtnClick);
		}
		if (BreakBtn != null)
		{
			BreakBtn.SetOnClickCallback(OnUpgradeOrBreakBtnClick);
		}
		if (GetLeagueWelfareBtn != null)
		{
			GetLeagueWelfareBtn.SetOnClickCallback(GetLeagueWelfareBtnOnClick);
		}
		if (UEGlobal.GetSkillLeagueMan() == null || !(SkillView != null))
		{
			return;
		}
		SkillView.Init(OnInitSkill, OnSelectSkill);
		SkillView.UpdateView();
		List<DlgGridCell> cellList = SkillView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		mSkillCells = new DlgLeagueSkillCell[cellList.Count];
		for (int i = 0; i < cellList.Count; i++)
		{
			if (i >= 0 && i < mSkillCells.Length)
			{
				mSkillCells[i] = cellList[i] as DlgLeagueSkillCell;
				mSkillCells[i].Init(UEGlobal.GetSkillLeagueMan().GetSkillByIndex(i));
			}
		}
	}

	private void OnUpgradeOrBreakBtnClick()
	{
		DlgLeagueSkillCell dlgLeagueSkillCell = SkillView.GetSelectedCell() as DlgLeagueSkillCell;
		if (!(dlgLeagueSkillCell != null))
		{
			return;
		}
		UESkillLeague skillData = dlgLeagueSkillCell.SkillData;
		if (skillData == null)
		{
			return;
		}
		if (UEGlobal.GetHostUsingContribute() < dlgLeagueSkillCell.SkillData.GetUpgradeCostLeagueContribute())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_CONTRIBUTE_NOT_ENOUGH"));
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		int itemTotalNum = hostPack.GetItemTotalNum((uint)dlgLeagueSkillCell.SkillData.GetUpgradeCostItemID());
		if (itemTotalNum < dlgLeagueSkillCell.SkillData.GetUpgradeCostItemNum())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BOUNTY_NOTIFY_NOT_ENOUGH_ITEM"));
			return;
		}
		if (skillData.GetMaxLevelLimit() <= skillData.GetSkillLevel())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_SKILL_LIMIT"), DlgTipMan.MessageType.SUCCES);
			return;
		}
		UEC2SCmd.CmdLearnSkill(skillData.GetSkillID(), false, true);
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.REINFORCE_SKILL, hostLeague.GetId(), hostLeague.GetLevel());
		}
	}

	private void OnInitSkill(DlgGridCell cell, int index)
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateShow(false);
		if (SkillView != null)
		{
			SkillView.SelectCell(0);
		}
	}

	private void OnSelectSkill(DlgGridCell cell, int index)
	{
		DlgLeagueSkillCell dlgLeagueSkillCell = cell as DlgLeagueSkillCell;
		if (dlgLeagueSkillCell == null || !dlgLeagueSkillCell.IsDataInited())
		{
			if (_desc != null)
			{
				_desc.text = "Error";
			}
			return;
		}
		UESkillLeague skillData = dlgLeagueSkillCell.SkillData;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (skillData == null || hostTreasure == null)
		{
			return;
		}
		int upgradeCostItemNum = skillData.GetUpgradeCostItemNum();
		bool flag = upgradeCostItemNum > 0;
		if (_upgradeObj != null)
		{
			_upgradeObj.SetActive(!flag);
		}
		if (_breakObj != null)
		{
			_breakObj.SetActive(flag);
		}
		if (_upgradeCostLeagueRepu != null)
		{
			_upgradeCostLeagueRepu.text = skillData.GetUpgradeCostLeagueContribute().ToString();
			_upgradeCostLeagueRepu.color = ((skillData.GetUpgradeCostLeagueContribute() > UEGlobal.GetHostUsingContribute()) ? Color.red : Color.white);
		}
		if (_breakCostLeagueRepu != null)
		{
			_breakCostLeagueRepu.text = skillData.GetUpgradeCostLeagueContribute().ToString();
			_breakCostLeagueRepu.color = ((skillData.GetUpgradeCostLeagueContribute() > UEGlobal.GetHostUsingContribute()) ? Color.red : Color.white);
		}
		if (_breakCostItem != null)
		{
			_breakCostItem.SetItem((uint)skillData.GetUpgradeCostItemID());
		}
		if (_breakCostItemButton != null)
		{
			_breakCostItemButton.SetOnClickCallback(ItemBtnOnClick);
		}
		if (_breakCostItemNum != null)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			int itemTotalNum = hostPack.GetItemTotalNum((uint)skillData.GetUpgradeCostItemID());
			_breakCostItemNum.text = itemTotalNum + "/" + upgradeCostItemNum.ToString();
			_breakCostItemNum.color = ((upgradeCostItemNum > itemTotalNum) ? Color.red : Color.white);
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
		if (_lv != null)
		{
			_lv.text = UIUtility.GetLevelText(skillData.GetSkillLevel());
		}
		if (_validLv != null)
		{
			_validLv.text = UIUtility.GetLevelText(skillData.GetMaxLevelLimit());
		}
		if (_validLvObj != null)
		{
			_validLvObj.SetActive(skillData.GetSkillLevel() > skillData.GetMaxLevelLimit());
		}
		if (TipFullObj != null)
		{
			TipFullObj.SetActive(false);
		}
		if (_lockObj != null)
		{
			_lockObj.SetActive(skillData.IsLocked());
		}
		if (_unlockObj != null)
		{
			_unlockObj.SetActive(!skillData.IsLocked());
		}
		if (skillData.IsLocked() && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetLeague() != null)
		{
			if (dlgLeagueSkillCell.SkillData.GetUnlockLevel() > UEGlobal.GetHostPlayer().GetLeague().GetLevel())
			{
				if (_lockLabel != null)
				{
					_lockLabel.text = string.Format(UEGlobal.GetString("LEAGUE_SKILL_LV_OPEN"), skillData.GetUnlockLevel().ToString());
				}
			}
			else if (_lockLabel != null)
			{
				UESkillLeague skillByID = UEGlobal.GetSkillLeagueMan().GetSkillByID(skillData.GetPreSkillID());
				_lockLabel.text = UEGlobal.GetString("LEAGUE_SKILL_LOCK_DESC" + (index + 1));
			}
			return;
		}
		if (TipFullObj != null)
		{
			if (skillData.IsUpgradeToMaxLevel())
			{
				TipFullObj.SetActive(true);
				if (_unlockObj != null)
				{
					_unlockObj.SetActive(false);
				}
			}
			else
			{
				TipFullObj.SetActive(false);
			}
		}
		if (skillData.GetUpgradeCostLeagueContribute() == 0 && TipFullObj != null)
		{
			TipFullObj.SetActive(true);
		}
	}

	private void ItemBtnOnClick()
	{
		DlgLeagueSkillCell dlgLeagueSkillCell = SkillView.GetSelectedCell() as DlgLeagueSkillCell;
		UIUtility.ShowIvtrItemHover((uint)dlgLeagueSkillCell.SkillData.GetUpgradeCostItemID());
	}

	public void PlayBreakSound()
	{
		UEUITools.PlayTween(base.gameObject, BreakTweenID);
	}

	public void PlayLevelUpSound()
	{
		UEUITools.PlayTween(base.gameObject, UpgradeTweenID);
	}

	public DlgLeagueSkillCell GetSkillCell(int skillId)
	{
		for (int i = 0; i < mSkillCells.Length; i++)
		{
			if (mSkillCells[i].SkillData != null && mSkillCells[i].SkillData.GetSkillID() == skillId)
			{
				return mSkillCells[i];
			}
		}
		return null;
	}

	public void UpdateShow(bool isUpdate)
	{
		if (UEGlobal.GetSkillLeagueMan() == null)
		{
			return;
		}
		if (mSkillCells != null)
		{
			for (int i = 0; i < mSkillCells.Length; i++)
			{
				mSkillCells[i].Init(UEGlobal.GetSkillLeagueMan().GetSkillByIndex(i));
			}
		}
		if (SkillView != null)
		{
			if (isUpdate)
			{
				SkillView.NotSelectIfIndexSame = true;
			}
			SkillView.UpdateView();
			SkillView.NotSelectIfIndexSame = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSkillCells = null;
	}

	public void PlayUpgradeEffect(int skillID)
	{
		DlgLeagueSkillCell skillCell = GetSkillCell(skillID);
		if (skillCell != null)
		{
			Transform transform = skillCell.transform.Find("EffectNode");
			if (transform != null && !string.IsNullOrEmpty(_effectPath))
			{
				UEGlobal.AddUIEffect(_effectPath, transform);
			}
		}
	}

	private void GetLeagueWelfareBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueWelfare>();
	}
}
