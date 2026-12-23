using System.Collections.Generic;
using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEHostMount
{
	public enum MountCheckResult
	{
		MCR_SUCCESS = 0,
		MCR_MONEY_UNENOUGH = 1,
		MCR_ITEM_UNENOUGH = 2,
		MCR_HOST_LEVEL_LOWER = 3,
		MCR_FIGHT_POWER_LOWER = 4,
		MCR_STAR_NO_FULL = 5,
		MCR_MOUNT_LEVEL_TOP = 6,
		MCR_MOUNT_CANNT_BREAK = 7,
		MCR_UNKNOWN = 8
	}

	public class MountInfo
	{
		public class UnLockMount
		{
			public int MountID;

			public int MountLevel;

			public byte[] MountStarLevels;

			public int Bless;

			public int[] MountEquipId = new int[5];

			public int[] cultivate_num = new int[5];

			public int[] quality = new int[5];
		}

		public class TimeInfo
		{
			public uint MountID;

			public uint TimeStamp;
		}

		public List<UnLockMount> lstUnlockMount = new List<UnLockMount>();

		public List<TimeInfo> lstTimeInfo = new List<TimeInfo>();
	}

	public const int MULTIMOUNT_LEADER_POS = 0;

	public uint MountequipPower;

	private MountInfo mInfo;

	private float OrgCarmerDistance;

	public uint ActiveMount { get; set; }

	public UEHostMount()
	{
		mInfo = new MountInfo();
	}

	public string GetCellName(int mountID)
	{
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		for (int i = 0; i < lstMount.Count; i++)
		{
			if (mountID == lstMount[i].tid)
			{
				return lstMount[i].name;
			}
		}
		return string.Empty;
	}

	public bool isAnyMountHaveEmptySlot(MountDisPlayType type = MountDisPlayType.All)
	{
		List<MountInfo.UnLockMount> unlockMountLst = GetUnlockMountLst();
		for (int i = 0; i < unlockMountLst.Count; i++)
		{
			if (type == MountDisPlayType.All)
			{
				if (HaveEmptySlotAndCanEquip(unlockMountLst[i].MountID))
				{
					return true;
				}
				continue;
			}
			UIDataMount mountUIData = GetMountUIData(unlockMountLst[i].MountID);
			if (mountUIData != null && mountUIData.disPlayType == (int)type && HaveEmptySlotAndCanEquip(unlockMountLst[i].MountID))
			{
				return true;
			}
		}
		return false;
	}

	public bool isAnyMountEquipCanUpgrade(MountDisPlayType type = MountDisPlayType.All)
	{
		List<MountInfo.UnLockMount> unlockMountLst = GetUnlockMountLst();
		for (int i = 0; i < unlockMountLst.Count; i++)
		{
			if (type == MountDisPlayType.All)
			{
				if (HaveMountEquipCanUpgrade(unlockMountLst[i].MountID))
				{
					return true;
				}
				continue;
			}
			UIDataMount mountUIData = GetMountUIData(unlockMountLst[i].MountID);
			if (mountUIData != null && mountUIData.disPlayType == (int)type && HaveMountEquipCanUpgrade(unlockMountLst[i].MountID))
			{
				return true;
			}
		}
		return false;
	}

	public MountDisPlayType GetMountDisPlayType(int mountId)
	{
		UIDataMount mountUIData = GetMountUIData(mountId);
		if (mountUIData != null)
		{
			return (MountDisPlayType)mountUIData.disPlayType;
		}
		return MountDisPlayType.InValid;
	}

	private UIDataMount GetMountUIData(int mountId)
	{
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		if (lstMount != null)
		{
			int i = 0;
			for (int count = lstMount.Count; i < count; i++)
			{
				if (lstMount[i] != null && lstMount[i].tid == mountId)
				{
					return lstMount[i];
				}
			}
		}
		return null;
	}

	public bool HaveEmptySlotAndCanEquip(int mountId)
	{
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan != null)
		{
			MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountId);
			if (unlockMountInfo != null && unlockMountInfo.MountEquipId != null)
			{
				int[] mountEquipId = unlockMountInfo.MountEquipId;
				for (int i = 0; i < mountEquipId.Length; i++)
				{
					if (mountEquipId[i] <= 0 && mountMan.CanEquipInMountAboutSlot(mountId, false))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool HaveMountEquipCanUpgrade(int mountId)
	{
		UEMountSealMan mountSealMan = UEGlobal.GetMountSealMan();
		if (mountSealMan != null)
		{
			MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountId);
			if (unlockMountInfo != null && unlockMountInfo.MountEquipId != null)
			{
				int[] mountEquipId = unlockMountInfo.MountEquipId;
				for (int i = 0; i < mountEquipId.Length; i++)
				{
					if (mountEquipId[i] > 0)
					{
						int nextLevelNeedPower = 0;
						if (mountSealMan.CanUpgradeMountEquip((uint)mountEquipId[i], out nextLevelNeedPower))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public List<uint> GetMountEquipSlotQuilty(int mountID, bool isFromTemplate = false)
	{
		List<uint> list = new List<uint>();
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountID);
		if (unlockMountInfo == null || !IsMountStarFull(unlockMountInfo) || (IsMountStarFull(unlockMountInfo) && GetMountMaxStage(unlockMountInfo.MountID) != unlockMountInfo.MountLevel) || isFromTemplate)
		{
			MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
			if (mountConfig != null)
			{
				for (int i = 0; i < mountConfig.mount_slot.Length; i++)
				{
					list.Add(mountConfig.mount_slot[i].quality);
				}
			}
		}
		else if (unlockMountInfo.quality != null)
		{
			for (int j = 0; j < unlockMountInfo.quality.Length; j++)
			{
				list.Add((uint)unlockMountInfo.quality[j]);
			}
		}
		return list;
	}

	public int[] GetALLMountEquipIdInSlot(int mountID)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountID);
		if (unlockMountInfo != null)
		{
			return unlockMountInfo.MountEquipId;
		}
		return null;
	}

	public int GetMountEquipIdBySlotPos(int mountID, int pos)
	{
		int[] aLLMountEquipIdInSlot = GetALLMountEquipIdInSlot(mountID);
		if (aLLMountEquipIdInSlot != null && aLLMountEquipIdInSlot.Length > pos)
		{
			return aLLMountEquipIdInSlot[pos];
		}
		return 0;
	}

	public void SetMountEquipIdInSlot(int mountID, int Index, int mountEquipId)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountID);
		if (unlockMountInfo == null)
		{
			return;
		}
		for (int i = 0; i < unlockMountInfo.MountEquipId.Length; i++)
		{
			if (i == Index)
			{
				unlockMountInfo.MountEquipId[Index] = mountEquipId;
			}
		}
	}

	public void SetMountEquipIdInSlotBoth(int mountID, int Index, int mountEquipId)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountID);
		if (unlockMountInfo != null)
		{
			for (int i = 0; i < unlockMountInfo.MountEquipId.Length; i++)
			{
				if (i == Index)
				{
					unlockMountInfo.MountEquipId[Index] = mountEquipId;
					break;
				}
			}
		}
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan == null)
		{
			return;
		}
		for (int j = 0; j < mountMan.cellData.Count; j++)
		{
			if (mountMan.cellData[j] != null && mountMan.cellData[j].mountID == mountID && mountMan.cellData[j].mount_slot != null && mountMan.cellData[j].mount_slot.Count > Index)
			{
				mountMan.cellData[j].mount_slot[Index] = (uint)mountEquipId;
				break;
			}
		}
	}

	public void SetMountInfo(UEGSS2CMountInfo cmd)
	{
		for (int i = 0; i < cmd.num; i++)
		{
			bool flag = false;
			for (int j = 0; j < mInfo.lstUnlockMount.Count; j++)
			{
				if (mInfo.lstUnlockMount[j].MountID == cmd.attrs[i].mountID)
				{
					flag = true;
					mInfo.lstUnlockMount[j].MountID = cmd.attrs[i].mountID;
					mInfo.lstUnlockMount[j].MountLevel = cmd.attrs[i].mountLevel;
					mInfo.lstUnlockMount[j].MountStarLevels = new byte[8];
					for (int k = 0; k < 8; k++)
					{
						mInfo.lstUnlockMount[j].MountStarLevels[k] = cmd.attrs[i].mountStar[k];
					}
					mInfo.lstUnlockMount[j].Bless = cmd.attrs[i].bless;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			MountInfo.UnLockMount unLockMount = new MountInfo.UnLockMount();
			unLockMount.MountID = cmd.attrs[i].mountID;
			unLockMount.MountLevel = cmd.attrs[i].mountLevel;
			unLockMount.MountStarLevels = new byte[8];
			for (int l = 0; l < 8; l++)
			{
				unLockMount.MountStarLevels[l] = cmd.attrs[i].mountStar[l];
			}
			unLockMount.Bless = cmd.attrs[i].bless;
			List<uint> mountEquipSlotQuilty = GetMountEquipSlotQuilty(cmd.attrs[i].mountID, true);
			for (int m = 0; m < unLockMount.cultivate_num.Length; m++)
			{
				unLockMount.cultivate_num[m] = 0;
				if (mountEquipSlotQuilty != null && mountEquipSlotQuilty.Count > m)
				{
					unLockMount.quality[m] = (int)mountEquipSlotQuilty[m];
				}
			}
			mInfo.lstUnlockMount.Add(unLockMount);
		}
		if (cmd.num == 0 && cmd.switch_tid > 0)
		{
			DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog != null)
			{
				dialog.UpdateSwitchBtn(cmd.switch_tid);
			}
			return;
		}
		DlgMount dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMount>();
		if (dialog2 != null && dialog2.IsShow())
		{
			if (dialog2.mNowPage == DlgMount.PageState.Break && dialog2.mCurSelMountID > 0)
			{
				MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(dialog2.mCurSelMountID);
				dialog2.UpdatePage(unlockMountInfo);
			}
			else
			{
				int firstCanDo = dialog2.GetFirstCanDo();
				dialog2.UpdateScrollView(firstCanDo);
			}
		}
	}

	public void SetMountUnlockInfo(UEGSS2CMountUnlock cmd)
	{
		int canMountNum = GetCanMountNum();
		MountInfo.UnLockMount unLockMount = new MountInfo.UnLockMount();
		unLockMount.MountID = cmd.tid;
		unLockMount.MountLevel = cmd.level;
		unLockMount.MountStarLevels = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			unLockMount.MountStarLevels[i] = cmd.mountStar[i];
		}
		unLockMount.Bless = cmd.bless;
		bool flag = false;
		for (int j = 0; j < mInfo.lstUnlockMount.Count; j++)
		{
			if (mInfo.lstUnlockMount[j].MountID == cmd.tid)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			List<uint> mountEquipSlotQuilty = GetMountEquipSlotQuilty(cmd.tid, true);
			for (int k = 0; k < unLockMount.cultivate_num.Length; k++)
			{
				unLockMount.cultivate_num[k] = 0;
				if (mountEquipSlotQuilty != null && mountEquipSlotQuilty.Count > k)
				{
					unLockMount.quality[k] = (int)mountEquipSlotQuilty[k];
				}
			}
			mInfo.lstUnlockMount.Add(unLockMount);
		}
		mInfo.lstUnlockMount.Sort(SortByIndex);
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan == null)
		{
			return;
		}
		for (int l = 0; l < mountMan.cellData.Count; l++)
		{
			if (mountMan.cellData[l].mountID == cmd.tid)
			{
				mountMan.cellData[l].mountID = cmd.tid;
				mountMan.cellData[l].islock = false;
				mountMan.cellData[l].level = cmd.level;
				mountMan.cellData[l].isMaxStage = ((GetMountMaxStage(cmd.tid) == cmd.level && IsMountStarFull(unLockMount)) ? true : false);
				mountMan.cellData[l].isActive = false;
				mountMan.cellData[l].name = GetCellName(cmd.tid);
				mountMan.cellData[l].mount_slot = GetMountEquipSlotQuilty(cmd.tid);
				break;
			}
		}
		DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
		if (!(dialog != null))
		{
			return;
		}
		int canMountNum2 = GetCanMountNum();
		if (canMountNum == 0 && canMountNum2 == 1)
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount != null)
			{
				hostMount.ActiveMount = (uint)cmd.tid;
			}
		}
		if (UEGlobal.GetMountMan() != null)
		{
			UEGlobal.GetMountMan().SetCellStarInfo(cmd.tid);
		}
		dialog.UpdatePage(unLockMount);
		dialog.ShowMsgTip(5);
		dialog.UpdateLeftScroll();
	}

	public void SetMountTimeLimitActiveInfo(UEGSS2CMount_Time_Limit_Active cmd)
	{
		for (int i = 0; i < cmd.num; i++)
		{
			MountInfo.TimeInfo timeInfo = new MountInfo.TimeInfo();
			timeInfo.MountID = cmd.info[i].mountID;
			timeInfo.TimeStamp = (uint)cmd.info[i].timeStamp;
			bool flag = false;
			for (int j = 0; j < mInfo.lstTimeInfo.Count; j++)
			{
				if (mInfo.lstTimeInfo[j].MountID == timeInfo.MountID)
				{
					mInfo.lstTimeInfo[j] = timeInfo;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				mInfo.lstTimeInfo.Add(timeInfo);
			}
		}
		if (cmd.num <= 0)
		{
			return;
		}
		if (cmd.info[0].timeStamp == 0)
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount == null)
			{
				return;
			}
			if (GetFirstCanBeCalled() > 0)
			{
				if (hostMount.ActiveMount != 0)
				{
					if (!CanCurMountBeCalled((int)hostMount.ActiveMount))
					{
						hostMount.RequestMount(2, GetFirstCanBeCalled());
					}
				}
				else
				{
					hostMount.RequestMount(2, GetFirstCanBeCalled());
				}
			}
		}
		DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
		if (dialog != null)
		{
			dialog.UpdateLeftScroll();
			dialog.SetLimitActiveShow((int)cmd.info[0].mountID);
		}
	}

	public uint GetActiveTimeStamp(uint mountID)
	{
		uint result = 0u;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (mountID == mInfo.lstTimeInfo[i].MountID)
			{
				result = mInfo.lstTimeInfo[i].TimeStamp;
				break;
			}
		}
		return result;
	}

	public MOUNT_STAGE_CONFIG GetMountStageConfigByLevel(int mountID, int level)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		if (mountConfig == null)
		{
			return null;
		}
		uint tid = mountConfig.stage_mount_ids[level - 1];
		return UEDataUtil.GetMountStageConfig(tid);
	}

	public int GetMountMaxStage(int id)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)id);
		if (mountConfig == null)
		{
			return 0;
		}
		int num = mountConfig.stage_mount_ids.Length;
		for (int i = 0; i < num; i++)
		{
			if (mountConfig.stage_mount_ids[i] == 0)
			{
				return i;
			}
		}
		return num;
	}

	public int GetUnlockMountCount()
	{
		return mInfo.lstUnlockMount.Count;
	}

	public List<MountInfo.UnLockMount> GetUnlockMountLst()
	{
		return mInfo.lstUnlockMount;
	}

	public MountCheckResult CheckMountBreakCondition(int mountID, int stage)
	{
		if (stage < 0)
		{
			return MountCheckResult.MCR_UNKNOWN;
		}
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(mountID, stage);
		if (mountStageConfigByLevel == null)
		{
			return MountCheckResult.MCR_UNKNOWN;
		}
		if (UEGlobal.GetHostPlayer().Level < mountStageConfigByLevel.break_next_req_level)
		{
			return MountCheckResult.MCR_HOST_LEVEL_LOWER;
		}
		if (!IsHostPowerMeet(mountStageConfigByLevel.break_next_req_power))
		{
			return MountCheckResult.MCR_FIGHT_POWER_LOWER;
		}
		if (!IsHostBindMoneyMeet((int)mountStageConfigByLevel.break_next_need_money))
		{
			return MountCheckResult.MCR_MONEY_UNENOUGH;
		}
		if (!IsHostPackItemMeet(mountStageConfigByLevel.break_next_need_item_id, mountStageConfigByLevel.break_next_need_item_num))
		{
			return MountCheckResult.MCR_ITEM_UNENOUGH;
		}
		return MountCheckResult.MCR_SUCCESS;
	}

	public MountCheckResult CheckMountUpStarCondition(int mountID, int stage)
	{
		if (stage < 0)
		{
			return MountCheckResult.MCR_UNKNOWN;
		}
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(mountID, stage);
		if (mountStageConfigByLevel == null)
		{
			return MountCheckResult.MCR_UNKNOWN;
		}
		if (UEGlobal.GetHostPlayer().Level < mountStageConfigByLevel.break_next_req_level)
		{
			return MountCheckResult.MCR_HOST_LEVEL_LOWER;
		}
		if (!IsHostPackItemMeet((uint)mountStageConfigByLevel.up_star_need_item_id, mountStageConfigByLevel.up_star_need_item_num))
		{
			return MountCheckResult.MCR_ITEM_UNENOUGH;
		}
		if (!IsHostBindMoneyMeet((int)mountStageConfigByLevel.up_star_need_money))
		{
			return MountCheckResult.MCR_MONEY_UNENOUGH;
		}
		return MountCheckResult.MCR_SUCCESS;
	}

	public bool IsMountStarFull(MountInfo.UnLockMount info)
	{
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(info.MountID, info.MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return false;
		}
		for (int i = 0; i < mountStageConfigByLevel.attrs.Length; i++)
		{
			if (mountStageConfigByLevel.attrs[i].is_open_attr != 0 && info.MountStarLevels[i] < 10)
			{
				return false;
			}
		}
		return true;
	}

	public MountCheckResult CheckCanMountBreak(int id)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(id);
		if (unlockMountInfo == null)
		{
			return MountCheckResult.MCR_UNKNOWN;
		}
		if (unlockMountInfo.MountLevel >= GetMountMaxStage(id))
		{
			return MountCheckResult.MCR_MOUNT_LEVEL_TOP;
		}
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(GetCurMountInfo().MountID, GetCurMountInfo().MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return MountCheckResult.MCR_UNKNOWN;
		}
		if (mountStageConfigByLevel.can_break != 1)
		{
			return MountCheckResult.MCR_MOUNT_CANNT_BREAK;
		}
		if (!IsMountStarFull(unlockMountInfo))
		{
			return MountCheckResult.MCR_STAR_NO_FULL;
		}
		return MountCheckResult.MCR_SUCCESS;
	}

	public MountInfo.UnLockMount GetUnlockMountInfo(int id)
	{
		for (int i = 0; i < mInfo.lstUnlockMount.Count; i++)
		{
			if (mInfo.lstUnlockMount[i].MountID == id)
			{
				return mInfo.lstUnlockMount[i];
			}
		}
		return null;
	}

	public bool IsHostLevelMeet(int minLv)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		return hostPlayer.Level >= minLv;
	}

	public bool IsHostPowerMeet(int minPower)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		return true;
	}

	public bool IsHostBindMoneyMeet(int minMoney)
	{
		return true;
	}

	public bool IsHostPackItemMeet(uint itemID, int minNUm)
	{
		return UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum(itemID) > minNUm;
	}

	public int GetFirstCanBeCalled()
	{
		for (int i = 0; i < mInfo.lstUnlockMount.Count; i++)
		{
			if (CanCurMountBeCalled(mInfo.lstUnlockMount[i].MountID) && ActiveMount != (uint)mInfo.lstUnlockMount[i].MountID)
			{
				return mInfo.lstUnlockMount[i].MountID;
			}
		}
		return -1;
	}

	public bool CanCurMountBeCalled(int mountID)
	{
		bool result = false;
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		if (mountConfig == null)
		{
			return result;
		}
		if (GetUnlockMountInfo(mountID) != null && GetUnlockMountInfo(mountID).MountLevel >= mountConfig.unlock_stage)
		{
			result = true;
		}
		return result;
	}

	public MountInfo.UnLockMount GetCurMountInfo()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null)
		{
			return null;
		}
		if (mInfo != null)
		{
			for (int i = 0; i < mInfo.lstUnlockMount.Count; i++)
			{
				if (mInfo.lstUnlockMount[i].MountID == hostMount.ActiveMount)
				{
					return mInfo.lstUnlockMount[i];
				}
			}
		}
		return null;
	}

	public MountInfo GetInfo()
	{
		return mInfo;
	}

	public int GetOpenLevel(int id, int index)
	{
		int result = 0;
		for (int i = 1; i <= 20; i++)
		{
			MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(id, i);
			if (index < 8 && mountStageConfigByLevel.attrs[index].is_open_attr != 0)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public List<Mount_UnActiveInfo> GetUnActiveList(int id)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(id);
		if (unlockMountInfo == null)
		{
			return null;
		}
		List<Mount_UnActiveInfo> list = new List<Mount_UnActiveInfo>();
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(id, unlockMountInfo.MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return null;
		}
		MOUNT_STAGE_CONFIG.MountAttrData[] attrs = mountStageConfigByLevel.attrs;
		for (int i = unlockMountInfo.MountLevel + 1; i < 21; i++)
		{
			MOUNT_STAGE_CONFIG mountStageConfigByLevel2 = GetMountStageConfigByLevel(id, i);
			if (mountStageConfigByLevel2 == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < 8; j++)
			{
				if (mountStageConfigByLevel2.attrs[j].is_open_attr != attrs[j].is_open_attr && mountStageConfigByLevel2.attrs[j].is_open_attr != 0)
				{
					Mount_UnActiveInfo mount_UnActiveInfo = new Mount_UnActiveInfo();
					mount_UnActiveInfo.index = j;
					mount_UnActiveInfo.activeStage = i;
					list.Add(mount_UnActiveInfo);
					flag = true;
				}
			}
			if (flag)
			{
				attrs = mountStageConfigByLevel2.attrs;
			}
		}
		return list;
	}

	public List<int> GetAllMountIDs()
	{
		List<int> list = new List<int>();
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		for (int i = 0; i < lstMount.Count; i++)
		{
			list.Add((int)lstMount[i].tid);
		}
		return list;
	}

	public void SetUpgradeInfo(UEGSS2CMountUpgrade cmd)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(cmd.mountID);
		if (unlockMountInfo == null)
		{
			return;
		}
		if (cmd.result == 1)
		{
			MountInfo.UnLockMount unLockMount = new MountInfo.UnLockMount();
			unLockMount.MountID = cmd.mountID;
			unLockMount.MountLevel = unlockMountInfo.MountLevel;
			unLockMount.MountStarLevels = new byte[8];
			for (int i = 0; i < 8; i++)
			{
				unLockMount.MountStarLevels[i] = cmd.mountStar[i];
			}
			DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog != null && dialog.mCurSelMountID == cmd.mountID)
			{
				dialog.UpdatePage(unLockMount);
				dialog.ShowMsgTip(2);
			}
		}
		else
		{
			if (cmd.result != 0)
			{
				return;
			}
			MountInfo.UnLockMount unLockMount2 = new MountInfo.UnLockMount();
			int index = 0;
			for (int j = 0; j < mInfo.lstUnlockMount.Count; j++)
			{
				if (mInfo.lstUnlockMount[j].MountID != cmd.mountID)
				{
					continue;
				}
				for (int k = 0; k < 8; k++)
				{
					if (mInfo.lstUnlockMount[j].MountStarLevels[k] != cmd.mountStar[k])
					{
						index = k;
						break;
					}
				}
				mInfo.lstUnlockMount[j].MountID = cmd.mountID;
				mInfo.lstUnlockMount[j].MountLevel = unlockMountInfo.MountLevel;
				mInfo.lstUnlockMount[j].MountStarLevels = new byte[8];
				for (int l = 0; l < 8; l++)
				{
					mInfo.lstUnlockMount[j].MountStarLevels[l] = cmd.mountStar[l];
				}
				unLockMount2 = mInfo.lstUnlockMount[j];
				break;
			}
			DlgMount dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog2 != null && dialog2.mCurSelMountID == cmd.mountID)
			{
				if (IsMountStarFull(unLockMount2))
				{
					dialog2.FireEffect = false;
					dialog2.UITweenPlay(cmd.mountID);
					dialog2.UpdatePage(unLockMount2);
				}
				else
				{
					dialog2.UpdatePage(unLockMount2);
				}
				dialog2.ShowMsgTip(4);
				dialog2.FireUpgradeEffect(index);
			}
		}
	}

	public void SetMountBreakInfo(UEGSS2CMountBreak cmd)
	{
		int canMountNum = GetCanMountNum();
		MountInfo.UnLockMount unLockMount = new MountInfo.UnLockMount();
		for (int i = 0; i < mInfo.lstUnlockMount.Count; i++)
		{
			if (mInfo.lstUnlockMount[i].MountID == cmd.mountID)
			{
				mInfo.lstUnlockMount[i].MountID = cmd.mountID;
				mInfo.lstUnlockMount[i].MountLevel = cmd.level;
				mInfo.lstUnlockMount[i].MountStarLevels = new byte[8];
				for (int j = 0; j < 8; j++)
				{
					mInfo.lstUnlockMount[i].MountStarLevels[j] = cmd.mountStar[j];
				}
				mInfo.lstUnlockMount[i].Bless = cmd.bless;
				unLockMount = mInfo.lstUnlockMount[i];
				break;
			}
		}
		if (unLockMount == null)
		{
			return;
		}
		if (cmd.result == 1)
		{
			DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog != null && dialog.mCurSelMountID == cmd.mountID)
			{
				dialog.FireBreakEffect();
				dialog.EffectFly(cmd.bless);
				dialog.UpdatePage(unLockMount);
				dialog.ShowMsgTip(1);
			}
		}
		else
		{
			if (cmd.result != 0)
			{
				return;
			}
			int canMountNum2 = GetCanMountNum();
			int timeActiveNum = GetTimeActiveNum();
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount == null)
			{
				return;
			}
			if (canMountNum == 0 && canMountNum2 == 1 && timeActiveNum == 0)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null)
				{
					hostMount.ActiveMount = (uint)cmd.mountID;
				}
				UEHostUser hostUser = UEGlobal.GetHostUser();
				if (hostUser == null || hostUser.HostMount == null)
				{
					return;
				}
				hostUser.HostMount.RequestMount(2, (int)hostMount.ActiveMount);
			}
			UEMountMan mountMan = UEGlobal.GetMountMan();
			if (mountMan == null)
			{
				return;
			}
			for (int k = 0; k < mountMan.cellData.Count; k++)
			{
				if (mountMan.cellData[k].mountID == cmd.mountID)
				{
					mountMan.cellData[k].mountID = cmd.mountID;
					mountMan.cellData[k].islock = false;
					mountMan.cellData[k].level = cmd.level;
					mountMan.cellData[k].isMaxStage = ((GetMountMaxStage(cmd.mountID) == cmd.level && IsMountStarFull(unLockMount)) ? true : false);
					mountMan.cellData[k].isActive = false;
					mountMan.cellData[k].name = GetCellName(cmd.mountID);
					mountMan.cellData[k].mount_slot = GetMountEquipSlotQuilty(cmd.mountID);
					break;
				}
			}
			DlgMount dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog2 != null && dialog2.mCurSelMountID == cmd.mountID)
			{
				dialog2.UpdatePage(unLockMount);
				dialog2.StopLoopEffect();
			}
		}
	}

	public int GetBattleNum(int id)
	{
		int num = 0;
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)id);
		if (mountConfig == null)
		{
			return 0;
		}
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(id);
		if (unlockMountInfo == null)
		{
			return 0;
		}
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(unlockMountInfo.MountID, unlockMountInfo.MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return 0;
		}
		for (int i = 0; i < 8; i++)
		{
			num += unlockMountInfo.MountStarLevels[i] * mountStageConfigByLevel.attrs[i].incr_power_each_up + mountStageConfigByLevel.attrs[i].fight_power_base;
		}
		num += GetMountPowerFightPowerByMountID(id);
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan != null)
		{
			num += mountMan.GetBreakAttributesFightPower(id);
		}
		return num;
	}

	public int GetMountPowerFightPowerByMountID(int mountID)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountID);
		if (unlockMountInfo == null)
		{
			return 0;
		}
		List<int> activeMountSlotAddonPercent = GetActiveMountSlotAddonPercent(mountID);
		List<int> list = new List<int>();
		for (int i = 0; i < unlockMountInfo.MountEquipId.Length; i++)
		{
			UEIvtrMountEquip uEIvtrMountEquip = UEIvtrItem.CreateItem((uint)unlockMountInfo.MountEquipId[i], 0u, 1) as UEIvtrMountEquip;
			if (uEIvtrMountEquip != null)
			{
				list.Add(uEIvtrMountEquip.add_on_id);
			}
		}
		int num = 0;
		float num2 = 0f;
		for (int j = 0; j < list.Count; j++)
		{
			List<AddonProp> addonPropsByAddonPackID = UEGlobal.GetAddonPropsByAddonPackID((uint)list[j]);
			if (addonPropsByAddonPackID.Count > 0 && addonPropsByAddonPackID[0] != null)
			{
				float num3 = 0f;
				if (activeMountSlotAddonPercent != null && activeMountSlotAddonPercent.Count > j)
				{
					num3 = (float)addonPropsByAddonPackID[0].addonPackageConf.fight_power * (float)activeMountSlotAddonPercent[j] / 100f;
				}
				num2 += (float)addonPropsByAddonPackID[0].addonPackageConf.fight_power + num3;
			}
		}
		return (int)Mathf.Ceil(num2);
	}

	public int GetFightPowerByAddonPackIDs(List<int> addonPackIDs)
	{
		int num = 0;
		for (int i = 0; i < addonPackIDs.Count; i++)
		{
			List<AddonProp> addonPropsByAddonPackID = UEGlobal.GetAddonPropsByAddonPackID((uint)addonPackIDs[i]);
			if (addonPropsByAddonPackID.Count > 0 && addonPropsByAddonPackID[0] != null)
			{
				num += addonPropsByAddonPackID[0].addonPackageConf.fight_power;
			}
		}
		return num;
	}

	public int GetMountStageMax(int id)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)id);
		if (mountConfig == null)
		{
			return 0;
		}
		for (int i = 0; i < 20; i++)
		{
			if (i + 1 < 20 && mountConfig.stage_mount_ids[i] != 0 && mountConfig.stage_mount_ids[i + 1] == 0)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public int GetCanMountNum()
	{
		int num = 0;
		for (int i = 0; i < mInfo.lstUnlockMount.Count; i++)
		{
			MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mInfo.lstUnlockMount[i].MountID);
			if (mountConfig == null)
			{
				return 0;
			}
			if (mountConfig.unlock_stage <= mInfo.lstUnlockMount[i].MountLevel)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTimeActiveNum()
	{
		int num = 0;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (mInfo.lstTimeInfo[i].TimeStamp != 0)
			{
				num++;
			}
		}
		return num;
	}

	public void OnMsgMountInfo(UEGSS2CMountInfo cmd)
	{
		SetMountInfo(cmd);
	}

	public void OnMsgMountUnlock(UEGSS2CMountUnlock cmd)
	{
		SetMountUnlockInfo(cmd);
	}

	public void OnMsgMountUpgrade(UEGSS2CMountUpgrade cmd)
	{
		SetUpgradeInfo(cmd);
	}

	public void OnMsgMountBreak(UEGSS2CMountBreak cmd)
	{
		SetMountBreakInfo(cmd);
	}

	public void OnMsgMountTimeLimitActiveInfo(UEGSS2CMount_Time_Limit_Active cmd)
	{
		SetMountTimeLimitActiveInfo(cmd);
	}

	public void OnMsgMountEquip(UEGSS2CMountEquipResult cmd)
	{
		SetMountEquipIdInSlotBoth(cmd.mountID, cmd.slotPositon, cmd.mountEquipTid);
		DlgMountEquipSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgMountEquipSelect>();
		if (dialog != null)
		{
			dialog.InlayResultSimplified(cmd.index, cmd.slotPositon);
		}
	}

	public void OnMsgMountUnloadEquip(UEGSS2CMountUnloadEquipResult cmd)
	{
		SetMountEquipIdInSlotBoth(cmd.mountID, cmd.slotPositon, 0);
		DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
		if (dialog != null && dialog.IsShow() && dialog.mNowPage == DlgMount.PageState.UpFull && dialog.mCurSelMountID > 0)
		{
			MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(dialog.mCurSelMountID);
			dialog.UpdatePage(unlockMountInfo);
		}
		DlgMountSeal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMountSeal>();
		if (dialog2 != null)
		{
			dialog2.OnRefreshSelectedMountEquip(cmd.mountID, cmd.slotPositon);
		}
	}

	public void OnMsgMountEquipAllInfo(UEGSS2CMountEquipAllInfo cmd)
	{
		MountequipPower = cmd.power;
		for (int i = 0; i < cmd.mountSize; i++)
		{
			UEGSS2CMountEquipAllInfo.MountInfo mountInfo = cmd.mountInfos[i];
			MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountInfo.mountId);
			if (unlockMountInfo != null && mountInfo.slotsMountEquipId != null && mountInfo.quality != null && mountInfo.cultivate_num != null)
			{
				int slotCount = mountInfo.slotsMountEquipId.Length;
				if (unlockMountInfo.MountEquipId == null || unlockMountInfo.MountEquipId.Length < slotCount)
				{
					unlockMountInfo.MountEquipId = new int[slotCount];
					unlockMountInfo.cultivate_num = new int[slotCount];
					unlockMountInfo.quality = new int[slotCount];
				}
				int minLen = Mathf.Min(unlockMountInfo.MountEquipId.Length, Mathf.Min(mountInfo.slotsMountEquipId.Length, Mathf.Min(mountInfo.cultivate_num.Length, mountInfo.quality.Length)));
				for (int j = 0; j < minLen; j++)
				{
					unlockMountInfo.MountEquipId[j] = mountInfo.slotsMountEquipId[j];
					unlockMountInfo.cultivate_num[j] = mountInfo.cultivate_num[j];
					unlockMountInfo.quality[j] = mountInfo.quality[j];
				}
			}
		}
	}

	public DlgMountSealUpgrade.SlotUpgradeResult OnMsgMountSlotUpgrade(UEGSS2CMountEquipSlotCultivateRe cmd)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(cmd.mountId);
		int num = 0;
		if (cmd != null && unlockMountInfo != null && unlockMountInfo.MountEquipId != null && unlockMountInfo.MountEquipId.Length > cmd.slot)
		{
			if (unlockMountInfo.cultivate_num[cmd.slot] < cmd.cultivate_num)
			{
				num++;
				if (unlockMountInfo.quality[cmd.slot] < cmd.quality)
				{
					num++;
				}
			}
			unlockMountInfo.cultivate_num[cmd.slot] = cmd.cultivate_num;
			unlockMountInfo.quality[cmd.slot] = cmd.quality;
		}
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan != null && num == 2)
		{
			for (int i = 0; i < mountMan.cellData.Count; i++)
			{
				if (mountMan.cellData[i].mountID == cmd.mountId)
				{
					mountMan.cellData[i].mountID = cmd.mountId;
					mountMan.cellData[i].mount_slot = GetMountEquipSlotQuilty(cmd.mountId);
					break;
				}
			}
		}
		return (DlgMountSealUpgrade.SlotUpgradeResult)num;
	}

	public void OnMsgMountEquipUpgrade(UEGSS2CMountEquipUpgradeResult cmd)
	{
		SetMountEquipIdInSlot(cmd.mountID, cmd.slotPositon, cmd.mountEquipTid);
		MountequipPower = cmd.power;
		UEMountSealMan mountSealMan = UEGlobal.GetMountSealMan();
		if (mountSealMan != null)
		{
			mountSealMan.AddUpgradeEffectInfo(cmd.mountID, cmd.slotPositon);
		}
		DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
		if (dialog != null && dialog.IsShow() && dialog.mNowPage == DlgMount.PageState.UpFull && dialog.mCurSelMountID > 0)
		{
			MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(dialog.mCurSelMountID);
			dialog.UpdatePage(unlockMountInfo);
		}
		DlgMountSeal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMountSeal>();
		if (dialog2 != null)
		{
			dialog2.OnRefreshSelectedMountEquip(cmd.mountID, cmd.slotPositon);
		}
	}

	public void OnMsgMountEquipEmpower(UEGSS2CMountEquipEmpowerResult cmd)
	{
		MountequipPower = cmd.power;
		DlgMinionMain dlgMinionMain = UEGlobal.GetUIMan().OpenDialog<DlgMinionMain>();
		if (dlgMinionMain != null && dlgMinionMain._gridViewTab != null)
		{
			dlgMinionMain._gridViewTab.SelectCell(1);
			DlgMountSecondPage dialog = UEGlobal.GetUIMan().GetDialog<DlgMountSecondPage>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.SelectPanelOnlySecondLevel(1);
				DlgMountSeal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMountSeal>();
				if (dialog2 != null)
				{
					dialog2.RefreshView();
				}
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgMountSealCompose>();
		UEMountSealMan mountSealMan = UEGlobal.GetMountSealMan();
		if (mountSealMan != null)
		{
			mountSealMan.NeedPlayEmpowerEffect = true;
		}
	}

	public void RequestMount(byte mount, int mountID)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		switch (mount)
		{
		case 1:
		{
			MRC_TYPE mRC_TYPE = hostPlayer.CheckMountCondition();
			UEHostPlayer hostPlayer3 = UEGlobal.GetHostPlayer();
			if ((hostPlayer3 != null && hostPlayer3.BindMode == BIND_MODE.BIND_HUG) || hostPlayer3.BindMode == BIND_MODE.BIND_HUGGED)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_BIND_HUG"));
			}
			if (mRC_TYPE == MRC_TYPE.MRC_SUCCESS)
			{
				UEC2SCmd.CmdMountRide(mountID, 1);
			}
			break;
		}
		case 2:
		{
			UEHostPlayer hostPlayer2 = UEGlobal.GetHostPlayer();
			if (hostPlayer2 != null && hostPlayer2.isRidingMultiMountWithOther())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_CHANGE"));
				break;
			}
			UEC2SCmd.CmdMountRide(mountID, 2);
			if (GetUnlockMountInfo(mountID) != null)
			{
				UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.RIDING, GROWTHY_USERITEM_STATETYPE.EQUIP, mountID.ToString(), GetUnlockMountInfo(mountID).MountLevel.ToString());
			}
			break;
		}
		case 0:
			UEC2SCmd.MountMultiCancel();
			UEC2SCmd.CmdMountRide(mountID, 0);
			break;
		}
	}

	public bool CanMountUnlock(int mountID)
	{
		UEMountMan mountMan = UEGlobal.GetMountMan();
		if (mountMan != null)
		{
			int usingUnlockCells = 0;
			if (mountMan.CanUnlock(mountID, out usingUnlockCells))
			{
				return true;
			}
		}
		return false;
	}

	public bool BeAcitveTimeLimit(int id)
	{
		bool result = true;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (id == mInfo.lstTimeInfo[i].MountID && mInfo.lstTimeInfo[i].TimeStamp != 0)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public bool BeInTimeLimitActiveList(int id)
	{
		bool result = false;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (id == mInfo.lstTimeInfo[i].MountID)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool BeInTimeLimitActiveState(int id)
	{
		bool result = false;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (id == mInfo.lstTimeInfo[i].MountID && mInfo.lstTimeInfo[i].TimeStamp != 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CanMountBeTimeActive(int mountID)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountID);
		if (unlockMountInfo != null)
		{
			return false;
		}
		if (BeInTimeLimitActiveList(mountID))
		{
			return false;
		}
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		if (mountConfig == null)
		{
			return false;
		}
		uint time_limit_active_task_tid = mountConfig.time_limit_active_task_tid;
		uint time_limit_active_task_cnt = mountConfig.time_limit_active_task_cnt;
		bool result = false;
		if (time_limit_active_task_tid != 0)
		{
			UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(time_limit_active_task_tid);
			if (taskTempByID == null)
			{
				return false;
			}
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return false;
			}
			if (hostTaskMan.GetTaskCompleteCount(time_limit_active_task_tid) >= time_limit_active_task_cnt)
			{
				result = true;
			}
		}
		return result;
	}

	private int SortByIndex(MountInfo.UnLockMount info1, MountInfo.UnLockMount info2)
	{
		int num = -1;
		int num2 = -1;
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		for (int i = 0; i < lstMount.Count; i++)
		{
			if (info1.MountID == lstMount[i].tid)
			{
				num = i;
			}
			if (info2.MountID == lstMount[i].tid)
			{
				num2 = i;
			}
		}
		return (num >= num2) ? 1 : (-1);
	}

	public bool CanMountBeUpgraded(int id)
	{
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(id);
		if (unlockMountInfo == null)
		{
			return false;
		}
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = GetMountStageConfigByLevel(id, unlockMountInfo.MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return false;
		}
		if (CheckMountUpStarCondition(id, unlockMountInfo.MountLevel) == MountCheckResult.MCR_HOST_LEVEL_LOWER)
		{
			return false;
		}
		if (!IsMountStarFull(unlockMountInfo))
		{
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)mountStageConfigByLevel.up_star_need_item_id);
			int up_star_need_item_num = mountStageConfigByLevel.up_star_need_item_num;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null && itemNum >= up_star_need_item_num && hostTreasure.CheckMoney(mountStageConfigByLevel.up_star_need_money))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsFullMount(MountInfo.UnLockMount data)
	{
		if (data != null && IsMountStarFull(data) && GetMountMaxStage(data.MountID) == data.MountLevel)
		{
			return true;
		}
		return false;
	}

	public int GetMountRiderMaxNum(uint mountId)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig(mountId);
		if (mountConfig == null)
		{
			return 0;
		}
		if (mountConfig.link_limit > mountConfig.link_actions.Length)
		{
			UELogMan.LogError("坐骑模板 多人骑乘数大于动作数，坐骑id为：" + mountId);
		}
		return mountConfig.link_limit;
	}

	public bool isMountMulti(uint mountId)
	{
		return GetMountRiderMaxNum(mountId) > 1;
	}

	public PLAYER_ACTION GetMountAction(uint mountId, int mountPos)
	{
		return PLAYER_ACTION.ACT_RIDE_UP;
	}

	public bool CheckMountMulitConditions(long elsePlayerId, bool isInvite)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return false;
		}
		if (hostPlayer.Level < 28)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_LOWLEVEL"));
			return false;
		}
		if (hostPlayer.IsDead())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_DEAD"));
			return false;
		}
		if (hostPlayer.IsPathMoving())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_PATHMOVING"));
			return false;
		}
		if (hostPlayer.BindMode == BIND_MODE.BIND_HUG || hostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_HUGGING"));
			return false;
		}
		if (hostPlayer.PrepareFighting)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_FIGHING"));
			return false;
		}
		if (isInvite)
		{
			if (hostPlayer.MountID == 0 || !isMountMulti(hostPlayer.MountID) || hostPlayer.MountEntity == null || !hostPlayer.MountEntity.IsLoaded())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_MOUNTING_INVITE"));
				return false;
			}
		}
		else if (hostPlayer.MountID != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_MOUNTING"));
			return false;
		}
		if (hostPlayer.ChangedShapeConf != null && hostPlayer.ChangedShapeConf.transform_type != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_SELF_CHANGING"));
			return false;
		}
		UEPlayer elsePlayer = UEGlobal.GetElsePlayer(elsePlayerId);
		if (elsePlayer == null)
		{
			return false;
		}
		if (elsePlayer.Level < 28)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_LOWLEVEL"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		if (elsePlayer.IsDead())
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_DEAD"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		if (elsePlayer.IsPathMoving())
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_PATHMOVING"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		if (elsePlayer.BindMode == BIND_MODE.BIND_HUG || elsePlayer.BindMode == BIND_MODE.BIND_HUGGED)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_HUGGING"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		if (elsePlayer.Fighting)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_FIGHING"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		if (isInvite)
		{
			if (elsePlayer.MountID != 0)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_MOUNTING_INVITE"), UEGlobal.GetPlayerName(elsePlayerId, true)));
				return false;
			}
		}
		else if (elsePlayer.MountID == 0 || !isMountMulti(elsePlayer.MountID) || elsePlayer.MountEntity == null || !elsePlayer.MountEntity.IsLoaded())
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_MOUNTING"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		if (elsePlayer.ChangedShapeConf != null && elsePlayer.ChangedShapeConf.transform_type != 0)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_CHANGING"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		if (elsePlayer.DistToHostH > 8f)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TARGET_TOO_FAR"), UEGlobal.GetPlayerName(elsePlayerId, true)));
			return false;
		}
		return true;
	}

	public void MountMultiInvite(long mPlayerID)
	{
		if (CheckMountMulitConditions(mPlayerID, true))
		{
			UEC2SCmd.MountMultiInvite(mPlayerID);
			string msg = string.Format(UEGlobal.GetString("MOUNT_MULTI_INVITE_SEND"), UEGlobal.GetPlayerName(mPlayerID, true));
			UEGlobal.ShowNotify(msg);
			UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.SYSTEM, -1L, null, 0, 0, null, -1L);
		}
	}

	public void MountMultiRequest(long mPlayerID)
	{
		if (CheckMountMulitConditions(mPlayerID, false))
		{
			UEC2SCmd.MountMultiApply(mPlayerID);
			string msg = string.Format(UEGlobal.GetString("MOUNT_MULTI_REQUEST_SEND"), UEGlobal.GetPlayerName(mPlayerID, true));
			UEGlobal.ShowNotify(msg);
			UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.SYSTEM, -1L, null, 0, 0, null, -1L);
		}
	}

	public void OnMsgMultiMountJoinRecieve(long leader, long member_id, byte bind_pos)
	{
		UEPlayer player = UEGlobal.GetPlayer(member_id);
		if (player != null)
		{
			player.MultiMountLeader = leader;
			player.MultiMountPos = bind_pos;
			if (leader != member_id)
			{
				player.MountPetForTaker(true, true);
			}
		}
	}

	public void OnMsgMultiMountCancle(long leader, long member_id, byte bind_pos)
	{
		UEPlayer player = UEGlobal.GetPlayer(member_id);
		if (player != null)
		{
			if (leader > 0)
			{
				player.MultiMountLeader = leader;
				player.MultiMountPos = bind_pos;
				player.MountPet(0u);
				player.MountPetForTaker(false);
			}
			else
			{
				player.LeaderRemoveBind();
			}
		}
	}

	public string GetPlayerHang(int playerMounttype)
	{
		switch (playerMounttype)
		{
		case 0:
			return "CC_Ride";
		case 1:
			return "CC_Stand";
		default:
			return string.Empty;
		}
	}

	public int GetMultiMountPlayerActiontype(uint MountId, int pos)
	{
		if (isMountMulti(MountId))
		{
			MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig(MountId);
			if (mountConfig != null && pos < mountConfig.link_actions.Length)
			{
				return mountConfig.link_actions[pos];
			}
		}
		return -1;
	}

	public string GetMultiMountPlayerHangStr(uint MountId, int pos)
	{
		int multiMountPlayerActiontype = GetMultiMountPlayerActiontype(MountId, pos);
		return GetPlayerHang(multiMountPlayerActiontype);
	}

	public MOUNT_MODE GetMultiMountPlayerMountMode(uint MountId, int pos)
	{
		switch (GetMultiMountPlayerActiontype(MountId, pos))
		{
		case 0:
			return MOUNT_MODE.MOUNT_RIDE;
		case 1:
			return MOUNT_MODE.MOUNT_STAND;
		default:
			return MOUNT_MODE.MOUNT_NONE;
		}
	}

	public float GetMountCameraZoom(uint MountID)
	{
		float result = 0f;
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig(MountID);
		if (mountConfig != null && (double)mountConfig.CameraDistance > 0.0001)
		{
			return mountConfig.CameraDistance;
		}
		return result;
	}

	public void CameraZoomForMount(uint MountID)
	{
		if (UEGlobal.GetConfig().GameSet.isGameCam2DMode)
		{
			return;
		}
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
		if (uEGameCamCtrl != null)
		{
			if ((double)OrgCarmerDistance < 1E-05)
			{
				OrgCarmerDistance = uEGameCamCtrl.GetDestDistance();
			}
			float desDis = ((!((double)GetMountCameraZoom(MountID) > 0.0001)) ? OrgCarmerDistance : GetMountCameraZoom(MountID));
			uEGameCamCtrl.SetGameCamParam(desDis, uEGameCamCtrl.GetDestYaw(), uEGameCamCtrl.GetDestPitch());
		}
	}

	public void CameraRecover()
	{
		if (!UEGlobal.GetConfig().GameSet.isGameCam2DMode)
		{
			UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
			if (uEGameCamCtrl != null)
			{
				OrgCarmerDistance = ((!((double)OrgCarmerDistance > 0.0001)) ? (uEGameCamCtrl.GetRealMaxDistance() * 0.5f) : OrgCarmerDistance);
				uEGameCamCtrl.SetGameCamParam(OrgCarmerDistance, uEGameCamCtrl.GetDestYaw(), uEGameCamCtrl.GetDestPitch());
			}
			OrgCarmerDistance = 0f;
		}
	}

	public List<int> GetActiveMountSlotAddonPercent(int mountId)
	{
		List<int> list = new List<int>();
		MountInfo.UnLockMount unlockMountInfo = GetUnlockMountInfo(mountId);
		if (unlockMountInfo == null || unlockMountInfo.cultivate_num == null || unlockMountInfo.MountEquipId == null)
		{
			return null;
		}
		DATA_TYPE dt;
		MOUNT_CONFIG mOUNT_CONFIG = UEGlobal.GetDataMan().GetData((uint)mountId, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_CONFIG;
		if (mOUNT_CONFIG == null)
		{
			return null;
		}
		if (mOUNT_CONFIG != null && mOUNT_CONFIG.mount_slot != null)
		{
			MOUNT_EQUIP_SLOT_UPGRADE_CONFIG mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = null;
			for (int i = 0; i < unlockMountInfo.MountEquipId.Length; i++)
			{
				mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = null;
				MOUNT_EQUIP_ESSENCE mOUNT_EQUIP_ESSENCE = UEGlobal.GetDataMan().GetData((uint)unlockMountInfo.MountEquipId[i], ID_SPACE.ID_SPACE_ESSENCE, out dt) as MOUNT_EQUIP_ESSENCE;
				if (mOUNT_EQUIP_ESSENCE == null)
				{
					continue;
				}
				if (mOUNT_CONFIG.mount_slot != null && i < mOUNT_CONFIG.mount_slot.Length)
				{
					mOUNT_EQUIP_SLOT_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mOUNT_CONFIG.mount_slot[i].upgrade_cfg_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_EQUIP_SLOT_UPGRADE_CONFIG;
				}
				int num = 0;
				int level = mOUNT_EQUIP_ESSENCE.level;
				bool flag = false;
				if (mOUNT_EQUIP_SLOT_UPGRADE_CONFIG != null)
				{
					for (int num2 = unlockMountInfo.cultivate_num[i] - 1; num2 >= 0; num2--)
					{
						if (num2 >= 0 && num2 < mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info.Length)
						{
							int level2 = mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num2].level;
							if (level >= level2)
							{
								flag = true;
								num = num2;
								break;
							}
						}
					}
				}
				if (flag)
				{
					list.Add(mOUNT_EQUIP_SLOT_UPGRADE_CONFIG.info[num].percent);
				}
				else
				{
					list.Add(0);
				}
			}
			if (list != null && list.Count <= 0)
			{
				return null;
			}
			return list;
		}
		return null;
	}

	public int GetMountActiveStage(int mountId)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountId);
		if (mountConfig != null)
		{
			return (int)mountConfig.unlock_stage;
		}
		return -1;
	}
}
