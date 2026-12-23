using System.Collections.Generic;
using UEEngine;

public class UEHostHorcrux
{
	public enum HorcruxStageType
	{
		None = 0,
		Lock = 1,
		Upgrade = 2,
		Break = 3,
		Max = 4
	}

	public enum UnlockConditionType
	{
		item = 0,
		task = 1,
		horcruxNum = 2,
		horcrux = 3
	}

	public struct ATTR_OPEN_INFO
	{
		public int AttrType;

		public int OpenStage;
	}

	public List<UnlockHorInfo> UnlockHorList = new List<UnlockHorInfo>();

	private Dictionary<uint, List<UnLockCondition>> mConditionDic = new Dictionary<uint, List<UnLockCondition>>();

	private List<UIDataHorcrux> _HorcruxList;

	public bool Init()
	{
		_HorcruxList = UIDataUtil.GetLstHorcrux();
		return true;
	}

	public UIDataHorcrux GetHorcruxUIData(uint horcruxId)
	{
		if (_HorcruxList != null)
		{
			for (int i = 0; i < _HorcruxList.Count; i++)
			{
				if (_HorcruxList[i] != null && _HorcruxList[i].tid == horcruxId)
				{
					return _HorcruxList[i];
				}
			}
		}
		return null;
	}

	public UnlockHorInfo GetUnlockHorInfoById(uint id)
	{
		for (int i = 0; i < UnlockHorList.Count; i++)
		{
			if (UnlockHorList[i].HorcruxId == id)
			{
				return UnlockHorList[i];
			}
		}
		return null;
	}

	public UnlockHorInfo UnlockHorcrux(uint horcruxId)
	{
		for (int i = 0; i < UnlockHorList.Count; i++)
		{
			if (UnlockHorList[i].HorcruxId == horcruxId)
			{
				UELogMan.LogError("erro:horcrux is unlocked,horcruxId=" + horcruxId);
				return UnlockHorList[i];
			}
		}
		UnlockHorInfo unlockHorInfo = new UnlockHorInfo(horcruxId);
		UnlockHorList.Add(unlockHorInfo);
		return unlockHorInfo;
	}

	public uint GetActiveHorcruxId()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			return hostPlayer.HorcruxId;
		}
		return 0u;
	}

	public List<UnLockCondition> GetUnlockCondition(uint horId)
	{
		if (mConditionDic.ContainsKey(horId))
		{
			return mConditionDic[horId];
		}
		List<UnLockCondition> list = new List<UnLockCondition>();
		HORCRUX_CONFIG horcruxConfig = GetHorcruxConfig(horId);
		if (horcruxConfig != null)
		{
			for (int i = 0; i < horcruxConfig.unlockItems.Length; i++)
			{
				if (horcruxConfig.unlockItems[i].unlock_req_item_tid != 0)
				{
					UnLockCondition unLockCondition = new UnLockCondition();
					unLockCondition.UType = UnlockConditionType.item;
					unLockCondition.ItemId = horcruxConfig.unlockItems[i].unlock_req_item_tid;
					unLockCondition.itemNum = (int)horcruxConfig.unlockItems[i].unlock_req_item_num;
					list.Add(unLockCondition);
				}
			}
			for (int j = 0; j < horcruxConfig.unlockTasks.Length; j++)
			{
				if (horcruxConfig.unlockTasks[j].unlock_taskId != 0)
				{
					UnLockCondition unLockCondition2 = new UnLockCondition();
					unLockCondition2.UType = UnlockConditionType.task;
					unLockCondition2.TaskId = horcruxConfig.unlockTasks[j].unlock_taskId;
					unLockCondition2.TaskNum = (int)horcruxConfig.unlockTasks[j].task_num;
					unLockCondition2.TaskDesc = horcruxConfig.unlockTasks[j].task_desc_id;
					list.Add(unLockCondition2);
				}
			}
			if (horcruxConfig.unlock_req_horcrux_num != 0)
			{
				UnLockCondition unLockCondition3 = new UnLockCondition();
				unLockCondition3.UType = UnlockConditionType.horcruxNum;
				unLockCondition3.activeHorcruxNum = (int)horcruxConfig.unlock_req_horcrux_num;
				list.Add(unLockCondition3);
			}
			if (horcruxConfig.unlock_horcrux != null && horcruxConfig.unlock_horcrux.id != 0)
			{
				UnLockCondition unLockCondition4 = new UnLockCondition();
				unLockCondition4.UType = UnlockConditionType.horcrux;
				unLockCondition4.HorcruxId = horcruxConfig.unlock_horcrux.id;
				unLockCondition4.HorcruxStatus = (HorcruxUnlockSystemStatus)horcruxConfig.unlock_horcrux.status;
				list.Add(unLockCondition4);
			}
		}
		mConditionDic[horId] = list;
		return list;
	}

	public HorcruxStageType GetHorStage(uint horcruxId)
	{
		UnlockHorInfo unlockHorInfo = null;
		for (int i = 0; i < UnlockHorList.Count; i++)
		{
			if (UnlockHorList[i].HorcruxId == horcruxId)
			{
				unlockHorInfo = UnlockHorList[i];
				break;
			}
		}
		if (unlockHorInfo == null)
		{
			return HorcruxStageType.Lock;
		}
		return unlockHorInfo.GetStageType();
	}

	public List<HORCRUX_STAGE_CONFIG.HORCRUX_ATTR_ITEM> GetHorcruxAttrInfo(uint horId, int stage)
	{
		List<HORCRUX_STAGE_CONFIG.HORCRUX_ATTR_ITEM> list = new List<HORCRUX_STAGE_CONFIG.HORCRUX_ATTR_ITEM>();
		HORCRUX_CONFIG horcruxConfig = GetHorcruxConfig(horId);
		int num = stage - 1;
		if (horcruxConfig != null && num >= 0 && num < horcruxConfig.horcruxStageIds.Length)
		{
			uint tid = horcruxConfig.horcruxStageIds[num];
			DATA_TYPE dt;
			HORCRUX_STAGE_CONFIG hORCRUX_STAGE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HORCRUX_STAGE_CONFIG;
			if (hORCRUX_STAGE_CONFIG != null)
			{
				for (int i = 0; i < hORCRUX_STAGE_CONFIG.atr_items.Length; i++)
				{
					if (hORCRUX_STAGE_CONFIG.atr_items[i].is_open)
					{
						list.Add(hORCRUX_STAGE_CONFIG.atr_items[i]);
					}
				}
			}
		}
		return list;
	}

	public List<BreakAttribute> GetBreakAttributes(uint horId, int stage)
	{
		List<BreakAttribute> list = new List<BreakAttribute>();
		HORCRUX_CONFIG horcruxConfig = GetHorcruxConfig(horId);
		if (horcruxConfig != null)
		{
			for (int i = 0; i < horcruxConfig.stage_addon_package_ids.Length; i++)
			{
				List<AddonProp> addonPropsByAddonPackID = UEPropUtil.GetAddonPropsByAddonPackID(horcruxConfig.stage_addon_package_ids[i]);
				if (addonPropsByAddonPackID.Count > 0)
				{
					BreakAttribute breakAttribute = new BreakAttribute();
					breakAttribute.Addons = addonPropsByAddonPackID;
					breakAttribute.Stage = stage;
					breakAttribute.OpenStage = i + 1;
					list.Add(breakAttribute);
				}
			}
		}
		return list;
	}

	public static List<ATTR_OPEN_INFO> GetHorcruxAttrOpenInfo(uint horcruxId)
	{
		List<ATTR_OPEN_INFO> list = new List<ATTR_OPEN_INFO>();
		HORCRUX_CONFIG horcruxConfig = GetHorcruxConfig(horcruxId);
		if (horcruxConfig != null)
		{
			List<int> list2 = new List<int>();
			HORCRUX_STAGE_CONFIG hORCRUX_STAGE_CONFIG = null;
			for (int i = 0; i < horcruxConfig.horcruxStageIds.Length; i++)
			{
				if (horcruxConfig.horcruxStageIds[i] == 0)
				{
					continue;
				}
				DATA_TYPE dt;
				hORCRUX_STAGE_CONFIG = UEGlobal.GetDataMan().GetData(horcruxConfig.horcruxStageIds[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as HORCRUX_STAGE_CONFIG;
				if (hORCRUX_STAGE_CONFIG == null)
				{
					continue;
				}
				for (int j = 0; j < hORCRUX_STAGE_CONFIG.atr_items.Length; j++)
				{
					if (hORCRUX_STAGE_CONFIG.atr_items[j].is_open && !list2.Contains(hORCRUX_STAGE_CONFIG.atr_items[j].attrType))
					{
						list2.Add(hORCRUX_STAGE_CONFIG.atr_items[j].attrType);
						list.Add(new ATTR_OPEN_INFO
						{
							AttrType = hORCRUX_STAGE_CONFIG.atr_items[j].attrType,
							OpenStage = i + 1
						});
					}
				}
			}
		}
		return list;
	}

	public void GetHostModelPath(uint horcruxId, ref string modelpahtL, ref string modelpathR)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			GetModelPath(horcruxId, hostPlayer.Profession, hostPlayer.Gender, ref modelpahtL, ref modelpathR);
		}
	}

	public static HORCRUX_CONFIG GetHorcruxConfig(uint horcruxId)
	{
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData(horcruxId, ID_SPACE.ID_SPACE_CONFIG, out dt) as HORCRUX_CONFIG;
	}

	public static HORCRUX_STAGE_CONFIG GetHorcruxStageConfig(uint horcruxId, int stage)
	{
		HORCRUX_CONFIG horcruxConfig = GetHorcruxConfig(horcruxId);
		if (horcruxConfig != null)
		{
			int num = stage - 1;
			if (num >= 0 && num < horcruxConfig.horcruxStageIds.Length)
			{
				uint tid = horcruxConfig.horcruxStageIds[num];
				DATA_TYPE dt;
				return UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HORCRUX_STAGE_CONFIG;
			}
		}
		return null;
	}

	public static void GetModelPath(uint horcruxId, int profresson, int gender, ref string modelpahtL, ref string modelpathR)
	{
		modelpahtL = string.Empty;
		modelpathR = string.Empty;
		HORCRUX_CONFIG horcruxConfig = GetHorcruxConfig(horcruxId);
		if (horcruxConfig == null)
		{
			return;
		}
		HORCRUX_CONFIG.weapon_model weapon_model = null;
		switch (profresson)
		{
		case 1:
			weapon_model = horcruxConfig.warrior_weapon;
			break;
		case 2:
			weapon_model = horcruxConfig.demon_weapon;
			break;
		case 5:
			weapon_model = horcruxConfig.archer_weapon;
			break;
		case 4:
			weapon_model = horcruxConfig.dancer_weapon;
			break;
		case 3:
			weapon_model = horcruxConfig.mage_weapon;
			break;
		case 6:
			weapon_model = horcruxConfig.duelist_weapon;
			break;
		}
		if (weapon_model != null)
		{
			switch (gender)
			{
			case 0:
				modelpahtL = UEGlobal.GetDataMan().GetPathByID(weapon_model.file_model_male_l);
				modelpathR = UEGlobal.GetDataMan().GetPathByID(weapon_model.file_model_male);
				break;
			case 1:
				modelpahtL = UEGlobal.GetDataMan().GetPathByID(weapon_model.file_model_female_l);
				modelpathR = UEGlobal.GetDataMan().GetPathByID(weapon_model.file_model_female);
				break;
			}
		}
	}
}
