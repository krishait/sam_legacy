using System.Collections.Generic;
using UnityEngine;

public class DlgEquipUpgrade : DlgEquipmentPanel
{
	private struct BagEquipData
	{
		public UEIvtrEquip Equip;

		public int Slot;
	}

	public DlgButton PackBtn;

	public UILabel CurLvLabel;

	public UILabel NextLvLabel;

	public UILabel NoEquipTip;

	public DlgContainer CenterNode;

	public DlgContainer MaterialNode;

	public DlgContainer NoUpgradeTip;

	public DlgContainer PackNode;

	public DlgButton PackCloseBtn;

	public DlgGridView AttributeView;

	public DlgGridView MaterialView;

	public DlgGridView PackView;

	public DlgButton UpgradeBtn;

	public UILabel MoneyLabel;

	public UIPlayTween SucPlayTween;

	public Transform EffectNode;

	public string EffectPath;

	private const int MAX_ATTRI_NUM = 3;

	private DlgEquipUpgradeAttribute[] ReinforceAttris = new DlgEquipUpgradeAttribute[3];

	private UPGRADE_EQUIP_CONFIG.upgrade_material mMaterial;

	private uint mNeedMoney;

	private List<BagEquipData> mBagEquips;

	public override void OnPostInit()
	{
		if (AttributeView != null)
		{
			AttributeView.Init(3, CreateAttribute);
			AttributeView.UpdateView();
		}
		if (SucPlayTween != null)
		{
			SucPlayTween.resetOnPlay = true;
		}
		base.OnPostInit();
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(UpgradeOnClick);
		}
		if (PackBtn != null)
		{
			PackBtn.SetOnClickCallback(PackBtnOnClick);
		}
		if (PackCloseBtn != null)
		{
			PackCloseBtn.SetOnClickCallback(PackCloseBtnOnClick);
		}
	}

	private void UpdateBagEuipInfo()
	{
		mBagEquips = new List<BagEquipData>();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack != null)
		{
			for (int i = 0; i < hostPack.GetSize(); i++)
			{
				UEIvtrItem item = hostPack.GetItem(i);
				if (item != null && item is UEIvtrEquip)
				{
					UEIvtrEquip uEIvtrEquip = item as UEIvtrEquip;
					if (uEIvtrEquip != null && uEIvtrEquip.DBEssence.can_upgrade)
					{
						BagEquipData item2 = new BagEquipData
						{
							Equip = uEIvtrEquip,
							Slot = i
						};
						mBagEquips.Add(item2);
					}
				}
			}
		}
		if (PackView != null)
		{
			PackView.Init(mBagEquips.Count, BagViewCellCreate, BagViewCellSelect);
			PackView.UpdateView();
		}
	}

	private void BagViewCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(mBagEquips[index].Equip);
		}
	}

	private void BagViewCellSelect(DlgGridCell cell, int index)
	{
		mSelectIvtrType = IVTR_TYPE.IVTR_EQUIP_PACK;
		mSelectSlot = mBagEquips[index].Slot;
		mSelectItem = mBagEquips[index].Equip;
		SelectItem();
	}

	private void CreateAttribute(DlgGridCell cell, int index)
	{
		if (ReinforceAttris[index] == null)
		{
			ReinforceAttris[index] = new DlgEquipUpgradeAttribute();
		}
		ReinforceAttris[index].AttributeCon = cell.gameObject;
		ReinforceAttris[index].AttriBaseLabel = cell.GetCellComponent<UILabel>(0);
		ReinforceAttris[index].AttriAddCurrLabel = cell.GetCellComponent<UILabel>(1);
		ReinforceAttris[index].AttriNextLabel = cell.GetCellComponent<UILabel>(2);
		ReinforceAttris[index].nextLabelPos = ReinforceAttris[index].AttriNextLabel.transform.localPosition;
	}

	public void UpgradeBack(IVTR_TYPE ivtrType, int slot, int level)
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_UPGRADE_SUC"));
		if (level == -1)
		{
			if (ivtrType == IVTR_TYPE.IVTR_EQUIPMENT && EquipView != null)
			{
				DlgGridCell cell = EquipView.GetCell(slot);
				if (cell != null)
				{
					DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
					SetItemCellInfo(component, slot);
				}
			}
			if (ivtrType == mSelectIvtrType && slot == mSelectSlot)
			{
				UEInventory hostPack = UEGlobal.GetHostPack(ivtrType);
				if (hostPack != null)
				{
					mSelectItem = hostPack.GetItem(slot) as UEIvtrEquip;
					SelectItem();
				}
			}
		}
		else
		{
			if (ivtrType != mSelectIvtrType || slot != mSelectSlot || mSelectItem == null)
			{
				return;
			}
			if (CurLvLabel != null)
			{
				CurLvLabel.text = mSelectItem.GetLevelRequirement().ToString();
			}
			if (NextLvLabel != null)
			{
				NextLvLabel.text = (mSelectItem.GetLevelRequirement() + 1).ToString();
			}
			if (mSelectItem.DynaData.upgrade_level >= mSelectItem.DBEssence.upgrade_max)
			{
				if (MaterialNode != null)
				{
					MaterialNode.Show(false);
				}
				if (NoUpgradeTip != null)
				{
					NoUpgradeTip.Show(true);
				}
			}
			else
			{
				if (MaterialNode != null)
				{
					MaterialNode.Show(true);
				}
				if (NoUpgradeTip != null)
				{
					NoUpgradeTip.Show(false);
				}
			}
			if (SucPlayTween != null)
			{
				SucPlayTween.onFinished.Clear();
				EventDelegate item = new EventDelegate(SucessTween);
				SucPlayTween.onFinished.Add(item);
				SucPlayTween.Play(true);
			}
			else
			{
				UpdateAttributeInfo();
			}
			UpdateMaterialInfo();
			if (EffectNode != null)
			{
				UEGlobal.AddUIEffect(EffectPath, EffectNode);
			}
		}
	}

	public void PackItemSwap(IVTR_TYPE ivtrType1, int slot1, IVTR_TYPE ivtrType2, int slot2)
	{
		if ((ivtrType1 == mSelectIvtrType && slot1 == mSelectSlot) || (ivtrType2 == mSelectIvtrType && slot2 == mSelectSlot))
		{
			UEInventory hostPack = UEGlobal.GetHostPack(mSelectIvtrType);
			if (hostPack != null)
			{
				mSelectItem = hostPack.GetItem(mSelectSlot) as UEIvtrEquip;
				SelectItem();
			}
		}
		int index = 0;
		bool flag = false;
		if (ivtrType1 == IVTR_TYPE.IVTR_EQUIPMENT)
		{
			index = slot1;
			flag = true;
		}
		if (ivtrType2 == IVTR_TYPE.IVTR_EQUIPMENT)
		{
			index = slot2;
			flag = true;
		}
		if (flag && EquipView != null)
		{
			DlgGridCell cell = EquipView.GetCell(index);
			if (cell != null)
			{
				DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
				SetItemCellInfo(component, index);
			}
		}
	}

	private void SucessTween()
	{
		UpdateAttributeInfo();
		for (int i = 0; i < 3; i++)
		{
			ReinforceAttris[i].ResetAttriNextLabel();
		}
	}

	public override void SelectItem()
	{
		base.SelectItem();
		UpdateCenterInfo(true);
	}

	private void UpdateCenterInfo(bool refreshData)
	{
		if (PackNode != null)
		{
			PackNode.Show(false);
		}
		if (mSelectItem != null && mSelectItem.DBEssence.can_upgrade)
		{
			if (CenterNode != null)
			{
				CenterNode.Show(true);
			}
			if (NoEquipTip != null)
			{
				NoEquipTip.gameObject.SetActive(false);
			}
			if (CurLvLabel != null)
			{
				CurLvLabel.text = mSelectItem.GetLevelRequirement().ToString();
			}
			if (NextLvLabel != null)
			{
				NextLvLabel.text = (mSelectItem.GetLevelRequirement() + 1).ToString();
			}
			if (mSelectItem.DynaData.upgrade_level >= mSelectItem.DBEssence.upgrade_max)
			{
				if (MaterialNode != null)
				{
					MaterialNode.Show(false);
				}
				if (NoUpgradeTip != null)
				{
					NoUpgradeTip.Show(true);
				}
			}
			else
			{
				if (MaterialNode != null)
				{
					MaterialNode.Show(true);
				}
				if (NoUpgradeTip != null)
				{
					NoUpgradeTip.Show(false);
				}
			}
			if (refreshData)
			{
				UpdateAttributeInfo();
				UpdateMaterialInfo();
			}
			return;
		}
		if (CenterNode != null)
		{
			CenterNode.Show(false);
		}
		if (NoEquipTip != null)
		{
			NoEquipTip.gameObject.SetActive(true);
		}
		if (mSelectItem == null)
		{
			if (NoEquipTip != null)
			{
				NoEquipTip.text = UEGlobal.GetString("EQUIP_UNDRESSED");
			}
		}
		else if (!mSelectItem.DBEssence.can_upgrade && NoEquipTip != null)
		{
			NoEquipTip.text = UEGlobal.GetString("EQUIP_UPGRADE_NOT");
		}
	}

	private void MaterialCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(UEDataUtil.GetIvrtInfo(mMaterial.material[index].itemId));
		}
		UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
		if (cellComponent2 != null)
		{
			cellComponent2.text = mMaterial.material[index].itemNum.ToString();
		}
		UILabel cellComponent3 = cell.GetCellComponent<UILabel>(2);
		if (cellComponent3 != null)
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			cellComponent3.text = ((hostPackSet != null) ? hostPackSet.GetItemNum(mMaterial.material[index].itemId) : 0).ToString();
		}
	}

	private void MaterialCellSelect(DlgGridCell cell, int index)
	{
		UIUtility.ShowIvtrItemHover(mMaterial.material[index].itemId);
	}

	private void UpdateAttributeInfo()
	{
		if (mSelectItem == null)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			ReinforceAttris[i].AttributeCon.SetActive(false);
		}
		int upgrade_level = mSelectItem.DynaData.upgrade_level;
		float upgradeRatio = mSelectItem.GetUpgradeRatio(upgrade_level);
		float nextRatio = 0f;
		if (upgrade_level < mSelectItem.DBEssence.upgrade_max)
		{
			nextRatio = mSelectItem.GetUpgradeRatio(upgrade_level + 1);
		}
		int num = 0;
		if (mSelectItem.EquipProp.damageMax > 0 && num < 3)
		{
			ReinforceAttris[num].SetInfo(mSelectItem, IVTR_BASE_PROP.DMAGE, upgradeRatio, nextRatio);
			if (upgrade_level == mSelectItem.DBEssence.upgrade_max - 1 && mSelectItem.DBEssence.casting_res_tid != 0)
			{
				ReinforceAttris[num].SpecialSetNextAttri(upgrade_level + 1);
			}
			num++;
		}
		if (mSelectItem.EquipProp.defence > 0 && num < 3)
		{
			ReinforceAttris[num].SetInfo(mSelectItem, IVTR_BASE_PROP.DEFENCE, upgradeRatio, nextRatio);
			if (upgrade_level == mSelectItem.DBEssence.upgrade_max - 1 && mSelectItem.DBEssence.casting_res_tid != 0)
			{
				ReinforceAttris[num].SpecialSetNextAttri(upgrade_level + 1);
			}
			num++;
		}
		if (mSelectItem.EquipProp.hpAdded > 0 && num < 3)
		{
			ReinforceAttris[num].SetInfo(mSelectItem, IVTR_BASE_PROP.HP, upgradeRatio, nextRatio);
			if (upgrade_level == mSelectItem.DBEssence.upgrade_max - 1 && mSelectItem.DBEssence.casting_res_tid != 0)
			{
				ReinforceAttris[num].SpecialSetNextAttri(upgrade_level + 1);
			}
			num++;
		}
		if (mSelectItem.EquipProp.hit > 0 && num < 3)
		{
			ReinforceAttris[num].SetInfo(mSelectItem, IVTR_BASE_PROP.HIT, upgradeRatio, nextRatio);
			if (upgrade_level == mSelectItem.DBEssence.upgrade_max - 1 && mSelectItem.DBEssence.casting_res_tid != 0)
			{
				ReinforceAttris[num].SpecialSetNextAttri(upgrade_level + 1);
			}
			num++;
		}
		if (mSelectItem.EquipProp.dodge > 0 && num < 3)
		{
			ReinforceAttris[num].SetInfo(mSelectItem, IVTR_BASE_PROP.DODGE, upgradeRatio, nextRatio);
			if (upgrade_level == mSelectItem.DBEssence.upgrade_max - 1 && mSelectItem.DBEssence.casting_res_tid != 0)
			{
				ReinforceAttris[num].SpecialSetNextAttri(upgrade_level + 1);
			}
			num++;
		}
	}

	private void UpdateMaterialInfo()
	{
		if (mSelectItem.DynaData.upgrade_level >= mSelectItem.DBEssence.upgrade_max)
		{
			return;
		}
		if (mSelectItem.UpgradeConfig != null)
		{
			if (mSelectItem.DynaData.upgrade_level > 0 && mSelectItem.DynaData.upgrade_level <= mSelectItem.UpgradeConfig.all_upgrage_material.Length)
			{
				mMaterial = mSelectItem.UpgradeConfig.all_upgrage_material[mSelectItem.DynaData.upgrade_level - 1];
			}
			if (mSelectItem.DynaData.upgrade_level > 0 && mSelectItem.DynaData.upgrade_level <= mSelectItem.UpgradeConfig.all_upgrade_momey.Length)
			{
				mNeedMoney = mSelectItem.UpgradeConfig.all_upgrade_momey[mSelectItem.DynaData.upgrade_level - 1];
			}
		}
		if (mMaterial != null && MaterialView != null)
		{
			MaterialView.Init(mMaterial.material.Length, MaterialCellCreate, MaterialCellSelect);
			MaterialView.UpdateView();
		}
		if (MoneyLabel != null)
		{
			MoneyLabel.text = mNeedMoney.ToString();
		}
	}

	private void UpgradeOnClick()
	{
		if (mSelectItem == null || !CheckCanUpgarede())
		{
			return;
		}
		if (mSelectItem.GetLevelRequirement() == mSelectItem.DBEssence.upgrade_max - 1 && mSelectItem.DBEssence.casting_res_tid > 0)
		{
			int nowGemNum = mSelectItem.GetNowGemNum();
			if (mSelectIvtrType == IVTR_TYPE.IVTR_EQUIPMENT && nowGemNum > 0)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("EQUIP_UPGRADE_GEM"), UEGlobal.GetString("EQUIP_UPGRADE_TITLE"), UnlayConfirm, mSelectSlot);
			}
			else if (mSelectItem.GetInlayEquipSoul() != null)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("EQUIP_UPGRADE_EQUIPSOUL"), UEGlobal.GetString("EQUIP_UPGRADE_TITLE"), UnlayEquipSoulConfirm, mSelectSlot);
			}
			else if (mSelectItem.UpgradeConfig.reset_property)
			{
				if (mSelectItem.DynaData != null && mSelectItem.DynaData.special_merge_item_num > 0)
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("EQUIP_UPGRADE_RECAST"), mSelectItem.DynaData.special_merge_item_num), UEGlobal.GetString("EQUIP_UPGRADE_TITLE"), ConfirmCheck);
				}
				else if (CheckCanUpgarede())
				{
					UEC2SCmd.UpgradeEquip(mSelectIvtrType, mSelectSlot, mSelectItem.Tid);
				}
			}
			else
			{
				UEC2SCmd.UpgradeEquip(mSelectIvtrType, mSelectSlot, mSelectItem.Tid);
			}
		}
		else
		{
			UEC2SCmd.UpgradeEquip(mSelectIvtrType, mSelectSlot, mSelectItem.Tid);
		}
	}

	private void UnlayEquipSoulConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int index = (int)info1;
			DlgEquipMain dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
			if (dialog != null)
			{
				dialog.ShowChild(DlgEquipMain.ChildPanelEnum.equipSoul);
			}
			DlgEquipSoul dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquipSoul>();
			if (dialog2 != null)
			{
				dialog2.ShowChild(DlgEquipSoul.CHILD_TYPE.EQUIP_SOUL_INLAY);
			}
			DlgEquipSoulInlay dialog3 = UEGlobal.GetUIMan().GetDialog<DlgEquipSoulInlay>();
			if (dialog3 != null)
			{
				dialog3.SelectEquip(index);
			}
		}
	}

	private void UnlayConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int index = (int)info1;
			DlgEquipMain dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
			if (dialog != null)
			{
				dialog.ShowChild(DlgEquipMain.ChildPanelEnum.gem);
			}
			DlgGemMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgGemMain>();
			if (dialog2 != null)
			{
				dialog2.ShowChild(DlgGemMain.GEM_CHILD.GEM_INLAY);
			}
			DlgGemInlay dialog3 = UEGlobal.GetUIMan().GetDialog<DlgGemInlay>();
			if (dialog3 != null)
			{
				dialog3.SelectEquip(index);
			}
		}
	}

	private void ConfirmCheck(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK && CheckCanUpgarede())
		{
			UEC2SCmd.UpgradeEquip(mSelectIvtrType, mSelectSlot, mSelectItem.Tid);
		}
	}

	private bool CheckCanUpgarede()
	{
		if (mSelectItem == null)
		{
			return false;
		}
		if (mSelectItem.GetLevelRequirement() >= UEGlobal.GetHostPlayerLevel())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_UPGRADE_ERR_LV"));
			return false;
		}
		if (mMaterial != null)
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			int num = 0;
			for (int i = 0; i < mMaterial.material.Length; i++)
			{
				num = ((hostPackSet != null) ? hostPackSet.GetItemNum(mMaterial.material[i].itemId) : 0);
				if (num < mMaterial.material[i].itemNum)
				{
					string nameByID = UEGlobal.GetDataMan().GetNameByID(ID_SPACE.ID_SPACE_ESSENCE, mMaterial.material[i].itemId);
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIP_UPGRADE_NOENOUGH_ITEM"), nameByID));
					return false;
				}
			}
		}
		if (!UEGlobal.GetHostTreasure().CheckMoney(mNeedMoney, true))
		{
			return false;
		}
		return true;
	}

	private void PackBtnOnClick()
	{
		UpdateBagEuipInfo();
		if (PackNode != null)
		{
			PackNode.Show(true);
		}
		if (NoEquipTip != null)
		{
			NoEquipTip.gameObject.SetActive(false);
		}
		if (MaterialNode != null)
		{
			MaterialNode.Show(false);
		}
		if (NoUpgradeTip != null)
		{
			NoUpgradeTip.Show(false);
		}
	}

	private void PackCloseBtnOnClick()
	{
		UpdateCenterInfo(false);
	}
}
