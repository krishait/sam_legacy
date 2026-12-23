using System.Collections.Generic;
using UnityEngine;

public class DlgEquipRecast : DlgEquipmentPanel
{
	private struct BagEquipData
	{
		public UEIvtrEquip Equip;

		public int Slot;
	}

	public DlgButton PackBtn;

	public UILabel NoEquipTip;

	public DlgContainer CenterNode;

	public DlgContainer MaterialNode;

	public DlgContainer NoRecastTip;

	public DlgContainer PackNode;

	public DlgButton PackCloseBtn;

	public DlgGridView BasePropView;

	public DlgGridView AddonView;

	public DlgGridView MaterialView;

	public GameObject ReplaceMaterialNode;

	public DlgInventoryItem ReplaceMaterialItem;

	public UILabel ReplaceMaterialLabel;

	public DlgCheckBox ReplaceCheckBox;

	public DlgButton ReplaceMaterialHoverBtn;

	public DlgGridView PackView;

	public DlgButton RecastBtn;

	public UILabel MoneyLabel;

	private const int MAX_ATTRI_NUM = 3;

	private List<BagEquipData> mBagEquips;

	private List<string> mBasePropDesc;

	private List<string> mAddonDesc;

	public override void OnPostInit()
	{
		if (ReplaceMaterialHoverBtn != null)
		{
			ReplaceMaterialHoverBtn.SetOnClickCallback(ReplaceHoverOnClick);
		}
		if (ReplaceCheckBox != null)
		{
			ReplaceCheckBox.SetOnCheckCallback(ReplaceCheckBoxOnCheck);
		}
		if (RecastBtn != null)
		{
			RecastBtn.SetOnClickCallback(RecastOnClick);
		}
		if (PackBtn != null)
		{
			PackBtn.SetOnClickCallback(PackBtnOnClick);
		}
		if (PackCloseBtn != null)
		{
			PackCloseBtn.SetOnClickCallback(PackCloseBtnOnClick);
		}
		base.OnPostInit();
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
					if (uEIvtrEquip != null && uEIvtrEquip.RecastConfig != null)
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
		if (PackNode != null)
		{
			PackNode.Show(false);
		}
		SelectItem();
	}

	private void CreateAttribute(DlgGridCell cell, int index)
	{
	}

	public void RecastBack(IVTR_TYPE type, int slot)
	{
		if (mSelectIvtrType == type && slot == mSelectSlot)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(type);
			if (hostPack != null)
			{
				mSelectItem = hostPack.GetItem(slot) as UEIvtrEquip;
			}
			UpdateCenterInfo(true);
		}
	}

	public override void SelectItem()
	{
		base.SelectItem();
		UpdateCenterInfo(true);
		if (ReplaceCheckBox != null)
		{
			ReplaceCheckBox.SetChecked(false);
		}
		else
		{
			ReplaceCheckBoxOnCheck(false);
		}
	}

	private void UpdateCenterInfo(bool refreshData)
	{
		if (PackNode != null)
		{
			PackNode.Show(false);
		}
		if (mSelectItem != null && mSelectItem.RecastConfig != null)
		{
			if (CenterNode != null)
			{
				CenterNode.Show(true);
			}
			if (NoEquipTip != null)
			{
				NoEquipTip.gameObject.SetActive(false);
			}
			if (MaterialNode != null)
			{
				MaterialNode.Show(true);
			}
			if (NoRecastTip != null)
			{
				NoRecastTip.Show(false);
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
		else if (NoEquipTip != null)
		{
			NoEquipTip.text = UEGlobal.GetString("EQUIP_RECAST_NOT");
		}
	}

	private void MaterialCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(UEDataUtil.GetIvrtInfo(mSelectItem.RecastConfig.materials[index].itemId));
		}
		UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
		if (cellComponent2 != null)
		{
			cellComponent2.text = string.Format(UEGlobal.GetString("CONSUME"), mSelectItem.RecastConfig.materials[index].itemNum.ToString());
		}
		UILabel cellComponent3 = cell.GetCellComponent<UILabel>(2);
		if (cellComponent3 != null)
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			cellComponent3.text = ((hostPackSet != null) ? hostPackSet.GetItemNum(mSelectItem.RecastConfig.materials[index].itemId) : 0).ToString();
		}
	}

	private void MaterialCellSelect(DlgGridCell cell, int index)
	{
		if (mSelectItem != null && mSelectItem.RecastConfig != null)
		{
			UIUtility.ShowIvtrItemHover(mSelectItem.RecastConfig.materials[index].itemId);
		}
	}

	private void UpdateAttributeInfo()
	{
		if (mSelectItem != null)
		{
			mBasePropDesc = mSelectItem.GetBasePropDesc();
			mAddonDesc = mSelectItem.GetAddonDesc();
			if (BasePropView != null)
			{
				BasePropView.Init(mBasePropDesc.Count, BasePropCellCreate);
				BasePropView.UpdateView();
			}
			if (AddonView != null)
			{
				AddonView.Init(mAddonDesc.Count, mAddonCellCreate);
				AddonView.UpdateView();
			}
		}
	}

	private void BasePropCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mBasePropDesc[index];
		}
	}

	private void mAddonCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mAddonDesc[index];
		}
	}

	public void UpdateMaterialInfo()
	{
		if (mSelectItem != null && mSelectItem.RecastConfig != null && MaterialView != null)
		{
			MaterialView.Init(mSelectItem.RecastConfig.materials.Length, MaterialCellCreate, MaterialCellSelect);
			MaterialView.UpdateView();
			if (MoneyLabel != null)
			{
				MoneyLabel.text = mSelectItem.RecastConfig.needMoney.ToString();
			}
			if (ReplaceMaterialItem != null)
			{
				ReplaceMaterialItem.SetItem(mSelectItem.RecastConfig.replace_id);
			}
			if (ReplaceMaterialLabel != null)
			{
				ReplaceMaterialLabel.text = string.Format(UEGlobal.GetString("CONSUME"), mSelectItem.RecastConfig.replace_num);
			}
		}
	}

	private void RecastOnClick()
	{
		if (mSelectItem == null || mSelectItem.RecastConfig == null)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		int num = 0;
		bool flag = false;
		if (ReplaceCheckBox != null && ReplaceCheckBox.IsChecked())
		{
			flag = true;
			num = ((hostPackSet != null) ? hostPackSet.GetItemNum(mSelectItem.RecastConfig.replace_id) : 0);
			if (num < mSelectItem.RecastConfig.replace_num)
			{
				string nameByID = UEGlobal.GetDataMan().GetNameByID(ID_SPACE.ID_SPACE_ESSENCE, mSelectItem.RecastConfig.replace_id);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIP_UPGRADE_NOENOUGH_ITEM"), nameByID));
				return;
			}
		}
		else
		{
			flag = false;
			for (int i = 0; i < mSelectItem.RecastConfig.materials.Length; i++)
			{
				num = ((hostPackSet != null) ? hostPackSet.GetItemNum(mSelectItem.RecastConfig.materials[i].itemId) : 0);
				if (num < mSelectItem.RecastConfig.materials[i].itemNum)
				{
					string nameByID2 = UEGlobal.GetDataMan().GetNameByID(ID_SPACE.ID_SPACE_ESSENCE, mSelectItem.RecastConfig.materials[i].itemId);
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIP_UPGRADE_NOENOUGH_ITEM"), nameByID2));
					return;
				}
			}
		}
		if (UEGlobal.GetHostTreasure().CheckMoney(mSelectItem.RecastConfig.needMoney, true))
		{
			UEC2SCmd.RecastEquip(mSelectIvtrType, mSelectSlot, mSelectItem.Tid, flag);
		}
	}

	private void PackBtnOnClick()
	{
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
		if (NoRecastTip != null)
		{
			NoRecastTip.Show(false);
		}
		UpdateBagEuipInfo();
	}

	private void PackCloseBtnOnClick()
	{
		UpdateCenterInfo(false);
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

	private void ReplaceCheckBoxOnCheck(bool ischecked)
	{
		if (ReplaceMaterialNode != null)
		{
			ReplaceMaterialNode.SetActive(ischecked);
		}
		if (MaterialView != null)
		{
			MaterialView.Show(!ischecked);
		}
	}

	private void ReplaceHoverOnClick()
	{
		if (mSelectItem != null && mSelectItem.RecastConfig != null)
		{
			UIUtility.ShowIvtrItemHover(mSelectItem.RecastConfig.replace_id);
		}
	}
}
