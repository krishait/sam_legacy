using System.Collections.Generic;
using UnityEngine;

public class DlgSkillBlood : DlgPanel
{
	public DlgSimpleGridView SkillView;

	public UILabel _desc;

	public UILabel _compDesc;

	public UILabel _name;

	public UILabel _lv;

	public DlgButton _unlockBtn;

	public DlgButton _upgradeBtn;

	public DlgButton _activeBtn;

	public DlgButton _lockBtn;

	public GameObject TipFullObj;

	public UILabel _upgradeCostMoney;

	public UILabel _unlockCostMoney;

	public UILabel _unlockCostItemNum;

	public DlgInventoryItem _unlockCostItem;

	public DlgButton _unlockCostItemButton;

	public UILabel _unlockLabel;

	public UILabel _lockLabel;

	public GameObject UpgradeRuneObj;

	public DlgInventoryItem RuneUpgradeCostItem;

	public DlgButton RuneUpgradeCostItemBtn;

	public UILabel RuneUpgradeCostItemNum;

	public DlgButton RuneUpgradeBtn;

	public DlgButton ActiveRuneMarkBtn;

	public GameObject[] UnLockLine;

	public GameObject[] LockLine;

	public string _effectPath;

	private DlgSkillBloodCell[] mSkillCells;

	public override void OnInit()
	{
		base.OnInit();
		if (_unlockBtn != null)
		{
			_unlockBtn.SetOnClickCallback(OnUnlockBtnClick);
		}
		if (_upgradeBtn != null)
		{
			_upgradeBtn.SetOnClickCallback(OnUpgradeBtnClick);
		}
		if (_activeBtn != null)
		{
			_activeBtn.SetOnClickCallback(OnActiveBtnClick);
		}
		if (UEGlobal.GetSkillBloodMan() == null)
		{
			return;
		}
		if (SkillView != null)
		{
			SkillView.Init(OnInitSkill, OnSelectSkill);
			SkillView.UpdateView();
			List<DlgGridCell> cellList = SkillView.GetCellList();
			if (cellList != null)
			{
				mSkillCells = new DlgSkillBloodCell[cellList.Count];
				for (int i = 0; i < cellList.Count; i++)
				{
					if (i >= 0 && i < mSkillCells.Length)
					{
						mSkillCells[i] = cellList[i] as DlgSkillBloodCell;
						mSkillCells[i].Init(UEGlobal.GetSkillBloodMan().GetBloodSkillByIndex(i));
					}
				}
			}
		}
		UpdateLineLock();
	}

	private void UpdateLineLock()
	{
		UESkillBloodMan skillBloodMan = UEGlobal.GetSkillBloodMan();
		for (int i = 0; i < UnLockLine.Length; i++)
		{
			if (LockLine[i] != null && UnLockLine[i] != null && skillBloodMan != null)
			{
				UESkillBlood[] skills = skillBloodMan.GetSkills();
				if (skills[i] != null)
				{
					UnLockLine[i].SetActive(skills[i].GetSkillLevel() > 0);
					LockLine[i].SetActive(skills[i].GetSkillLevel() <= 0);
				}
			}
		}
	}

	private void OnUnlockBtnClick()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		DlgSkillBloodCell dlgSkillBloodCell = SkillView.GetSelectedCell() as DlgSkillBloodCell;
		if (!(dlgSkillBloodCell != null) || dlgSkillBloodCell.SkillData == null || hostTreasure == null)
		{
			return;
		}
		if (dlgSkillBloodCell.SkillData.GetNeedPreSkillLevel() > dlgSkillBloodCell.SkillData.GetPreSkillLevel())
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("NOT_ENOUGH_PREMISE_LEVEL"), dlgSkillBloodCell.SkillData.GetNeedPreSkillLevel()), DlgTipMan.MessageType.SUCCES);
		}
		else
		{
			if (!hostTreasure.CheckMoney(dlgSkillBloodCell.SkillData.GetUnlockCostMoney(), true))
			{
				return;
			}
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			int itemTotalNum = hostPack.GetItemTotalNum(dlgSkillBloodCell.SkillData.GetUnlockCostItemId());
			if (dlgSkillBloodCell.SkillData.GetUnlockCostItemNum() <= itemTotalNum)
			{
				if (UIUtility.CheckPlayerLevel(dlgSkillBloodCell.SkillData.GetUnlockLevel()))
				{
					UEC2SCmd.CmdLearnSkill(dlgSkillBloodCell.SkillData.GetSkillID(), true, false);
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("RUNNE_BLOOD_NOT_ENOUGH"));
			}
		}
	}

	private void OnUpgradeBtnClick()
	{
		DlgSkillBloodCell dlgSkillBloodCell = SkillView.GetSelectedCell() as DlgSkillBloodCell;
		if (!(dlgSkillBloodCell != null))
		{
			return;
		}
		UESkillBlood skillData = dlgSkillBloodCell.SkillData;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null || skillData == null || !hostTreasure.CheckMoney(skillData.GetUpgradeCostMoney(), true))
		{
			return;
		}
		if (skillData.GetMaxLevelLimit() <= skillData.GetSkillLevel())
		{
			if (skillData.IsRune())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("RUNNE_UPGRADE_MAX_LIMIT"), DlgTipMan.MessageType.SUCCES);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKILL_UPGRADE_MAX_LIMIT"), DlgTipMan.MessageType.SUCCES);
			}
			return;
		}
		if (dlgSkillBloodCell.SkillData.IsUpgradeToMaxLevel())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("RUNNE_UPGRADE_MAX_LIMIT"));
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		int itemTotalNum = hostPack.GetItemTotalNum((uint)dlgSkillBloodCell.SkillData.GetUpgradeCostItemID());
		if (itemTotalNum >= dlgSkillBloodCell.SkillData.GetUpgradeCostItemNum())
		{
			UEC2SCmd.CmdLearnSkill(skillData.GetSkillID(), false, false);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BOUNTY_NOTIFY_NOT_ENOUGH_ITEM"));
		}
	}

	private void OnActiveBtnClick()
	{
		DlgSkillBloodCell dlgSkillBloodCell = SkillView.GetSelectedCell() as DlgSkillBloodCell;
		if (dlgSkillBloodCell != null)
		{
			uint relateRune = UEGlobal.GetSkillBloodMan().GetRelateRune((uint)dlgSkillBloodCell.SkillData.GetSkillID());
			UEC2SCmd.SwitchSkillBlood(relateRune, (uint)dlgSkillBloodCell.SkillData.GetSkillID());
		}
	}

	private void OnInitSkill(DlgGridCell cell, int index)
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		List<DlgGridCell> cellList = SkillView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			mSkillCells[i] = cellList[i] as DlgSkillBloodCell;
		}
		UpdateShow();
		if (SkillView != null)
		{
			SkillView.SelectCell(0);
		}
	}

	private void OnSelectSkill(DlgGridCell cell, int index)
	{
		DlgSkillBloodCell dlgSkillBloodCell = cell as DlgSkillBloodCell;
		if (dlgSkillBloodCell == null || !dlgSkillBloodCell.IsDataInited())
		{
			if (_desc != null)
			{
				_desc.text = "Error";
			}
			return;
		}
		UESkillBlood skillData = dlgSkillBloodCell.SkillData;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (skillData == null || hostTreasure == null)
		{
			return;
		}
		if (_upgradeCostMoney != null)
		{
			_upgradeCostMoney.text = skillData.GetUpgradeCostMoney().ToString();
			_upgradeCostMoney.color = ((!hostTreasure.CheckMoney(skillData.GetUpgradeCostMoney())) ? Color.red : Color.white);
		}
		if (_unlockCostMoney != null)
		{
			_unlockCostMoney.text = skillData.GetUnlockCostMoney().ToString();
			_unlockCostMoney.color = ((!hostTreasure.CheckMoney(skillData.GetUnlockCostMoney())) ? Color.red : Color.white);
		}
		if (_unlockCostItem != null)
		{
			_unlockCostItem.SetItem(skillData.GetUnlockCostItemId());
		}
		if (_unlockCostItemButton != null)
		{
			_unlockCostItemButton.SetOnClickCallback(ItemBtnOnClick);
		}
		if (RuneUpgradeCostItemBtn != null)
		{
			RuneUpgradeCostItemBtn.SetOnClickCallback(RuneUpgradeItemBtnOnClick);
		}
		if (_unlockCostItemNum != null)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			int itemTotalNum = hostPack.GetItemTotalNum(skillData.GetUnlockCostItemId());
			_unlockCostItemNum.text = itemTotalNum + "/" + skillData.GetUnlockCostItemNum().ToString();
			_unlockCostItemNum.color = ((skillData.GetUnlockCostItemNum() > itemTotalNum) ? Color.red : Color.white);
		}
		if (ActiveRuneMarkBtn != null)
		{
			ActiveRuneMarkBtn.gameObject.SetActive(false);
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
		if (_activeBtn != null)
		{
			_activeBtn.Show(false);
		}
		if (_unlockBtn != null)
		{
			_unlockBtn.Show(false);
		}
		if (_lockBtn != null)
		{
			_lockBtn.Show(false);
		}
		if (UpgradeRuneObj != null)
		{
			UpgradeRuneObj.gameObject.SetActive(false);
		}
		if (RuneUpgradeCostItem != null)
		{
			RuneUpgradeCostItem.SetItem((uint)skillData.GetUpgradeCostItemID());
		}
		if (RuneUpgradeCostItemNum != null)
		{
			UEInventory hostPack2 = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			int itemTotalNum2 = hostPack2.GetItemTotalNum((uint)skillData.GetUpgradeCostItemID());
			RuneUpgradeCostItemNum.text = itemTotalNum2 + "/" + skillData.GetUpgradeCostItemNum().ToString();
			RuneUpgradeCostItemNum.color = ((skillData.GetUpgradeCostItemNum() > itemTotalNum2) ? Color.red : Color.white);
		}
		if (skillData.IsLocked())
		{
			if (dlgSkillBloodCell.SkillData.GetUnlockLevel() > UEGlobal.GetPlayerLevel())
			{
				if (_lockLabel != null)
				{
					_lockLabel.text = string.Format(UEGlobal.GetString("LV_OPEN"), skillData.GetUnlockLevel().ToString());
				}
				_lockBtn.Show(true);
			}
			else if (dlgSkillBloodCell.SkillData.GetNeedPreSkillLevel() > dlgSkillBloodCell.SkillData.GetPreSkillLevel())
			{
				if (_lockLabel != null)
				{
					UESkillBlood skillByID = UEGlobal.GetSkillBloodMan().GetSkillByID(skillData.GetPreSkillID());
					string desc2;
					string compDesc2;
					string arg;
					string attackType2;
					string actionName2;
					string postion2;
					bool useDetail2;
					string descDetail2;
					skillByID.GetDesc(out desc2, out compDesc2, out arg, out attackType2, out actionName2, out postion2, out useDetail2, out descDetail2);
					_lockLabel.text = string.Format(UEGlobal.GetString("NEED_PREMISE_LEVEL"), arg, dlgSkillBloodCell.SkillData.GetNeedPreSkillLevel().ToString());
				}
				_lockBtn.Show(true);
			}
			else
			{
				_unlockBtn.Show(true);
			}
			return;
		}
		if (UpgradeRuneObj != null)
		{
			UpgradeRuneObj.gameObject.SetActive(true);
		}
		if (TipFullObj != null)
		{
			if (skillData.IsUpgradeToMaxLevel())
			{
				TipFullObj.SetActive(true);
				RuneUpgradeBtn.gameObject.SetActive(false);
			}
			else
			{
				TipFullObj.SetActive(false);
				RuneUpgradeBtn.gameObject.SetActive(true);
			}
		}
		if (skillData.IsRune())
		{
			uint relateRune = UEGlobal.GetSkillBloodMan().GetRelateRune((uint)skillData.GetSkillID());
			UESkillBlood skillByID2 = UEGlobal.GetSkillBloodMan().GetSkillByID((int)relateRune);
			if (!skillData.Active)
			{
				_activeBtn.Show(true);
				RuneUpgradeBtn.gameObject.SetActive(false);
			}
			else
			{
				_activeBtn.Show(false);
				if (skillData.IsUpgradeToMaxLevel())
				{
					RuneUpgradeBtn.gameObject.SetActive(false);
				}
				else
				{
					RuneUpgradeBtn.gameObject.SetActive(true);
				}
			}
			if (skillData.GetUpgradeCostMoney() == 0 && TipFullObj != null)
			{
				TipFullObj.SetActive(true);
			}
		}
		else if (skillData.GetUpgradeCostMoney() == 0 && TipFullObj != null)
		{
			TipFullObj.SetActive(true);
		}
	}

	private void RuneUpgradeItemBtnOnClick()
	{
		DlgSkillBloodCell dlgSkillBloodCell = SkillView.GetSelectedCell() as DlgSkillBloodCell;
		UIUtility.ShowIvtrItemHover((uint)dlgSkillBloodCell.SkillData.GetUpgradeCostItemID());
	}

	private void ItemBtnOnClick()
	{
		DlgSkillBloodCell dlgSkillBloodCell = SkillView.GetSelectedCell() as DlgSkillBloodCell;
		UIUtility.ShowIvtrItemHover(dlgSkillBloodCell.SkillData.GetUnlockCostItemId());
	}

	public void playUnlockSound()
	{
		UEUITools.PlayTween(base.gameObject, 3);
	}

	public void playLevelUpSound()
	{
		UEUITools.PlayTween(base.gameObject, 4);
	}

	public DlgSkillBloodCell GetSkillCell(int skillId)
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

	public void UpdateShow()
	{
		if (UEGlobal.GetSkillBloodMan() == null)
		{
			return;
		}
		if (mSkillCells != null)
		{
			for (int i = 0; i < mSkillCells.Length; i++)
			{
				mSkillCells[i].Init(UEGlobal.GetSkillBloodMan().GetBloodSkillByIndex(i));
			}
		}
		if (SkillView != null)
		{
			SkillView.UpdateView();
		}
		UpdateLineLock();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSkillCells = null;
	}

	public void PlayUpgradeEffect(int skillID)
	{
		DlgSkillBloodCell skillCell = GetSkillCell(skillID);
		if (skillCell != null)
		{
			Transform transform = skillCell.transform.Find("EffectNode");
			if (transform != null && !string.IsNullOrEmpty(_effectPath))
			{
				UEGlobal.AddUIEffect(_effectPath, transform);
			}
		}
	}
}
