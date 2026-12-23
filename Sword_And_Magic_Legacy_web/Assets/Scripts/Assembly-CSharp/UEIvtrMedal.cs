using System.Collections.Generic;
using System.IO;
using UEEngine;

public class UEIvtrMedal : UEIvtrItem
{
	public MILITARY_MEDAL_ESSENCE DBEssence;

	public UEIvtrMedalDynaData DynaData;

	public int medalType;

	public bool isExperience;

	public List<AddonProp> BaseAddonProp = new List<AddonProp>();

	public int addon_prop_num;

	public List<AddonProp> AddonPropLst = new List<AddonProp>();

	public uint upgradeConfigId;

	public uint decomposeConfigId;

	public int maxLevel;

	public int reinforceLv;

	public UEIvtrMedal(UEIvtrMedal medal)
		: base(medal)
	{
		DBEssence = medal.DBEssence;
		if (medal.DynaData != null)
		{
			DynaData = medal.DynaData.Clone();
		}
		medalType = medal.medalType;
		isExperience = medal.isExperience;
		if (medal.BaseAddonProp != null)
		{
			for (int i = 0; i < medal.BaseAddonProp.Count; i++)
			{
				BaseAddonProp.Add(medal.BaseAddonProp[i].Clone());
			}
		}
		addon_prop_num = medal.addon_prop_num;
		if (medal.AddonPropLst != null)
		{
			for (int j = 0; j < medal.AddonPropLst.Count; j++)
			{
				AddonPropLst.Add(medal.AddonPropLst[j].Clone());
			}
		}
		upgradeConfigId = medal.upgradeConfigId;
		decomposeConfigId = medal.decomposeConfigId;
		maxLevel = medal.maxLevel;
		reinforceLv = medal.reinforceLv;
	}

	public UEIvtrMedal(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_MILITARY_MEDAL;
		DBEssence = UEDataUtil.GetMilitaryMedalEssence(tid);
		if (DBEssence != null)
		{
			InitItemCommonData(DBEssence.item_prop);
			base.Name = DBEssence.name;
			CalMedalProp();
		}
	}

	public override UEIvtrItem Clone()
	{
		return new UEIvtrMedal(this);
	}

	public override bool SetItemInfo(byte[] info)
	{
		base.SetItemInfo(info);
		if (!base.DetailDataReady)
		{
			return false;
		}
		using (MemoryStream memoryStream = new MemoryStream(info))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				DynaData = new UEIvtrMedalDynaData();
				DynaData.SetItemInfo(binaryReader);
				binaryReader.Close();
			}
			memoryStream.Close();
		}
		CalMedalDynaProp();
		return true;
	}

	private void CalMedalProp()
	{
		if (DBEssence != null)
		{
			medalType = DBEssence.item_type;
			isExperience = DBEssence.is_experience;
			BaseAddonProp = UEPropUtil.GetAddonPropsByAddonPackID(DBEssence.base_prop_id);
			addon_prop_num = DBEssence.prop_num;
			upgradeConfigId = DBEssence.upgrade_config_id;
			decomposeConfigId = DBEssence.decompose_config_id;
			maxLevel = DBEssence.max_level;
		}
	}

	private void CalMedalDynaProp()
	{
		if (DynaData != null)
		{
			AddonPropLst.Clear();
			BaseAddonProp = UEPropUtil.GetAddonPropsByAddonPackID(DBEssence.base_prop_id);
			List<AddonProp> list = new List<AddonProp>();
			for (int i = 0; i < DynaData.addon_props.Length; i++)
			{
				list = UEPropUtil.GetAddonPropsByAddonPackID(DynaData.addon_props[i]);
				AddonPropLst.AddRange(list);
			}
			reinforceLv = DynaData.reinforceLv;
			if (DynaData.reinforceLv > 0 && DynaData.reinforceLv <= maxLevel)
			{
				AmendAllPropValueByLevel(DynaData.reinforceLv);
			}
		}
	}

	private void AmendAllPropValueByLevel(int level)
	{
		AmendPropValueByLevel(BaseAddonProp, level);
		AmendPropValueByLevel(AddonPropLst, level);
	}

	private void AmendPropValueByLevel(List<AddonProp> addonProp, int level)
	{
		if (DBEssence == null || addonProp == null || DynaData == null)
		{
			return;
		}
		MILITARY_MEDAL_UPGRADE_CONFIG upgradeConfig = GetUpgradeConfig(DBEssence.upgrade_config_id);
		if (upgradeConfig == null || level <= 0 || level > upgradeConfig.addon_prop_add.Length)
		{
			return;
		}
		for (int i = 0; i < addonProp.Count; i++)
		{
			if (addonProp[i].isInt)
			{
				addonProp[i].intValue = UEMathUtil.FloatToInt((float)addonProp[i].intValue * (upgradeConfig.addon_prop_add[level - 1] + 1f));
			}
			else
			{
				addonProp[i].floatValue = addonProp[i].floatValue * (upgradeConfig.addon_prop_add[level - 1] + 1f);
			}
		}
	}

	public int GetCurrentDecomposeMeritorious()
	{
		MILITARY_MEDAL_DECOMPOSE_CONFIG currentDecomposeConfig = GetCurrentDecomposeConfig();
		if (currentDecomposeConfig == null || DBEssence == null || DynaData == null)
		{
			return 0;
		}
		if (DynaData.reinforceLv <= 0 || DynaData.reinforceLv > DBEssence.max_level)
		{
			return 0;
		}
		if (DynaData.reinforceLv > currentDecomposeConfig.decompose_meritorious.Length)
		{
			return 0;
		}
		return currentDecomposeConfig.decompose_meritorious[DynaData.reinforceLv - 1];
	}

	public int GetCurrentUpgradeMeritorious()
	{
		MILITARY_MEDAL_UPGRADE_CONFIG currentUpgradeConfig = GetCurrentUpgradeConfig();
		if (currentUpgradeConfig == null || DBEssence == null || DynaData == null)
		{
			return 0;
		}
		if (DynaData.reinforceLv == 0 || DynaData.reinforceLv > DBEssence.max_level)
		{
			return 0;
		}
		if (DynaData.reinforceLv > currentUpgradeConfig.need_meritorious.Length)
		{
			return 0;
		}
		return currentUpgradeConfig.need_meritorious[DynaData.reinforceLv - 1];
	}

	public MILITARY_MEDAL_UPGRADE_CONFIG GetCurrentUpgradeConfig()
	{
		if (DBEssence == null)
		{
			return null;
		}
		return GetUpgradeConfig(DBEssence.upgrade_config_id);
	}

	public MILITARY_MEDAL_DECOMPOSE_CONFIG GetCurrentDecomposeConfig()
	{
		if (DBEssence == null)
		{
			return null;
		}
		return GetDecomposeConfig(DBEssence.decompose_config_id);
	}

	public List<AddonProp> GetAllStorageAddonProps()
	{
		if (DBEssence == null)
		{
			return new List<AddonProp>();
		}
		List<AddonProp> list = new List<AddonProp>();
		List<AddonProp> list2 = new List<AddonProp>();
		for (int i = 0; i < DBEssence.prop_config_id.Length; i++)
		{
			list2.Clear();
			list2 = UEPropUtil.GetAddonPropsByStorageID(DBEssence.prop_config_id[i]);
			if (list2 != null)
			{
				list.AddRange(list2);
			}
		}
		return list;
	}

	public int GetPower()
	{
		int result = 0;
		if (DBEssence == null)
		{
			return result;
		}
		if (DynaData == null)
		{
			return result;
		}
		List<uint> list = new List<uint>();
		list.Add(DBEssence.base_prop_id);
		for (int i = 0; i < DynaData.addon_props.Length; i++)
		{
			list.Add(DynaData.addon_props[i]);
		}
		result = UEPropUtil.GetFightPowerByAddonPackIDs(list);
		MILITARY_MEDAL_UPGRADE_CONFIG currentUpgradeConfig = GetCurrentUpgradeConfig();
		if (currentUpgradeConfig != null)
		{
			result = (int)((float)result * (currentUpgradeConfig.addon_prop_add[reinforceLv - 1] + 1f));
		}
		return result;
	}

	public string GetLevelStr()
	{
		return UEGlobal.GetString("LEVEL") + reinforceLv;
	}

	public int GetNextLevel()
	{
		if (IsMaxLevel())
		{
			return reinforceLv;
		}
		return reinforceLv + 1;
	}

	public string GetNextLevelStr()
	{
		return UEGlobal.GetString("LEVEL") + GetNextLevel();
	}

	public bool CanUpgrade()
	{
		return !IsMaxLevel();
	}

	public bool IsMaxLevel()
	{
		if (DynaData == null || DBEssence == null)
		{
			return true;
		}
		if (DynaData.reinforceLv <= 0 || DynaData.reinforceLv >= DBEssence.max_level)
		{
			return true;
		}
		return false;
	}

	public List<AddonProp> GetNextLevelBaseAddonProp()
	{
		if (DBEssence == null || DynaData == null)
		{
			return new List<AddonProp>();
		}
		if (IsMaxLevel())
		{
			return new List<AddonProp>();
		}
		List<AddonProp> addonPropsByAddonPackID = UEPropUtil.GetAddonPropsByAddonPackID(DBEssence.base_prop_id);
		AmendPropValueByLevel(addonPropsByAddonPackID, DynaData.reinforceLv + 1);
		return addonPropsByAddonPackID;
	}

	public List<AddonProp> GetNextLevelAddonPropList()
	{
		if (DBEssence == null || DynaData == null)
		{
			return new List<AddonProp>();
		}
		if (IsMaxLevel())
		{
			return new List<AddonProp>();
		}
		List<AddonProp> list = new List<AddonProp>();
		list.Clear();
		List<AddonProp> list2 = new List<AddonProp>();
		for (int i = 0; i < DynaData.addon_props.Length; i++)
		{
			list2 = UEPropUtil.GetAddonPropsByAddonPackID(DynaData.addon_props[i]);
			list.AddRange(list2);
		}
		AmendPropValueByLevel(list, DynaData.reinforceLv + 1);
		return list;
	}

	public void ChangeReinforceLevel(int level)
	{
		if (level > 0 && level <= maxLevel)
		{
			DynaData.reinforceLv = level;
			CalMedalDynaProp();
		}
	}

	public override int GetReinforceLv()
	{
		return reinforceLv;
	}

	public static MILITARY_MEDAL_UPGRADE_CONFIG GetUpgradeConfig(uint tid)
	{
		return UEDataUtil.GetMilitaryUpgradeConfig(tid);
	}

	public static MILITARY_MEDAL_DECOMPOSE_CONFIG GetDecomposeConfig(uint tid)
	{
		return UEDataUtil.GetMilitaryDecomposeConfig(tid);
	}
}
