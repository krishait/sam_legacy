using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEPropUtil
{
	public static List<AddonProp> GetAddonPropsByStorageID(uint storageID)
	{
		List<AddonProp> list = new List<AddonProp>();
		List<AddonProp> list2 = new List<AddonProp>();
		ADDON_STORAGE_CONFIG addonStorageConfig = UEDataUtil.GetAddonStorageConfig(storageID);
		if (addonStorageConfig != null)
		{
			for (int i = 0; i < addonStorageConfig.packages.Length; i++)
			{
				list2.Clear();
				list2 = GetAddonPropsByAddonPackID((uint)addonStorageConfig.packages[i].id_package);
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
		}
		return list;
	}

	public static List<AddonProp> GetAddonPropsByAddonPackID(uint addonPackID)
	{
		List<AddonProp> list = new List<AddonProp>();
		if (addonPackID != 0)
		{
			DATA_TYPE dt;
			ADDON_PACKAGE_CONFIG aDDON_PACKAGE_CONFIG = UEGlobal.GetDataMan().GetData(addonPackID, ID_SPACE.ID_SPACE_CONFIG, out dt) as ADDON_PACKAGE_CONFIG;
			if (aDDON_PACKAGE_CONFIG != null && dt == DATA_TYPE.DT_ADDON_PACKAGE_CONFIG)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				for (int i = 0; i < aDDON_PACKAGE_CONFIG.id_addon_prop.Length; i++)
				{
					if (aDDON_PACKAGE_CONFIG.id_addon_prop[i] > 0)
					{
						num++;
					}
				}
				for (int j = 0; j < aDDON_PACKAGE_CONFIG.id_addon_prop.Length; j++)
				{
					if (aDDON_PACKAGE_CONFIG.id_addon_prop[j] <= 0)
					{
						continue;
					}
					PROPERTY_ADDON pROPERTY_ADDON = (PROPERTY_ADDON)UEGlobal.GetDataMan().GetData((uint)aDDON_PACKAGE_CONFIG.id_addon_prop[j], ID_SPACE.ID_SPACE_ADDON, out dt);
					if (pROPERTY_ADDON != null && dt == DATA_TYPE.DT_PROPERTY_ADDON)
					{
						AddonProp addonProp = new AddonProp();
						addonProp.addonPackageConf = aDDON_PACKAGE_CONFIG;
						addonProp.type = (uint)pROPERTY_ADDON.addon_type;
						addonProp.isInt = pROPERTY_ADDON.param_type == 0;
						addonProp.basePower = aDDON_PACKAGE_CONFIG.addon_fight_power[j];
						if (pROPERTY_ADDON.param_type == 0)
						{
							addonProp.intValue = pROPERTY_ADDON.int_value;
						}
						else
						{
							addonProp.floatValue = pROPERTY_ADDON.float_value;
						}
						list.Add(addonProp);
					}
				}
			}
		}
		return list;
	}

	public static List<AddonProp> GetAddonPropsMergedByAddonPackIDs(List<uint> addonPackIDs)
	{
		List<AddonProp> list = new List<AddonProp>();
		if (addonPackIDs == null)
		{
			return list;
		}
		for (int i = 0; i < addonPackIDs.Count; i++)
		{
			List<AddonProp> addonPropsByAddonPackID = GetAddonPropsByAddonPackID(addonPackIDs[i]);
			for (int j = 0; j < addonPropsByAddonPackID.Count; j++)
			{
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					if (addonPropsByAddonPackID[j].type == list[k].type)
					{
						flag = true;
						if (list[k].isInt)
						{
							list[k].intValue += addonPropsByAddonPackID[j].intValue;
						}
						else
						{
							list[k].floatValue += addonPropsByAddonPackID[j].floatValue;
						}
						list[k].basePower += addonPropsByAddonPackID[j].basePower;
					}
				}
				if (!flag)
				{
					list.Add(addonPropsByAddonPackID[j]);
				}
			}
		}
		list.Sort(SortPropList);
		return list;
	}

	public static List<string> GetAddonPropsDescMergedByAddonPackIDs(List<uint> addonPackIDs)
	{
		List<string> list = new List<string>();
		List<AddonProp> addonPropsMergedByAddonPackIDs = GetAddonPropsMergedByAddonPackIDs(addonPackIDs);
		if (addonPropsMergedByAddonPackIDs != null)
		{
			for (int i = 0; i < addonPropsMergedByAddonPackIDs.Count; i++)
			{
				list.Add(addonPropsMergedByAddonPackIDs[i].GetDesc());
			}
		}
		return list;
	}

	public static List<string> GetAddonPropsDescByAddonPackID(uint addonPackID)
	{
		List<string> list = new List<string>();
		List<AddonProp> addonPropsByAddonPackID = GetAddonPropsByAddonPackID(addonPackID);
		if (addonPropsByAddonPackID != null && addonPropsByAddonPackID.Count > 0)
		{
			for (int i = 0; i < addonPropsByAddonPackID.Count; i++)
			{
				list.Add(addonPropsByAddonPackID[i].GetDesc());
			}
		}
		return list;
	}

	public static int GetFightPowerByAddonPackID(uint addonPackID)
	{
		int num = 0;
		List<AddonProp> addonPropsByAddonPackID = GetAddonPropsByAddonPackID(addonPackID);
		for (int i = 0; i < addonPropsByAddonPackID.Count; i++)
		{
			num += addonPropsByAddonPackID[i].GetPower();
		}
		return num;
	}

	public static int GetFightPowerByAddonPackIDs(List<uint> addonPackIDs)
	{
		int num = 0;
		for (int i = 0; i < addonPackIDs.Count; i++)
		{
			num += GetFightPowerByAddonPackID(addonPackIDs[i]);
		}
		return num;
	}

	public static string GetPropTypeDesc(uint type)
	{
		return UEGlobal.GetString("ADDON_TYPE_" + type);
	}

	public static bool CanPropInherit(uint type)
	{
		if (type >= 1 && type <= 56)
		{
			return true;
		}
		if (type >= 58 && type <= 63)
		{
			return true;
		}
		if (type >= 65 && type <= 77)
		{
			return true;
		}
		return false;
	}

	public static PROPERTY_ADDON GetPropertyAddon(uint tid)
	{
		DATA_TYPE dt;
		PROPERTY_ADDON pROPERTY_ADDON = (PROPERTY_ADDON)UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_ADDON, out dt);
		if (pROPERTY_ADDON != null && dt == DATA_TYPE.DT_PROPERTY_ADDON)
		{
			return pROPERTY_ADDON;
		}
		return null;
	}

	public static List<AddonProp> MergeAddons(List<AddonProp> addons)
	{
		List<AddonProp> list = new List<AddonProp>();
		bool flag = false;
		if (addons != null)
		{
			for (int i = 0; i < addons.Count; i++)
			{
				if (addons[i] == null)
				{
					continue;
				}
				flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (addons[i].type == list[j].type)
					{
						list[j].Add(addons[i]);
						flag = true;
					}
				}
				if (!flag)
				{
					list.Add(addons[i].Clone());
				}
			}
		}
		return list;
	}

	private static int SortPropList(AddonProp i, AddonProp j)
	{
		if (i == null || j == null)
		{
			return 0;
		}
		if (IsMainPropType(i.type) && !IsMainPropType(j.type))
		{
			return -1;
		}
		if (!IsMainPropType(i.type) && IsMainPropType(j.type))
		{
			return 1;
		}
		if (i.type > j.type)
		{
			return 1;
		}
		if (i.type == j.type)
		{
			return 0;
		}
		return -1;
	}

	private static bool IsMainPropType(uint type)
	{
		if (type >= 69 && type <= 73)
		{
			return true;
		}
		return false;
	}

	public static int GetAddonPropFightPower(AddonProp addon)
	{
		if (addon != null)
		{
			return GetPropFightPower(addon.type, addon.intValue, addon.floatValue, addon.basePower, addon.equip);
		}
		return 0;
	}

	public static int GetAddonPropFightPower(AddonProp addon, UEIvtrEquip equip)
	{
		if (addon != null)
		{
			return GetPropFightPower(addon.type, addon.intValue, addon.floatValue, addon.basePower, equip);
		}
		return 0;
	}

	public static int GetRefineAddonFightPower(REFINE_ADDON_CONFIG refineAddon, float ratio, int basePower, UEIvtrEquip equip = null)
	{
		if (refineAddon != null)
		{
			return GetPropFightPower(refineAddon.prop_type, (int)(refineAddon.high * ratio), refineAddon.high * ratio, basePower, equip);
		}
		return 0;
	}

	public static int GetPropFightPower(uint type, int intValue, float floatValue, int basePower, UEIvtrEquip equip = null)
	{
		if (UEGlobal.GetHostPlayer() == null)
		{
			return basePower;
		}
		if (UEGlobal.GetHostPlayer().HostBaseProp == null)
		{
			return basePower;
		}
		if (UEGlobal.GetHostPlayer().SpecialBaseProps == null)
		{
			return basePower;
		}
		if (UEGlobal.GetHostPlayer().SpecialBaseProps.Length < 4)
		{
			return basePower;
		}
		float num = intValue;
		switch (type)
		{
		case 2u:
			num = (float)UEGlobal.GetHostPlayer().HostBaseProp.max_hp * floatValue;
			break;
		case 4u:
			num = (float)UEGlobal.GetHostPlayer().HostBaseProp.def * floatValue;
			break;
		case 6u:
			num = (float)UEGlobal.GetHostPlayer().HostBaseProp.dmg_low_high * floatValue;
			break;
		case 8u:
			num = (float)UEGlobal.GetHostPlayer().HostBaseProp.dmg_high * floatValue;
			break;
		case 10u:
			num = (float)UEGlobal.GetHostPlayer().HostBaseProp.hit * floatValue;
			break;
		case 12u:
			num = (float)UEGlobal.GetHostPlayer().HostBaseProp.evade * floatValue;
			break;
		case 50u:
			if (equip != null)
			{
				num = (float)((equip.GetCompareAttribute(equip.EquipProp.damageMin) + equip.GetCompareAttribute(equip.EquipProp.damageMax)) / 2) * floatValue;
			}
			break;
		case 51u:
			if (equip != null)
			{
				num = (float)equip.GetCompareAttribute(equip.EquipProp.defence) * floatValue;
			}
			break;
		case 52u:
			if (equip != null)
			{
				num = (float)equip.GetCompareAttribute(equip.EquipProp.hpAdded) * floatValue;
			}
			break;
		case 53u:
			if (equip != null)
			{
				num = (float)equip.GetCompareAttribute(equip.EquipProp.mpAdded) * floatValue;
			}
			break;
		case 54u:
			if (equip != null)
			{
				num = (float)equip.GetCompareAttribute(equip.EquipProp.hit) * floatValue;
			}
			break;
		case 55u:
			if (equip != null)
			{
				num = (float)equip.GetCompareAttribute(equip.EquipProp.dodge) * floatValue;
			}
			break;
		case 57u:
			if (UEGlobal.GetSkillMan() != null)
			{
				SkillExpTypes.SKILL_ESSENCE essence = UEGlobal.GetSkillMan().GetEssence((uint)intValue);
				if (essence != null)
				{
					num = essence.GetFightValue();
				}
			}
			break;
		case 78u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[0].dmg * floatValue;
			break;
		case 79u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[0].def * floatValue;
			break;
		case 80u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[0].max_hp * floatValue;
			break;
		case 81u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[1].dmg * floatValue;
			break;
		case 82u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[1].def * floatValue;
			break;
		case 83u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[1].max_hp * floatValue;
			break;
		case 84u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[2].dmg * floatValue;
			break;
		case 85u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[2].def * floatValue;
			break;
		case 86u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[2].max_hp * floatValue;
			break;
		case 87u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[3].dmg * floatValue;
			break;
		case 88u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[3].def * floatValue;
			break;
		case 89u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[3].max_hp * floatValue;
			break;
		case 90u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[4].dmg * floatValue;
			break;
		case 91u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[4].def * floatValue;
			break;
		case 92u:
			num = (float)UEGlobal.GetHostPlayer().SpecialBaseProps[4].max_hp * floatValue;
			break;
		}
		List<UIDataPropValueToFightPower> lstPropValueToFightPower = UIDataUtil.GetLstPropValueToFightPower();
		if (lstPropValueToFightPower != null && type <= lstPropValueToFightPower.Count)
		{
			float num2 = num * lstPropValueToFightPower[(int)(type - 1)].ValueToFightPower;
			if (UEGlobal.IsMasterOrResist((int)type))
			{
				num2 *= 0.0005f;
			}
			return Mathf.Max(UEMathUtil.FloatToInt(num2), basePower);
		}
		return basePower;
	}
}
