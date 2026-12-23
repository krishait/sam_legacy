using System.Collections.Generic;
using GNET;
using UEEngine;

public class UEGSCmdIvtr
{
	public static int On_GSCmd_PLAYER_EQUIPMENT_HIDE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerEquipmentHide uEGSS2CPlayerEquipmentHide = (UEGSS2CPlayerEquipmentHide)gsCmd;
		return 0;
	}

	public static int On_GSCmd_PICKUP_ITEM(UEGSCmd gsCmd)
	{
		UEGSS2CPickupItem uEGSS2CPickupItem = (UEGSS2CPickupItem)gsCmd;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return 2;
		}
		hostPackSet.OnMsgHstPickupItem(uEGSS2CPickupItem.tid, uEGSS2CPickupItem.expire_date, uEGSS2CPickupItem.bind, uEGSS2CPickupItem.amount, uEGSS2CPickupItem.index, uEGSS2CPickupItem.slot_amount, (IVTR_TYPE)uEGSS2CPickupItem.where);
		UEIvtrItem packItem = UEGlobal.GetPackItem((IVTR_TYPE)uEGSS2CPickupItem.where, uEGSS2CPickupItem.index);
		DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshItemNum();
		}
		DlgEquip dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquip>();
		if (dialog2 != null && dialog2.IsShow())
		{
			dialog2.UpdateShow();
		}
		return 0;
	}

	public static int On_GSCmd_Self_Inventory_Data(UEGSCmd gsCmd)
	{
		UEGSS2CSelfInventoryData uEGSS2CSelfInventoryData = (UEGSS2CSelfInventoryData)gsCmd;
		IVTR_TYPE location = (IVTR_TYPE)uEGSS2CSelfInventoryData.location;
		UEInventory hostPack = UEGlobal.GetHostPack(location);
		if (hostPack == null)
		{
			return 1;
		}
		if (location == IVTR_TYPE.IVTR_EQUIPMENT)
		{
			if (UEGlobal.GetHostPlayer() != null)
			{
				UELogMan.LogMsg("Self Inventory Data!");
				UEGlobal.GetHostPlayer().UpdateEquipSkins(uEGSS2CSelfInventoryData.effectLvl);
				UEGlobal.GetHostPlayer().SetMaxActiveEffectLv(uEGSS2CSelfInventoryData.max_active_effectLvl);
				UEGlobal.GetHostPlayer().SetMaxEffectLv(uEGSS2CSelfInventoryData.max_effectLvl);
			}
		}
		else
		{
			hostPack.ResetItems(uEGSS2CSelfInventoryData.inv_size, uEGSS2CSelfInventoryData.content);
		}
		return 0;
	}

	public static int On_GSCmd_Self_Inventory_Detail_Data(UEGSCmd gsCmd)
	{
		UEGSS2CSelfInventoryDetailData uEGSS2CSelfInventoryDetailData = (UEGSS2CSelfInventoryDetailData)gsCmd;
		IVTR_TYPE location = (IVTR_TYPE)uEGSS2CSelfInventoryDetailData.location;
		UEInventory hostPack = UEGlobal.GetHostPack(location);
		if (hostPack == null)
		{
			return 0;
		}
		hostPack.ResetWithDetailData(uEGSS2CSelfInventoryDetailData.inv_size, uEGSS2CSelfInventoryDetailData.content);
		if (location == IVTR_TYPE.IVTR_EQUIPMENT && UEGlobal.GetHostPlayer() != null)
		{
			UELogMan.LogMsg("Self Inventory Detail Data!");
			UEGlobal.GetHostPlayer().UpdateEquipSkins(uEGSS2CSelfInventoryDetailData.effectLvl);
			UEGlobal.GetHostPlayer().SetMaxActiveEffectLv(uEGSS2CSelfInventoryDetailData.max_active_effectLvl);
			UEGlobal.GetHostPlayer().SetMaxEffectLv(uEGSS2CSelfInventoryDetailData.max_effectLvl);
			if (UEGlobal.GetHostPlayerLevel() < 30)
			{
				UIUtility.CheckBetterEquip();
			}
		}
		return 0;
	}

	public static int On_GSCmd_Swap_Item(UEGSCmd gsCmd)
	{
		UEGSS2CSwapItem uEGSS2CSwapItem = (UEGSS2CSwapItem)gsCmd;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			IVTR_TYPE location = (IVTR_TYPE)uEGSS2CSwapItem.location1;
			IVTR_TYPE location2 = (IVTR_TYPE)uEGSS2CSwapItem.location2;
			if (location == location2)
			{
				UEInventory pack = hostPackSet.GetPack(location);
				pack.SwapItem(uEGSS2CSwapItem.index1, uEGSS2CSwapItem.index2);
			}
			else
			{
				hostPackSet.SwapItemBetweenPack(location, location2, uEGSS2CSwapItem.index1, uEGSS2CSwapItem.index2);
			}
			if (location == IVTR_TYPE.IVTR_EQUIPMENT || location2 == IVTR_TYPE.IVTR_EQUIPMENT)
			{
				if (UEGlobal.GetHostPlayer() != null)
				{
					UEGlobal.GetHostPlayer().UpdateEquipSkins(uEGSS2CSwapItem.effectLvl);
				}
				DlgSkin dialog = UEGlobal.GetUIMan().GetDialog<DlgSkin>();
				if (dialog != null)
				{
					dialog.Refresh();
				}
				DlgEquip dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquip>();
				if (dialog2 != null)
				{
					dialog2.UpdateShow(true);
				}
				UEIvtrEquip uEIvtrEquip = null;
				UEIvtrEquip uEIvtrEquip2 = null;
				if (location == IVTR_TYPE.IVTR_EQUIPMENT)
				{
					uEIvtrEquip = hostPackSet.GetItem(location, uEGSS2CSwapItem.index1) as UEIvtrEquip;
					uEIvtrEquip2 = hostPackSet.GetItem(location2, uEGSS2CSwapItem.index2) as UEIvtrEquip;
				}
				else if (location2 == IVTR_TYPE.IVTR_EQUIPMENT)
				{
					uEIvtrEquip = hostPackSet.GetItem(location2, uEGSS2CSwapItem.index2) as UEIvtrEquip;
					uEIvtrEquip2 = hostPackSet.GetItem(location, uEGSS2CSwapItem.index1) as UEIvtrEquip;
				}
				if (uEIvtrEquip2 != null && uEIvtrEquip != null && uEIvtrEquip.EquipProp.reinforceLv > 0)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_WEAR_SUCCESS"));
				}
			}
			DlgEquipUpgrade dialog3 = UEGlobal.GetUIMan().GetDialog<DlgEquipUpgrade>();
			if (dialog3 != null)
			{
				dialog3.PackItemSwap(location, uEGSS2CSwapItem.index1, location2, uEGSS2CSwapItem.index2);
			}
			DlgEquipRecast dialog4 = UEGlobal.GetUIMan().GetDialog<DlgEquipRecast>();
			if (dialog4 != null)
			{
				dialog4.PackItemSwap(location, uEGSS2CSwapItem.index1, location2, uEGSS2CSwapItem.index2);
			}
			DlgEquipInherit dialog5 = UEGlobal.GetUIMan().GetDialog<DlgEquipInherit>();
			if (dialog5 != null)
			{
				dialog5.PackItemSwap(location, uEGSS2CSwapItem.index1, location2, uEGSS2CSwapItem.index2);
			}
		}
		return 0;
	}

	public static int On_GSCmd_Move_Item(UEGSCmd gsCmd)
	{
		UEGSS2CMoveItem uEGSS2CMoveItem = (UEGSS2CMoveItem)gsCmd;
		UEInventory hostEquipPack = UEGlobal.GetHostEquipPack();
		if (hostEquipPack != null)
		{
			hostEquipPack.MoveItem(uEGSS2CMoveItem.src, uEGSS2CMoveItem.dest, uEGSS2CMoveItem.count);
		}
		DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshItemNum();
		}
		return 0;
	}

	public static int On_GSCmd_Unlock_Inventory_Slot(UEGSCmd gsCmd)
	{
		UEGSS2CUnlockInventorySlot uEGSS2CUnlockInventorySlot = (UEGSS2CUnlockInventorySlot)gsCmd;
		if (UEGlobal.GetHostPackSet() != null)
		{
			UEGlobal.GetHostPackSet().FreezeItem((IVTR_TYPE)uEGSS2CUnlockInventorySlot.where, uEGSS2CUnlockInventorySlot.index, false);
		}
		return 0;
	}

	public static int On_GSCmd_Move_Multi_Item(UEGSCmd gsCmd)
	{
		UEGSS2CMoveMultiItem uEGSS2CMoveMultiItem = (UEGSS2CMoveMultiItem)gsCmd;
		UEInventory uEInventory = ((UEGlobal.GetHostPackSet() == null) ? null : UEGlobal.GetHostPackSet().GetPack((IVTR_TYPE)uEGSS2CMoveMultiItem.where));
		if (uEInventory == null)
		{
			return 0;
		}
		if (uEGSS2CMoveMultiItem.req_ok_count <= 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARRANGE_PACK_SERVER_ERROR"));
		}
		for (int i = 0; i < uEGSS2CMoveMultiItem.req_ok_count; i++)
		{
			uEInventory.MoveItem(uEGSS2CMoveMultiItem.req[i].src_index, uEGSS2CMoveMultiItem.req[i].dst_index, uEGSS2CMoveMultiItem.req[i].amount);
		}
		uEInventory.UnfreezeAllItems();
		DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshItemNum();
		}
		if (UEGlobal.GetHostPackSet() != null)
		{
			UEGlobal.GetHostPackSet().SortInventory((IVTR_TYPE)uEGSS2CMoveMultiItem.where);
		}
		return 0;
	}

	public static int On_GSCmd_Sort_Inventory(UEGSCmd gsCmd)
	{
		UEGSS2CSortInventory uEGSS2CSortInventory = (UEGSS2CSortInventory)gsCmd;
		UEInventory uEInventory = ((UEGlobal.GetHostPackSet() == null) ? null : UEGlobal.GetHostPackSet().GetPack((IVTR_TYPE)uEGSS2CSortInventory.where));
		if (uEInventory == null)
		{
			return 0;
		}
		List<SortIvtrItem> list = new List<SortIvtrItem>();
		for (int i = 0; i < uEGSS2CSortInventory.req.Length; i++)
		{
			SortIvtrItem item = new SortIvtrItem(uEGSS2CSortInventory.req[i].srcIndex, uEGSS2CSortInventory.req[i].dstIndex);
			list.Add(item);
		}
		uEInventory.SortItem(list);
		return 0;
	}

	public static int On_GSCmd_Self_Item_Info(UEGSCmd gsCmd)
	{
		UEGSS2CSelfItemInfo uEGSS2CSelfItemInfo = gsCmd as UEGSS2CSelfItemInfo;
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEGlobal.GetHostPlayer().SetMaxEffectLv(uEGSS2CSelfItemInfo.effectLvl);
		}
		IVTR_TYPE iVTR_TYPE = (IVTR_TYPE)uEGSS2CSelfItemInfo.where;
		UEInventory uEInventory = ((UEGlobal.GetHostPackSet() == null) ? null : UEGlobal.GetHostPackSet().GetPack(iVTR_TYPE));
		if (uEGSS2CSelfItemInfo.tid == -1)
		{
			uEInventory.RemoveItem(uEGSS2CSelfItemInfo.index);
			if (iVTR_TYPE == IVTR_TYPE.IVTR_EQUIPMENT)
			{
			}
			return 0;
		}
		UEIvtrItem uEIvtrItem = uEInventory.GetItem(uEGSS2CSelfItemInfo.index);
		bool flag = false;
		if (uEIvtrItem == null || uEIvtrItem.Tid != uEGSS2CSelfItemInfo.tid)
		{
			uEIvtrItem = UEIvtrItem.CreateItem((uint)uEGSS2CSelfItemInfo.tid, (uint)uEGSS2CSelfItemInfo.expire_date, (int)uEGSS2CSelfItemInfo.count);
			uEInventory.PutItem(uEGSS2CSelfItemInfo.index, uEIvtrItem);
		}
		else
		{
			flag = uEIvtrItem.BindState != (uint)uEGSS2CSelfItemInfo.state;
			uEIvtrItem.Count = (int)uEGSS2CSelfItemInfo.count;
		}
		bool flag2 = !uEIvtrItem.DetailDataReady && uEIvtrItem.IsEquipment();
		bool flag3 = !uEIvtrItem.DetailDataReady && uEIvtrItem.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL;
		uEIvtrItem.SetItemInfo(uEGSS2CSelfItemInfo.content);
		uEIvtrItem.BindState = (uint)uEGSS2CSelfItemInfo.state;
		uEInventory.UpdateNotify(true);
		uEInventory.InventoryItemChange();
		if (flag && !uEIvtrItem.IsEquipment())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BIND_SUCCEED"));
			UEGlobal.GetUIMan().CloseDialog<DlgItemHover>();
			DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.UpdateShow();
			}
		}
		if (flag3)
		{
			uEIvtrItem.ShowNewTag = true;
			DlgInventory dialog2 = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
			if (dialog2 != null && dialog2.IsShow())
			{
				dialog2.UpdateShow();
			}
		}
		if (flag2 && iVTR_TYPE == IVTR_TYPE.IVTR_EQUIP_PACK)
		{
			uEIvtrItem.ShowNewTag = flag2;
			DlgInventory dialog3 = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
			if (dialog3 != null && dialog3.IsShow())
			{
				dialog3.UpdateShow();
			}
			DlgEquip dialog4 = UEGlobal.GetUIMan().GetDialog<DlgEquip>();
			if (dialog4 != null)
			{
				dialog4.UpdateShow();
			}
			if (UEGlobal.GetQuickActionMan() != null)
			{
				UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.NEW_EQUIP, (int)uEGSS2CSelfItemInfo.index);
			}
			UEGlobal.NotifyGetItem(uEIvtrItem, (int)uEGSS2CSelfItemInfo.count);
		}
		return 0;
	}

	public static int On_GSCmd_Obtain_Item(UEGSCmd gsCmd)
	{
		UEGSS2CObtainItem uEGSS2CObtainItem = (UEGSS2CObtainItem)gsCmd;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return 2;
		}
		hostPackSet.OnMsgHstPickupItem(uEGSS2CObtainItem.tid, uEGSS2CObtainItem.expire_date, (uEGSS2CObtainItem.bind != 0) ? true : false, uEGSS2CObtainItem.amount, uEGSS2CObtainItem.index, uEGSS2CObtainItem.slot_amount, (IVTR_TYPE)uEGSS2CObtainItem.where);
		DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.UpdateShow();
		}
		DlgEquipReinforce dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquipReinforce>();
		if (dialog2 != null)
		{
			dialog2.RefreshCostNum();
		}
		return 0;
	}

	public static int On_GSCmd_Player_Equip_Detail(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerEquipDetail uEGSS2CPlayerEquipDetail = (UEGSS2CPlayerEquipDetail)gsCmd;
		for (int i = 0; i < uEGSS2CPlayerEquipDetail.equip_length; i++)
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(uEGSS2CPlayerEquipDetail.equipIteams[i].tid, (uint)uEGSS2CPlayerEquipDetail.equipIteams[i].expire_date, 1);
			if (uEIvtrItem != null)
			{
				uEIvtrItem.SetItemInfo(uEGSS2CPlayerEquipDetail.equipIteams[i].content);
				uEIvtrItem.BindState = (uint)uEGSS2CPlayerEquipDetail.equipIteams[i].ProctypeState;
				uEIvtrItem.UpdateInfoMD5();
			}
			UEObserveMan.Get()._ivtrItems[i] = uEIvtrItem;
			if (UEObserveMan.Get()._ivtrItems[0] != null)
			{
				UEObserveMan.Get().Demoinfo.weaponId = UEObserveMan.Get()._ivtrItems[0].Tid;
			}
			UEObserveMan.Get().isGetIvtr = true;
		}
		if (UEObserveMan.Get().is_getAllInfo())
		{
			DlgObserveMain dlgObserveMain = UEGlobal.GetUIMan().OpenDialog<DlgObserveMain>();
		}
		return 0;
	}

	public static int On_GSCmd_Equip_Data(UEGSCmd gsCmd)
	{
		UEGSS2CEquipData uEGSS2CEquipData = (UEGSS2CEquipData)gsCmd;
		UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CEquipData.idPlayer);
		if (uEElsePlayer != null)
		{
			uint maskdel = 0u;
			uint maskadd = 0u;
			int weaponID = (int)uEGSS2CEquipData.weaponID;
			uint[] data = null;
			if (weaponID > 0)
			{
				maskadd = 1u;
				data = new uint[1] { uEGSS2CEquipData.weaponID };
			}
			uEElsePlayer.ChangeEquipments(true, uEGSS2CEquipData.effectLvl, uEGSS2CEquipData.crc, maskadd, maskdel, data);
		}
		return 0;
	}

	public static int On_GSCmd_Equip_Info_Changed(UEGSCmd gsCmd)
	{
		UEGSS2CEquipInfoChanged uEGSS2CEquipInfoChanged = (UEGSS2CEquipInfoChanged)gsCmd;
		UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CEquipInfoChanged.idPlayer);
		if (uEElsePlayer != null)
		{
			uint maskdel = 0u;
			uint maskadd = 0u;
			int weaponID = (int)uEGSS2CEquipInfoChanged.weaponID;
			uint[] data = null;
			if (weaponID > 0)
			{
				maskadd = 1u;
				data = new uint[1] { uEGSS2CEquipInfoChanged.weaponID };
			}
			uEElsePlayer.ChangeEquipments(true, uEGSS2CEquipInfoChanged.effectLvl, uEGSS2CEquipInfoChanged.crc, maskadd, maskdel, data);
		}
		return 0;
	}

	public static int On_GSCmd_Player_Change_Inventory_Size(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerChangeInventorySize uEGSS2CPlayerChangeInventorySize = (UEGSS2CPlayerChangeInventorySize)gsCmd;
		UEInventory uEInventory = ((UEGlobal.GetHostPackSet() == null) ? null : UEGlobal.GetHostPackSet().GetPack((IVTR_TYPE)uEGSS2CPlayerChangeInventorySize.location));
		if (uEInventory != null)
		{
			uEInventory.Resize(uEGSS2CPlayerChangeInventorySize.new_size);
		}
		DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshItemNum();
		}
		DlgInventoryUnlock dialog2 = UEGlobal.GetUIMan().GetDialog<DlgInventoryUnlock>();
		if (dialog2 != null)
		{
			int num = ((uEInventory != null) ? uEInventory.GetSize() : 0);
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig.max_pack_size - num > 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("PACK_EXTEND_BUY_SUCCES"));
				dialog2.InitData(specialIDConfig.max_pack_size - num);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("PACK_EXTEND_BUY_SUCCES_MAX"));
				dialog2.Close();
			}
		}
		return 0;
	}

	public static int On_GSCmd_Player_Drop_Item(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerDropItem uEGSS2CPlayerDropItem = (UEGSS2CPlayerDropItem)gsCmd;
		UEInventory hostPack = UEGlobal.GetHostPack((IVTR_TYPE)uEGSS2CPlayerDropItem.where);
		if (hostPack != null)
		{
			hostPack.RemoveItem(uEGSS2CPlayerDropItem.index, uEGSS2CPlayerDropItem.count);
			if (uEGSS2CPlayerDropItem.drop_type == 4)
			{
				string playerName = UEGlobal.GetPlayerName(uEGSS2CPlayerDropItem.drop_param, true);
				if (!string.IsNullOrEmpty(playerName))
				{
					hostPack.ShowRemoveItemChatMesseage(playerName, uEGSS2CPlayerDropItem.index, uEGSS2CPlayerDropItem.count);
				}
			}
		}
		DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshItemNum();
		}
		DlgEquip dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquip>();
		if (dialog2 != null && dialog2.IsShow())
		{
			dialog2.UpdateShow();
		}
		DlgServantInfo dialog3 = UEGlobal.GetUIMan().GetDialog<DlgServantInfo>();
		if (dialog3 != null)
		{
			dialog3.UpdateView(false);
		}
		DlgServantExpStone dialog4 = UEGlobal.GetUIMan().GetDialog<DlgServantExpStone>();
		if (dialog4 != null)
		{
			dialog4.UpdateView();
		}
		return 0;
	}

	public static int On_GsCmd_Compose_Equip_result(UEGSCmd gsCmd)
	{
		UEGSS2CEquipCompose uEGSS2CEquipCompose = (UEGSS2CEquipCompose)gsCmd;
		if (uEGSS2CEquipCompose.result == 0)
		{
			DlgEquipCompose dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipCompose>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.ComposeResult(uEGSS2CEquipCompose.equip_tid);
			}
		}
		else
		{
			string gSErrorMsg = UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CEquipCompose.result);
			if (gSErrorMsg != null && gSErrorMsg != string.Empty)
			{
				UEGlobal.ShowNotify(gSErrorMsg);
			}
		}
		return 0;
	}

	public static int On_GSCmd_Decompose_Equip_result(UEGSCmd gsCmd)
	{
		UEGSS2CEquipDecompose uEGSS2CEquipDecompose = (UEGSS2CEquipDecompose)gsCmd;
		if (uEGSS2CEquipDecompose.result == 0)
		{
			DlgEquipDecompose dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipDecompose>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.DeComposeResult(uEGSS2CEquipDecompose.products);
			}
		}
		else
		{
			string gSErrorMsg = UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CEquipDecompose.result);
			if (gSErrorMsg != null && gSErrorMsg != string.Empty)
			{
				UEGlobal.ShowNotify(gSErrorMsg);
			}
		}
		return 0;
	}

	public static int On_GSCmd_EquipSoul_Inaly_result(UEGSCmd gsCmd)
	{
		UEGSS2CEquipSoulInlay_Re uEGSS2CEquipSoulInlay_Re = (UEGSS2CEquipSoulInlay_Re)gsCmd;
		if (uEGSS2CEquipSoulInlay_Re.retcode != 0)
		{
			UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CEquipSoulInlay_Re.retcode);
			return 0;
		}
		DlgEquipSoulInlay dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipSoulInlay>();
		if (dialog != null)
		{
			dialog.InlayRe(uEGSS2CEquipSoulInlay_Re.index);
		}
		return 0;
	}

	public static int On_GSCmd_EquipSoul_Remove_result(UEGSCmd gsCmd)
	{
		UEGSS2CEquipSoulRemove_Re uEGSS2CEquipSoulRemove_Re = (UEGSS2CEquipSoulRemove_Re)gsCmd;
		if (uEGSS2CEquipSoulRemove_Re.retcode != 0)
		{
			UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CEquipSoulRemove_Re.retcode);
			return 0;
		}
		DlgEquipSoulInlay dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipSoulInlay>();
		if (dialog != null)
		{
			dialog.RemoveRe(uEGSS2CEquipSoulRemove_Re.index);
		}
		return 0;
	}

	public static int On_GSCmd_EquipSoul_Reinforce_result(UEGSCmd gsCmd)
	{
		UEGSS2CEquipSoulReinforce_Re uEGSS2CEquipSoulReinforce_Re = (UEGSS2CEquipSoulReinforce_Re)gsCmd;
		if (uEGSS2CEquipSoulReinforce_Re.retcode != 0)
		{
			UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CEquipSoulReinforce_Re.retcode);
			return 0;
		}
		DlgEquipSoulReinforce dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipSoulReinforce>();
		if (dialog != null)
		{
			dialog.ReinforceRe(uEGSS2CEquipSoulReinforce_Re.packType, uEGSS2CEquipSoulReinforce_Re.index);
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_REINFORCE_OK"));
		return 0;
	}

	public static int On_GSCmd_EquipSoul_Decompose_result(UEGSCmd gsCmd)
	{
		UEGSS2CEquipSoulDecompose_Re uEGSS2CEquipSoulDecompose_Re = (UEGSS2CEquipSoulDecompose_Re)gsCmd;
		if (uEGSS2CEquipSoulDecompose_Re.retcode != 0)
		{
			UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CEquipSoulDecompose_Re.retcode);
			return 0;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_DECOMPOSE_OK"));
		DlgEquipSoulDecompose dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipSoulDecompose>();
		if (dialog != null)
		{
			dialog.DecomposeRe();
		}
		return 0;
	}

	public static int On_GSCmd_Use_Item_Re(UEGSCmd gsCmd)
	{
		UEGSS2CUseItemRe uEGSS2CUseItemRe = (UEGSS2CUseItemRe)gsCmd;
		if (uEGSS2CUseItemRe.result != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CUseItemRe.result));
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TASKDICE_SUCCESS"));
		}
		return 0;
	}

	public static void RegistGSCmdIvtr(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(21, On_GSCmd_PLAYER_EQUIPMENT_HIDE);
			handler.RegisterCmdHandler(79, On_GSCmd_PICKUP_ITEM);
			handler.RegisterCmdHandler(75, On_GSCmd_Self_Inventory_Data);
			handler.RegisterCmdHandler(76, On_GSCmd_Self_Inventory_Detail_Data);
			handler.RegisterCmdHandler(71, On_GSCmd_Swap_Item);
			handler.RegisterCmdHandler(70, On_GSCmd_Move_Item);
			handler.RegisterCmdHandler(86, On_GSCmd_Unlock_Inventory_Slot);
			handler.RegisterCmdHandler(72, On_GSCmd_Move_Multi_Item);
			handler.RegisterCmdHandler(74, On_GSCmd_Sort_Inventory);
			handler.RegisterCmdHandler(73, On_GSCmd_Self_Item_Info);
			handler.RegisterCmdHandler(77, On_GSCmd_Obtain_Item);
			handler.RegisterCmdHandler(87, On_GSCmd_Player_Equip_Detail);
			handler.RegisterCmdHandler(88, On_GSCmd_Equip_Data);
			handler.RegisterCmdHandler(89, On_GSCmd_Equip_Info_Changed);
			handler.RegisterCmdHandler(90, On_GSCmd_Player_Change_Inventory_Size);
			handler.RegisterCmdHandler(85, On_GSCmd_Player_Drop_Item);
			handler.RegisterCmdHandler(147, On_GsCmd_Compose_Equip_result);
			handler.RegisterCmdHandler(148, On_GSCmd_Decompose_Equip_result);
			handler.RegisterCmdHandler(345, On_GSCmd_EquipSoul_Inaly_result);
			handler.RegisterCmdHandler(346, On_GSCmd_EquipSoul_Remove_result);
			handler.RegisterCmdHandler(347, On_GSCmd_EquipSoul_Reinforce_result);
			handler.RegisterCmdHandler(348, On_GSCmd_EquipSoul_Decompose_result);
			handler.RegisterCmdHandler(372, On_GSCmd_Use_Item_Re);
		}
	}
}
