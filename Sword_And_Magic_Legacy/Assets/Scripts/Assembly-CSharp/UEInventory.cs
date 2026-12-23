using System;
using System.Collections.Generic;
using System.IO;
using UEEngine;

public class UEInventory
{
	protected UEIvtrItem[] mItems = new UEIvtrItem[0];

	protected IVTR_TYPE mIvtrType;

	protected bool mIsReady;

	public UEInventory()
	{
		mIvtrType = IVTR_TYPE.IVTR_INVALID;
		mIsReady = false;
	}

	public virtual bool Init(int size, IVTR_TYPE ivtrType = IVTR_TYPE.IVTR_INVALID)
	{
		mIvtrType = ivtrType;
		Resize(size);
		return true;
	}

	public virtual void Release()
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			mItems[i] = null;
		}
	}

	public virtual void RemoveAllItems()
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			if (mItems[i] != null)
			{
				mItems[i] = null;
			}
		}
		UpdateNotify(true);
		InventoryItemChange();
	}

	public virtual void Resize(int newSize)
	{
		int num = ((mItems != null) ? mItems.Length : 0);
		if (num <= newSize)
		{
			UEIvtrItem[] array = new UEIvtrItem[newSize];
			for (int i = 0; i < num; i++)
			{
				array[i] = mItems[i];
			}
			for (int j = num; j < newSize; j++)
			{
				array[j] = null;
			}
			mItems = array;
			UpdateNotify(true);
			InventoryItemChange();
		}
	}

	public virtual void DoTick()
	{
		UEIvtrItem uEIvtrItem = null;
		for (int i = 0; i < GetSize(); i++)
		{
			uEIvtrItem = GetItem(i);
			if (uEIvtrItem != null)
			{
				uEIvtrItem.Tick();
			}
		}
	}

	public IVTR_TYPE GetIvtrType()
	{
		return mIvtrType;
	}

	public UEIvtrItem PutItem(int slot, UEIvtrItem item)
	{
		if (slot < 0 || slot >= mItems.Length)
		{
			return null;
		}
		UEIvtrItem result = mItems[slot];
		mItems[slot] = item;
		UpdateNotify(true, slot);
		InventoryItemChange();
		return result;
	}

	public UEIvtrItem GetItem(int slot, bool isRemove = false)
	{
		if (slot < 0 || slot >= mItems.Length)
		{
			return null;
		}
		UEIvtrItem result = mItems[slot];
		if (isRemove)
		{
			mItems[slot] = null;
		}
		return result;
	}

	public void SetItem(int slot, UEIvtrItem item, bool isUpdate = true)
	{
		if (slot >= 0 && slot < mItems.Length)
		{
			if (mItems[slot] != null)
			{
				mItems[slot] = null;
			}
			mItems[slot] = item;
			if (isUpdate)
			{
				UpdateNotify(true, slot);
			}
		}
	}

	public bool MergeItem(uint tid, uint expireDate, bool isBind, int amount, ref int lastSlot, ref int slotAmount)
	{
		int num = -1;
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null)
			{
				int num2 = uEIvtrItem.MergeItem(tid, expireDate, isBind, amount);
				amount -= num2;
				if (amount == 0)
				{
					lastSlot = i;
					slotAmount = uEIvtrItem.Count;
					UpdateNotify(true);
					InventoryItemChange();
					return true;
				}
			}
			else if (num < 0)
			{
				num = i;
			}
		}
		if (num < 0 || amount == 0)
		{
			return false;
		}
		UEIvtrItem uEIvtrItem2 = UEIvtrItem.CreateItem(tid, expireDate, amount);
		if (uEIvtrItem2 == null)
		{
			return false;
		}
		uEIvtrItem2.SetBind(isBind);
		uEIvtrItem2.InitNewItemState();
		mItems[num] = uEIvtrItem2;
		lastSlot = num;
		slotAmount = amount;
		UpdateNotify(true);
		InventoryItemChange();
		return true;
	}

	public bool MergeItem(uint tid, uint expireDate, bool isBind, int amount, int slot)
	{
		int num = 0;
		UEIvtrItem uEIvtrItem = mItems[slot];
		if (uEIvtrItem == null)
		{
			UEIvtrItem uEIvtrItem2 = UEIvtrItem.CreateItem(tid, expireDate, amount);
			uEIvtrItem2.SetBind(isBind);
			mItems[slot] = uEIvtrItem2;
			num = amount;
		}
		else
		{
			num = uEIvtrItem.MergeItem(tid, expireDate, isBind, amount);
		}
		if (num > 0)
		{
			UpdateNotify(true);
		}
		InventoryItemChange();
		return num > 0;
	}

	public void SwapItem(int slot1, int slot2, bool updateNotify = true)
	{
		if (slot1 < 0 || slot1 >= mItems.Length || slot2 < 0 || slot2 >= mItems.Length)
		{
			return;
		}
		if (slot1 != slot2)
		{
			UEIvtrItem uEIvtrItem = mItems[slot1];
			mItems[slot1] = mItems[slot2];
			mItems[slot2] = uEIvtrItem;
			List<MoveIvtrItem> list = new List<MoveIvtrItem>();
			if (mItems[slot1] != null)
			{
				list.Add(new MoveIvtrItem(mItems[slot1].Tid, mIvtrType, slot2, mIvtrType, slot1));
			}
			if (mItems[slot2] != null)
			{
				list.Add(new MoveIvtrItem(mItems[slot2].Tid, mIvtrType, slot1, mIvtrType, slot2));
			}
			UEShortcutMan.Get().UpdateMovedItemSC(list);
		}
		if (updateNotify)
		{
			UpdateNotify(true);
		}
	}

	public void SortItem(List<SortIvtrItem> swapItems)
	{
		UEIvtrItem[] array = new UEIvtrItem[mItems.Length];
		int num = -1;
		for (int i = 0; i < swapItems.Count; i++)
		{
			SortIvtrItem sortIvtrItem = swapItems[i];
			array[sortIvtrItem.dstIndex] = mItems[sortIvtrItem.srcIndex];
			num = sortIvtrItem.dstIndex;
		}
		for (int j = 0; j < GetLastItemSlot() + 1; j++)
		{
			bool flag = false;
			for (int k = 0; k < num + 1; k++)
			{
				if (array[k] == mItems[j])
				{
					flag = true;
					break;
				}
			}
			if (!flag && mItems[j] != null)
			{
				array[j] = mItems[j];
			}
		}
		for (int l = 0; l < mItems.Length; l++)
		{
			mItems[l] = array[l];
		}
		UpdateNotify(true);
	}

	public void MoveMultiItem(List<MoveIvtrItem> moveItems)
	{
		if (moveItems.Count == 0)
		{
			return;
		}
		List<bool> list = new List<bool>();
		List<bool> list2 = new List<bool>();
		List<UEIvtrItem> list3 = new List<UEIvtrItem>();
		for (int i = 0; i < mItems.Length; i++)
		{
			list3.Add(mItems[i]);
			list.Add(false);
			list2.Add(false);
		}
		for (int i = 0; i < moveItems.Count; i++)
		{
			int srcSlot = moveItems[i].srcSlot;
			int destSlot = moveItems[i].destSlot;
			if (srcSlot < 0 || srcSlot >= list3.Count || destSlot < 0 || destSlot >= list3.Count)
			{
				return;
			}
			list3[destSlot] = mItems[srcSlot];
			list[srcSlot] = true;
			list2[destSlot] = true;
		}
		for (int i = 0; i < list3.Count; i++)
		{
			mItems[i] = list3[i];
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] && !list2[i])
			{
				mItems[i] = null;
			}
		}
		for (int i = 0; i < moveItems.Count; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[moveItems[i].destSlot];
			moveItems[i].tid = ((uEIvtrItem != null) ? uEIvtrItem.Tid : 0u);
			moveItems[i].destIvtrType = (moveItems[i].srcIvtrType = mIvtrType);
		}
		UEShortcutMan.Get().UpdateMovedItemSC(moveItems);
		UpdateNotify(true);
		InventoryItemChange();
	}

	public bool ResetItems(int ivtrSize, byte[] data)
	{
		RemoveAllItems();
		if (mItems.Length != ivtrSize)
		{
			Resize(ivtrSize);
		}
		if (data.Length == 0)
		{
			return false;
		}
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			using (MemoryStream memoryStream = new MemoryStream(data))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					for (int i = 0; i < mItems.Length; i++)
					{
						uint num = binaryReader.ReadUInt32();
						if (num < 0)
						{
							SetItem(i, null, false);
							continue;
						}
						uint expire = binaryReader.ReadUInt32();
						uint bindState = binaryReader.ReadUInt32();
						int num2 = binaryReader.ReadInt32();
						if (num2 > 0)
						{
							UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(num, expire, num2);
							uEIvtrItem.BindState = bindState;
							uEIvtrItem.UpdateInfoMD5();
							SetItem(i, uEIvtrItem, false);
							if (dictionary.ContainsKey(uEIvtrItem.Name))
							{
								int result = 0;
								int.TryParse(dictionary[uEIvtrItem.Name], out result);
								dictionary[uEIvtrItem.Name] = (result + num2).ToString();
							}
							else
							{
								dictionary.Add(uEIvtrItem.Name, num2.ToString());
							}
						}
					}
					mIsReady = true;
					UpdateNotify(true);
					memoryStream.Close();
					binaryReader.Close();
					if (dictionary.Count > 0)
					{
						SDKMan.GetInstance().AnalyticsTask("Item", dictionary);
					}
				}
			}
			InventoryItemChange();
		}
		catch (Exception ex)
		{
			UELogMan.LogError(string.Format("UEInventory.ResetItemsWithDetailData, data read error ({0})", ex.ToString()));
			return false;
		}
		return true;
	}

	public bool ResetWithDetailData(int ivtrSize, byte[] data)
	{
		RemoveAllItems();
		if (ivtrSize > 0 && mItems.Length != ivtrSize)
		{
			Resize(ivtrSize);
		}
		if (data.Length == 0)
		{
			return true;
		}
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			using (MemoryStream memoryStream = new MemoryStream(data))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					int num = binaryReader.ReadInt32();
					for (int i = 0; i < num; i++)
					{
						int num2 = binaryReader.ReadInt32();
						if (num2 < 0)
						{
							continue;
						}
						uint tid = binaryReader.ReadUInt32();
						uint expire = binaryReader.ReadUInt32();
						uint bindState = binaryReader.ReadUInt32();
						int num3 = binaryReader.ReadInt32();
						short count = binaryReader.ReadInt16();
						byte[] array = binaryReader.ReadBytes(count);
						UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(tid, expire, num3);
						if (uEIvtrItem == null)
						{
							continue;
						}
						uEIvtrItem.BindState = bindState;
						if (array != null)
						{
							uEIvtrItem.SetItemInfo(array);
						}
						else
						{
							uEIvtrItem.SetItemInfo(null);
						}
						uEIvtrItem.UpdateInfoMD5();
						SetItem(num2, uEIvtrItem, false);
						if (dictionary.ContainsKey(uEIvtrItem.Name))
						{
							int result = 0;
							if (int.TryParse(dictionary[uEIvtrItem.Name], out result))
							{
								dictionary[uEIvtrItem.Name] = (result + num3).ToString();
							}
						}
						else
						{
							dictionary.Add(uEIvtrItem.Name, num3.ToString());
						}
					}
					mIsReady = true;
					UpdateNotify(true);
					memoryStream.Close();
					binaryReader.Close();
					InventoryItemChange();
					if (dictionary.Count > 0)
					{
						SDKMan.GetInstance().AnalyticsTask("Item", dictionary);
					}
				}
			}
		}
		catch (Exception ex)
		{
			UEGlobal.ShowNotify(string.Concat(mIvtrType, " package data dirty !"));
			UELogMan.LogError("ResetWithDetailData Error ! " + ex.ToString());
		}
		return true;
	}

	public bool MoveItem(int src, int dest, int amount)
	{
		if (src < 0 || src >= mItems.Length || dest < 0 || dest >= mItems.Length || amount <= 0)
		{
			return false;
		}
		UEIvtrItem uEIvtrItem = mItems[src];
		UEIvtrItem uEIvtrItem2 = mItems[dest];
		if (uEIvtrItem == null)
		{
			return false;
		}
		if (uEIvtrItem2 == null)
		{
			uEIvtrItem2 = uEIvtrItem.Clone();
			uEIvtrItem2.Count = amount;
			SetItem(dest, uEIvtrItem2, false);
		}
		else
		{
			int num = uEIvtrItem2.MergeItem(uEIvtrItem.Tid, uEIvtrItem.ExpireDate, uEIvtrItem.IsBind(), amount);
		}
		RemoveItem(src, amount);
		UEShortcutMan.Get().UpdateMovedItemSC(new MoveIvtrItem(uEIvtrItem2.Tid, mIvtrType, src, mIvtrType, dest));
		return true;
	}

	public bool RemoveItem(int slot, int amount)
	{
		if (slot < 0 || slot >= mItems.Length)
		{
			return false;
		}
		UEIvtrItem uEIvtrItem = mItems[slot];
		if (uEIvtrItem == null)
		{
			return true;
		}
		uEIvtrItem.AddCount(-amount);
		if (uEIvtrItem.Count <= 0)
		{
			SetItem(slot, null);
		}
		UpdateNotify(true, slot);
		InventoryItemChange();
		return true;
	}

	public void ShowRemoveItemChatMesseage(string killerName, int slot, int amount)
	{
		if (slot >= 0 && slot < mItems.Length)
		{
			UEIvtrItem uEIvtrItem = mItems[slot];
			if (uEIvtrItem != null)
			{
				string strName;
				string color;
				UEChatMan.TransformItemColorName(uEIvtrItem, out strName, out color);
				UELinkIvtrItem uELinkIvtrItem = new UELinkIvtrItem();
				uELinkIvtrItem.Name = strName;
				uELinkIvtrItem.Color = color;
				uELinkIvtrItem.SetItemInfo(mIvtrType, slot);
				uELinkIvtrItem.CreateContent();
				UEGlobal.GetChatMan().AddIvtrItemInfo(uEIvtrItem, slot, mIvtrType);
				UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("CHAT_KILLED_AND_DROP"), killerName, uELinkIvtrItem.GetText(), amount), UENetDef.ChatChannel.SYSTEM, -1L, null, 0, 0, uEIvtrItem, -1L);
			}
		}
	}

	public bool RemoveItem(int slot)
	{
		if (slot < 0 || slot >= mItems.Length)
		{
			return false;
		}
		mItems[slot] = null;
		UpdateNotify(true, slot);
		InventoryItemChange();
		return true;
	}

	public int FindItem(uint idItem)
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.Tid == idItem)
			{
				return i;
			}
		}
		return -1;
	}

	public int FindSlotForNewItem(UEIvtrItem itemSrc)
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.IsMergeable(itemSrc) && itemSrc.Count + uEIvtrItem.Count <= uEIvtrItem.PileLimit)
			{
				return i;
			}
		}
		return SearchEmpty();
	}

	public UEIvtrItem GetFirstItemByTid(uint tid)
	{
		int num = FindItem(tid);
		if (num == -1)
		{
			return null;
		}
		return GetItem(num);
	}

	public UEIvtrItem GetNearItemBySlot(int slot, bool isNext, out int newSlot, bool ignoreRepeat = false)
	{
		UEIvtrItem uEIvtrItem = null;
		UEIvtrItem item = GetItem(slot);
		if (item == null)
		{
			newSlot = slot;
			return null;
		}
		do
		{
			slot = ((!isNext) ? (slot - 1) : (slot + 1));
			if (slot < 0 || slot >= mItems.Length)
			{
				break;
			}
			uEIvtrItem = GetItem(slot);
		}
		while (uEIvtrItem == null || (ignoreRepeat && uEIvtrItem.Tid == item.Tid));
		newSlot = slot;
		return uEIvtrItem;
	}

	public UEIvtrItem GetNearItemByTid(uint tid, bool isNext)
	{
		UEIvtrItem uEIvtrItem = null;
		int num = FindItem(tid);
		if (num == -1)
		{
			return null;
		}
		do
		{
			num = ((!isNext) ? (num - 1) : (num + 1));
			if (num < 0 || num >= mItems.Length)
			{
				break;
			}
			uEIvtrItem = GetItem(num);
		}
		while (uEIvtrItem == null);
		return uEIvtrItem;
	}

	public int GetFirstItemByType(DATA_TYPE templateType)
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null)
			{
				DATA_TYPE dt;
				UEGlobal.GetDataMan().GetData(uEIvtrItem.Tid, ID_SPACE.ID_SPACE_ESSENCE, out dt);
				if (templateType == dt)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public List<uint> GetAllItemsByType(DATA_TYPE templateType)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null)
			{
				DATA_TYPE dt;
				UEGlobal.GetDataMan().GetData(uEIvtrItem.Tid, ID_SPACE.ID_SPACE_ESSENCE, out dt);
				if (templateType == dt)
				{
					list.Add((uint)i);
				}
			}
		}
		return list;
	}

	public List<UEIvtrItem> GetAllItemsByIDClass(IVTR_ITEMCLASS idClass)
	{
		List<UEIvtrItem> list = new List<UEIvtrItem>();
		if (mItems != null)
		{
			for (int i = 0; i < mItems.Length; i++)
			{
				if (mItems[i] != null && mItems[i].ClassID == idClass)
				{
					list.Add(mItems[i]);
				}
			}
		}
		return list;
	}

	public List<UEIvtrItem> GetAllItemsByIDClassWithItemIndexs(IVTR_ITEMCLASS idClass, out List<int> ItemIndexs)
	{
		List<UEIvtrItem> list = new List<UEIvtrItem>();
		ItemIndexs = new List<int>();
		if (mItems != null)
		{
			for (int i = 0; i < mItems.Length; i++)
			{
				if (mItems[i] != null && mItems[i].ClassID == idClass)
				{
					list.Add(mItems[i]);
					ItemIndexs.Add(i);
				}
			}
		}
		return list;
	}

	public List<uint> GetAllItemSlotsByTid(uint templateID)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.Tid == templateID)
			{
				list.Add((uint)i);
			}
		}
		return list;
	}

	public List<UEIvtrItem> GetAllItemsByTid(uint templateID)
	{
		List<UEIvtrItem> list = new List<UEIvtrItem>();
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.Tid == templateID)
			{
				list.Add(uEIvtrItem);
			}
		}
		return list;
	}

	public int GetItemsByTidBoundPriority(List<uint> slots, List<uint> counts, int amount, int templateID)
	{
		slots.Clear();
		counts.Clear();
		if (amount <= 0)
		{
			return 0;
		}
		int num = 0;
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.IsBind() && uEIvtrItem.Tid == templateID)
			{
				list.Add((uint)i);
				if (num + uEIvtrItem.Count >= amount)
				{
					list2.Add((uint)(amount - num));
					num = amount;
					break;
				}
				num += uEIvtrItem.Count;
				list2.Add((uint)uEIvtrItem.Count);
			}
		}
		List<uint> list3 = new List<uint>();
		List<uint> list4 = new List<uint>();
		if (num < amount)
		{
			for (int j = 0; j < mItems.Length; j++)
			{
				UEIvtrItem uEIvtrItem2 = mItems[j];
				if (uEIvtrItem2 != null && !uEIvtrItem2.IsBind() && uEIvtrItem2.Tid == templateID)
				{
					list3.Add((uint)j);
					if (num + uEIvtrItem2.Count >= amount)
					{
						list4.Add((uint)(amount - num));
						num = amount;
						break;
					}
					num += uEIvtrItem2.Count;
					list4.Add((uint)uEIvtrItem2.Count);
				}
			}
		}
		int num2 = 0;
		int num3 = 0;
		while (num2 < list.Count || num3 < list3.Count)
		{
			if (num2 >= list.Count)
			{
				for (int k = num3; k < list3.Count; k++)
				{
					slots.Add(list3[k]);
					counts.Add(list4[k]);
				}
				break;
			}
			if (num3 >= list3.Count)
			{
				for (int l = num2; l < list.Count; l++)
				{
					slots.Add(list[l]);
					counts.Add(list2[l]);
				}
				break;
			}
			if (list3[num3] > list[num2])
			{
				slots.Add(list[num2]);
				counts.Add(list2[num2]);
				num2++;
			}
			else
			{
				slots.Add(list3[num3]);
				counts.Add(list4[num3]);
				num3++;
			}
		}
		return num;
	}

	public int GetItemsByTid(List<uint> slots, List<uint> counts, int amount, int templateID)
	{
		slots.Clear();
		counts.Clear();
		if (amount <= 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.Tid == templateID)
			{
				slots.Add((uint)i);
				if (num + uEIvtrItem.Count >= amount)
				{
					counts.Add((uint)(amount - num));
					return amount;
				}
				num += uEIvtrItem.Count;
				counts.Add((uint)uEIvtrItem.Count);
			}
		}
		return num;
	}

	public int GetItemsByTidExceptSlot(List<uint> slots, List<uint> counts, int amount, int except, int templateID)
	{
		slots.Clear();
		counts.Clear();
		if (amount <= 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			if (i == except)
			{
				continue;
			}
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.Tid == templateID)
			{
				slots.Add((uint)i);
				if (num + uEIvtrItem.Count >= amount)
				{
					counts.Add((uint)(amount - num));
					return amount;
				}
				num += uEIvtrItem.Count;
				counts.Add((uint)uEIvtrItem.Count);
			}
		}
		return num;
	}

	public int GetItemTotalNum(uint tid)
	{
		int num = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.Tid == tid)
			{
				num += uEIvtrItem.Count;
			}
		}
		return num;
	}

	public int GetItemNumBySlot(int slot)
	{
		if (slot >= 0)
		{
			UEIvtrItem uEIvtrItem = mItems[slot];
			if (uEIvtrItem != null)
			{
				return uEIvtrItem.Count;
			}
		}
		return 0;
	}

	public int GetAllEquipmentReinforceLv()
	{
		int num = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.IsEquipment())
			{
				UEIvtrEquip uEIvtrEquip = uEIvtrItem as UEIvtrEquip;
				if (uEIvtrEquip != null)
				{
					num += uEIvtrEquip.EquipProp.reinforceLv;
				}
			}
		}
		return num;
	}

	public int GetAllEquipGemLv()
	{
		int num = 0;
		GEM_ESSENCE gEM_ESSENCE = null;
		UEIvtrEquip uEIvtrEquip = null;
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem == null || !uEIvtrItem.IsEquipment())
			{
				continue;
			}
			uEIvtrEquip = uEIvtrItem as UEIvtrEquip;
			uint[] array = ((uEIvtrEquip == null) ? null : uEIvtrEquip.GetInlayGem());
			if (array == null)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] != 0)
				{
					gEM_ESSENCE = UEDataUtil.GetGemEssence(array[j]);
					if (gEM_ESSENCE != null)
					{
						num += gEM_ESSENCE.gem_lvl;
					}
				}
			}
		}
		return num;
	}

	public int GetItemTotalNumByType(IVTR_ITEMCLASS type)
	{
		int num = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null && uEIvtrItem.ClassID == type)
			{
				num += uEIvtrItem.Count;
			}
		}
		return num;
	}

	public int SearchEmpty()
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			if (mItems[i] == null)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetEmptySlotNum()
	{
		int num = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			if (mItems[i] == null)
			{
				num++;
			}
		}
		return num;
	}

	public int GetNonEmptySlotNum()
	{
		int num = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			if (mItems[i] != null)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsEmpty()
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			if (mItems[i] != null)
			{
				return false;
			}
		}
		return true;
	}

	public bool CanAddItem(int idItem, int amount)
	{
		return false;
	}

	public int GetContainMaxNum(int idItem)
	{
		return -1;
	}

	public void UnfreezeAllItems()
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			if (mItems[i] != null)
			{
				mItems[i].Freeze(false);
			}
		}
		UpdateNotify(false);
	}

	public int GetLastItemSlot()
	{
		int result = 0;
		for (int i = 0; i < mItems.Length; i++)
		{
			UEIvtrItem uEIvtrItem = mItems[i];
			if (uEIvtrItem != null)
			{
				result = i;
			}
		}
		return result;
	}

	public int GetSize()
	{
		return mItems.Length;
	}

	public bool IsReady()
	{
		return mIsReady;
	}

	public void UpdateNotify(bool isReload, int slot = -1)
	{
		DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (dialog != null)
		{
			dialog.UpdateShow();
		}
		DlgEquip dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquip>();
		if (dialog2 != null)
		{
			dialog2.UpdateShow();
		}
		if (mIvtrType == IVTR_TYPE.IVTR_EQUIPMENT)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.UpdateEquipSkins(hostPlayer.ServerEffectLvl);
			}
			DlgGemInlay dialog3 = UEGlobal.GetUIMan().GetDialog<DlgGemInlay>();
			if (dialog3 != null)
			{
				dialog3.UpdateShow();
			}
		}
		DlgServantEquip dialog4 = UEGlobal.GetUIMan().GetDialog<DlgServantEquip>();
		if (dialog4 != null)
		{
			dialog4.RefreshBagInfo();
		}
	}

	public int GetItemInfo(uint tid, out int slot, out UEIvtrItem item)
	{
		slot = -1;
		item = null;
		int itemTotalNum = GetItemTotalNum(tid);
		if (itemTotalNum > 0)
		{
			slot = FindItem(tid);
			item = GetItem(slot);
		}
		return itemTotalNum;
	}

	public void InventoryItemChange()
	{
		if (mIvtrType == IVTR_TYPE.IVTR_EQUIP_PACK)
		{
			DlgEquipCompose dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipCompose>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.RefreshBagEquip();
			}
		}
		if (mIvtrType == IVTR_TYPE.IVTR_EQUIP_PACK || mIvtrType == IVTR_TYPE.IVTR_MINION_PACK || mIvtrType == IVTR_TYPE.IVTR_NORMAL_PACK)
		{
			DlgAuctionSell dialog2 = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
			if (dialog2 != null)
			{
				dialog2.UpdateBagView();
			}
		}
	}

	public void RemoveAllitemNewTag()
	{
		for (int i = 0; i < mItems.Length; i++)
		{
			if (mItems[i] != null)
			{
				mItems[i].ShowNewTag = false;
			}
		}
	}

	public List<UEIvtrItem> GetAllSlotItems()
	{
		List<UEIvtrItem> list = new List<UEIvtrItem>();
		for (int i = 0; i < mItems.Length; i++)
		{
			list.Add(mItems[i]);
		}
		return list;
	}

	public List<KeyValuePair<int, UEIvtrItem>> GetAllItemAndIndex()
	{
		List<KeyValuePair<int, UEIvtrItem>> list = new List<KeyValuePair<int, UEIvtrItem>>();
		if (mItems != null)
		{
			for (int i = 0; i < mItems.Length; i++)
			{
				if (mItems[i] != null && mItems[i].IsEquipment())
				{
					KeyValuePair<int, UEIvtrItem> item = new KeyValuePair<int, UEIvtrItem>(i, mItems[i]);
					list.Add(item);
				}
			}
		}
		return list;
	}
}
