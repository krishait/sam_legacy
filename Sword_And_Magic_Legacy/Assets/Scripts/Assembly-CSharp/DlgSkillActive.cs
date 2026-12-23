using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgSkillActive : DlgPanel
{
	[Serializable]
	public class BranchEffect
	{
		public Color color;

		public string effetPathBig;

		public string effetPathSmall;

		public string effetPathLine;
	}

	private class SkillUpgrade
	{
		public int skillId { get; set; }

		public SkillExpTypes.SKILL_LEARN skillLearn { get; set; }

		public int level { get; set; }
	}

	public const int SKILL_CELL_COUNT = 17;

	public DlgSimpleTabView _gridViewTab;

	public DlgSimpleGridView _gridViewSkill;

	public UILabel _desc;

	public UILabel _compDesc;

	public UILabel _name;

	public UILabel _lv;

	public UILabel _attackType;

	public UISprite _posIcon;

	public DlgButton _upgradeBtn;

	public DlgButton _activeRuneBtn;

	public DlgButton _unlockRuneBtn;

	public DlgButton _lockBtn;

	public DlgButton _onkeyUpgradeBtn;

	public DlgButton _changeBranchBtn;

	public GameObject ChangeTips;

	public UILabel _upgradeCostMoney;

	public UILabel _unlockCostMoney;

	public UILabel _unlockCostItemNum;

	public DlgInventoryItem _unlockCostItem;

	public DlgButton _unlockCostItemButton;

	public UILabel _unlockLabel;

	public UILabel _lockLabel;

	public GameObject UpgradeRuneObj;

	public UISprite[] _professionIcon;

	public UIWidget[] BranchColorWidgets;

	public BranchEffect[] BranchEffects;

	public Color RuneIconUnlockColor;

	public DlgSkillPreview _skillPreview;

	public string _effectPath1;

	public string _effectPath2;

	public string _effectPath3;

	private DlgSkillCell[] mSkillCells;

	private int mBranch;

	private bool mIsCurBranch;

	public UISprite _topIcon;

	public UISprite _bottomIcon;

	public int ActiveRuneTweenID = 3;

	public int UpgradeSkillTweenID = 4;

	public DlgInventoryItem RuneUpgradeCostItem;

	public DlgButton RuneUpgradeCostItemBtn;

	public UILabel RuneUpgradeCostItemNum;

	public DlgButton RuneUpgradeBtn;

	public GameObject TipSkillObj;

	public GameObject TipRuneObj;

	public DlgButton ActiveRuneMarkBtn;

	public UILabel UpgradeRuneCostMoney;

	public DlgButton DetailBtn;

	public DlgButton DetailBackBtn;

	public DlgScrollTextView MoreInfoTextView;

	public GameObject[] DetailObjs;

	public GameObject[] DetailBackObjs;

	public override void OnInit()
	{
		base.OnInit();
		ShowBranchIcon();
		_upgradeBtn.SetOnClickCallback(OnUpgradeBtnClick);
		_activeRuneBtn.SetOnClickCallback(OnActiveBtnClick);
		_unlockRuneBtn.SetOnClickCallback(OnUnlockBtnClick);
		_onkeyUpgradeBtn.SetOnClickCallback(OnOnekeyUpgradeBtnClick);
		_changeBranchBtn.SetOnClickCallback(OnChangeBranchBtnClick);
		RuneUpgradeBtn.SetOnClickCallback(OnRuneUpgradeBtnClick);
		if (DetailBtn != null)
		{
			DetailBtn.SetOnClickCallback(DetailBtnOnClick);
		}
		if (DetailBackBtn != null)
		{
			DetailBackBtn.SetOnClickCallback(DetailBackBtnOnClick);
		}
		_gridViewSkill.Init(OnInitSkill, OnSelectSkill);
		_gridViewSkill.UpdateView();
		List<DlgGridCell> cellList = _gridViewSkill.GetCellList();
		mSkillCells = new DlgSkillCell[cellList.Count];
		for (int i = 0; i < cellList.Count; i++)
		{
			mSkillCells[i] = cellList[i] as DlgSkillCell;
		}
		_gridViewTab.Init(OnSelectTab);
		List<DlgGridCell> cellList2 = _gridViewTab.GetCellList();
		for (int j = 0; j < cellList2.Count; j++)
		{
			DlgSkillTabCell dlgSkillTabCell = cellList2[j] as DlgSkillTabCell;
			if (j == 0)
			{
				dlgSkillTabCell.Init(1);
			}
			if (j == 1)
			{
				dlgSkillTabCell.Init(2);
			}
		}
		SelectCurBranch();
	}

	public void PlayActiveRuneTween()
	{
		UEUITools.PlayTween(base.gameObject, ActiveRuneTweenID);
	}

	public void PlayUpgradeSkillTween()
	{
		UEUITools.PlayTween(base.gameObject, UpgradeSkillTweenID);
	}

	public DlgSkillCell GetSkillCell(int skillId)
	{
		for (int i = 0; i < mSkillCells.Length; i++)
		{
			if (mSkillCells[i].SkillData.GetSkillID() == skillId)
			{
				return mSkillCells[i];
			}
		}
		return null;
	}

	public void ShowBranchIcon()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			switch (hostPlayer.Profession)
			{
			case 1:
				_professionIcon[0].spriteName = "skill_wind_ico";
				_professionIcon[1].spriteName = "skill_light_ico";
				break;
			case 2:
				_professionIcon[0].spriteName = "skill_dark_ico";
				_professionIcon[1].spriteName = "skill_fire_ico";
				break;
			case 3:
				_professionIcon[0].spriteName = "skill_fire_ico";
				_professionIcon[1].spriteName = "skill_ice_ico";
				break;
			case 4:
				_professionIcon[0].spriteName = "skill_light_ico";
				_professionIcon[1].spriteName = "skill_dark_ico";
				break;
			case 5:
				_professionIcon[0].spriteName = "skill_ice_ico";
				_professionIcon[1].spriteName = "skill_wind_ico";
				break;
			case 6:
				_professionIcon[0].spriteName = "skill_wind_ico";
				_professionIcon[1].spriteName = "skill_fire_ico";
				break;
			}
		}
	}

	public void SelectCurBranch()
	{
		int playerBranch = GetPlayerBranch();
		if (playerBranch == 0)
		{
			ShowBranch(0);
			return;
		}
		_gridViewTab.Show();
		_gridViewTab.NotSelectIfIndexSame = false;
		_gridViewTab.UpdateView(playerBranch - 1);
		_gridViewTab.NotSelectIfIndexSame = true;
	}

	public void UpdateShow()
	{
		SetBranchColor();
		for (int i = 0; i < mSkillCells.Length; i++)
		{
			int num = i;
			if (i >= 1)
			{
				num += 2;
			}
			UESkillRune uESkillRune = ((UEGlobal.GetSkillRuneMan() == null) ? null : UEGlobal.GetSkillRuneMan().GetSkillRune(mBranch, num));
			if (uESkillRune == null)
			{
				UELogMan.LogError("skillRune == null, _branch == " + mBranch);
			}
			mSkillCells[i].Init(uESkillRune, mIsCurBranch);
		}
		_gridViewSkill.UpdateView();
		_changeBranchBtn.Show(!mIsCurBranch && UEGlobal.CanChangeBranch());
		if (ChangeTips != null)
		{
			ChangeTips.SetActive(!mIsCurBranch && !UEGlobal.CanChangeBranch());
		}
		_onkeyUpgradeBtn.Show(mIsCurBranch);
		if (_gridViewSkill != null)
		{
			DlgSkillCell dlgSkillCell = _gridViewSkill.GetSelectedCell() as DlgSkillCell;
			if (dlgSkillCell != null && dlgSkillCell.SkillData.IsRune())
			{
				_onkeyUpgradeBtn.Show(false);
			}
		}
	}

	public void PlayUpgradeEffect(int skillID)
	{
		PlayUpgradeSkillTween();
		DlgSkillCell skillCell = GetSkillCell(skillID);
		if (!(skillCell != null))
		{
			return;
		}
		Transform transform = skillCell.transform.Find("EffectNode1");
		if (transform != null && !string.IsNullOrEmpty(_effectPath1))
		{
			UEGlobal.AddUIEffect(_effectPath1, transform);
			return;
		}
		transform = skillCell.transform.Find("EffectNode2");
		if (transform != null && !string.IsNullOrEmpty(_effectPath2))
		{
			UEGlobal.AddUIEffect(_effectPath2, transform);
			return;
		}
		transform = skillCell.transform.Find("EffectNode3");
		if (transform != null && !string.IsNullOrEmpty(_effectPath3))
		{
			UEGlobal.AddUIEffect(_effectPath3, transform);
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		DlgSkillTabCell dlgSkillTabCell = item as DlgSkillTabCell;
		dlgSkillTabCell._nameAndBg.SetActive(true);
		UpgradeRuneObj.gameObject.SetActive(false);
		for (int i = 0; i < 2; i++)
		{
			if (index != i)
			{
				DlgSkillTabCell dlgSkillTabCell2 = _gridViewTab.GetCell(i) as DlgSkillTabCell;
				dlgSkillTabCell2._nameAndBg.SetActive(false);
			}
		}
		ShowBranch(dlgSkillTabCell._branch);
	}

	private void ShowBranch(int branch)
	{
		mBranch = branch;
		int playerBranch = GetPlayerBranch();
		mIsCurBranch = playerBranch == mBranch;
		UpdateShow();
		_gridViewSkill.SelectCell(0);
	}

	private void SetBranchColor()
	{
		BranchEffect branchEffect = GetBranchEffect();
		if (branchEffect == null)
		{
			return;
		}
		for (int i = 0; i < BranchColorWidgets.Length; i++)
		{
			if (BranchColorWidgets[i] != null)
			{
				BranchColorWidgets[i].color = branchEffect.color;
			}
		}
	}

	public BranchEffect GetBranchEffect()
	{
		int profRealBranch = UEPlayerUtil.GetProfRealBranch(UEGlobal.GetHostPlayer().Profession, mBranch);
		if (BranchEffects != null && profRealBranch >= 0 && profRealBranch < BranchEffects.Length)
		{
			return BranchEffects[profRealBranch];
		}
		return null;
	}

	public void OnInitSkill(DlgGridCell cell, int index)
	{
	}

	private void OnSelectSkill(DlgGridCell cell, int index)
	{
		DlgSkillCell dlgSkillCell = cell as DlgSkillCell;
		if (dlgSkillCell == null || !dlgSkillCell.IsDataInited())
		{
			if (_desc != null)
			{
				_desc.text = "Error";
			}
			return;
		}
		UESkillRune skillData = dlgSkillCell.SkillData;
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
		if (UpgradeRuneCostMoney != null)
		{
			UpgradeRuneCostMoney.text = skillData.GetUpgradeCostMoney().ToString();
			UpgradeRuneCostMoney.color = ((!hostTreasure.CheckMoney(skillData.GetUpgradeCostMoney())) ? Color.red : Color.white);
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
		if (_lockLabel != null)
		{
			_lockLabel.text = string.Format(UEGlobal.GetString("LV_OPEN"), skillData.GetUnlockLevel().ToString());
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
		if (DetailBtn != null)
		{
			DetailBtn.Show(useDetail);
		}
		ShowDetail(false);
		if (MoreInfoTextView != null)
		{
			MoreInfoTextView.SetText(descDetail);
		}
		if (!string.IsNullOrEmpty(actionName))
		{
			_skillPreview.PlayActionName(actionName);
		}
		else
		{
			_skillPreview.PlaySkillPreview(mBranch, skillData.btnId, skillData.runePos);
		}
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
		if (_attackType != null)
		{
			_attackType.text = attackType;
		}
		if (_posIcon != null)
		{
			UEUITools.SetSpriteName(_posIcon, GetPosIconName(skillData.btnId));
		}
		if (_activeRuneBtn != null)
		{
			_activeRuneBtn.Show(false);
		}
		if (_unlockRuneBtn != null)
		{
			_unlockRuneBtn.Show(false);
		}
		if (_lockBtn != null)
		{
			_lockBtn.Show(false);
		}
		if (_upgradeBtn != null)
		{
			_upgradeBtn.Show(false);
		}
		if (TipRuneObj != null)
		{
			TipRuneObj.SetActive(false);
		}
		if (TipSkillObj != null)
		{
			TipSkillObj.SetActive(false);
		}
		if (!mIsCurBranch)
		{
			return;
		}
		if (UpgradeRuneObj != null)
		{
			UpgradeRuneObj.gameObject.SetActive(false);
		}
		if (_onkeyUpgradeBtn != null)
		{
			_onkeyUpgradeBtn.Show(mIsCurBranch);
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
		if (skillData.IsRune())
		{
			if (_onkeyUpgradeBtn != null)
			{
				_onkeyUpgradeBtn.Show(false);
			}
			if (!skillData.IsLocked())
			{
				if (UpgradeRuneObj != null)
				{
					UpgradeRuneObj.gameObject.SetActive(true);
				}
				if (TipRuneObj != null)
				{
					if (skillData.IsUpgradeToMaxLevel())
					{
						TipRuneObj.SetActive(true);
						RuneUpgradeBtn.gameObject.SetActive(false);
					}
					else
					{
						TipRuneObj.SetActive(false);
						RuneUpgradeBtn.gameObject.SetActive(true);
					}
				}
				if (!skillData.IsActived())
				{
					_activeRuneBtn.Show(true);
				}
				else
				{
					_activeRuneBtn.Show(false);
					ActiveRuneMarkBtn.gameObject.SetActive(true);
				}
			}
			else if (dlgSkillCell.SkillData.GetUnlockLevel() > UEGlobal.GetPlayerLevel())
			{
				_lockBtn.Show(true);
			}
			else
			{
				_unlockRuneBtn.Show(true);
			}
		}
		else
		{
			if (skillData.GetUpgradeCostMoney() == 0 && TipSkillObj != null)
			{
				TipSkillObj.SetActive(true);
			}
			_upgradeBtn.Show(true);
		}
		if (skillData.branch == 0 && skillData.IsRune())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("RUNE_FUNC_LOCKED"));
			_unlockRuneBtn.Show(false);
			_lockBtn.Show(false);
		}
	}

	private string GetPosIconName(int btnID)
	{
		return string.Format("skill_skillPosition{0}_ico", btnID + 1);
	}

	private void OnUpgradeBtnClick()
	{
		DlgSkillCell dlgSkillCell = _gridViewSkill.GetSelectedCell() as DlgSkillCell;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (dlgSkillCell != null && hostTreasure != null)
		{
			if (dlgSkillCell.SkillData.GetSkillLevel() >= UEGlobal.GetHostPlayer().Level)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKILL_ACHIVE_MAX_LIMIT"));
			}
			else if (hostTreasure.CheckMoney(dlgSkillCell.SkillData.GetUpgradeCostMoney(), true))
			{
				UEC2SCmd.CmdLearnSkill(dlgSkillCell.SkillData.GetSkillID(), false, false);
			}
		}
	}

	private void OnRuneUpgradeBtnClick()
	{
		DlgSkillCell dlgSkillCell = _gridViewSkill.GetSelectedCell() as DlgSkillCell;
		if (!(dlgSkillCell != null))
		{
			return;
		}
		if (dlgSkillCell.SkillData.GetSkillLevel() >= UEGlobal.GetHostPlayer().Level)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("RUNNE_ACHIVE_MAX_LIMIT"));
		}
		else if (dlgSkillCell.SkillData.IsUpgradeToMaxLevel())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("RUNNE_UPGRADE_MAX_LIMIT"));
		}
		else if (UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(dlgSkillCell.SkillData.GetUpgradeCostMoney(), true))
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			int itemTotalNum = hostPack.GetItemTotalNum((uint)dlgSkillCell.SkillData.GetUpgradeCostItemID());
			if (itemTotalNum >= dlgSkillCell.SkillData.GetUpgradeCostItemNum())
			{
				UEC2SCmd.CmdLearnSkill(dlgSkillCell.SkillData.GetSkillID(), false, false);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BOUNTY_NOTIFY_NOT_ENOUGH_ITEM"));
			}
		}
	}

	private void OnActiveBtnClick()
	{
		DlgSkillCell dlgSkillCell = _gridViewSkill.GetSelectedCell() as DlgSkillCell;
		if (dlgSkillCell != null)
		{
			UEC2SCmd.CmdActivateRuneSkill(dlgSkillCell.SkillData.GetDefaultSkillID(), dlgSkillCell.SkillData.runePos, dlgSkillCell.SkillData.skillType);
		}
	}

	private void OnUnlockBtnClick()
	{
		DlgSkillCell dlgSkillCell = _gridViewSkill.GetSelectedCell() as DlgSkillCell;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (!(dlgSkillCell != null) || hostTreasure == null || !hostTreasure.CheckMoney(dlgSkillCell.SkillData.GetUnlockCostMoney(), true))
		{
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		int itemTotalNum = hostPack.GetItemTotalNum(dlgSkillCell.SkillData.GetUnlockCostItemId());
		if (dlgSkillCell.SkillData.GetUnlockCostItemNum() <= itemTotalNum)
		{
			if (UIUtility.CheckPlayerLevel(dlgSkillCell.SkillData.GetUnlockLevel()))
			{
				UEC2SCmd.CmdLearnSkill(dlgSkillCell.SkillData.GetSkillID(), true, false);
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("RUNE_NOT_ENOUGH"));
		}
	}

	private void OnOnekeyUpgradeBtnClick()
	{
		UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (skillRuneMan != null && hostTreasure != null)
		{
			long moneyAmount = hostTreasure.Money;
			int[] array = new int[5];
			int[] array2 = new int[5] { -1, -1, -1, -1, -1 };
			while (((array2[0] = skillRuneMan.UpgradeCostMoney(mBranch, 0, ref array[0], ref moneyAmount)) == 0 || array2[0] == 1) && ((array2[1] = skillRuneMan.UpgradeCostMoney(mBranch, 1, ref array[1], ref moneyAmount)) == 0 || array2[1] == 1) && ((array2[2] = skillRuneMan.UpgradeCostMoney(mBranch, 2, ref array[2], ref moneyAmount)) == 0 || array2[2] == 1) && ((array2[3] = skillRuneMan.UpgradeCostMoney(mBranch, 3, ref array[3], ref moneyAmount)) == 0 || array2[3] == 1) && ((array2[4] = skillRuneMan.UpgradeCostMoney(mBranch, 4, ref array[4], ref moneyAmount)) == 0 || array2[4] == 1) && (array2[0] != 1 || array2[1] != 1 || array2[2] != 1 || array2[3] != 1 || array2[4] != 1))
			{
			}
			if (array2[0] == -1 && array2[1] == -1 && array2[2] == -1 && array2[3] == -1 && array2[4] == -1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("UPGRADE_SKILL_FAILED"));
			}
			else if (array2[0] == 2 && array[0] == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_MONEY"));
			}
			else if (array2[0] == 1 && array2[2] == 1 && array2[1] == 1 && array2[3] == 1 && array2[4] == 1 && array[0] == 0 && array[1] == 0 && array[2] == 0 && array[3] == 0 && array[4] == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ALL_SKILLS_ACHIEVE_MAX_LEVEL"));
			}
			else if (hostTreasure.Money - moneyAmount <= 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ONKEY_UPGRADE_COST_FAILED"));
			}
			else
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("ONKEY_UPGRADE_COST"), hostTreasure.Money - moneyAmount), string.Empty, CallbackOnKeyUpgrad);
			}
		}
	}

	public void CallbackOnKeyUpgrad(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.CmdBatchLearnSkill();
		}
	}

	private void OnChangeBranchBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgSwitchProf>();
	}

	private int GetPlayerBranch()
	{
		return UEGlobal.GetHostPlayer().Branch;
	}

	public override void OnShow()
	{
		base.OnShow();
		SetLayer(DlgCamLayer.UI_2D_Top);
		if (_gridViewSkill != null)
		{
			_gridViewSkill.SelectCell(_gridViewSkill.CurSelectlIndex);
		}
	}

	private void ItemBtnOnClick()
	{
		DlgSkillCell dlgSkillCell = _gridViewSkill.GetSelectedCell() as DlgSkillCell;
		UIUtility.ShowIvtrItemHover(dlgSkillCell.SkillData.GetUnlockCostItemId());
	}

	public void playUnlockSound()
	{
		UEUITools.PlayTween(base.gameObject, 3);
	}

	public void playLevelUpSound()
	{
		UEUITools.PlayTween(base.gameObject, 4);
	}

	private void RuneUpgradeItemBtnOnClick()
	{
		DlgSkillCell dlgSkillCell = _gridViewSkill.GetSelectedCell() as DlgSkillCell;
		UIUtility.ShowIvtrItemHover((uint)dlgSkillCell.SkillData.GetUpgradeCostItemID());
	}

	private void DetailBtnOnClick()
	{
		ShowDetail(true);
	}

	private void DetailBackBtnOnClick()
	{
		ShowDetail(false);
	}

	private void ShowDetail(bool isShow)
	{
		if (DetailObjs != null)
		{
			for (int i = 0; i < DetailObjs.Length; i++)
			{
				if (DetailObjs[i] != null)
				{
					DetailObjs[i].SetActive(isShow);
				}
			}
		}
		if (DetailBackObjs == null)
		{
			return;
		}
		for (int j = 0; j < DetailBackObjs.Length; j++)
		{
			if (DetailBackObjs[j] != null)
			{
				DetailBackObjs[j].SetActive(!isShow);
			}
		}
	}
}
