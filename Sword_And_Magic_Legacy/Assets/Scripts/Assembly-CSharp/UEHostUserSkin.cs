using System.Collections.Generic;

public class UEHostUserSkin
{
	public enum SKINTYPE
	{
		SKIN = 0,
		FASHION = 1,
		ALL = 2
	}

	public enum UNLOCK_TIME_LIMIT
	{
		SEVEN = 0,
		THIRTY = 1,
		FOREVER = 2
	}

	public enum UNLOCK_TYPE
	{
		EQUIP_UNLOCK = 1,
		ITEM_UNLOCK = 2,
		ITEM_BINDCASH_UNLOCK = 3,
		ITEM_CASH_UNLOCK = 4
	}

	public List<uint> UnlockedSkinId = new List<uint>();

	public Dictionary<uint, long> UnlockedFashon = new Dictionary<uint, long>();

	private List<UIDataSkin> mHostSkins;

	private Dictionary<uint, uint[]> mValidEquipIDCache = new Dictionary<uint, uint[]>();

	private uint thetime;

	public void SetSkinData(UEGSS2CPlayerSkinData cmd)
	{
		for (int i = 0; i < cmd.count; i++)
		{
			long end_time = cmd.skinInfo[i].end_time;
			ushort unlock_skin_id = cmd.skinInfo[i].unlock_skin_id;
			if (end_time == -1)
			{
				UnlockedSkinId.Add(unlock_skin_id);
				continue;
			}
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			if (end_time - servGMTTime > 0)
			{
				UnlockedSkinId.Add(unlock_skin_id);
				UnlockedFashon.Add(unlock_skin_id, end_time - servGMTTime);
			}
			else
			{
				UnlockedFashon.Remove(unlock_skin_id);
				UnlockedSkinId.Remove(unlock_skin_id);
			}
		}
	}

	public void OnMsgUnlockSkin(uint skinId, long time)
	{
		if (!UnlockedSkinId.Contains(skinId))
		{
			UnlockedSkinId.Add(skinId);
			if (GetConfig(skinId).unlock_type == 1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKIN_FASHION_GET"), DlgTipMan.MessageType.SPECIAL);
			}
		}
		if (time == -1)
		{
			UnlockedFashon.Remove(skinId);
			if (GetConfig(skinId).unlock_type != 1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKIN_FASHION_GET"), DlgTipMan.MessageType.SPECIAL);
			}
			return;
		}
		int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
		if (time - servGMTTime > 0)
		{
			long value;
			if (!UnlockedFashon.TryGetValue(skinId, out value))
			{
				UnlockedFashon.Add(skinId, time - servGMTTime);
			}
			else
			{
				UnlockedFashon[skinId] = time - servGMTTime;
			}
		}
		else
		{
			UnlockedFashon.Remove(skinId);
			UnlockedSkinId.Remove(skinId);
		}
	}

	public bool IsSkinUnlockFover(uint skinId)
	{
		if (UnlockedSkinId.Contains(skinId))
		{
			long value;
			if (UnlockedFashon.TryGetValue(skinId, out value))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool IsSkinUnlock(uint skinId)
	{
		return UnlockedSkinId.Contains(skinId);
	}

	public List<UIDataSkin> GetHostSkins()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.Profession == 0 || hostPlayer.Level == 0)
		{
			return null;
		}
		if (mHostSkins == null)
		{
			mHostSkins = new List<UIDataSkin>();
			List<UIDataSkin> lstSkin = UIDataUtil.GetLstSkin();
			for (int i = 0; i < lstSkin.Count; i++)
			{
				UIDataSkin uIDataSkin = lstSkin[i];
				DATA_TYPE dt;
				SKIN_CONFIG sKIN_CONFIG = UEGlobal.GetDataMan().GetData(uIDataSkin.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SKIN_CONFIG;
				if (sKIN_CONFIG != null && uIDataSkin != null && (sKIN_CONFIG.prof_mask & (1 << hostPlayer.Profession)) != 0 && uIDataSkin.level <= hostPlayer.Level)
				{
					mHostSkins.Add(uIDataSkin);
				}
			}
		}
		return mHostSkins;
	}

	public SKIN_CONFIG GetConfig(uint skinID)
	{
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData(skinID, ID_SPACE.ID_SPACE_CONFIG, out dt) as SKIN_CONFIG;
	}

	public uint[] GetValidEquipIDs(uint skinID)
	{
		uint[] value = null;
		if (!mValidEquipIDCache.TryGetValue(skinID, out value))
		{
			SKIN_CONFIG config = GetConfig(skinID);
			if (config == null)
			{
				return null;
			}
			List<uint> list = new List<uint>();
			for (int i = 0; i < config.unlock_equip_ids.Length; i++)
			{
				if (config.unlock_equip_ids[i] != 0)
				{
					list.Add(config.unlock_equip_ids[i]);
				}
			}
			value = list.ToArray();
			mValidEquipIDCache.Add(skinID, value);
		}
		return value;
	}

	public bool IsWearEquip(uint tid)
	{
		if (UEGlobal.GetHostEquipment() != null)
		{
			return UEGlobal.GetHostEquipment().FindItem(tid) > 0;
		}
		return false;
	}

	public bool FindCanWearItem(uint tid)
	{
		UEInventory hostEquipPack = UEGlobal.GetHostEquipPack();
		if (hostEquipPack != null)
		{
			List<uint> allItemSlotsByTid = hostEquipPack.GetAllItemSlotsByTid(tid);
			if (allItemSlotsByTid != null)
			{
				for (int i = 0; i < allItemSlotsByTid.Count; i++)
				{
					UEIvtrEquip uEIvtrEquip = hostEquipPack.GetItem((int)allItemSlotsByTid[i]) as UEIvtrEquip;
					if (uEIvtrEquip != null && UEGlobal.GetHostPlayer().CanUseEquipment(uEIvtrEquip) == UEIvtrEquip.EQUIP_STATE.OK)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IsGetEquip(uint tid)
	{
		if (UEGlobal.GetHostPackSet() != null)
		{
			return UEGlobal.GetHostPackSet().FindItem(tid);
		}
		return true;
	}

	public int GetCurUnlockCount(uint[] requireEquipIDs)
	{
		int num = 0;
		for (int i = 0; i < requireEquipIDs.Length; i++)
		{
			if (IsWearEquip(requireEquipIDs[i]))
			{
				num++;
			}
		}
		return num;
	}

	public bool DoHaveAllItems(uint skinID, SKINTYPE skinType = SKINTYPE.ALL)
	{
		SKIN_CONFIG config = GetConfig(skinID);
		if (config.unlock_type == 1 && (skinType == SKINTYPE.SKIN || skinType == SKINTYPE.ALL))
		{
			uint[] validEquipIDs = GetValidEquipIDs(skinID);
			if (validEquipIDs != null && validEquipIDs.Length > 0)
			{
				return GetCurUnlockCount(validEquipIDs) == validEquipIDs.Length;
			}
		}
		else if (config.unlock_type != 1 && (skinType == SKINTYPE.FASHION || skinType == SKINTYPE.ALL))
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			int itemTotalNum = hostPack.GetItemTotalNum(config.unlock_item_id);
			return itemTotalNum >= config.unlock_item_num_forever;
		}
		return false;
	}

	public List<uint> GetCanUnlockSkins(SKINTYPE skinType = SKINTYPE.ALL)
	{
		List<uint> list = new List<uint>();
		List<UIDataSkin> hostSkins = GetHostSkins();
		if (hostSkins != null)
		{
			for (int i = 0; i < hostSkins.Count; i++)
			{
				if (hostSkins[i] != null && !IsSkinUnlockFover(hostSkins[i].tid) && DoHaveAllItems(hostSkins[i].tid, skinType))
				{
					list.Add(hostSkins[i].tid);
				}
			}
		}
		return list;
	}

	public bool CheckUnlockSkin(SKINTYPE skinType = SKINTYPE.ALL)
	{
		List<uint> canUnlockSkins = GetCanUnlockSkins(skinType);
		if (canUnlockSkins == null || canUnlockSkins.Count <= 0)
		{
			return false;
		}
		if (UEGlobal.GetQuickActionMan() == null)
		{
			return false;
		}
		for (int i = 0; i < canUnlockSkins.Count; i++)
		{
			UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.UNLOCK_SKIN, canUnlockSkins[i]);
		}
		return canUnlockSkins.Count > 0;
	}

	public bool CanUnlockSkin(SKINTYPE skinType = SKINTYPE.ALL)
	{
		List<uint> canUnlockSkins = GetCanUnlockSkins(skinType);
		if (canUnlockSkins == null || canUnlockSkins.Count <= 0)
		{
			return false;
		}
		return true;
	}

	public void Tick(uint time)
	{
		thetime += time;
		if (thetime < 1000)
		{
			return;
		}
		thetime -= 1000u;
		for (int i = 0; i < UnlockedSkinId.Count; i++)
		{
			long value;
			if (!UnlockedFashon.TryGetValue(UnlockedSkinId[i], out value))
			{
				continue;
			}
			if (value > 0)
			{
				value--;
				if (value < 0)
				{
					value = 0L;
				}
				UnlockedFashon[UnlockedSkinId[i]] = value;
			}
			else
			{
				UnlockedFashon.Remove(UnlockedSkinId[i]);
				UnlockedSkinId.Remove(UnlockedSkinId[i]);
			}
		}
	}

	public UIDataSkin GetSkinData(uint skinId)
	{
		if (mHostSkins != null)
		{
			for (int i = 0; i < mHostSkins.Count; i++)
			{
				if (mHostSkins[i].tid == skinId)
				{
					return mHostSkins[i];
				}
			}
		}
		return null;
	}
}
