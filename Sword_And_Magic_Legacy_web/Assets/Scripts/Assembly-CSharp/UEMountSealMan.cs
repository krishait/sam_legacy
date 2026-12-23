using System.Collections.Generic;

public class UEMountSealMan
{
	public enum SelectColor
	{
		Blue = 3,
		Purple = 4,
		Orange = 5
	}

	public struct UpgradeEffectInfo
	{
		public int mountId;

		public int slotIndex;
	}

	public List<MOUNTEQUIP_SELECT_INFO> mMountEquipInPackList = new List<MOUNTEQUIP_SELECT_INFO>();

	public bool isBlueCheck;

	public bool isPurpleCheck;

	public bool isOrangeCheck;

	public bool NeedPlayEmpowerEffect;

	public UpgradeEffectInfo effectInfo;

	public Queue<UpgradeEffectInfo> effectInfoList = new Queue<UpgradeEffectInfo>();

	public const int MOUNT_EQUIP_STACK_LEVEL = 6;

	public void AddUpgradeEffectInfo(int MountID, int slotPos)
	{
		UpgradeEffectInfo item = new UpgradeEffectInfo
		{
			mountId = MountID,
			slotIndex = slotPos
		};
		effectInfoList.Enqueue(item);
	}

	public int GetFirstCanEquipMountId(MountDisPlayType type = MountDisPlayType.All)
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null)
		{
			return -1;
		}
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan == null)
		{
			return -1;
		}
		UEHostMount.MountInfo info = hostMount.GetInfo();
		if (info == null)
		{
			return -1;
		}
		for (int num = info.lstUnlockMount.Count - 1; num >= 0; num--)
		{
			UEHostMount.MountInfo.UnLockMount unLockMount = info.lstUnlockMount[num];
			if (unLockMount != null)
			{
				bool flag = false;
				if (type == MountDisPlayType.All)
				{
					flag = true;
				}
				else
				{
					UIDataMount mountUIData = mountMan.GetMountUIData(unLockMount.MountID);
					if (mountUIData != null && mountUIData.disPlayType == (int)type)
					{
						flag = true;
					}
				}
				if (flag && hostMount.IsFullMount(unLockMount))
				{
					return unLockMount.MountID;
				}
			}
		}
		return -1;
	}

	private int GetFirstCanDo(MountDisPlayType type = MountDisPlayType.All)
	{
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan == null)
		{
			return -1;
		}
		int firstCanEquipMountId = GetFirstCanEquipMountId(type);
		if (firstCanEquipMountId > 0)
		{
			return -1;
		}
		return -1;
	}

	public void CheckByColor(SelectColor color, bool Check, int maxLimit)
	{
		int num = ((mMountEquipInPackList.Count >= maxLimit) ? maxLimit : mMountEquipInPackList.Count);
		for (int i = 0; i < num; i++)
		{
			if (mMountEquipInPackList[i].MountEquip != null && mMountEquipInPackList[i].MountEquip.Quality == (int)color)
			{
				mMountEquipInPackList[i].isCheck = Check;
			}
		}
	}

	public void CheckPiece(int maxLimit)
	{
		int num = ((mMountEquipInPackList.Count >= maxLimit) ? maxLimit : mMountEquipInPackList.Count);
		for (int i = 0; i < num; i++)
		{
			if (mMountEquipInPackList[i].MountEquip != null && mMountEquipInPackList[i].MountEquip.is_piece)
			{
				mMountEquipInPackList[i].isCheck = true;
			}
		}
	}

	public void SetMountEquipInPackList()
	{
		mMountEquipInPackList.Clear();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item == null || !(item is UEIvtrMountEquip))
			{
				continue;
			}
			UEIvtrMountEquip uEIvtrMountEquip = item as UEIvtrMountEquip;
			if (uEIvtrMountEquip == null)
			{
				continue;
			}
			if (uEIvtrMountEquip.level < 6)
			{
				MOUNTEQUIP_SELECT_INFO mOUNTEQUIP_SELECT_INFO = new MOUNTEQUIP_SELECT_INFO();
				mOUNTEQUIP_SELECT_INFO.MountEquip = uEIvtrMountEquip;
				mOUNTEQUIP_SELECT_INFO.Index = (short)i;
				mOUNTEQUIP_SELECT_INFO.stackNum = hostPack.GetItemNumBySlot(i);
				mOUNTEQUIP_SELECT_INFO.isCheck = uEIvtrMountEquip.is_piece;
				mMountEquipInPackList.Add(mOUNTEQUIP_SELECT_INFO);
				continue;
			}
			int itemNumBySlot = hostPack.GetItemNumBySlot(i);
			for (int j = 0; j < itemNumBySlot; j++)
			{
				MOUNTEQUIP_SELECT_INFO mOUNTEQUIP_SELECT_INFO2 = new MOUNTEQUIP_SELECT_INFO();
				mOUNTEQUIP_SELECT_INFO2.MountEquip = uEIvtrMountEquip;
				mOUNTEQUIP_SELECT_INFO2.Index = (short)i;
				mOUNTEQUIP_SELECT_INFO2.stackNum = 1;
				mOUNTEQUIP_SELECT_INFO2.isCheck = false;
				mMountEquipInPackList.Add(mOUNTEQUIP_SELECT_INFO2);
			}
		}
		mMountEquipInPackList.Sort(SortPackList);
	}

	private int SortPackList(MOUNTEQUIP_SELECT_INFO i, MOUNTEQUIP_SELECT_INFO j)
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null || i.MountEquip == null || j.MountEquip == null)
		{
			return 0;
		}
		if (i.MountEquip.Quality < j.MountEquip.Quality)
		{
			return -1;
		}
		if (i.MountEquip.Quality > j.MountEquip.Quality)
		{
			return 1;
		}
		if (i.MountEquip.level < j.MountEquip.level)
		{
			return -1;
		}
		if (i.MountEquip.level > j.MountEquip.level)
		{
			return 1;
		}
		return (i.MountEquip.affix >= j.MountEquip.affix) ? 1 : (-1);
	}

	public ushort[] GetCmdSlot(out bool isAllCannotEquip)
	{
		isAllCannotEquip = true;
		List<ushort> list = new List<ushort>();
		for (int i = 0; i < mMountEquipInPackList.Count; i++)
		{
			if (mMountEquipInPackList[i].MountEquip != null && mMountEquipInPackList[i].isCheck && mMountEquipInPackList[i].Index >= 0)
			{
				if (isAllCannotEquip)
				{
					isAllCannotEquip = isAllMountCannotEquipThisMountEquip((int)mMountEquipInPackList[i].MountEquip.Tid);
				}
				for (int j = 0; j < mMountEquipInPackList[i].stackNum; j++)
				{
					list.Add((ushort)mMountEquipInPackList[i].Index);
				}
			}
		}
		return list.ToArray();
	}

	public bool isAllMountCannotEquipThisMountEquip(int mountEquipId)
	{
		UEMountMan mountMan = UEGlobal.GetMountMan();
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (mountMan != null && hostMount != null)
		{
			for (int i = 0; i < hostMount.GetUnlockMountLst().Count; i++)
			{
				UEHostMount.MountInfo.UnLockMount unLockMount = hostMount.GetUnlockMountLst()[i];
				if (unLockMount == null || unLockMount.MountEquipId == null)
				{
					continue;
				}
				int[] mountEquipId2 = hostMount.GetUnlockMountLst()[i].MountEquipId;
				for (int j = 0; j < mountEquipId2.Length; j++)
				{
					if (mountEquipId2[j] == 0 && mountMan.CanEquipInMount(unLockMount.MountID, mountEquipId, j, false))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public int GetEmpowerNum()
	{
		int num = 0;
		for (int i = 0; i < mMountEquipInPackList.Count; i++)
		{
			UEIvtrMountEquip mountEquip = mMountEquipInPackList[i].MountEquip;
			if (mountEquip != null && mountEquip.upgrade_id > 0 && mMountEquipInPackList[i].isCheck)
			{
				MOUNT_EQUIP_UPGRADE_CONFIG mountEquipUpgradeTable = UEDataUtil.GetMountEquipUpgradeTable((uint)mountEquip.upgrade_id);
				if (mountEquipUpgradeTable != null && mountEquipUpgradeTable.need_exp != null && mountEquipUpgradeTable.need_exp.Length >= mountEquip.level && mountEquip.level > 0)
				{
					num += mountEquipUpgradeTable.need_exp[mountEquip.level - 1] * mMountEquipInPackList[i].stackNum;
				}
			}
		}
		return num;
	}

	public bool CanUpgradeByMountEquipLevel(uint mountEquipId, bool ShowNotify = false)
	{
		UEIvtrMountEquip uEIvtrMountEquip = UEIvtrItem.CreateItem(mountEquipId, 0u, 1) as UEIvtrMountEquip;
		if (uEIvtrMountEquip != null)
		{
			UEIvtrMountEquip uEIvtrMountEquip2 = UEIvtrItem.CreateItem((uint)uEIvtrMountEquip.next_level_tid, 0u, 1) as UEIvtrMountEquip;
			if (uEIvtrMountEquip2 != null && uEIvtrMountEquip.next_level_tid > 0 && uEIvtrMountEquip.level < uEIvtrMountEquip.max_level)
			{
				return true;
			}
		}
		if (ShowNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_SEAL_CAN_NOT_UPGRADE_LEVEL_MAX"));
		}
		return false;
	}

	public bool CanUpgradeByPlayerLevel(uint mountEquipId, bool ShowNotify = false)
	{
		UEIvtrMountEquip uEIvtrMountEquip = UEIvtrItem.CreateItem(mountEquipId, 0u, 1) as UEIvtrMountEquip;
		if (uEIvtrMountEquip != null)
		{
			UEIvtrMountEquip uEIvtrMountEquip2 = UEIvtrItem.CreateItem((uint)uEIvtrMountEquip.next_level_tid, 0u, 1) as UEIvtrMountEquip;
			if (uEIvtrMountEquip2 != null)
			{
				if (uEIvtrMountEquip2.limit_level <= UEGlobal.GetHostPlayerLevel())
				{
					return true;
				}
				if (ShowNotify)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_SEAL_CAN_NOT_UPGRADE_PLAYERLEVEL"), uEIvtrMountEquip2.limit_level));
				}
				return false;
			}
		}
		return false;
	}

	public bool CanUpgradeMountEquip(uint mountEquipId, out int nextLevelNeedPower, bool ShowNotify = false)
	{
		nextLevelNeedPower = 0;
		if (CanUpgradeByMountEquipLevel(mountEquipId, ShowNotify) && CanUpgradeByPlayerLevel(mountEquipId, ShowNotify))
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount != null)
			{
				UEIvtrMountEquip uEIvtrMountEquip = UEIvtrItem.CreateItem(mountEquipId, 0u, 1) as UEIvtrMountEquip;
				if (uEIvtrMountEquip != null && uEIvtrMountEquip.next_level_tid > 0)
				{
					UEIvtrMountEquip uEIvtrMountEquip2 = UEIvtrItem.CreateItem((uint)uEIvtrMountEquip.next_level_tid, 0u, 1) as UEIvtrMountEquip;
					if (uEIvtrMountEquip2 != null && uEIvtrMountEquip.upgrade_id > 0 && uEIvtrMountEquip.next_level_tid > 0)
					{
						MOUNT_EQUIP_UPGRADE_CONFIG mountEquipUpgradeTable = UEDataUtil.GetMountEquipUpgradeTable((uint)uEIvtrMountEquip.upgrade_id);
						if (mountEquipUpgradeTable != null && mountEquipUpgradeTable.need_exp != null && mountEquipUpgradeTable.need_exp.Length >= uEIvtrMountEquip.level && uEIvtrMountEquip.level > 0)
						{
							nextLevelNeedPower = mountEquipUpgradeTable.need_exp[uEIvtrMountEquip.level] - mountEquipUpgradeTable.need_exp[uEIvtrMountEquip.level - 1];
							if (nextLevelNeedPower > 0 && nextLevelNeedPower <= hostMount.MountequipPower)
							{
								return true;
							}
							if (ShowNotify)
							{
								UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_SEAL_CAN_NOT_UPGRADE_POWER"));
							}
							return false;
						}
					}
				}
			}
		}
		if (ShowNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_SEAL_CAN_NOT_UPGRADE"));
		}
		return false;
	}
}
