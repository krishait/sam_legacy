using System.Collections.Generic;
using UEEngine;

public class UEIvtrEquipAdvance
{
	private int advance_level = 1;

	private int advance_bless_value;

	private int advance_prop_num;

	private EquipAdvanceProp[] advance_stars = new EquipAdvanceProp[5];

	private bool isBindEquip;

	private UEIvtrEquip bindIvtrEquip;

	private EQUIPMENT_ESSENCE equipConfig;

	private EQUIP_ADVANCE_CONFIG AdvanceConfig;

	private int AdvanceMaxLevel;

	private static uint[] mEquipAdvanceConfigTids = new uint[10] { 15181u, 15182u, 15183u, 15184u, 15185u, 15186u, 15187u, 15188u, 15189u, 15189u };

	private static EQUIP_ADVANCE_CONFIG[] mEquipAdvanceConfigs = new EQUIP_ADVANCE_CONFIG[10];

	public UEIvtrEquipAdvance()
	{
		DebindIvtrEquipAndDefaultValue();
	}

	public void SetDefaultValueInDynaData()
	{
	}

	private void DefaultValue()
	{
		advance_level = 1;
		advance_bless_value = 0;
		advance_prop_num = 0;
		if (advance_stars == null)
		{
			advance_stars = new EquipAdvanceProp[5];
		}
		for (int i = 0; i < advance_stars.Length; i++)
		{
			if (advance_stars[i] == null)
			{
				advance_stars[i] = new EquipAdvanceProp();
			}
		}
	}

	public void BindIvtrEquip(UEIvtrEquip item)
	{
		if (item != null && item != bindIvtrEquip)
		{
			DebindIvtrEquip();
			bindIvtrEquip = item;
			isBindEquip = true;
			ReCalulateDataBasedOnIvtrEquip();
		}
	}

	private void ReCalulateDataBasedOnIvtrEquip()
	{
		isBindEquip = true;
		if (bindIvtrEquip == null)
		{
			DebindIvtrEquip();
			return;
		}
		equipConfig = bindIvtrEquip.DBEssence;
		if (equipConfig == null)
		{
			DebindIvtrEquip();
			return;
		}
		AdvanceMaxLevel = equipConfig.max_advance_level;
		if (CanEquipAdvance())
		{
			int i = 0;
			for (int num = 10; i < num; i++)
			{
				int num2 = 1 << i;
				if ((num2 & bindIvtrEquip.EquipMask) != 0)
				{
					AdvanceConfig = GetEquipAdvanceConfigByPosition((EQUIPMENT_SLOT)i);
					break;
				}
			}
			if (AdvanceConfig == null)
			{
				DebindIvtrEquip();
			}
			else
			{
				InitStarInfo();
			}
		}
		else
		{
			DebindIvtrEquip();
		}
	}

	private void InitStarInfo()
	{
		if (!CanEquipAdvance() || AdvanceConfig == null)
		{
			return;
		}
		int[] prop_id = AdvanceConfig.prop_id;
		if (prop_id == null)
		{
			return;
		}
		if (advance_stars == null)
		{
			advance_stars = new EquipAdvanceProp[5];
		}
		if (advance_stars.Length != prop_id.Length)
		{
			return;
		}
		for (int i = 0; i < advance_stars.Length; i++)
		{
			if (advance_stars[i] == null)
			{
				advance_stars[i] = new EquipAdvanceProp();
			}
			advance_stars[i].RefineId = prop_id[i];
		}
		int currentEquipPropLimit = GetCurrentEquipPropLimit();
		EQUIP_TRAIN_CONFIG[] curEquipAllStarConfig = GetCurEquipAllStarConfig();
		if (currentEquipPropLimit <= 0 || curEquipAllStarConfig == null)
		{
			return;
		}
		for (int j = 0; j < advance_stars.Length; j++)
		{
			if (advance_stars[j] == null)
			{
				continue;
			}
			if (j + 1 <= currentEquipPropLimit)
			{
				advance_stars[j].isCanOpen = true;
			}
			else
			{
				advance_stars[j].isCanOpen = false;
			}
			for (int k = 0; k < curEquipAllStarConfig.Length; k++)
			{
				if (curEquipAllStarConfig[k] != null && curEquipAllStarConfig[k].prop_num >= j + 1)
				{
					advance_stars[j].openLevel = k + 1;
					break;
				}
			}
		}
	}

	public void DebindIvtrEquip()
	{
		isBindEquip = false;
		bindIvtrEquip = null;
		equipConfig = null;
		AdvanceConfig = null;
		AdvanceMaxLevel = 0;
	}

	public void DebindIvtrEquipAndDefaultValue()
	{
		DebindIvtrEquip();
		DefaultValue();
	}

	public bool CanEquipAdvance()
	{
		if (!isBindEquip)
		{
			return false;
		}
		return AdvanceMaxLevel > 0;
	}

	public int GetEquipMaxAdvanceLevel()
	{
		return AdvanceMaxLevel;
	}

	public bool IsEquipAdvanced()
	{
		if (!CanEquipAdvance())
		{
			return false;
		}
		if (advance_level <= 0)
		{
			return false;
		}
		if (advance_stars == null)
		{
			return false;
		}
		if (advance_level > 1)
		{
			return true;
		}
		if (advance_level == 1 && advance_stars != null)
		{
			for (int i = 0; i < advance_stars.Length; i++)
			{
				if (advance_stars[i] != null && advance_stars[i].stars > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsEquipReachAdvanceMaxLevel()
	{
		if (!CanEquipAdvance())
		{
			return false;
		}
		return advance_level >= AdvanceMaxLevel;
	}

	public int GetCurrentEquipAdvanceLevel()
	{
		if (!CanEquipAdvance())
		{
			return 0;
		}
		return advance_level;
	}

	public int GetCurrentEquipPropLimit()
	{
		if (!CanEquipAdvance())
		{
			return 0;
		}
		EQUIP_TRAIN_CONFIG curEquipMaxAdvanceLevelStarConfig = GetCurEquipMaxAdvanceLevelStarConfig();
		if (curEquipMaxAdvanceLevelStarConfig != null)
		{
			return curEquipMaxAdvanceLevelStarConfig.prop_num;
		}
		return 0;
	}

	public int GetPropOpenLevel(int propNum)
	{
		if (!CanEquipAdvance())
		{
			return -1;
		}
		EQUIP_TRAIN_CONFIG[] curEquipAllStarConfig = GetCurEquipAllStarConfig();
		if (curEquipAllStarConfig != null)
		{
			for (int i = 0; i < curEquipAllStarConfig.Length; i++)
			{
				if (curEquipAllStarConfig[i] != null && curEquipAllStarConfig[i].prop_num >= propNum)
				{
					return i + 1;
				}
			}
		}
		return -1;
	}

	public int GetCurrentEquipPropOpenNum()
	{
		if (!CanEquipAdvance())
		{
			return 0;
		}
		EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = GetCurEquipAdvanceLevelStarConfig();
		if (curEquipAdvanceLevelStarConfig != null)
		{
			return curEquipAdvanceLevelStarConfig.prop_num;
		}
		return 0;
	}

	public float GetEquipMergeStrengthenFactor()
	{
		if (!CanEquipAdvance())
		{
			return 0f;
		}
		EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = GetCurEquipAdvanceLevelStarConfig();
		if (curEquipAdvanceLevelStarConfig != null)
		{
			return curEquipAdvanceLevelStarConfig.refine_prop_add;
		}
		return 0f;
	}

	public float GetCurrentEquipReinforceRatio()
	{
		if (!CanEquipAdvance())
		{
			return 0f;
		}
		if (advance_level <= 1)
		{
			return 0f;
		}
		EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = GetCurEquipAdvanceLevelStarConfig();
		if (curEquipAdvanceLevelStarConfig == null)
		{
			return 0f;
		}
		return curEquipAdvanceLevelStarConfig.reinforce_prop_add;
	}

	private EQUIP_TRAIN_CONFIG GetCurEquipTrainConfigByAdvanceLevel(int level)
	{
		if (!CanEquipAdvance())
		{
			return null;
		}
		if (level <= 0 || level > 10)
		{
			return null;
		}
		if (level > AdvanceMaxLevel)
		{
			return null;
		}
		if (AdvanceConfig == null || AdvanceConfig.train_conf == null)
		{
			return null;
		}
		if (level > AdvanceConfig.train_conf.Length)
		{
			return null;
		}
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData((uint)AdvanceConfig.train_conf[level - 1], ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIP_TRAIN_CONFIG;
	}

	public EQUIP_TRAIN_CONFIG GetCurEquipMaxAdvanceLevelStarConfig()
	{
		return GetCurEquipTrainConfigByAdvanceLevel(AdvanceMaxLevel);
	}

	public EQUIP_TRAIN_CONFIG GetCurEquipAdvanceLevelStarConfig()
	{
		return GetCurEquipTrainConfigByAdvanceLevel(advance_level);
	}

	public EQUIP_TRAIN_CONFIG GetCurEquipNextAdvanceLevelStarConfig()
	{
		return GetCurEquipTrainConfigByAdvanceLevel(advance_level + 1);
	}

	public EQUIP_TRAIN_CONFIG[] GetCurEquipAllStarConfig()
	{
		if (!CanEquipAdvance())
		{
			return null;
		}
		if (AdvanceConfig == null || AdvanceConfig.train_conf == null || AdvanceConfig.train_conf.Length != 10)
		{
			return null;
		}
		EQUIP_TRAIN_CONFIG[] array = new EQUIP_TRAIN_CONFIG[10];
		for (int i = 0; i < AdvanceConfig.train_conf.Length; i++)
		{
			EQUIP_TRAIN_CONFIG eQUIP_TRAIN_CONFIG = null;
			DATA_TYPE dt;
			eQUIP_TRAIN_CONFIG = UEGlobal.GetDataMan().GetData((uint)AdvanceConfig.train_conf[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIP_TRAIN_CONFIG;
			array[i] = eQUIP_TRAIN_CONFIG;
		}
		return array;
	}

	public EquipAdvanceProp[] GetCurrentEquipAdvanceStarsInfo()
	{
		if (!CanEquipAdvance())
		{
			return null;
		}
		return advance_stars;
	}

	public int GetCurEquipStarLimit()
	{
		EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = GetCurEquipAdvanceLevelStarConfig();
		if (curEquipAdvanceLevelStarConfig != null)
		{
			return curEquipAdvanceLevelStarConfig.prop_star_max;
		}
		return 0;
	}

	public int GetCurrentEquipBlessingValue()
	{
		if (!CanEquipAdvance())
		{
			return 0;
		}
		if (!IsEquipAdvanced())
		{
			return 0;
		}
		if (IsEquipReachAdvanceMaxLevel())
		{
			return 0;
		}
		if (!IsEquipAdvanceCurFullStar())
		{
			return 0;
		}
		return advance_bless_value;
	}

	public bool IsEquipAdvanceCurFullStar()
	{
		if (!CanEquipAdvance())
		{
			return false;
		}
		EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = GetCurEquipAdvanceLevelStarConfig();
		if (curEquipAdvanceLevelStarConfig == null)
		{
			return false;
		}
		if (advance_stars == null)
		{
			return false;
		}
		if (curEquipAdvanceLevelStarConfig.prop_num <= 0)
		{
			return false;
		}
		if (curEquipAdvanceLevelStarConfig.prop_star_max <= 0)
		{
			return false;
		}
		if (advance_stars.Length < curEquipAdvanceLevelStarConfig.prop_num)
		{
			return false;
		}
		for (int i = 0; i < curEquipAdvanceLevelStarConfig.prop_num; i++)
		{
			if (advance_stars[i] != null)
			{
				if (advance_stars[i].stars < curEquipAdvanceLevelStarConfig.prop_star_max)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	public int GetCurrentEquipBlessingValueLimit()
	{
		if (!CanEquipAdvance())
		{
			return 0;
		}
		EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = GetCurEquipAdvanceLevelStarConfig();
		if (curEquipAdvanceLevelStarConfig != null)
		{
			return curEquipAdvanceLevelStarConfig.advance_bless_top;
		}
		return 0;
	}

	public int GetEquipAdvancePower()
	{
		if (!CanEquipAdvance())
		{
			return 0;
		}
		if (advance_stars == null)
		{
			return 0;
		}
		if (advance_level <= 0)
		{
			return 0;
		}
		int num = 0;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = null;
		for (int i = 0; i < advance_stars.Length; i++)
		{
			if (advance_stars[i] == null || advance_stars[i].RefineId <= 0)
			{
				continue;
			}
			num2 = 0f;
			num3 = 0f;
			num4 = 0f;
			num2 = advance_stars[i].ratio_present + advance_stars[i].ratio_pervious;
			num3 = advance_stars[i].ratio_present;
			num4 = advance_stars[i].ratio_pervious;
			if (num2 > 0f)
			{
				rEFINE_ADDON_CONFIG = null;
				DATA_TYPE dt;
				rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData((uint)advance_stars[i].RefineId, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
				if (rEFINE_ADDON_CONFIG != null)
				{
					num5 = rEFINE_ADDON_CONFIG.high;
					num = ((!(num5 >= 1f)) ? (num + UEMathUtil.FloatToInt(num2 * (float)UEPropUtil.GetRefineAddonFightPower(rEFINE_ADDON_CONFIG, 1f, rEFINE_ADDON_CONFIG.combat, bindIvtrEquip))) : (num + UEMathUtil.FloatToInt((float)UEMathUtil.FloatToInt(num2 * num5) * ((float)UEPropUtil.GetRefineAddonFightPower(rEFINE_ADDON_CONFIG, 1f, rEFINE_ADDON_CONFIG.combat, bindIvtrEquip) / num5))));
				}
			}
		}
		return num;
	}

	public Dictionary<int, int> GetEquipDecomposeReturnMaterialAndAmount()
	{
		if (!CanEquipAdvance())
		{
			return null;
		}
		if (!IsEquipAdvanced())
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		EQUIP_TRAIN_CONFIG eQUIP_TRAIN_CONFIG = null;
		int num = 0;
		float num2 = 0f;
		int num3 = 0;
		float num4 = 0f;
		int num5 = 0;
		int num6 = 0;
		for (int i = 1; i <= advance_level; i++)
		{
			num = 0;
			num2 = 0f;
			num3 = 0;
			num4 = 0f;
			num5 = 0;
			num6 = 0;
			eQUIP_TRAIN_CONFIG = null;
			if (i >= 1 && i <= AdvanceConfig.train_conf.Length)
			{
				DATA_TYPE dt;
				eQUIP_TRAIN_CONFIG = UEGlobal.GetDataMan().GetData((uint)AdvanceConfig.train_conf[i - 1], ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIP_TRAIN_CONFIG;
			}
			if (eQUIP_TRAIN_CONFIG == null)
			{
				continue;
			}
			if (i < advance_level)
			{
				num4 = 0f;
				num5 = 0;
				num6 = 0;
				num2 = eQUIP_TRAIN_CONFIG.train_success_ratio;
				num = eQUIP_TRAIN_CONFIG.prop_num * eQUIP_TRAIN_CONFIG.prop_star_max;
				num3 = eQUIP_TRAIN_CONFIG.advance_bless_top;
				if (num > 0 && num2 > 0f)
				{
					num5 = eQUIP_TRAIN_CONFIG.train_req_item_id;
					num4 = eQUIP_TRAIN_CONFIG.train_req_item_num * num;
					num6 = UEMathUtil.FloatToInt(num4 / num2);
				}
				if (num5 > 0 && num6 > 0)
				{
					if (dictionary.ContainsKey(num5))
					{
						dictionary[num5] += num6;
					}
					else
					{
						dictionary.Add(num5, num6);
					}
				}
				num4 = 0f;
				num5 = 0;
				num6 = 0;
				if (num3 > 0)
				{
					num5 = eQUIP_TRAIN_CONFIG.advance_req_item_id;
					num4 = num3;
					num6 = UEMathUtil.FloatToInt(num4 * eQUIP_TRAIN_CONFIG.per_bless_return_materials);
				}
				if (num5 > 0 && num6 > 0)
				{
					if (dictionary.ContainsKey(num5))
					{
						dictionary[num5] += num6;
					}
					else
					{
						dictionary.Add(num5, num6);
					}
				}
				continue;
			}
			num4 = 0f;
			num5 = 0;
			num6 = 0;
			num2 = eQUIP_TRAIN_CONFIG.train_success_ratio;
			if (eQUIP_TRAIN_CONFIG.prop_num > 0 && advance_stars != null && advance_stars.Length >= eQUIP_TRAIN_CONFIG.prop_num)
			{
				for (int j = 0; j < eQUIP_TRAIN_CONFIG.prop_num; j++)
				{
					if (advance_stars[j] != null)
					{
						num += advance_stars[j].stars;
					}
				}
			}
			if (num > 0 && num2 > 0f)
			{
				num5 = eQUIP_TRAIN_CONFIG.train_req_item_id;
				num4 = eQUIP_TRAIN_CONFIG.train_req_item_num * num;
				num6 = UEMathUtil.FloatToInt(num4 / num2);
			}
			if (num5 > 0 && num6 > 0)
			{
				if (dictionary.ContainsKey(num5))
				{
					dictionary[num5] += num6;
				}
				else
				{
					dictionary.Add(num5, num6);
				}
			}
			num4 = 0f;
			num5 = 0;
			num6 = 0;
			if (advance_bless_value > 0)
			{
				num5 = eQUIP_TRAIN_CONFIG.advance_req_item_id;
				num4 = advance_bless_value;
				num6 = UEMathUtil.FloatToInt(num4 * eQUIP_TRAIN_CONFIG.per_bless_return_materials);
			}
			if (num5 > 0 && num6 > 0)
			{
				if (dictionary.ContainsKey(num5))
				{
					dictionary[num5] += num6;
				}
				else
				{
					dictionary.Add(num5, num6);
				}
			}
		}
		return dictionary;
	}

	public void ReadAdvanceDynaData(EquipAdvanceDynamicaData cmdData)
	{
		if (cmdData == null)
		{
			return;
		}
		advance_bless_value = cmdData.bless;
		advance_level = cmdData.stage;
		advance_prop_num = cmdData.prop_num;
		if (advance_stars == null || advance_stars.Length != 5)
		{
			InitStarInfo();
		}
		if (cmdData.advance_props == null)
		{
			return;
		}
		if (cmdData.advance_props.Length <= 5)
		{
			for (int i = 0; i < cmdData.advance_props.Length; i++)
			{
				if (cmdData.advance_props[i] == null || advance_stars[i] == null)
				{
					continue;
				}
				if (cmdData.advance_props[i].RefineId > 0)
				{
					if (cmdData.advance_props[i].RefineId == advance_stars[i].RefineId)
					{
						advance_stars[i].stars = cmdData.advance_props[i].stars;
						advance_stars[i].ratio_pervious = cmdData.advance_props[i].ratio_pervious;
						advance_stars[i].ratio_present = cmdData.advance_props[i].ratio_present;
						continue;
					}
					for (int j = 0; j < advance_stars.Length; j++)
					{
						if (advance_stars[j] != null && advance_stars[j].RefineId == cmdData.advance_props[i].RefineId)
						{
							advance_stars[j].stars = cmdData.advance_props[i].stars;
							advance_stars[j].ratio_pervious = cmdData.advance_props[i].ratio_pervious;
							advance_stars[j].ratio_present = cmdData.advance_props[i].ratio_present;
							break;
						}
					}
				}
				else
				{
					advance_stars[i].stars = cmdData.advance_props[i].stars;
					advance_stars[i].ratio_pervious = cmdData.advance_props[i].ratio_pervious;
					advance_stars[i].ratio_present = cmdData.advance_props[i].ratio_present;
				}
			}
			return;
		}
		for (int k = 0; k < advance_stars.Length; k++)
		{
			if (cmdData.advance_props[k] == null || advance_stars[k] == null)
			{
				continue;
			}
			if (cmdData.advance_props[k].RefineId > 0)
			{
				if (cmdData.advance_props[k].RefineId == advance_stars[k].RefineId)
				{
					advance_stars[k].stars = cmdData.advance_props[k].stars;
					advance_stars[k].ratio_pervious = cmdData.advance_props[k].ratio_pervious;
					advance_stars[k].ratio_present = cmdData.advance_props[k].ratio_present;
					continue;
				}
				for (int l = 0; l < cmdData.advance_props.Length; l++)
				{
					if (cmdData.advance_props[l] != null && advance_stars[k].RefineId == cmdData.advance_props[l].RefineId)
					{
						advance_stars[k].stars = cmdData.advance_props[l].stars;
						advance_stars[k].ratio_pervious = cmdData.advance_props[l].ratio_pervious;
						advance_stars[k].ratio_present = cmdData.advance_props[l].ratio_present;
						break;
					}
				}
			}
			else
			{
				advance_stars[k].stars = cmdData.advance_props[k].stars;
				advance_stars[k].ratio_pervious = cmdData.advance_props[k].ratio_pervious;
				advance_stars[k].ratio_present = cmdData.advance_props[k].ratio_present;
			}
		}
	}

	public static EQUIP_ADVANCE_CONFIG GetEquipAdvanceConfigByPosition(EQUIPMENT_SLOT slotPosition)
	{
		if (mEquipAdvanceConfigTids == null || mEquipAdvanceConfigs == null || slotPosition < EQUIPMENT_SLOT.WEAPON || slotPosition >= EQUIPMENT_SLOT.COUNT)
		{
			return null;
		}
		if (mEquipAdvanceConfigs[(int)slotPosition] != null)
		{
			return mEquipAdvanceConfigs[(int)slotPosition];
		}
		DATA_TYPE dt;
		mEquipAdvanceConfigs[(int)slotPosition] = UEGlobal.GetDataMan().GetData(mEquipAdvanceConfigTids[(int)slotPosition], ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIP_ADVANCE_CONFIG;
		return mEquipAdvanceConfigs[(int)slotPosition];
	}
}
