using System;
using System.Collections.Generic;
using System.Text;

public class UEMountMan
{
	public struct ServantUnlockData
	{
		public uint id;

		public uint level;

		public uint star;
	}

	public enum UnlockType
	{
		NONE = -1,
		MOUNT_NUM = 0,
		TASK = 1,
		ITEM = 2,
		SERVANT = 3,
		MOUNT = 4
	}

	public const int SlotMaxNum = 3;

	public List<MountStarCell> mStarsCells = new List<MountStarCell>();

	public UEHostMount mMount;

	public UEHostMount.MountInfo mInfo;

	public List<UIDataMount> mMountXmlData = new List<UIDataMount>();

	public Dictionary<int, List<string>> mMountDesDict = new Dictionary<int, List<string>>();

	public List<ServantUnlockData> ServantData = new List<ServantUnlockData>();

	public List<MountCell> cellData = new List<MountCell>();

	public List<string> ShowPropsList = new List<string>();

	public List<MOUNTEQUIP_INFO> mMountEquipInPackList = new List<MOUNTEQUIP_INFO>();

	public List<BreakAttribute> BreakAttributeCells = new List<BreakAttribute>();

	private int MountIdForSort;

	private int SlotIndexForSort;

	private const float INTSHOWLIMIT = 1f;

	private const float FLOATSHOWLIMIT = 0.01f;

	private const float FLOATSHOWLIMIT2 = 0.0001f;

	public bool Init()
	{
		mMount = UEGlobal.GetHostMount();
		if (mMount == null)
		{
			return false;
		}
		mMountXmlData = UIDataUtil.GetLstMount();
		if (mMountXmlData == null)
		{
			return false;
		}
		mMountDesDict.Clear();
		for (int i = 0; i < mMountXmlData.Count; i++)
		{
			List<string> list = new List<string>();
			list.Add(mMountXmlData[i].unlockDes1);
			list.Add(mMountXmlData[i].unlockDes2);
			list.Add(mMountXmlData[i].unlockDes3);
			mMountDesDict[(int)mMountXmlData[i].tid] = list;
		}
		return true;
	}

	public UIDataMount GetMountUIData(int mountId)
	{
		if (mMountXmlData != null)
		{
			for (int i = 0; i < mMountXmlData.Count; i++)
			{
				if (mMountXmlData[i] != null && mMountXmlData[i].tid == mountId)
				{
					return mMountXmlData[i];
				}
			}
		}
		return null;
	}

	public void DataRefresh()
	{
		mInfo = mMount.GetInfo();
		cellData = GetMountCellData();
		SetCellData(true);
	}

	public void SortCellDataForSeal()
	{
		cellData.Sort(SortForSeal);
	}

	public int SortForSeal(MountCell i, MountCell j)
	{
		if (mMount == null)
		{
			return 0;
		}
		bool flag = CanEquipInMountAboutSlot(i.mountID, false);
		bool flag2 = CanEquipInMountAboutSlot(j.mountID, false);
		if (flag && !flag2)
		{
			return -1;
		}
		if (!flag && flag2)
		{
			return 1;
		}
		bool flag3 = mMount.GetUnlockMountInfo(i.mountID) != null;
		bool flag4 = mMount.GetUnlockMountInfo(j.mountID) != null;
		if (flag3 && !flag4)
		{
			return -1;
		}
		if (!flag3 && flag4)
		{
			return 1;
		}
		return (i.mountID >= j.mountID) ? 1 : (-1);
	}

	public string GetDes(int mountId, int index)
	{
		return mMountDesDict[mountId][index];
	}

	public string GetUnlockNumDes(int mountId, int index)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountId);
		if (mountConfig == null)
		{
			return string.Empty;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return string.Empty;
		}
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null)
		{
			return string.Empty;
		}
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan == null)
		{
			return string.Empty;
		}
		switch (GetUnLockType(mountId))
		{
		case UnlockType.NONE:
			return string.Empty;
		case UnlockType.MOUNT_NUM:
		{
			int canMountNum = hostMount.GetCanMountNum();
			uint unlock_req_mount_num = mountConfig.unlock_req_mount_num;
			if (unlock_req_mount_num != 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendFormat("{0}/{1}", canMountNum, unlock_req_mount_num);
				return stringBuilder2.ToString();
			}
			break;
		}
		case UnlockType.TASK:
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return string.Empty;
			}
			uint taskID = 0u;
			uint num3 = 0u;
			switch (index)
			{
			case 0:
				taskID = mountConfig.unlock_req_mount_task_id1;
				num3 = mountConfig.unlock_req_mount_task_finish_times1;
				break;
			case 1:
				taskID = mountConfig.unlock_req_mount_task_id2;
				num3 = mountConfig.unlock_req_mount_task_finish_times2;
				break;
			}
			return string.Format("{0}/{1}", hostTaskMan.GetTaskCompleteCount(taskID), num3);
		}
		case UnlockType.ITEM:
		{
			int num2 = ((hostPackSet != null) ? hostPackSet.GetItemNum(mountConfig.unlock_req_item[index].unlock_req_item_tid) : 0);
			uint unlock_req_item_num = mountConfig.unlock_req_item[index].unlock_req_item_num;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}/{1}", num2, unlock_req_item_num);
			return stringBuilder.ToString();
		}
		case UnlockType.MOUNT:
		{
			UEHostMount hostMount2 = UEGlobal.GetHostMount();
			if (hostMount2 != null)
			{
				int num = (CheckMount(mountConfig.unlock_mounts[index].id, (MountUnlockSystemStatus)mountConfig.unlock_mounts[index].status) ? 1 : 0);
				return string.Format("{0}/{1}", num, 1);
			}
			return null;
		}
		}
		return mMountDesDict[mountId][index];
	}

	private bool CheckMount(int mountId, MountUnlockSystemStatus status)
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null)
		{
			return false;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = hostMount.GetUnlockMountInfo(mountId);
		if (unlockMountInfo != null)
		{
			switch (status)
			{
			case MountUnlockSystemStatus.Unlock:
				return true;
			case MountUnlockSystemStatus.Active:
				if (unlockMountInfo.MountLevel >= hostMount.GetMountActiveStage(mountId))
				{
					return true;
				}
				break;
			case MountUnlockSystemStatus.MaxStage:
				if (hostMount.GetMountMaxStage(mountId) == unlockMountInfo.MountLevel && hostMount.IsMountStarFull(unlockMountInfo))
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private string GetStringByType(string systemName, int systemStatus, string name, int activeStage = 0)
	{
		switch ((MountUnlockSystemStatus)systemStatus)
		{
		case MountUnlockSystemStatus.Unlock:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_UNLOCK"), systemName, name);
		case MountUnlockSystemStatus.Active:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_ACTIVE"), systemName, name, activeStage);
		case MountUnlockSystemStatus.MaxStage:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_MAX_STAGE"), systemName, name);
		default:
			return null;
		}
	}

	public UnlockType GetUnLockType(int mountID)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		if (mountConfig == null)
		{
			return UnlockType.NONE;
		}
		if (mountConfig.unlock_req_mount_num != 0)
		{
			return UnlockType.MOUNT_NUM;
		}
		if (mountConfig.unlock_req_mount_task_id1 != 0 || mountConfig.unlock_req_mount_task_id2 != 0)
		{
			return UnlockType.TASK;
		}
		if (mountConfig.unlock_req_item[0].unlock_req_item_tid != 0 || mountConfig.unlock_req_item[1].unlock_req_item_tid != 0)
		{
			return UnlockType.ITEM;
		}
		if (mountConfig.unlock_req_servant[0].unlock_req_servant_tid != 0 || mountConfig.unlock_req_servant[1].unlock_req_servant_tid != 0 || mountConfig.unlock_req_servant[2].unlock_req_servant_tid != 0)
		{
			return UnlockType.SERVANT;
		}
		if (HaveUnlockMounts(mountID))
		{
			return UnlockType.MOUNT;
		}
		return UnlockType.NONE;
	}

	private bool HaveUnlockMounts(int mountID)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		if (mountConfig == null)
		{
			return false;
		}
		for (int i = 0; i < mountConfig.unlock_mounts.Length; i++)
		{
			if (mountConfig.unlock_mounts[i].id > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanUnlock(int mountID, out int usingUnlockCells)
	{
		usingUnlockCells = 0;
		if (mMount == null)
		{
			return false;
		}
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mountID);
		if (unlockMountInfo != null)
		{
			return false;
		}
		switch (GetUnLockType(mountID))
		{
		case UnlockType.NONE:
			return true;
		case UnlockType.MOUNT_NUM:
		{
			int canMountNum = mMount.GetCanMountNum();
			uint unlock_req_mount_num = mountConfig.unlock_req_mount_num;
			usingUnlockCells = 1;
			return canMountNum >= unlock_req_mount_num;
		}
		case UnlockType.TASK:
		{
			uint unlock_req_mount_task_id = mountConfig.unlock_req_mount_task_id1;
			uint unlock_req_mount_task_finish_times = mountConfig.unlock_req_mount_task_finish_times1;
			uint unlock_req_mount_task_id2 = mountConfig.unlock_req_mount_task_id2;
			uint unlock_req_mount_task_finish_times2 = mountConfig.unlock_req_mount_task_finish_times2;
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return false;
			}
			bool flag3 = false;
			if (unlock_req_mount_task_id != 0)
			{
				UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(unlock_req_mount_task_id);
				if (taskTempByID == null)
				{
					return false;
				}
				if (hostTaskMan.GetTaskCompleteCount(unlock_req_mount_task_id) >= unlock_req_mount_task_finish_times)
				{
					flag3 = true;
				}
				usingUnlockCells = 1;
			}
			bool flag4 = false;
			if (unlock_req_mount_task_id2 != 0)
			{
				UETaskDef.UETask taskTempByID2 = UEGlobal.GetTaskMan().GetTaskTempByID(unlock_req_mount_task_id2);
				if (taskTempByID2 == null)
				{
					return false;
				}
				if (hostTaskMan.GetTaskCompleteCount(unlock_req_mount_task_id2) >= unlock_req_mount_task_finish_times2)
				{
					flag4 = true;
				}
				usingUnlockCells = 2;
			}
			else
			{
				flag4 = true;
			}
			return flag3 && flag4;
		}
		case UnlockType.ITEM:
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			if (hostPackSet == null)
			{
				return false;
			}
			int num = ((hostPackSet != null) ? hostPackSet.GetItemNum(mountConfig.unlock_req_item[0].unlock_req_item_tid) : 0);
			uint unlock_req_item_num = mountConfig.unlock_req_item[0].unlock_req_item_num;
			int num2 = ((hostPackSet != null) ? hostPackSet.GetItemNum(mountConfig.unlock_req_item[1].unlock_req_item_tid) : 0);
			uint unlock_req_item_num2 = mountConfig.unlock_req_item[1].unlock_req_item_num;
			bool flag = false;
			if (unlock_req_item_num != 0)
			{
				if (num >= unlock_req_item_num)
				{
					flag = true;
				}
				usingUnlockCells = 1;
			}
			bool flag2 = false;
			if (unlock_req_item_num2 != 0)
			{
				if (num2 >= unlock_req_item_num2)
				{
					flag2 = true;
				}
				usingUnlockCells = 2;
			}
			else
			{
				flag2 = true;
			}
			return flag && flag2;
		}
		case UnlockType.SERVANT:
		{
			ServantData.Clear();
			for (int k = 0; k < 3; k++)
			{
				ServantUnlockData item = new ServantUnlockData
				{
					id = mountConfig.unlock_req_servant[k].unlock_req_servant_tid,
					level = mountConfig.unlock_req_servant[k].unlock_req_servant_level,
					star = mountConfig.unlock_req_servant[k].unlock_req_servant_star
				};
				if (item.id != 0)
				{
					ServantData.Add(item);
				}
			}
			usingUnlockCells = ServantData.Count;
			bool result = true;
			for (int l = 0; l < ServantData.Count; l++)
			{
				UEHostServant.ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem(ServantData[l].id));
				if (servantItem != null && (servantItem.Level < ServantData[l].level || servantItem.StarNum < ServantData[l].star))
				{
					result = false;
				}
			}
			return result;
		}
		case UnlockType.MOUNT:
		{
			for (int i = 0; i < mountConfig.unlock_mounts.Length; i++)
			{
				if (mountConfig.unlock_mounts[i].id > 0)
				{
					usingUnlockCells++;
				}
			}
			for (int j = 0; j < mountConfig.unlock_mounts.Length; j++)
			{
				UEHostMount hostMount = UEGlobal.GetHostMount();
				if (hostMount == null)
				{
					return false;
				}
				if (mountConfig.unlock_mounts[j].id <= 0)
				{
					continue;
				}
				UEHostMount.MountInfo.UnLockMount unlockMountInfo2 = hostMount.GetUnlockMountInfo(mountConfig.unlock_mounts[j].id);
				if (unlockMountInfo2 != null)
				{
					if (mountConfig.unlock_mounts[j].status == 0)
					{
						continue;
					}
					if (mountConfig.unlock_mounts[j].status == 1)
					{
						if (unlockMountInfo2.MountLevel < hostMount.GetMountActiveStage(mountConfig.unlock_mounts[j].id))
						{
							return false;
						}
					}
					else if (mountConfig.unlock_mounts[j].status == 2 && (hostMount.GetMountMaxStage(mountConfig.unlock_mounts[j].id) != unlockMountInfo2.MountLevel || !hostMount.IsMountStarFull(unlockMountInfo2)))
					{
						return false;
					}
					continue;
				}
				return false;
			}
			return true;
		}
		default:
			return false;
		}
	}

	private int GetCellIndexByMountId(int MountId)
	{
		for (int i = 0; i < cellData.Count; i++)
		{
			if (cellData[i].mountID == MountId)
			{
				return i;
			}
		}
		return -1;
	}

	private void SetCellDataName()
	{
		for (int i = 0; i < cellData.Count; i++)
		{
			for (int j = 0; j < mMountXmlData.Count; j++)
			{
				if (cellData[i].mountID == mMountXmlData[j].tid)
				{
					cellData[i].name = mMountXmlData[j].name;
				}
			}
		}
	}

	private void SetCellDataName(List<MountCell> cellInfos)
	{
		if (cellInfos == null)
		{
			return;
		}
		for (int i = 0; i < cellInfos.Count; i++)
		{
			for (int j = 0; j < mMountXmlData.Count; j++)
			{
				if (cellInfos[i].mountID == mMountXmlData[j].tid)
				{
					cellInfos[i].name = mMountXmlData[j].name;
				}
			}
		}
	}

	public void SetCellData(bool setName = false)
	{
		for (int i = 0; i < cellData.Count; i++)
		{
			UEHostMount.MountInfo.UnLockMount curMountInfo = mMount.GetCurMountInfo();
			uint activeTimeStamp = mMount.GetActiveTimeStamp((uint)cellData[i].mountID);
			if (cellData[i].mountID == mMount.ActiveMount && (mMount.CanCurMountBeCalled(cellData[i].mountID) || activeTimeStamp != 0))
			{
				cellData[i].isActive = true;
			}
			else
			{
				cellData[i].isActive = false;
			}
			cellData[i].isTimeActive = activeTimeStamp != 0;
		}
		if (setName)
		{
			SetCellDataName();
		}
	}

	public void SetCellData(List<MountCell> cellInfos, bool setName = false)
	{
		if (cellInfos != null)
		{
			for (int i = 0; i < cellInfos.Count; i++)
			{
				UEHostMount.MountInfo.UnLockMount curMountInfo = mMount.GetCurMountInfo();
				uint activeTimeStamp = mMount.GetActiveTimeStamp((uint)cellInfos[i].mountID);
				if (cellInfos[i].mountID == mMount.ActiveMount && (mMount.CanCurMountBeCalled(cellInfos[i].mountID) || activeTimeStamp != 0))
				{
					cellInfos[i].isActive = true;
				}
				else
				{
					cellInfos[i].isActive = false;
				}
				cellInfos[i].isTimeActive = activeTimeStamp != 0;
			}
		}
		if (setName)
		{
			SetCellDataName(cellInfos);
		}
	}

	public List<MountCell> GetMountCellData()
	{
		List<MountCell> list = new List<MountCell>();
		List<int> allMountIDs = mMount.GetAllMountIDs();
		List<UEHostMount.MountInfo.UnLockMount> unlockMountLst = mMount.GetUnlockMountLst();
		for (int i = 0; i < unlockMountLst.Count; i++)
		{
			MountCell mountCell = new MountCell();
			mountCell.level = unlockMountLst[i].MountLevel;
			mountCell.islock = false;
			mountCell.mountID = unlockMountLst[i].MountID;
			mountCell.isMaxStage = ((mMount.GetMountMaxStage(unlockMountLst[i].MountID) == unlockMountLst[i].MountLevel && mMount.IsMountStarFull(unlockMountLst[i])) ? true : false);
			mountCell.name = mMount.GetCellName(mountCell.mountID);
			mountCell.mount_slot = mMount.GetMountEquipSlotQuilty(mountCell.mountID);
			list.Add(mountCell);
		}
		for (int j = 0; j < allMountIDs.Count; j++)
		{
			bool flag = true;
			for (int k = 0; k < unlockMountLst.Count; k++)
			{
				if (unlockMountLst[k].MountID == allMountIDs[j])
				{
					flag = false;
				}
			}
			if (flag)
			{
				MountCell mountCell2 = new MountCell();
				mountCell2.level = 0;
				mountCell2.islock = true;
				mountCell2.mountID = allMountIDs[j];
				mountCell2.isMaxStage = false;
				mountCell2.name = mMount.GetCellName(mountCell2.mountID);
				mountCell2.mount_slot = mMount.GetMountEquipSlotQuilty(mountCell2.mountID);
				list.Add(mountCell2);
			}
		}
		return list;
	}

	private int GetFirstCanDo()
	{
		int num = 0;
		bool flag = false;
		for (int num2 = mInfo.lstUnlockMount.Count - 1; num2 >= 0; num2--)
		{
			UEHostMount.MountInfo.UnLockMount unLockMount = mInfo.lstUnlockMount[num2];
			if (!mMount.IsMountStarFull(unLockMount) || (mMount.IsMountStarFull(unLockMount) && mMount.GetMountMaxStage(unLockMount.MountID) != unLockMount.MountLevel))
			{
				num = num2;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			num += mInfo.lstUnlockMount.Count;
		}
		return num;
	}

	public void SetCellStarInfo(int id)
	{
		if (mMount == null)
		{
			return;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(id);
		if (unlockMountInfo == null)
		{
			return;
		}
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = mMount.GetMountStageConfigByLevel(unlockMountInfo.MountID, unlockMountInfo.MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return;
		}
		mStarsCells.Clear();
		for (int i = 0; i < mountStageConfigByLevel.attrs.Length; i++)
		{
			if (mountStageConfigByLevel.attrs[i].is_open_attr != 0)
			{
				MountStarCell mountStarCell = new MountStarCell();
				mountStarCell.index = i;
				mountStarCell.star = unlockMountInfo.MountStarLevels[i];
				mountStarCell.value = mountStageConfigByLevel.attrs[i].attr_base;
				mountStarCell.addvalue = mountStarCell.star * mountStageConfigByLevel.attrs[i].incr_attr_each_up;
				mountStarCell.isActive = true;
				mountStarCell.openLevel = mMount.GetOpenLevel(unlockMountInfo.MountID, i);
				mStarsCells.Add(mountStarCell);
			}
		}
		List<Mount_UnActiveInfo> unActiveList = mMount.GetUnActiveList(id);
		if (unActiveList == null)
		{
			return;
		}
		for (int j = 0; j < unActiveList.Count; j++)
		{
			MOUNT_STAGE_CONFIG mountStageConfigByLevel2 = mMount.GetMountStageConfigByLevel(id, unActiveList[j].activeStage);
			if (mountStageConfigByLevel2 != null)
			{
				MountStarCell mountStarCell2 = new MountStarCell();
				mountStarCell2.index = unActiveList[j].index;
				mountStarCell2.star = unActiveList[j].activeStage;
				mountStarCell2.value = mountStageConfigByLevel2.attrs[unActiveList[j].index].attr_base;
				mountStarCell2.addvalue = 0;
				mountStarCell2.isActive = false;
				mountStarCell2.openLevel = mountStarCell2.star;
				mStarsCells.Add(mountStarCell2);
			}
		}
		mStarsCells.Sort(SortByIndex);
	}

	public void SetBreakAttributeCellInfo(int id)
	{
		BreakAttributeCells = GetBreakAttributes(id);
	}

	public List<BreakAttribute> GetBreakAttributes(int id)
	{
		List<BreakAttribute> list = new List<BreakAttribute>();
		if (mMount == null)
		{
			return list;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(id);
		if (unlockMountInfo == null)
		{
			return list;
		}
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)id);
		if (mountConfig != null)
		{
			for (int i = 0; i < mountConfig.stage_addon_package_ids.Length; i++)
			{
				List<AddonProp> addonPropsByAddonPackID = UEPropUtil.GetAddonPropsByAddonPackID(mountConfig.stage_addon_package_ids[i]);
				if (addonPropsByAddonPackID.Count > 0)
				{
					BreakAttribute breakAttribute = new BreakAttribute();
					breakAttribute.Addons = addonPropsByAddonPackID;
					breakAttribute.Stage = unlockMountInfo.MountLevel;
					breakAttribute.OpenStage = i + 1;
					list.Add(breakAttribute);
				}
			}
		}
		return list;
	}

	public int GetBreakAttributesFightPower(int id)
	{
		List<BreakAttribute> breakAttributes = GetBreakAttributes(id);
		int num = 0;
		if (breakAttributes != null)
		{
			for (int i = 0; i < breakAttributes.Count; i++)
			{
				num += breakAttributes[i].GetFightPower();
			}
		}
		return num;
	}

	private int SortByIndex(MountStarCell i, MountStarCell j)
	{
		return (i.openLevel >= j.openLevel) ? 1 : (-1);
	}

	public void SetMountEquipProp(int mountId)
	{
		ShowPropsList.Clear();
		ShowPropsList = GetMountEquipProp(mountId);
	}

	public List<string> GetMountEquipProp(int mountId)
	{
		List<string> result = new List<string>();
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mountId);
		if (unlockMountInfo != null && unlockMountInfo.MountEquipId != null)
		{
			List<uint> list = new List<uint>();
			List<int> activeMountSlotAddonPercent = UEGlobal.GetHostMount().GetActiveMountSlotAddonPercent(mountId);
			for (int i = 0; i < unlockMountInfo.MountEquipId.Length; i++)
			{
				UEIvtrMountEquip uEIvtrMountEquip = UEIvtrItem.CreateItem((uint)unlockMountInfo.MountEquipId[i], 0u, 1) as UEIvtrMountEquip;
				if (uEIvtrMountEquip != null)
				{
					list.Add((uint)uEIvtrMountEquip.add_on_id);
				}
			}
			result = GetAddonPropsDesc(list, activeMountSlotAddonPercent);
		}
		return result;
	}

	public List<string> GetAddonPropsDesc(List<uint> addonPackIDs, List<int> slotAddonsPercent)
	{
		List<string> list = new List<string>();
		List<AddonProp> list2 = new List<AddonProp>();
		List<float> list3 = new List<float>();
		for (int i = 0; i < addonPackIDs.Count; i++)
		{
			int num = ((slotAddonsPercent != null && slotAddonsPercent.Count > i) ? slotAddonsPercent[i] : 0);
			List<AddonProp> addonPropsByAddonPackID = UEGlobal.GetAddonPropsByAddonPackID(addonPackIDs[i]);
			for (int j = 0; j < addonPropsByAddonPackID.Count; j++)
			{
				bool flag = false;
				for (int k = 0; k < list2.Count; k++)
				{
					if (addonPropsByAddonPackID[j].type == list2[k].type)
					{
						flag = true;
						if (UEGlobal.IsMasterOrResist((int)addonPropsByAddonPackID[j].type))
						{
							list2[k].intValue += addonPropsByAddonPackID[j].intValue;
							list3[k] += UEGlobal.GetMasterOrResistFloat((int)Math.Ceiling((float)(addonPropsByAddonPackID[j].intValue * num) / 100f));
						}
						else if (addonPropsByAddonPackID[j].isInt)
						{
							list2[k].intValue += addonPropsByAddonPackID[j].intValue;
							list3[k] += (float)addonPropsByAddonPackID[j].intValue * (float)num / 100f;
						}
						else
						{
							list2[k].floatValue += addonPropsByAddonPackID[j].floatValue;
							list3[k] += addonPropsByAddonPackID[j].floatValue * (float)num / 100f;
						}
					}
				}
				if (!flag)
				{
					list2.Add(addonPropsByAddonPackID[j]);
					if (UEGlobal.IsMasterOrResist((int)addonPropsByAddonPackID[j].type))
					{
						list3.Add(UEGlobal.GetMasterOrResistFloat((int)Math.Ceiling((float)(addonPropsByAddonPackID[j].intValue * num) / 100f)));
					}
					else if (addonPropsByAddonPackID[j].isInt)
					{
						list3.Add((float)addonPropsByAddonPackID[j].intValue * (float)num / 100f);
					}
					else
					{
						list3.Add(addonPropsByAddonPackID[j].floatValue * (float)num / 100f);
					}
				}
			}
		}
		for (int l = 0; l < list2.Count; l++)
		{
			if (list2[l] == null)
			{
				continue;
			}
			if (UEGlobal.IsMasterOrResist((int)list2[l].type))
			{
				if (list3[l] >= 0.01f)
				{
					list.Add(list2[l].GetDesc() + string.Format(UEGlobal.GetString("MOUNT_SLOT_ADD_FLOAT"), list3[l].ToString("0.##")));
				}
				else if (list3[l] > 0f && list3[l] < 0.01f)
				{
					list.Add(list2[l].GetDesc() + string.Format(UEGlobal.GetString("MOUNT_SLOT_ADD_FLOAT"), 0.01f.ToString("0.##")));
				}
				else
				{
					list.Add(list2[l].GetDesc());
				}
			}
			else if (list2[l].isInt)
			{
				if (list3[l] > 0f)
				{
					list.Add(list2[l].GetDesc() + string.Format(UEGlobal.GetString("MOUNT_SLOT_ADD_INT"), (int)Math.Ceiling(list3[l])));
				}
				else
				{
					list.Add(list2[l].GetDesc());
				}
			}
			else if (list3[l] >= 0.0001f)
			{
				list.Add(list2[l].GetDesc() + string.Format(UEGlobal.GetString("MOUNT_SLOT_ADD_FLOAT"), (list3[l] * 100f).ToString("0.##")));
			}
			else if (list3[l] > 0f && list3[l] < 0.0001f)
			{
				list.Add(list2[l].GetDesc() + string.Format(UEGlobal.GetString("MOUNT_SLOT_ADD_FLOAT"), 0.01f.ToString("0.##")));
			}
			else
			{
				list.Add(list2[l].GetDesc());
			}
		}
		return list;
	}

	public bool CanMountShine(int id, int level)
	{
		bool result = false;
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)id);
		if (mountConfig != null)
		{
			result = ((level >= mountConfig.activate_effect_stage) ? true : false);
		}
		return result;
	}

	public void SetMountEquipInPackList(int mountId, int slotID)
	{
		mMountEquipInPackList.Clear();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null && item is UEIvtrMountEquip)
			{
				UEIvtrMountEquip uEIvtrMountEquip = item as UEIvtrMountEquip;
				if (uEIvtrMountEquip != null && !uEIvtrMountEquip.is_piece)
				{
					MOUNTEQUIP_INFO item2 = new MOUNTEQUIP_INFO
					{
						MountEquip = uEIvtrMountEquip,
						Index = (short)i
					};
					mMountEquipInPackList.Add(item2);
				}
			}
		}
		MountIdForSort = mountId;
		SlotIndexForSort = slotID;
		mMountEquipInPackList.Sort(SortPackList);
	}

	private int SortPackList(MOUNTEQUIP_INFO i, MOUNTEQUIP_INFO j)
	{
		if (mMount == null || i.MountEquip == null || j.MountEquip == null)
		{
			return 0;
		}
		bool flag = CanEquipInMount(MountIdForSort, (int)i.MountEquip.Tid, SlotIndexForSort, false);
		bool flag2 = CanEquipInMount(MountIdForSort, (int)j.MountEquip.Tid, SlotIndexForSort, false);
		if (flag && !flag2)
		{
			return -1;
		}
		if (!flag && flag2)
		{
			return 1;
		}
		List<uint> list = new List<uint>();
		list.Add((uint)i.MountEquip.add_on_id);
		int fightPowerByAddonPackIDs = UEGlobal.GetFightPowerByAddonPackIDs(list);
		List<uint> list2 = new List<uint>();
		list2.Add((uint)j.MountEquip.add_on_id);
		int fightPowerByAddonPackIDs2 = UEGlobal.GetFightPowerByAddonPackIDs(list2);
		return (fightPowerByAddonPackIDs <= fightPowerByAddonPackIDs2) ? 1 : (-1);
	}

	public bool CanEquipInMountAboutSlot(int moutId, bool showTips = true, bool isMountEquip = true)
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return false;
		}
		if (specialIDConfig.mount_equip_unlock_level > UEGlobal.GetHostPlayerLevel())
		{
			if (showTips)
			{
				if (isMountEquip)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_UNLOCK_LEVEL"), specialIDConfig.mount_equip_unlock_level));
				}
				else
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_UNLOCK_LEVEL2"), specialIDConfig.mount_equip_unlock_level));
				}
			}
			return false;
		}
		if (mMount.GetUnlockMountInfo(moutId) == null || !mMount.IsFullMount(mMount.GetUnlockMountInfo(moutId)))
		{
			if (showTips)
			{
				if (isMountEquip)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_UNLOCK_NOT_FULL"));
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_UNLOCK_NOT_FULL2"));
				}
			}
			return false;
		}
		return true;
	}

	private bool CanEquipByPiece(int moutId, UEIvtrMountEquip armItem, int slotPsoition, bool showTips = true)
	{
		if (armItem == null)
		{
			return false;
		}
		return !armItem.is_piece;
	}

	private bool CanEquipByQuility(int moutId, UEIvtrMountEquip armItem, int slotPsoition, bool showTips = true)
	{
		if (armItem == null)
		{
			return false;
		}
		List<uint> mountEquipSlotQuilty = mMount.GetMountEquipSlotQuilty(moutId);
		if (mountEquipSlotQuilty != null && mountEquipSlotQuilty.Count > slotPsoition)
		{
			if (armItem.slot_max_quality > mountEquipSlotQuilty[slotPsoition])
			{
				if (showTips)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_EQUIP_QUALITY"));
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool CanEquipByAffix(int moutId, UEIvtrMountEquip armItem, int slotPsoition, bool showTips = true)
	{
		if (armItem == null)
		{
			return false;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(moutId);
		if (unlockMountInfo != null && unlockMountInfo.MountEquipId != null)
		{
			bool flag = false;
			for (int i = 0; i < unlockMountInfo.MountEquipId.Length; i++)
			{
				UEIvtrMountEquip uEIvtrMountEquip = UEIvtrItem.CreateItem((uint)unlockMountInfo.MountEquipId[i], 0u, 1) as UEIvtrMountEquip;
				if (uEIvtrMountEquip != null && uEIvtrMountEquip.affix == armItem.affix)
				{
					if (showTips)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_EQUIP_AFFIX"));
					}
					flag = true;
					return false;
				}
			}
			return !flag;
		}
		return false;
	}

	private bool CanEquipByLevel(UEIvtrMountEquip armItem, bool showTips = true)
	{
		if (armItem == null)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayerLevel() < armItem.limit_level)
		{
			if (showTips)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_EQUIP_LEVEL"), armItem.limit_level));
			}
			return false;
		}
		return true;
	}

	public bool CanEquipInMount(int moutId, int mountEquipID, int slotPsoition, bool showTips = true)
	{
		if (CanEquipInMountAboutSlot(moutId, showTips))
		{
			UEIvtrMountEquip uEIvtrMountEquip = UEIvtrItem.CreateItem((uint)mountEquipID, 0u, 1) as UEIvtrMountEquip;
			if (uEIvtrMountEquip != null && CanEquipByPiece(moutId, uEIvtrMountEquip, slotPsoition, showTips) && CanEquipByQuility(moutId, uEIvtrMountEquip, slotPsoition, showTips) && CanEquipByAffix(moutId, uEIvtrMountEquip, slotPsoition, showTips) && CanEquipByLevel(uEIvtrMountEquip, showTips))
			{
				return true;
			}
		}
		return false;
	}
}
