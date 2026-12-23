using System.Collections.Generic;
using System.IO;
using System.Text;
using UEEngine;

public class UEIvtrServantEquip : UEIvtrItem
{
	public class SuitAddon
	{
		public int ActiveNeedNum;

		public ServantAddon Addon;

		public string GetDesc()
		{
			return Addon.GetDesc();
		}
	}

	public class ServantAddon
	{
		public int Type;

		public int Value;

		public int Power;

		public uint SpecialDescId;

		public string GetDesc()
		{
			if (SpecialDescId != 0)
			{
				return string.Format(UEGlobal.GetDataMan().GetTextByID(SpecialDescId), Value);
			}
			return string.Format(UEGlobal.GetString("SERVANT_ADDON_" + Type), Value);
		}

		public void Add(ServantAddon addon)
		{
			if (Type == addon.Type)
			{
				Value += addon.Value;
				Power += addon.Power;
			}
		}

		public ServantAddon Clone()
		{
			ServantAddon servantAddon = new ServantAddon();
			servantAddon.Type = Type;
			servantAddon.Value = Value;
			servantAddon.Power = Power;
			servantAddon.SpecialDescId = SpecialDescId;
			return servantAddon;
		}
	}

	public SERVANT_EQUIP_ESSENCE DBEssence;

	public UEIvtrServantEquipDynaData DynaData;

	public int EquipMask;

	public bool IsPiece;

	public List<ServantAddon> BaseServantAddons;

	public List<ServantAddon> ServantAddons;

	public uint SuitId;

	public List<SuitAddon> SuitAddons;

	public List<AddonProp> BaseAddonProps;

	public List<AddonProp> AddonProps;

	public uint UpgradeConfigId;

	public uint DecomposeConfigId;

	public int MaxLevel;

	public int ReinforceLv;

	public UEIvtrServantEquip(UEIvtrServantEquip servantEquip)
		: base(servantEquip)
	{
		DBEssence = servantEquip.DBEssence;
		if (servantEquip.DynaData != null)
		{
			DynaData = servantEquip.DynaData.Clone();
		}
		EquipMask = servantEquip.EquipMask;
		IsPiece = servantEquip.IsPiece;
		BaseServantAddons = servantEquip.BaseServantAddons;
		ServantAddons = servantEquip.ServantAddons;
		SuitId = servantEquip.SuitId;
		UpgradeConfigId = servantEquip.UpgradeConfigId;
		DecomposeConfigId = servantEquip.DecomposeConfigId;
		MaxLevel = servantEquip.MaxLevel;
		ReinforceLv = servantEquip.ReinforceLv;
	}

	public UEIvtrServantEquip(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_SERVANT_EQUIP;
		DBEssence = UEDataUtil.GetServantEquipEssence(tid);
		if (DBEssence != null)
		{
			InitItemCommonData(DBEssence.item_prop);
			base.Name = DBEssence.name;
			CalServantEquipProp();
		}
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
				DynaData = new UEIvtrServantEquipDynaData();
				DynaData.SetItemInfo(binaryReader);
				binaryReader.Close();
			}
			memoryStream.Close();
		}
		CalServantEquipDynaProp();
		return true;
	}

	private void CalServantEquipProp()
	{
		if (DBEssence == null)
		{
			return;
		}
		EquipMask = DBEssence.equip_mask;
		IsPiece = DBEssence.is_piece;
		BaseServantAddons = new List<ServantAddon>();
		for (int i = 0; i < DBEssence.servant_addons.Length; i++)
		{
			if (DBEssence.servant_addons[i].value > 0)
			{
				ServantAddon servantAddon = new ServantAddon();
				servantAddon.Type = DBEssence.servant_addons[i].type;
				servantAddon.Value = DBEssence.servant_addons[i].value;
				servantAddon.Power = DBEssence.servant_addons[i].power;
				BaseServantAddons.Add(servantAddon);
			}
		}
		ServantAddons = BaseServantAddons;
		SuitId = DBEssence.suit_id;
		BaseAddonProps = new List<AddonProp>();
		for (int j = 0; j < DBEssence.addon_package_ids.Length; j++)
		{
			if (DBEssence.addon_package_ids[j] != 0)
			{
				List<AddonProp> addonPropsByAddonPackID = UEPropUtil.GetAddonPropsByAddonPackID(DBEssence.addon_package_ids[j]);
				BaseAddonProps.AddRange(addonPropsByAddonPackID);
			}
		}
		AddonProps = BaseAddonProps;
		UpgradeConfigId = DBEssence.upgrade_config_id;
		DecomposeConfigId = DBEssence.decompose_config_id;
		MaxLevel = DBEssence.max_level;
		SERVANT_EQUIP_SUIT_CONFIG servantEquipSuitConfig = UEDataUtil.GetServantEquipSuitConfig(SuitId);
		if (servantEquipSuitConfig == null)
		{
			return;
		}
		SuitAddons = new List<SuitAddon>();
		for (int k = 0; k < servantEquipSuitConfig.suitAddons.Length; k++)
		{
			if (servantEquipSuitConfig.suitAddons[k].value > 0)
			{
				SuitAddon suitAddon = new SuitAddon();
				suitAddon.ActiveNeedNum = servantEquipSuitConfig.suitAddons[k].active_need_num;
				suitAddon.Addon = new ServantAddon();
				suitAddon.Addon.Type = servantEquipSuitConfig.suitAddons[k].type;
				suitAddon.Addon.SpecialDescId = servantEquipSuitConfig.suitAddons[k].special_desc_id;
				suitAddon.Addon.Value = servantEquipSuitConfig.suitAddons[k].value;
				suitAddon.Addon.Power = servantEquipSuitConfig.suitAddons[k].power;
				SuitAddons.Add(suitAddon);
			}
		}
	}

	private void CalServantEquipDynaProp()
	{
		if (DynaData != null)
		{
			ReinforceLv = DynaData.ReinforceLv;
			if (DynaData.ReinforceLv >= 0 && DynaData.ReinforceLv <= MaxLevel)
			{
				ServantAddons = AmendServantAddonValueByLevel(DynaData.ReinforceLv);
				AddonProps = AmendAddonValueByLevel(DynaData.ReinforceLv);
			}
		}
	}

	public List<ServantAddon> GetNextLevelServantAddon()
	{
		if (BaseServantAddons == null)
		{
			return null;
		}
		if (DBEssence == null)
		{
			return null;
		}
		if (ReinforceLv < 0 || ReinforceLv >= DBEssence.max_level)
		{
			return null;
		}
		return AmendServantAddonValueByLevel(ReinforceLv + 1);
	}

	public List<AddonProp> GetNextLevelAddon()
	{
		if (BaseAddonProps == null)
		{
			return null;
		}
		if (DBEssence == null)
		{
			return null;
		}
		if (ReinforceLv < 0 || ReinforceLv >= DBEssence.max_level)
		{
			return null;
		}
		return AmendAddonValueByLevel(ReinforceLv + 1);
	}

	private List<ServantAddon> AmendServantAddonValueByLevel(int level)
	{
		List<ServantAddon> list = new List<ServantAddon>();
		if (BaseServantAddons == null)
		{
			return list;
		}
		if (DBEssence == null)
		{
			return list;
		}
		if (level < 0 || level > DBEssence.max_level)
		{
			return list;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG servantEquipUpgradeConfig = UEDataUtil.GetServantEquipUpgradeConfig(DBEssence.upgrade_config_id);
		if (servantEquipUpgradeConfig == null)
		{
			return list;
		}
		if (level > servantEquipUpgradeConfig.upgrade_infos.Length)
		{
			return list;
		}
		for (int i = 0; i < BaseServantAddons.Count; i++)
		{
			float num = 1f;
			if (level > 0)
			{
				num = servantEquipUpgradeConfig.upgrade_infos[level - 1].addon_add + 1f;
			}
			ServantAddon servantAddon = new ServantAddon();
			servantAddon.Type = BaseServantAddons[i].Type;
			servantAddon.Value = UEMathUtil.FloatToInt((float)BaseServantAddons[i].Value * num);
			servantAddon.Power = UEMathUtil.FloatToInt((float)BaseServantAddons[i].Power * num);
			list.Add(servantAddon);
		}
		return list;
	}

	private List<AddonProp> AmendAddonValueByLevel(int level)
	{
		List<AddonProp> list = new List<AddonProp>();
		if (BaseAddonProps == null)
		{
			return list;
		}
		if (DBEssence == null)
		{
			return list;
		}
		if (level < 0 || level > DBEssence.max_level)
		{
			return list;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG servantEquipUpgradeConfig = UEDataUtil.GetServantEquipUpgradeConfig(DBEssence.upgrade_config_id);
		if (servantEquipUpgradeConfig == null)
		{
			return list;
		}
		if (level > servantEquipUpgradeConfig.upgrade_infos.Length)
		{
			return list;
		}
		for (int i = 0; i < BaseAddonProps.Count; i++)
		{
			float ratio = 1f;
			if (level > 0)
			{
				ratio = servantEquipUpgradeConfig.upgrade_infos[level - 1].addon_prop_add + 1f;
			}
			AddonProp addonProp = BaseAddonProps[i].Clone();
			addonProp.Multiply(ratio);
			list.Add(addonProp);
		}
		return list;
	}

	public bool IsMaxLevel()
	{
		return ReinforceLv >= MaxLevel;
	}

	public string GetAddonDesc()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetAddonListDesc(ServantAddons));
		stringBuilder.Append(GetAddonListDesc(AddonProps));
		return stringBuilder.ToString();
	}

	public string GetNextLevelAddonDesc()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetAddonListDesc(GetNextLevelServantAddon()));
		stringBuilder.Append(GetAddonListDesc(GetNextLevelAddon()));
		return stringBuilder.ToString();
	}

	private string GetAddonListDesc(List<ServantAddon> addons)
	{
		if (addons == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < addons.Count; i++)
		{
			stringBuilder.Append(addons[i].GetDesc());
			if (i != addons.Count)
			{
				stringBuilder.AppendLine();
			}
		}
		return stringBuilder.ToString();
	}

	private string GetAddonListDesc(List<AddonProp> addons)
	{
		if (addons == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < addons.Count; i++)
		{
			stringBuilder.Append(addons[i].GetDesc());
			if (i != addons.Count)
			{
				stringBuilder.AppendLine();
			}
		}
		return stringBuilder.ToString();
	}

	public int GetNextLevelPower()
	{
		if (IsMaxLevel())
		{
			return GetPower();
		}
		List<ServantAddon> nextLevelServantAddon = GetNextLevelServantAddon();
		List<AddonProp> nextLevelAddon = GetNextLevelAddon();
		return GetPower(nextLevelServantAddon) + GetPower(nextLevelAddon);
	}

	public int GetPower()
	{
		return GetPower(ServantAddons) + GetPower(AddonProps);
	}

	public int GetPower(List<ServantAddon> addons)
	{
		if (addons == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < addons.Count; i++)
		{
			if (addons[i] != null)
			{
				num += addons[i].Power;
			}
		}
		return num;
	}

	public int GetPower(List<AddonProp> addons)
	{
		if (addons == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < addons.Count; i++)
		{
			if (addons[i] != null)
			{
				num += addons[i].GetPower();
			}
		}
		return num;
	}

	public override UEIvtrItem Clone()
	{
		return new UEIvtrServantEquip(this);
	}

	public void GetCurrentDecomposePieces(ref uint itemId, ref int num)
	{
		itemId = 0u;
		num = 0;
		SERVANT_EQUIP_DECOMPOSE_CONFIG decomposeConfig = GetDecomposeConfig();
		if (decomposeConfig != null && ReinforceLv >= 0 && ReinforceLv <= decomposeConfig.decompose_item_nums.Length)
		{
			itemId = decomposeConfig.decompose_item_id;
			num = decomposeConfig.decompose_item_nums[ReinforceLv];
		}
	}

	public SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo GetCurUpgradeInfo()
	{
		SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo result = null;
		SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = GetUpgradeConfig();
		if (upgradeConfig != null)
		{
			int num = ReinforceLv;
			if (IsMaxLevel())
			{
				num = ReinforceLv - 1;
			}
			if (num < upgradeConfig.upgrade_infos.Length)
			{
				result = upgradeConfig.upgrade_infos[num];
			}
		}
		return result;
	}

	public SERVANT_EQUIP_UPGRADE_CONFIG GetUpgradeConfig()
	{
		return UEDataUtil.GetServantEquipUpgradeConfig(UpgradeConfigId);
	}

	public SERVANT_EQUIP_UPGRADE_BLESS_CONFIG GetUpgradeBlessConfig()
	{
		SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = GetUpgradeConfig();
		if (upgradeConfig != null)
		{
			return UEDataUtil.GetServantEquipUpgradeBlessConfig(upgradeConfig.bless_config_id);
		}
		return null;
	}

	public SERVANT_EQUIP_DECOMPOSE_CONFIG GetDecomposeConfig()
	{
		return UEDataUtil.GetServantEquipDecomposeConfig(DecomposeConfigId);
	}

	public override int GetReinforceLv()
	{
		return ReinforceLv;
	}

	public bool HaveFailurePenalty()
	{
		SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo curUpgradeInfo = GetCurUpgradeInfo();
		if (IsMaxLevel())
		{
			return false;
		}
		if (curUpgradeInfo != null && curUpgradeInfo.protect_item_num == 0)
		{
			return false;
		}
		return true;
	}
}
