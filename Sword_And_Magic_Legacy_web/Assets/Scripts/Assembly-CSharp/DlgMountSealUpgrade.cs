using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgMountSealUpgrade : DlgPanel
{
	public enum SlotUpgradeResult
	{
		NoChange = 0,
		LevelUp = 1,
		QualityUp = 2,
		Count = 3
	}

	private enum UpGradeState
	{
		Unknown = 0,
		CanUpdate = 1,
		NotEnough = 2,
		Full = 3
	}

	private UpGradeState upGradeBtnstate;

	public DlgScrollView LeftScrollView;

	public DlgGridView MountEquipSlotGridView;

	public UILabel TitleLabel;

	public GameObject Attribute_Node;

	public DlgMountEquipSlotItem SelectSlotItem;

	public UILabel MountSealAddOn1_Label;

	public UILabel MountSealAddOn2_Label;

	public UILabel MountSealAddOn3_Label;

	public UILabel MountSealAddon4_Label;

	public GameObject FullLevel_Node;

	public DlgButton MountSealUpgrade_Btn;

	public DlgButton MountSealSelect_Btn;

	public DlgButton MountSealUpgradeItem_Btn;

	public UISprite MountSealUpgradeItem_Sprite;

	public UILabel MountSealUpgradeItemNum_Label;

	public DlgButton MountSealUpgradeItem2_Btn;

	public UISprite MountSealUpgradeItem2_Sprite;

	public UILabel MountSealUpgradeItemNum2_Label;

	public DlgButton MountSealUpgradeItem1Ico_Btn;

	public DlgButton MountSealUpgradeItem2Ico_Btn;

	public GameObject UpgradeEffect_Node;

	public UISprite UpgradeSlider;

	public UISprite ActiveSlider;

	public UILabel CurrentLevel;

	public UILabel MaxLevel;

	public GameObject MountSealUpgradeSlotHalo;

	public Transform EffectNode;

	public string UpgradeEffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private int mCurSelMountID;

	private int mSlot;

	private UEHostMount mMount;

	private UEMountMan mountMan;

	private UEMountSealMan sealMan;

	private List<MountCell> typeMountData = new List<MountCell>();

	private MountDisPlayType cachedDisPlayType = MountDisPlayType.All;

	public override void OnInit()
	{
		base.OnInit();
		InitUIConfig();
		RefreshSelectSlotToEmpty();
		if (TitleLabel != null)
		{
			TitleLabel.text = null;
		}
	}

	private void InitUIConfig()
	{
		mMount = UEGlobal.GetHostMount();
		mountMan = UEGlobal.GetMountMan();
		sealMan = UEGlobal.GetMountSealMan();
		if (mMount != null && sealMan != null && mountMan != null)
		{
			if (MountSealUpgrade_Btn != null)
			{
				MountSealUpgrade_Btn.SetOnClickCallback(OnUpgradeBtnCallBack);
			}
			if (MountSealSelect_Btn != null)
			{
				MountSealSelect_Btn.SetOnClickCallback(OnSelectBtnCallBack);
			}
			if (MountSealUpgradeItem_Btn != null)
			{
				MountSealUpgradeItem_Btn.SetOnClickCallback(OnUpgradeItemBtnCallBack);
			}
			if (MountSealUpgradeItem2_Btn != null)
			{
				MountSealUpgradeItem2_Btn.SetOnClickCallback(OnUpgradeItem2BtnCallBack);
			}
			if (MountSealUpgradeItem1Ico_Btn != null)
			{
				MountSealUpgradeItem1Ico_Btn.SetOnClickCallback(OnUpgradeItem1IcoBtnCallBack);
			}
			if (MountSealUpgradeItem2Ico_Btn != null)
			{
				MountSealUpgradeItem2Ico_Btn.SetOnClickCallback(OnUpgradeItem2IcoBtnCallBack);
			}
		}
	}

	public void InitDisPlayDataAndPanel(MountDisPlayType disPlayType = MountDisPlayType.All)
	{
		mCurSelMountID = 0;
		mSlot = 0;
		RefreshCacheData(disPlayType);
		if (typeMountData == null)
		{
			return;
		}
		int count = typeMountData.Count;
		int num = GetFirstCanDo();
		if (!(LeftScrollView != null))
		{
			return;
		}
		if (count <= 0)
		{
			LeftScrollView.Init(0, null);
			LeftScrollView.UpdateView();
			return;
		}
		LeftScrollView.Init(count, OnCreateScrollCell, OnSelectCell);
		if (num < 0 || num >= count)
		{
			num = 0;
		}
		LeftScrollView.UpdateView(num);
	}

	private void RefreshCacheData(MountDisPlayType disPlayType = MountDisPlayType.All)
	{
		if (mountMan == null || mountMan.cellData == null)
		{
			return;
		}
		mountMan.DataRefresh();
		mountMan.SortCellDataForSeal();
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		if (lstMount == null)
		{
			return;
		}
		cachedDisPlayType = disPlayType;
		List<MountCell> cellData = mountMan.cellData;
		typeMountData.Clear();
		MountCell mountCell = null;
		UIDataMount uIDataMount = null;
		if (disPlayType == MountDisPlayType.All)
		{
			int i = 0;
			for (int count = cellData.Count; i < count; i++)
			{
				typeMountData.Add(cellData[i]);
			}
			return;
		}
		int j = 0;
		for (int count2 = cellData.Count; j < count2; j++)
		{
			mountCell = cellData[j];
			int k = 0;
			for (int count3 = lstMount.Count; k < count3; k++)
			{
				uIDataMount = lstMount[k];
				if (uIDataMount.tid == mountCell.mountID && disPlayType == (MountDisPlayType)uIDataMount.disPlayType)
				{
					typeMountData.Add(cellData[j]);
				}
			}
		}
	}

	public int GetFirstCanDo()
	{
		UEMountMan uEMountMan = UEGlobal.GetMountMan();
		if (uEMountMan == null)
		{
			return -1;
		}
		if (sealMan == null)
		{
			return -1;
		}
		int firstCanEquipMountId = sealMan.GetFirstCanEquipMountId(cachedDisPlayType);
		if (firstCanEquipMountId > 0 && typeMountData != null)
		{
			for (int i = 0; i < typeMountData.Count; i++)
			{
				if (typeMountData[i] != null && typeMountData[i].mountID == firstCanEquipMountId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private int GetCellIndexByMountId(int mountID)
	{
		if (typeMountData != null)
		{
			for (int i = 0; i < typeMountData.Count; i++)
			{
				if (typeMountData[i] != null && mountID == typeMountData[i].mountID)
				{
					return i;
				}
			}
		}
		return 0;
	}

	public void OnSlotUpgradeMsg(SlotUpgradeResult result, UEGSS2CMountEquipSlotCultivateRe cmd, bool showNotify = true)
	{
		if (cmd != null && cmd.mountId == mCurSelMountID && cmd.slot == mSlot)
		{
			switch (result)
			{
			case SlotUpgradeResult.LevelUp:
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_UPGRADE_SUCCESS"));
				RefreshSelectSlotUpgradeInfo();
				break;
			case SlotUpgradeResult.QualityUp:
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_UPGRADE_SUCCESS2"));
				RefreshWhenQualityUp();
				PlayMountEquipEffect();
				break;
			case SlotUpgradeResult.NoChange:
				break;
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshSelectSlotUpgradeInfo();
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgMountSealUpgradeCell dlgMountSealUpgradeCell = item as DlgMountSealUpgradeCell;
		if (dlgMountSealUpgradeCell != null && mountMan != null && typeMountData != null && typeMountData.Count > index && index >= 0 && typeMountData[index] != null)
		{
			dlgMountSealUpgradeCell.Init(index, typeMountData[index]);
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (mMount != null && sealMan != null && mountMan != null && index >= 0 && typeMountData != null && index < typeMountData.Count && typeMountData[index] != null)
		{
			mCurSelMountID = typeMountData[index].mountID;
			RefreshMountEquipSlot();
		}
	}

	public void OnCreateMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mMount == null || sealMan == null || mountMan == null)
		{
			return;
		}
		DlgMountEquipSlotItem component = item.GetComponent<DlgMountEquipSlotItem>();
		if (component != null && mMount.GetMountEquipSlotQuilty(mCurSelMountID) != null && mMount.GetMountEquipSlotQuilty(mCurSelMountID).Count > index)
		{
			component.Init(index, (int)mMount.GetMountEquipSlotQuilty(mCurSelMountID)[index]);
			UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
			if (unlockMountInfo != null && unlockMountInfo.MountEquipId != null && unlockMountInfo.MountEquipId.Length > index)
			{
				component.SetGemId((uint)unlockMountInfo.MountEquipId[index]);
			}
			else
			{
				component.SetGemId(0u);
			}
		}
	}

	public void OnSelectMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mMount != null && sealMan != null && mountMan != null)
		{
			mSlot = index;
			if (mountMan.CanEquipInMountAboutSlot(mCurSelMountID, true, false))
			{
				RefreshSelectSlotUpgradeInfo();
			}
			else
			{
				RefreshSelectSlotToEmpty();
			}
		}
	}

	public void OnLongSelectMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mMount != null && sealMan != null && mountMan != null)
		{
			int mountEquipIdBySlotPos = mMount.GetMountEquipIdBySlotPos(mCurSelMountID, index);
			if (mountEquipIdBySlotPos > 0)
			{
				UIUtility.ShowIvtrItemHover((uint)mountEquipIdBySlotPos);
			}
		}
	}

	public void RefreshMountEquipSlot()
	{
		if (TitleLabel != null && mMount != null)
		{
			TitleLabel.text = mMount.GetCellName(mCurSelMountID);
		}
		if (MountEquipSlotGridView != null)
		{
			MountEquipSlotGridView.Clear();
			int slotCount = (mMount != null && mMount.GetMountEquipSlotQuilty(mCurSelMountID) != null) ? mMount.GetMountEquipSlotQuilty(mCurSelMountID).Count : 5;
			MountEquipSlotGridView.Init(slotCount, OnCreateMountEquipSlotCell, OnSelectMountEquipSlotCell);
			MountEquipSlotGridView.SetOnLongPressCallback(OnLongSelectMountEquipSlotCell);
			MountEquipSlotGridView.UpdateView();
			RefreshSelectSlotToEmpty();
		}
	}

	public void RefreshSelectSlotUpgradeInfo()
	{
		bool flag = false;
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		MOUNT_EQUIP_ESSENCE mOUNT_EQUIP_ESSENCE = null;
		if (unlockMountInfo != null && unlockMountInfo.MountEquipId != null)
		{
			if (mSlot >= 0 && mSlot < unlockMountInfo.MountEquipId.Length)
			{
				SelectSlotItem.Init(0, unlockMountInfo.quality[mSlot]);
				SelectSlotItem.SetGemId((uint)unlockMountInfo.MountEquipId[mSlot]);
				DATA_TYPE dt;
				mOUNT_EQUIP_ESSENCE = UEGlobal.GetDataMan().GetData((uint)unlockMountInfo.MountEquipId[mSlot], ID_SPACE.ID_SPACE_ESSENCE, out dt) as MOUNT_EQUIP_ESSENCE;
				if (mOUNT_EQUIP_ESSENCE != null)
				{
					flag = true;
				}
				if (MountSealAddOn1_Label == null || MountSealAddOn2_Label == null || MountSealAddOn3_Label == null || MountSealAddon4_Label == null || MountSealUpgradeItem_Sprite == null || MountSealUpgradeItemNum_Label == null || MountSealUpgrade_Btn == null || MountSealUpgradeItem_Btn == null || MountSealUpgradeItem2_Btn == null || MountSealUpgradeItem2_Sprite == null || MountSealUpgradeItemNum2_Label == null)
				{
					return;
				}
				if (MountSealUpgradeSlotHalo != null)
				{
					MountSealUpgradeSlotHalo.SetActive(true);
				}
				MOUNT_CONFIG mOUNT_CONFIG = UEGlobal.GetDataMan().GetData((uint)unlockMountInfo.MountID, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_CONFIG;
				if (mOUNT_CONFIG == null)
				{
					UELogMan.LogError("cannot find the Mount Template with Tid:" + unlockMountInfo.MountID);
					RefreshSelectSlotToEmpty();
					return;
				}
				MOUNT_EQUIP_SLOT_UPGRADE_CONFIG mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = null;
				if (mOUNT_CONFIG != null && mOUNT_CONFIG.mount_slot != null && mOUNT_CONFIG.mount_slot.Length > mSlot)
				{
					mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mOUNT_CONFIG.mount_slot[mSlot].upgrade_cfg_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_EQUIP_SLOT_UPGRADE_CONFIG;
				}
				if (mOUNT_EQUIP_SLOT_UPGRADE_CONFIG != null)
				{
					if (Attribute_Node != null)
					{
						Attribute_Node.SetActive(true);
					}
					int num = unlockMountInfo.cultivate_num[mSlot];
					if (num < 0)
					{
						num = 0;
					}
					if (num >= mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size)
					{
						num = mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size;
					}
					int num2 = 0;
					if (num <= 0)
					{
						num2 = 0;
						MountSealAddOn1_Label.text = UEGlobal.GetString("MOUNT_SEAL_PLEASE_LEVELUP2");
						MountSealAddOn2_Label.text = UEGlobal.GetString("MOUNT_SEAL_PLEASE_LEVELUP");
						MountSealAddOn3_Label.text = string.Format(UEGlobal.GetString("MOUNT_SLOT_ADDON"), mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[0].percent);
						MountSealAddon4_Label.text = UEGlobal.GetString("MOUNT_SEAL_PLEASE_LEVELUP3");
						SetUpgradeItem(mOUNT_EQUIP_SLOT_UPGRADE_CONFIG, 0);
					}
					else
					{
						int num3 = num - 1;
						int num4 = mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num3].level - 1;
						int num5 = num4;
						int num6 = num + 1;
						if (flag)
						{
							int level = mOUNT_EQUIP_ESSENCE.level;
							for (int num7 = num3; num7 >= 0; num7--)
							{
								int level2 = mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num7].level;
								if (level >= level2)
								{
									num5 = num7;
									break;
								}
							}
							num2 = num5 + 1;
							MountSealAddOn1_Label.text = string.Format(UEGlobal.GetString("MOUNT_SLOT_ADDON"), mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num5].percent);
						}
						else
						{
							num2 = 0;
							MountSealAddOn1_Label.text = UEGlobal.GetString("MOUNT_SEAL_PLEASE_EQUIP");
						}
						MountSealAddOn2_Label.text = string.Format(UEGlobal.GetString("MOUNT_SLOT_ADDON"), mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num3].percent);
						if (num6 > mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size)
						{
							MountSealAddOn3_Label.text = UEGlobal.GetString("MOUNT_SEAL_FULLLEVEL");
							upGradeBtnstate = UpGradeState.Full;
							MountSealUpgradeItem_Btn.Hide();
							MountSealUpgradeItemNum_Label.text = null;
							MountSealUpgradeItem_Sprite.spriteName = null;
							MountSealUpgradeItem2_Btn.Hide();
							MountSealUpgradeItemNum2_Label.text = null;
							MountSealUpgradeItem2_Sprite.spriteName = null;
						}
						else
						{
							MountSealAddOn3_Label.text = string.Format(UEGlobal.GetString("MOUNT_SLOT_ADDON"), mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num3 + 1].percent);
							SetUpgradeItem(mOUNT_EQUIP_SLOT_UPGRADE_CONFIG, num3 + 1);
						}
						if (num3 < mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info.Length)
						{
							int level3 = mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num3].level;
							MountSealAddon4_Label.text = string.Format(UEGlobal.GetString("MOUNT_SEAL_LEVEL"), level3);
						}
						else
						{
							MountSealAddon4_Label.text = null;
						}
					}
					RefreshSlotLevel(num, num2, mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size);
					RefreshUpgradeBtn();
				}
				else
				{
					RefreshSelectSlotToEmpty();
					UELogMan.LogError("Cannot Find the MountSlot Template from the Mount Template. The Mount Template has a Name: " + mOUNT_CONFIG.name + ". Slot index:" + mSlot + ". mount slot ID: " + mOUNT_CONFIG.mount_slot[mSlot].upgrade_cfg_id);
				}
			}
			else
			{
				RefreshSelectSlotToEmpty();
			}
		}
		else
		{
			RefreshSelectSlotToEmpty();
		}
	}

	private void SetUpgradeItem(MOUNT_EQUIP_SLOT_UPGRADE_CONFIG config, int Index)
	{
		if (config == null || (config != null && config.info == null) || (config != null && config.info != null && config.cultivate_size <= Index))
		{
			MountSealUpgradeItem_Sprite.spriteName = null;
			MountSealUpgradeItemNum_Label.text = null;
			MountSealUpgradeItem_Btn.Hide();
			MountSealUpgradeItem2_Sprite.spriteName = null;
			MountSealUpgradeItemNum2_Label.text = null;
			MountSealUpgradeItem2_Btn.Hide();
			MountSealUpgrade_Btn.Hide();
			return;
		}
		int id = config.info[Index].id;
		int id2 = config.info[Index].id2;
		DATA_TYPE dt;
		MINION_MATERIAL_ESSENCE mINION_MATERIAL_ESSENCE = UEGlobal.GetDataMan().GetData((uint)config.info[Index].id, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
		MINION_MATERIAL_ESSENCE mINION_MATERIAL_ESSENCE2 = UEGlobal.GetDataMan().GetData((uint)config.info[Index].id2, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
		bool flag = ((mINION_MATERIAL_ESSENCE != null) ? true : false);
		bool flag2 = ((mINION_MATERIAL_ESSENCE2 != null) ? true : false);
		int num = 0;
		int num2 = 0;
		int num3 = config.info[Index].num;
		int num4 = config.info[Index].num2;
		if (!flag && !flag2)
		{
			upGradeBtnstate = UpGradeState.CanUpdate;
			MountSealUpgradeItem_Sprite.spriteName = null;
			MountSealUpgradeItemNum_Label.text = null;
			MountSealUpgradeItem_Btn.Hide();
			MountSealUpgradeItem2_Sprite.spriteName = null;
			MountSealUpgradeItemNum2_Label.text = null;
			MountSealUpgradeItem2_Btn.Hide();
		}
		else if (flag && flag2)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum((uint)config.info[0].id);
			num2 = UEGlobal.GetHostPackSet().GetItemNum((uint)config.info[0].id2);
			UEUITools.SetSpriteName(MountSealUpgradeItem_Sprite, UIUtility.GetIconName(mINION_MATERIAL_ESSENCE.item_prop.icon_path));
			UEUITools.SetSpriteName(MountSealUpgradeItem2_Sprite, UIUtility.GetIconName(mINION_MATERIAL_ESSENCE2.item_prop.icon_path));
			MountSealUpgradeItemNum_Label.text = num + "/" + num3;
			MountSealUpgradeItemNum2_Label.text = num2 + "/" + num4;
			if (num >= num3 && num2 >= num4)
			{
				upGradeBtnstate = UpGradeState.CanUpdate;
				MountSealUpgradeItem_Btn.Hide();
				MountSealUpgradeItem2_Btn.Hide();
				return;
			}
			upGradeBtnstate = UpGradeState.NotEnough;
			if (num < num3 && IsCanFastBuy(id))
			{
				MountSealUpgradeItem_Btn.Show();
			}
			else
			{
				MountSealUpgradeItem_Btn.Hide();
			}
			if (num2 < num4 && IsCanFastBuy(id2))
			{
				MountSealUpgradeItem2_Btn.Show();
			}
			else
			{
				MountSealUpgradeItem2_Btn.Hide();
			}
		}
		else if (flag && !flag2)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum((uint)config.info[Index].id);
			UEUITools.SetSpriteName(MountSealUpgradeItem_Sprite, UIUtility.GetIconName(mINION_MATERIAL_ESSENCE.item_prop.icon_path));
			MountSealUpgradeItemNum_Label.text = num + "/" + num3;
			if (num >= num3)
			{
				upGradeBtnstate = UpGradeState.CanUpdate;
				MountSealUpgradeItem_Btn.Hide();
			}
			else
			{
				upGradeBtnstate = UpGradeState.NotEnough;
				if (IsCanFastBuy(id))
				{
					MountSealUpgradeItem_Btn.Show();
				}
				else
				{
					MountSealUpgradeItem_Btn.Hide();
				}
			}
			MountSealUpgradeItem2_Sprite.spriteName = null;
			MountSealUpgradeItemNum2_Label.text = null;
			MountSealUpgradeItem2_Btn.Hide();
		}
		else
		{
			if (flag || !flag2)
			{
				return;
			}
			num2 = UEGlobal.GetHostPackSet().GetItemNum((uint)config.info[Index].id2);
			UEUITools.SetSpriteName(MountSealUpgradeItem2_Sprite, UIUtility.GetIconName(mINION_MATERIAL_ESSENCE2.item_prop.icon_path));
			MountSealUpgradeItemNum2_Label.text = num2 + "/" + num4;
			if (num2 >= num4)
			{
				MountSealUpgradeItem2_Btn.Hide();
				upGradeBtnstate = UpGradeState.CanUpdate;
			}
			else
			{
				upGradeBtnstate = UpGradeState.NotEnough;
				if (IsCanFastBuy(id2))
				{
					MountSealUpgradeItem2_Btn.Show();
				}
				else
				{
					MountSealUpgradeItem2_Btn.Hide();
				}
			}
			MountSealUpgradeItem_Sprite.spriteName = null;
			MountSealUpgradeItemNum_Label.text = null;
			MountSealUpgradeItem_Btn.Hide();
		}
	}

	private void RefreshUpgradeBtn()
	{
		if (!(MountSealUpgrade_Btn == null) && !(FullLevel_Node == null))
		{
			switch (upGradeBtnstate)
			{
			case UpGradeState.Full:
				MountSealUpgrade_Btn.Hide();
				FullLevel_Node.SetActive(true);
				break;
			case UpGradeState.CanUpdate:
			case UpGradeState.NotEnough:
				FullLevel_Node.SetActive(false);
				MountSealUpgrade_Btn.Show();
				break;
			case UpGradeState.Unknown:
				FullLevel_Node.SetActive(false);
				MountSealUpgrade_Btn.Hide();
				break;
			}
		}
	}

	private void RefreshSelectSlotToEmpty()
	{
		if (Attribute_Node != null)
		{
			Attribute_Node.SetActive(false);
		}
		if (MountSealUpgradeSlotHalo != null)
		{
			MountSealUpgradeSlotHalo.SetActive(false);
		}
		if (!(MountSealAddOn1_Label == null) && !(MountSealAddOn2_Label == null) && !(MountSealAddOn3_Label == null) && !(MountSealAddon4_Label == null) && !(MountSealUpgradeItem_Sprite == null) && !(MountSealUpgradeItemNum_Label == null) && !(MountSealUpgrade_Btn == null) && !(MountSealUpgradeItem_Btn == null))
		{
			MountSealAddOn1_Label.text = null;
			MountSealAddOn2_Label.text = null;
			MountSealAddOn3_Label.text = null;
			MountSealAddon4_Label.text = null;
			MountSealUpgradeItem_Sprite.spriteName = null;
			MountSealUpgradeItemNum_Label.text = null;
			MountSealUpgradeItem_Btn.Hide();
			MountSealUpgradeItem2_Sprite.spriteName = null;
			MountSealUpgradeItemNum2_Label.text = null;
			MountSealUpgradeItem2_Btn.Hide();
			MountSealUpgrade_Btn.Hide();
			SelectSlotItem.Init(0, 0);
			SelectSlotItem.SetGemId(0u);
			RefreshSlotLevel(0, 0, 0);
		}
	}

	private void RefreshSlotLevel(int level, int activeLevel, int cultivateSize)
	{
		if (UpgradeSlider != null)
		{
			float fillAmount = 0f;
			if (cultivateSize != 0)
			{
				fillAmount = (float)level / (float)cultivateSize;
			}
			UpgradeSlider.fillAmount = fillAmount;
		}
		if (ActiveSlider != null)
		{
			float fillAmount2 = 0f;
			if (cultivateSize != 0)
			{
				fillAmount2 = (float)activeLevel / (float)cultivateSize;
			}
			ActiveSlider.fillAmount = fillAmount2;
		}
		if (CurrentLevel != null)
		{
			CurrentLevel.text = string.Format(UEGlobal.GetString("MOUNT_SEAL_LEVEL"), level);
		}
		if (MaxLevel != null)
		{
			MaxLevel.text = string.Format(UEGlobal.GetString("MOUNT_SEAL_LEVEL"), cultivateSize);
		}
	}

	private void RefreshWhenQualityUp()
	{
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (!(LeftScrollView != null))
		{
			return;
		}
		int num = -1;
		if (mountMan == null)
		{
			return;
		}
		num = GetCellIndexByMountId(mCurSelMountID);
		if (num < 0 || num >= LeftScrollView.GetCellCount())
		{
			return;
		}
		DlgGridCell cell = LeftScrollView.GetCell(num);
		DlgMountSealUpgradeCell dlgMountSealUpgradeCell = cell as DlgMountSealUpgradeCell;
		if (!(dlgMountSealUpgradeCell != null) || typeMountData == null || typeMountData.Count <= 0 || num < 0 || num >= typeMountData.Count)
		{
			return;
		}
		dlgMountSealUpgradeCell.Init(num, typeMountData[num]);
		if (MountEquipSlotGridView != null && mSlot >= 0 && mSlot < MountEquipSlotGridView.GetCellCount())
		{
			DlgGridCell cell2 = MountEquipSlotGridView.GetCell(mSlot);
			if (cell2 != null)
			{
				OnCreateMountEquipSlotCell(cell2, mSlot);
				RefreshSelectSlotUpgradeInfo();
			}
		}
	}

	private bool IsCanFastBuy(int itemId)
	{
		UEItemPriceConf itemPriceConf = UEGlobal.GetItemPriceConf();
		int num = -1;
		if (itemPriceConf != null)
		{
			num = itemPriceConf.GetPrice(itemId);
		}
		if (num <= 0)
		{
			return false;
		}
		return true;
	}

	private void OnUpgradeBtnCallBack()
	{
		switch (upGradeBtnstate)
		{
		case UpGradeState.Full:
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_SEAL_FULL_LEVEL"));
			break;
		case UpGradeState.CanUpdate:
			UEC2SCmd.MountEquipSlotUpgrade(mCurSelMountID, mSlot);
			break;
		case UpGradeState.NotEnough:
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_SEAL_NOT_ENOUGH"));
			break;
		case UpGradeState.Unknown:
			break;
		}
	}

	private void OnSelectBtnCallBack()
	{
		DlgMountSecondPage dialog = UIManager.Instance.GetDialog<DlgMountSecondPage>();
		if (dialog != null)
		{
			dialog.SelectPanelOnlySecondLevel(1);
		}
		DlgMountSeal dialog2 = UIManager.Instance.GetDialog<DlgMountSeal>();
		int cellIndexByMountId = GetCellIndexByMountId(mCurSelMountID);
		if (dialog2 != null)
		{
			dialog2.SelectSlot(mCurSelMountID, mSlot);
		}
	}

	private void OnUpgradeItemBtnCallBack()
	{
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo == null || unlockMountInfo.MountEquipId == null || unlockMountInfo.MountEquipId.Length <= mSlot)
		{
			return;
		}
		DATA_TYPE dt;
		MOUNT_CONFIG mOUNT_CONFIG = UEGlobal.GetDataMan().GetData((uint)mCurSelMountID, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_CONFIG;
		MOUNT_EQUIP_SLOT_UPGRADE_CONFIG mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = null;
		if (mOUNT_CONFIG == null)
		{
			return;
		}
		if (mOUNT_CONFIG != null && mOUNT_CONFIG.mount_slot != null && mOUNT_CONFIG.mount_slot.Length > mSlot)
		{
			mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mOUNT_CONFIG.mount_slot[mSlot].upgrade_cfg_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_EQUIP_SLOT_UPGRADE_CONFIG;
		}
		if (mOUNT_EQUIP_SLOT_UPGRADE_CONFIG == null)
		{
			return;
		}
		int num = unlockMountInfo.cultivate_num[mSlot];
		if (num >= 0 && num < mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData((uint)mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num].id);
			}
		}
	}

	private void OnUpgradeItem2BtnCallBack()
	{
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo == null || unlockMountInfo.MountEquipId == null || unlockMountInfo.MountEquipId.Length <= mSlot)
		{
			return;
		}
		DATA_TYPE dt;
		MOUNT_CONFIG mOUNT_CONFIG = UEGlobal.GetDataMan().GetData((uint)mCurSelMountID, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_CONFIG;
		MOUNT_EQUIP_SLOT_UPGRADE_CONFIG mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = null;
		if (mOUNT_CONFIG == null)
		{
			return;
		}
		if (mOUNT_CONFIG != null && mOUNT_CONFIG.mount_slot != null && mOUNT_CONFIG.mount_slot.Length > mSlot)
		{
			mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mOUNT_CONFIG.mount_slot[mSlot].upgrade_cfg_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_EQUIP_SLOT_UPGRADE_CONFIG;
		}
		if (mOUNT_EQUIP_SLOT_UPGRADE_CONFIG == null)
		{
			return;
		}
		int num = unlockMountInfo.cultivate_num[mSlot];
		if (num >= 0 && num < mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData((uint)mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num].id2);
			}
		}
	}

	private void OnUpgradeItem1IcoBtnCallBack()
	{
		int num = -100;
		MOUNT_CONFIG mOUNT_CONFIG = null;
		MOUNT_EQUIP_SLOT_UPGRADE_CONFIG mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = null;
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo == null)
		{
			return;
		}
		if (mSlot >= 0 && mSlot < unlockMountInfo.MountEquipId.Length)
		{
			num = unlockMountInfo.cultivate_num[mSlot];
		}
		if (num < 0)
		{
			UELogMan.LogError("slot level small than 0. The mount ID is :" + unlockMountInfo.MountID + ". The Slot index is: " + mSlot);
			return;
		}
		DATA_TYPE dt;
		mOUNT_CONFIG = UEGlobal.GetDataMan().GetData((uint)unlockMountInfo.MountID, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_CONFIG;
		if (mOUNT_CONFIG == null)
		{
			UELogMan.LogError("cannot find the Mount Template with Tid:" + unlockMountInfo.MountID);
			return;
		}
		if (mOUNT_CONFIG != null && mOUNT_CONFIG.mount_slot != null && mOUNT_CONFIG.mount_slot.Length > mSlot)
		{
			mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mOUNT_CONFIG.mount_slot[mSlot].upgrade_cfg_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_EQUIP_SLOT_UPGRADE_CONFIG;
		}
		if (num < mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size)
		{
			int id = mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num].id;
			UIUtility.ShowIvtrItemHover((uint)id);
		}
	}

	private void OnUpgradeItem2IcoBtnCallBack()
	{
		int num = -100;
		MOUNT_CONFIG mOUNT_CONFIG = null;
		MOUNT_EQUIP_SLOT_UPGRADE_CONFIG mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = null;
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo == null)
		{
			return;
		}
		if (mSlot >= 0 && mSlot < unlockMountInfo.MountEquipId.Length)
		{
			num = unlockMountInfo.cultivate_num[mSlot];
		}
		if (num < 0)
		{
			UELogMan.LogError("slot level small than 0. The mount ID is :" + unlockMountInfo.MountID + ". The Slot index is: " + mSlot);
			return;
		}
		DATA_TYPE dt;
		mOUNT_CONFIG = UEGlobal.GetDataMan().GetData((uint)unlockMountInfo.MountID, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_CONFIG;
		if (mOUNT_CONFIG == null)
		{
			UELogMan.LogError("cannot find the Mount Template with Tid:" + unlockMountInfo.MountID);
			return;
		}
		if (mOUNT_CONFIG != null && mOUNT_CONFIG.mount_slot != null && mOUNT_CONFIG.mount_slot.Length > mSlot)
		{
			mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mOUNT_CONFIG.mount_slot[mSlot].upgrade_cfg_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_EQUIP_SLOT_UPGRADE_CONFIG;
		}
		if (num < mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.cultivate_size)
		{
			int id = mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num].id2;
			UIUtility.ShowIvtrItemHover((uint)id);
		}
	}

	public void PlayMountEquipEffect()
	{
		if (mMount == null || sealMan == null || mountMan == null)
		{
			return;
		}
		UEGlobal.AddUIEffect(UpgradeEffectPath, EffectNode);
		if (!(MountEquipSlotGridView != null) || mSlot < 0 || mSlot >= MountEquipSlotGridView.GetCellCount())
		{
			return;
		}
		DlgGridCell cell = MountEquipSlotGridView.GetCell(mSlot);
		if (cell != null)
		{
			DlgMountEquipSlotItem component = cell.GetComponent<DlgMountEquipSlotItem>();
			if (component != null)
			{
				component.PlayEffect();
			}
		}
	}
}
