using System.Collections.Generic;
using UEEngine;

public class UEHostPackSet
{
	public class IvtrItemWrapper
	{
		public UEIvtrItem item;

		public int slotOri;

		public IvtrItemWrapper(UEIvtrItem item, int slotOri)
		{
			this.item = item;
			this.slotOri = slotOri;
		}

		public static int Compare(IvtrItemWrapper a, IvtrItemWrapper b)
		{
			if (b.item == null || a.item == null)
			{
				if (b.item == null && a.item == null)
				{
					return 0;
				}
				if (a.item == null)
				{
					return 1;
				}
				return -1;
			}
			int num = a.item.Tid.CompareTo(b.item.Tid);
			if (num != 0)
			{
				return num;
			}
			num = a.item.IsBind().CompareTo(b.item.IsBind());
			if (num != 0)
			{
				return num;
			}
			num = a.item.ExpireDate.CompareTo(b.item.ExpireDate);
			if (num != 0)
			{
				return num;
			}
			num = b.item.Count.CompareTo(a.item.Count);
			if (num != 0)
			{
				return num;
			}
			return a.slotOri.CompareTo(b.slotOri);
		}
	}

	public const int PACK_LINE_LEN = 6;

	public UENormalPack EquipPack { get; private set; }

	public UENormalPack NormalPack { get; private set; }

	public UENormalPack MinionPack { get; private set; }

	public UEInventory Equipment { get; private set; }

	public UEInventory TempPack { get; private set; }

	public List<int> PackLockState { get; private set; }

	public UEHostPackSet()
	{
		EquipPack = new UENormalPack();
		NormalPack = new UENormalPack();
		MinionPack = new UENormalPack();
		Equipment = new UEInventory();
		TempPack = new UEInventory();
		PackLockState = new List<int>();
	}

	public bool Init()
	{
		EquipPack.Init(0, IVTR_TYPE.IVTR_EQUIP_PACK);
		NormalPack.Init(0, IVTR_TYPE.IVTR_NORMAL_PACK);
		MinionPack.Init(0, IVTR_TYPE.IVTR_MINION_PACK);
		Equipment.Init(10, IVTR_TYPE.IVTR_EQUIPMENT);
		TempPack.Init(4, IVTR_TYPE.IVTR_TEMPPACK);
		return true;
	}

	public void Release()
	{
		EquipPack = null;
		NormalPack = null;
		MinionPack = null;
		Equipment = null;
		TempPack = null;
	}

	public UEInventory GetPack(IVTR_TYPE packType)
	{
		UEInventory uEInventory = null;
		switch (packType)
		{
		case IVTR_TYPE.IVTR_EQUIP_PACK:
			return EquipPack;
		case IVTR_TYPE.IVTR_NORMAL_PACK:
			return NormalPack;
		case IVTR_TYPE.IVTR_MINION_PACK:
			return MinionPack;
		case IVTR_TYPE.IVTR_EQUIPMENT:
			return Equipment;
		case IVTR_TYPE.IVTR_TEMPPACK:
			return TempPack;
		default:
			return null;
		}
	}

	public void RetrieveDetailFromServ(IVTR_TYPE packType, int slot)
	{
		UEInventory pack = GetPack(packType);
		if (pack != null)
		{
			UEIvtrItem item = pack.GetItem(slot);
			if (item != null)
			{
				item.GetDetailDataFromSev(packType, slot);
			}
		}
	}

	public bool FindItem(uint tid, out IVTR_TYPE packType, out int slot)
	{
		packType = IVTR_TYPE.IVTR_INVALID;
		slot = 0;
		if (tid == 0)
		{
			return false;
		}
		for (IVTR_TYPE iVTR_TYPE = IVTR_TYPE.IVTR_NORMAL_PACK; iVTR_TYPE < IVTR_TYPE.IVTR_NUMBER; iVTR_TYPE++)
		{
			UEInventory pack = GetPack(iVTR_TYPE);
			if (pack != null)
			{
				int num = pack.FindItem(tid);
				if (num >= 0)
				{
					packType = iVTR_TYPE;
					slot = num;
					return true;
				}
			}
		}
		return false;
	}

	public bool FindItem(uint tid)
	{
		IVTR_TYPE packType;
		int slot;
		return FindItem(tid, out packType, out slot);
	}

	public int GetItemNum(uint tid, bool includeEquipment = true)
	{
		if (tid == 0)
		{
			return 0;
		}
		for (IVTR_TYPE iVTR_TYPE = IVTR_TYPE.IVTR_NORMAL_PACK; iVTR_TYPE < IVTR_TYPE.IVTR_NUMBER; iVTR_TYPE++)
		{
			if (!includeEquipment && iVTR_TYPE == IVTR_TYPE.IVTR_EQUIPMENT)
			{
				continue;
			}
			UEInventory pack = GetPack(iVTR_TYPE);
			if (pack != null)
			{
				int num = pack.FindItem(tid);
				if (num >= 0)
				{
					return pack.GetItemTotalNum(tid);
				}
			}
		}
		return 0;
	}

	public UEIvtrItem GetItem(uint tid)
	{
		IVTR_TYPE packType;
		int slot;
		if (FindItem(tid, out packType, out slot))
		{
			UEInventory pack = GetPack(packType);
			if (pack != null)
			{
				return pack.GetItem(slot);
			}
		}
		return null;
	}

	public bool FreezeItem(IVTR_TYPE packType, int index, bool isFreeze)
	{
		UEInventory pack = GetPack(packType);
		if (pack == null)
		{
			return false;
		}
		UEIvtrItem item = pack.GetItem(index);
		if (item == null)
		{
			return false;
		}
		item.Freeze(isFreeze);
		pack.UpdateNotify(false);
		return true;
	}

	public UEIvtrItem GetItem(IVTR_TYPE packType, int index)
	{
		UEInventory pack = GetPack(packType);
		if (pack == null)
		{
			return null;
		}
		UEIvtrItem item = pack.GetItem(index);
		if (item == null)
		{
			return null;
		}
		return item;
	}

	public bool CanTakeItem(int idItem, int amount)
	{
		bool result = false;
		if (EquipPack.CanAddItem(idItem, amount))
		{
			result = true;
		}
		return result;
	}

	public bool CanTakeMaxHoldItem(uint idItem, int amount)
	{
		if (amount <= 0)
		{
			return true;
		}
		int itemTotalNum = EquipPack.GetItemTotalNum(idItem);
		itemTotalNum += Equipment.GetItemTotalNum(idItem);
		itemTotalNum += TempPack.GetItemTotalNum(idItem);
		return itemTotalNum < amount;
	}

	public bool ArrangeInventory(IVTR_TYPE packType)
	{
		UEInventory pack = GetPack(packType);
		if (pack == null || pack.GetSize() <= 0)
		{
			return false;
		}
		if (IsArrangeCoolingdown())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARRANGE_PACK_COOLDOWN"));
			return false;
		}
		for (int i = 0; i < pack.GetSize(); i++)
		{
			UEIvtrItem item = pack.GetItem(i);
			if (item != null && item.Frozen)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_ARRANGE"));
				return false;
			}
		}
		// Merge first; the server reply (On_GSCmd_Move_Multi_Item) sorts automatically.
		if (!MergeInventory(packType))
		{
			return SortInventory(packType);
		}
		return true;
	}

	public bool IsArrangeCoolingdown()
	{
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan == null)
		{
			return false;
		}
		UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(10);
		if (coolTime == null || coolTime.CurTime > 0)
		{
			return true;
		}
		coolTime = coolTimeMan.GetCoolTime(11);
		if (coolTime == null || coolTime.CurTime > 0)
		{
			return true;
		}
		return false;
	}

	public bool SortInventory(IVTR_TYPE packType)
	{
		UEInventory pack = GetPack(packType);
		if (pack == null || pack.GetSize() <= 0)
		{
			return false;
		}
		List<IvtrItemWrapper> list = new List<IvtrItemWrapper>();
		List<IvtrItemWrapper> list2 = new List<IvtrItemWrapper>();
		for (int i = 0; i < pack.GetLastItemSlot() + 1; i++)
		{
			UEIvtrItem item = pack.GetItem(i);
			IvtrItemWrapper item2 = new IvtrItemWrapper(item, i);
			list.Add(item2);
			list2.Add(item2);
		}
		list2.Sort(IvtrItemWrapper.Compare);
		List<UEC2SCmd.SortIvtrInfo> list3 = new List<UEC2SCmd.SortIvtrInfo>();
		for (int j = 0; j < list2.Count; j++)
		{
			IvtrItemWrapper ivtrItemWrapper = list2[j];
			int num = j;
			int slotOri = ivtrItemWrapper.slotOri;
			if (slotOri != num)
			{
				if (ivtrItemWrapper.item == null)
				{
					break;
				}
				UEC2SCmd.SortIvtrInfo sortIvtrInfo = new UEC2SCmd.SortIvtrInfo();
				sortIvtrInfo.src_index = (ushort)slotOri;
				sortIvtrInfo.dst_index = (ushort)num;
				list3.Add(sortIvtrInfo);
			}
		}
		UEC2SCmd.CmdSortInventory(packType, list3);
		return true;
	}

	// gs PlayerController::CommandHandler rejects move_multi_item / sort_backpack with more than 399 entries
	public const int MAX_ARRANGE_REQ = 399;

	private static bool CanStackTogether(UEIvtrItem a, UEIvtrItem b)
	{
		return a.Tid == b.Tid && a.ExpireDate == b.ExpireDate && a.IsBind() == b.IsBind();
	}

	public bool MergeInventory(IVTR_TYPE packType)
	{
		UEInventory pack = GetPack(packType);
		if (pack == null || pack.GetSize() <= 0)
		{
			return false;
		}
		int size = pack.GetSize();
		int[] counts = new int[size];
		for (int i = 0; i < size; i++)
		{
			UEIvtrItem item = pack.GetItem(i);
			if (item != null && item.Frozen)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_ARRANGE"));
				return false;
			}
			counts[i] = (item != null) ? item.Count : 0;
		}
		// Simulates the server: gs applies the requests in order and stops at the first one
		// that fails (e.g. amount 0), so every request must be valid against the simulated state.
		List<UEC2SCmd.MoveItemInfo> moves = new List<UEC2SCmd.MoveItemInfo>();
		for (int j = 0; j < size && moves.Count < MAX_ARRANGE_REQ; j++)
		{
			UEIvtrItem target = pack.GetItem(j);
			if (target == null || counts[j] <= 0)
			{
				continue;
			}
			int pileLimit = target.PileLimit;
			if (pileLimit <= 1 || counts[j] >= pileLimit)
			{
				continue;
			}
			int dst = j;
			for (int k = j + 1; k < size && moves.Count < MAX_ARRANGE_REQ; k++)
			{
				UEIvtrItem src = pack.GetItem(k);
				if (src == null || counts[k] <= 0 || !CanStackTogether(target, src))
				{
					continue;
				}
				int amount = pileLimit - counts[dst];
				if (counts[k] < amount)
				{
					amount = counts[k];
				}
				if (amount > 65535)
				{
					amount = 65535;
				}
				if (amount <= 0)
				{
					break;
				}
				UEC2SCmd.MoveItemInfo moveItemInfo = new UEC2SCmd.MoveItemInfo();
				moveItemInfo.src_index = (ushort)k;
				moveItemInfo.dst_index = (ushort)dst;
				moveItemInfo.amount = (ushort)amount;
				moves.Add(moveItemInfo);
				counts[dst] += amount;
				counts[k] -= amount;
				if (counts[dst] >= pileLimit)
				{
					if (counts[k] <= 0)
					{
						// target full and source used up: the remaining stacks of this item
						// are handled when the outer loop reaches the next partial stack
						break;
					}
					// the rest of the source stays in slot k; keep filling it
					dst = k;
				}
			}
		}
		if (moves.Count > 0)
		{
			for (int l = 0; l < size; l++)
			{
				FreezeItem(packType, l, true);
			}
			UEC2SCmd.CmdMoveMultiItem(packType, moves.Count, moves);
			return true;
		}
		return false;
	}

	public bool LockPackLine(IVTR_TYPE packType, int line, bool isLock = true)
	{
		if (line <= 0)
		{
			return false;
		}
		UEInventory pack = GetPack(packType);
		if (pack == null)
		{
			return false;
		}
		int size = pack.GetSize();
		int num = line * 6;
		for (int i = 0; i < num; i++)
		{
			if (isLock)
			{
				PackLockState.Add(i);
			}
			else
			{
				PackLockState.Remove(i);
			}
		}
		return true;
	}

	public void ClearPackLockLine()
	{
		PackLockState.Clear();
	}

	public bool SwapItemBetweenPack(IVTR_TYPE packType1, IVTR_TYPE packType2, int index1, int index2)
	{
		if (packType1 == packType2)
		{
			return false;
		}
		UEInventory pack = GetPack(packType1);
		UEInventory pack2 = GetPack(packType2);
		UEIvtrItem item = pack.GetItem(index1);
		UEIvtrItem item2 = pack2.GetItem(index2);
		pack.SetItem(index1, item2);
		pack2.SetItem(index2, item);
		pack.UpdateNotify(true);
		pack2.UpdateNotify(true);
		pack.InventoryItemChange();
		pack2.InventoryItemChange();
		return true;
	}

	public bool CheckPackRoom(int normalreq = 0, int equipreq = 0, int servantreq = 0, bool notify = false)
	{
		if (NormalPack.GetSize() > 0 && NormalPack.GetEmptySlotNum() < normalreq)
		{
			if (notify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_NORMAL_PACK_SLOT"));
			}
			return false;
		}
		if (EquipPack.GetSize() > 0 && EquipPack.GetEmptySlotNum() < equipreq)
		{
			if (notify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_EQUIP_PACK_SLOT"));
			}
			return false;
		}
		if (MinionPack.GetSize() > 0 && MinionPack.GetEmptySlotNum() < servantreq)
		{
			if (notify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_SERVANT_SERVANT_SLOT"));
			}
			return false;
		}
		return true;
	}

	public void OnMsgHstPickupItem(uint idItem, uint expireDate, bool bind, int amount, int slot, int slotAmount, IVTR_TYPE packType)
	{
		UEInventory pack = GetPack(packType);
		if (pack == null)
		{
			return;
		}
		int itemTotalNum = pack.GetItemTotalNum(idItem);
		bool showNewTag = itemTotalNum == 0;
		int lastSlot = -1;
		int slotAmount2 = -1;
		if (!pack.MergeItem(idItem, expireDate, bind, amount, ref lastSlot, ref slotAmount2) && (lastSlot != slot || slotAmount2 != slotAmount))
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(idItem, expireDate, amount);
			if (uEIvtrItem != null && !uEIvtrItem.IsEquipment())
			{
				UEGlobal.NotifyGetItem(uEIvtrItem, amount);
			}
			UELogMan.LogError("xiao na server erro: tid=" + idItem + " amount =" + amount + " slot =" + slot + " slotAmount=" + slotAmount);
			UELogMan.LogError("xiao na clinet erro: tid=" + idItem + " amount =" + amount + " tmpLastSlot =" + lastSlot + " tmpSlotNum=" + slotAmount2);
			UEC2SCmd.CmdGetInventoryData((int)packType);
			UELogMan.LogError(packType.ToString() + " package data is not synchronized with server, get package data again");
			return;
		}
		UEIvtrItem item = pack.GetItem(slot);
		if (item == null)
		{
			UELogMan.LogError("Cannot find item at " + packType.ToString() + ":" + slot + " after pickup");
			return;
		}
		if (!item.IsEquipment() && item.ClassID != IVTR_ITEMCLASS.ICID_EQUIPSOUL)
		{
			item.ShowNewTag = showNewTag;
		}
		if (!item.IsEquipment())
		{
			UEGlobal.NotifyGetItem(item, amount);
		}
		UEShortcutMan.Get().UpdateZeroItemSC(idItem, 1, slot);
		if (UEGlobal.GetHelpMan() != null)
		{
			UEGlobal.GetHelpMan().OnHelpEvent(3, (int)idItem);
		}
		switch (item.ClassID)
		{
		case IVTR_ITEMCLASS.ICID_LOTTERY:
		{
			UEIvtrLottery uEIvtrLottery = (UEIvtrLottery)item;
			if (uEIvtrLottery == null)
			{
			}
			break;
		}
		case IVTR_ITEMCLASS.ICID_SERVANTSTONE:
		{
			if (UEServantUitl.CheckCanActiveServant())
			{
				List<UEHostServant.ServantItem> list = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetCanActiveServants());
				if (list != null && list.Count > 0)
				{
					for (int i = 0; i < list.Count; i++)
					{
						if (UEGlobal.GetQuickActionMan() != null)
						{
							UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.ACTIVE_SERVANT, list[i]);
						}
					}
				}
			}
			DlgServantInfo dialog4 = UEGlobal.GetUIMan().GetDialog<DlgServantInfo>();
			if (dialog4 != null)
			{
				dialog4.UpdateView(false);
			}
			break;
		}
		case IVTR_ITEMCLASS.ICID_EQUIP:
		{
			UEC2SCmd.CmdGetItemInfo(packType, slot);
			DlgSkinDetail dialog3 = UEGlobal.GetUIMan().GetDialog<DlgSkinDetail>();
			if (dialog3 != null)
			{
				dialog3.Refresh();
			}
			break;
		}
		case IVTR_ITEMCLASS.ICID_MINIONMATERIAL:
		{
			DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.RefreshItemNum();
			}
			DlgServantExpStone dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantExpStone>();
			if (dialog2 != null)
			{
				dialog2.UpdateView();
			}
			break;
		}
		case IVTR_ITEMCLASS.ICID_EQUIPSOUL:
			UEC2SCmd.CmdGetItemInfo(packType, slot);
			break;
		case IVTR_ITEMCLASS.ICID_MILITARY_MEDAL:
			UEC2SCmd.CmdGetItemInfo(packType, slot);
			break;
		case IVTR_ITEMCLASS.ICID_SERVANT_EQUIP:
			UEC2SCmd.CmdGetItemInfo(packType, slot);
			break;
		case IVTR_ITEMCLASS.ICID_GEM:
		case IVTR_ITEMCLASS.ICID_EQUIPSHARD:
		case IVTR_ITEMCLASS.ICID_GIFTBAG:
		case IVTR_ITEMCLASS.ICID_EQUIPMATERIAL:
		case IVTR_ITEMCLASS.ICID_MOUNTEQUIP:
		case IVTR_ITEMCLASS.ICID_RANDOM_EQUIPSOUL:
		case IVTR_ITEMCLASS.ICID_ITEM_TASKTRIGGER:
			break;
		}
	}

	public IVTR_TYPE GetPackType(uint tid)
	{
		DATA_TYPE dataType = UEGlobal.GetDataMan().GetDataType(tid, ID_SPACE.ID_SPACE_ESSENCE);
		if (dataType == DATA_TYPE.DT_INVALID)
		{
			UELogMan.LogError("UEGlobal.GetDataMn().GetDataType Error, tid == " + tid);
			return IVTR_TYPE.IVTR_INVALID;
		}
		return GetPackType(dataType);
	}

	public IVTR_TYPE GetPackType(DATA_TYPE dt)
	{
		IVTR_TYPE iVTR_TYPE = IVTR_TYPE.IVTR_INVALID;
		switch (dt)
		{
		case DATA_TYPE.DT_EQUIPMENT_ESSENCE:
		case DATA_TYPE.DT_ENHANCE_ITEM_ESSENCE:
		case DATA_TYPE.DT_EQUIP_MATERIAL_ESSENCE:
			return IVTR_TYPE.IVTR_EQUIP_PACK;
		case DATA_TYPE.DT_SERVANT_STONE_ESSENCE:
			return IVTR_TYPE.IVTR_MINION_PACK;
		default:
			return IVTR_TYPE.IVTR_NORMAL_PACK;
		}
	}
}
