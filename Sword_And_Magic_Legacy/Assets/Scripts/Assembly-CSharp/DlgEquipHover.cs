using System.Collections.Generic;

public class DlgEquipHover : DlgPanel
{
	public enum TweenGroupID
	{
		None = 0,
		InitAll = 1,
		InitAllWithoutSuit = 2,
		InitAllWithoutPack = 3,
		InitAllWithoutBoth = 4,
		ShowSuitWithPack = 5,
		ShowSuitWithoutPack = 6,
		HideSuitWithPack = 7,
		HideSuitWithoutPack = 8,
		ShowCompare = 9
	}

	public enum From
	{
		Equipment = 0,
		EquipPack = 1,
		DlgEquip = 2,
		OtherOwnEquip = 3,
		Other = 4
	}

	public UEIvtrEquip CurEquip;

	public UEIvtrEquip DestEquip;

	private EQUIPMENT_SLOT mEquipmentSlot;

	private From mFrom;

	private UIDataIvtrItem mItemData;

	private int mEquipPackSlot;

	public void Init(UEIvtrEquip curEquip, From from, EQUIPMENT_SLOT equipmentSlot = EQUIPMENT_SLOT.INVALID, int equipPackSlot = -1)
	{
		if (equipPackSlot >= 0 && from == From.DlgEquip)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
			if (hostPack != null && hostPack.GetItem(equipPackSlot) != curEquip)
			{
				return;
			}
		}
		mEquipmentSlot = equipmentSlot;
		mEquipPackSlot = equipPackSlot;
		mFrom = from;
		List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
		UIDataIvtrItem uIDataIvtrItem = null;
		for (int i = 0; i < lstIvtrItem.Count; i++)
		{
			if (lstIvtrItem[i].tid == curEquip.Tid)
			{
				uIDataIvtrItem = lstIvtrItem[i];
			}
		}
		DlgEquipHoverSuit dialog = GetDialog<DlgEquipHoverSuit>();
		if (dialog != null)
		{
			dialog.Hide();
		}
		UpdateEquip(curEquip, mFrom == From.Equipment, true, mEquipPackSlot);
		PlayInitTween();
	}

	public void UpdateEquip(UEIvtrEquip curEquip, bool updateFromEquipment = false, bool isInit = false, int packSlot = 0)
	{
		CurEquip = curEquip;
		DestEquip = UIUtility.GetDestEquip(CurEquip);
		mEquipPackSlot = packSlot;
		List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
		UIDataIvtrItem itemData = null;
		for (int i = 0; i < lstIvtrItem.Count; i++)
		{
			if (lstIvtrItem[i].tid == curEquip.Tid)
			{
				itemData = lstIvtrItem[i];
				break;
			}
		}
		DlgEquipHoverMsg dialog = GetDialog<DlgEquipHoverMsg>();
		if (dialog != null)
		{
			dialog.Init(CurEquip, itemData);
		}
		DlgEquipHoverCompare dialog2 = GetDialog<DlgEquipHoverCompare>();
		bool flag = false;
		bool flag2 = false;
		if (dialog2 != null)
		{
			flag = dialog2.IsShow();
			if (dialog != null)
			{
				if (updateFromEquipment)
				{
					dialog2.Hide();
				}
				else
				{
					dialog2.Show();
					dialog2.Init(CurEquip, DestEquip);
				}
			}
			flag2 = dialog2.IsShow();
		}
		DlgItemHoverLink dialog3 = GetDialog<DlgItemHoverLink>();
		if (dialog3 != null)
		{
			dialog3.Init(curEquip, itemData);
			if (updateFromEquipment)
			{
				if (mFrom == From.Other || mFrom == From.Equipment)
				{
					dialog3.Show(true);
				}
				else
				{
					dialog3.Show(false);
				}
			}
			else
			{
				dialog3.Show(false);
			}
		}
		DlgEquipHoverOperation dialog4 = GetDialog<DlgEquipHoverOperation>();
		if (dialog4 != null)
		{
			dialog4.SetEquipPackSlot(mEquipPackSlot, (int)mEquipmentSlot);
			if (mFrom == From.Equipment)
			{
				if (updateFromEquipment)
				{
					dialog4.Hide();
				}
				else
				{
					dialog4.Show();
					dialog4.ShowPutOn();
				}
			}
			else if (mFrom == From.EquipPack || mFrom == From.DlgEquip)
			{
				dialog4.Show();
				if (curEquip.CanBeAuctioned() && !UEGlobal.IsLimited(30))
				{
					dialog4.ShowAll();
				}
				else
				{
					dialog4.ShowAllButAuction();
				}
			}
			else if (mFrom == From.Other)
			{
				dialog4.Hide();
			}
			else if (mFrom == From.OtherOwnEquip)
			{
				dialog4.ShowPutOnAndDecompse();
			}
			dialog4.UpdateBtn();
		}
		HandleShowFromOther();
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		if (CurEquip != null && CurEquip.SuiteConfID != 0)
		{
			flag5 = true;
		}
		if (CurEquip != null)
		{
			UEIvtrEquipSoul inlayEquipSoul = curEquip.GetInlayEquipSoul();
			if (inlayEquipSoul != null)
			{
				List<SuiteInfo> suitProp = inlayEquipSoul.GetSuitProp();
				if (suitProp != null && suitProp.Count > 0)
				{
					flag5 = true;
				}
			}
		}
		DlgEquipHoverSuit dialog5 = GetDialog<DlgEquipHoverSuit>();
		if (dialog5 != null)
		{
			flag3 = dialog5.IsShow();
			if (flag5)
			{
				if (CurEquip.SuiteConfID != 0)
				{
					string suitename;
					string[] equipnames;
					string[] addondescs;
					CurEquip.GetSuiteEquipDesc(out suitename, out equipnames, out addondescs);
					dialog5.SetAddonEquipDescs(suitename, equipnames, addondescs);
				}
				dialog5.SetSoulSuiteInfo(CurEquip);
				dialog5.Show();
			}
			else
			{
				dialog5.Hide();
			}
			flag4 = dialog5.IsShow();
		}
		DlgEquipHoverPack dialog6 = GetDialog<DlgEquipHoverPack>();
		if (dialog6 != null)
		{
			if (mFrom == From.Equipment)
			{
				dialog6.Show();
				dialog6.Init(mEquipmentSlot);
			}
			else if (mFrom == From.EquipPack || mFrom == From.DlgEquip)
			{
				dialog6.Show();
				dialog6.Init(mEquipmentSlot);
				dialog6.SelectEquip(mEquipPackSlot);
			}
			else
			{
				dialog6.Hide();
			}
		}
		if (isInit)
		{
			return;
		}
		if (!flag && flag2)
		{
			PlayTween(TweenGroupID.ShowCompare);
		}
		bool flag6 = false;
		dialog6 = GetDialog<DlgEquipHoverPack>();
		if (dialog6 != null)
		{
			flag6 = dialog6.IsShow();
		}
		if (flag6)
		{
			if (!flag3 && flag4)
			{
				PlayTween(TweenGroupID.ShowSuitWithPack);
			}
			else if (flag3 && !flag4)
			{
				PlayTween(TweenGroupID.HideSuitWithPack);
			}
		}
		else if (!flag3 && flag4)
		{
			PlayTween(TweenGroupID.ShowSuitWithoutPack);
		}
		else if (flag3 && !flag4)
		{
			PlayTween(TweenGroupID.HideSuitWithoutPack);
		}
	}

	private void PlayInitTween()
	{
		bool flag = false;
		bool flag2 = false;
		DlgEquipHoverPack dialog = GetDialog<DlgEquipHoverPack>();
		if (dialog != null)
		{
			flag2 = dialog.IsShow();
		}
		DlgEquipHoverSuit dialog2 = GetDialog<DlgEquipHoverSuit>();
		if (dialog2 != null)
		{
			flag = dialog2.IsShow();
		}
		if (flag && flag2)
		{
			PlayTween(TweenGroupID.InitAll);
		}
		else if (!flag && flag2)
		{
			PlayTween(TweenGroupID.InitAllWithoutSuit);
		}
		else if (flag && !flag2)
		{
			PlayTween(TweenGroupID.InitAllWithoutPack);
		}
		else
		{
			PlayTween(TweenGroupID.InitAllWithoutBoth);
		}
	}

	private void HandleShowFromOther()
	{
		if (mFrom != From.Other)
		{
			return;
		}
		DlgEquipHoverCompare dialog = GetDialog<DlgEquipHoverCompare>();
		if (dialog == null)
		{
			return;
		}
		DlgEquipHoverOperation dialog2 = GetDialog<DlgEquipHoverOperation>();
		if (dialog2 == null)
		{
			return;
		}
		DlgItemHoverLink dialog3 = GetDialog<DlgItemHoverLink>();
		if (!(dialog3 == null))
		{
			if (CurEquip.DetailDataReady)
			{
				dialog3.Show(false);
				dialog.Show(true);
				dialog2.Show(true);
				dialog2.ShowSwitch();
			}
			else
			{
				dialog3.Show(true);
				dialog.Show(false);
				dialog2.Hide();
			}
		}
	}

	public void PlayTween(TweenGroupID groupId)
	{
		UEUITools.PlayTween(base.gameObject, (int)groupId);
	}
}
