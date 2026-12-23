using System.Collections.Generic;
using System.IO;

public class UEIvtrEquipSoul : UEIvtrItem
{
	public EQUIPSOUL_ESSENCE DBEssence;

	public uint Star;

	public UEIvtrEquipSoulDynaData DynaData;

	public AddonProp BaseAddonProp;

	public List<AddonProp> AddonPropLst = new List<AddonProp>();

	private List<SuiteInfo> mSuiteInfoLst;

	private List<int> mReinforceLvStage;

	private int mInlayIndexPart;

	public static int MAX_STAR = 6;

	public UEIvtrEquipSoul(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_EQUIPSOUL;
		DBEssence = UEDataUtil.GetEquipSoulEssence(tid);
		if (DBEssence != null)
		{
			InitItemCommonData(DBEssence.item_prop);
			base.Name = DBEssence.name;
			Star = DBEssence.equip_soul_stars;
		}
	}

	public UEIvtrEquipSoul(UEIvtrEquipSoul equipSoul)
		: base(equipSoul)
	{
		DBEssence = equipSoul.DBEssence;
		Star = equipSoul.Star;
		if (equipSoul.DynaData != null)
		{
			DynaData = equipSoul.DynaData.Clone();
		}
		if (equipSoul.BaseAddonProp != null)
		{
			BaseAddonProp = equipSoul.BaseAddonProp.Clone();
		}
		for (int i = 0; i < equipSoul.AddonPropLst.Count; i++)
		{
			AddonPropLst.Add(equipSoul.AddonPropLst[i]);
		}
		if (equipSoul.mSuiteInfoLst != null)
		{
			mSuiteInfoLst = new List<SuiteInfo>();
			for (int j = 0; j < equipSoul.mSuiteInfoLst.Count; j++)
			{
				mSuiteInfoLst.Add(equipSoul.mSuiteInfoLst[j].Clone());
			}
		}
		if (equipSoul.mReinforceLvStage != null)
		{
			mReinforceLvStage = new List<int>();
			for (int k = 0; k < equipSoul.mReinforceLvStage.Count; k++)
			{
				mReinforceLvStage.Add(equipSoul.mReinforceLvStage[k]);
			}
		}
		mInlayIndexPart = equipSoul.mInlayIndexPart;
	}

	public override UEIvtrItem Clone()
	{
		return new UEIvtrEquipSoul(this);
	}

	public override bool SetItemInfo(byte[] info)
	{
		base.SetItemInfo(info);
		using (MemoryStream memoryStream = new MemoryStream(info))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				DynaData = new UEIvtrEquipSoulDynaData();
				DynaData.SetItemInfo(binaryReader);
				binaryReader.Close();
			}
			memoryStream.Close();
		}
		CalEquipSoulProp();
		return true;
	}

	public void SetSoulBaseData(EquipSoulDynaBaseData data)
	{
		if (DynaData == null)
		{
			DynaData = new UEIvtrEquipSoulDynaData();
		}
		DynaData.SetBaseInfo(data);
		CalEquipSoulProp();
	}

	private void CalEquipSoulProp()
	{
		if (DynaData == null)
		{
			return;
		}
		REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = null;
		DATA_TYPE dt;
		if (DynaData.baseProp != null)
		{
			rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData(DynaData.baseProp.id, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
			if (rEFINE_ADDON_CONFIG != null)
			{
				BaseAddonProp = new AddonProp();
				BaseAddonProp.refineAddonConf = rEFINE_ADDON_CONFIG;
				BaseAddonProp.type = rEFINE_ADDON_CONFIG.prop_type;
				BaseAddonProp.isInt = rEFINE_ADDON_CONFIG.diff == 0;
				if (rEFINE_ADDON_CONFIG.diff == 0)
				{
					BaseAddonProp.intValue = (int)(rEFINE_ADDON_CONFIG.high * DynaData.baseProp.ratio);
				}
				else
				{
					BaseAddonProp.floatValue = rEFINE_ADDON_CONFIG.high * DynaData.baseProp.ratio;
				}
			}
		}
		AddonPropLst.Clear();
		for (int i = 0; i < DynaData.addon_prop.Length; i++)
		{
			if (DynaData.addon_prop[i] == null)
			{
				continue;
			}
			rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData(DynaData.addon_prop[i].id, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
			if (rEFINE_ADDON_CONFIG != null)
			{
				AddonProp addonProp = new AddonProp();
				addonProp.refineAddonConf = rEFINE_ADDON_CONFIG;
				addonProp.type = rEFINE_ADDON_CONFIG.prop_type;
				addonProp.isInt = rEFINE_ADDON_CONFIG.diff == 0;
				if (rEFINE_ADDON_CONFIG.diff == 0)
				{
					addonProp.intValue = (int)(rEFINE_ADDON_CONFIG.high * DynaData.addon_prop[i].ratio);
				}
				else
				{
					addonProp.floatValue = rEFINE_ADDON_CONFIG.high * DynaData.addon_prop[i].ratio;
				}
				AddonPropLst.Add(addonProp);
			}
		}
	}

	public bool CheckInlay(UEIvtrEquip equip, bool showNotify = false)
	{
		if (equip == null)
		{
			return false;
		}
		if (!CheckInlayType(equip))
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_INLAY_ERRO_TYPE"));
			}
			return false;
		}
		if (Star > equip.SoulStarLimit)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_INLAY_ERRO_START"));
			}
			return false;
		}
		return true;
	}

	public bool CheckInlayType(UEIvtrEquip equip)
	{
		if (equip == null)
		{
			return false;
		}
		if ((equip.EquipMask & GetInlayMask()) == 0)
		{
			return false;
		}
		return true;
	}

	public int GetScore()
	{
		if (DynaData != null)
		{
			return DynaData.power;
		}
		return 0;
	}

	public override int GetReinforceLv()
	{
		if (DynaData != null)
		{
			return DynaData.reinforceLv;
		}
		return 0;
	}

	public uint GetInlayMask()
	{
		if (DynaData != null)
		{
			return (uint)DynaData.equipMask;
		}
		return 0u;
	}

	public int GetInlayPartIndex()
	{
		if (mInlayIndexPart > 0)
		{
			return mInlayIndexPart;
		}
		if (DynaData != null)
		{
			for (EQUIPMENT_SLOT eQUIPMENT_SLOT = EQUIPMENT_SLOT.WEAPON; eQUIPMENT_SLOT < EQUIPMENT_SLOT.COUNT; eQUIPMENT_SLOT++)
			{
				if ((DynaData.equipMask & (1 << (int)eQUIPMENT_SLOT)) != 0)
				{
					mInlayIndexPart = (int)eQUIPMENT_SLOT;
					return mInlayIndexPart;
				}
			}
		}
		return -1;
	}

	public bool IsReinforceMax()
	{
		if (DBEssence == null || DynaData == null)
		{
			return false;
		}
		if (DynaData.reinforceLv >= DBEssence.max_upgrade_level)
		{
			return true;
		}
		return false;
	}

	public string GetPartIcon()
	{
		return UIUtility.GetEquipDefaultIcon(GetInlayMask());
	}

	public List<SuiteInfo> GetSuitProp()
	{
		if (mSuiteInfoLst != null)
		{
			return mSuiteInfoLst;
		}
		if (DBEssence == null || !DBEssence.is_suit)
		{
			return null;
		}
		DATA_TYPE dt;
		SUITE_CONFIG sUITE_CONFIG = UEGlobal.GetDataMan().GetData(DBEssence.id_suit, ID_SPACE.ID_SPACE_CONFIG, out dt) as SUITE_CONFIG;
		if (sUITE_CONFIG != null)
		{
			mSuiteInfoLst = new List<SuiteInfo>();
			for (int i = 0; i < sUITE_CONFIG.active_addon_id.Length; i++)
			{
				if (sUITE_CONFIG.active_addon_id[i] != 0)
				{
					SuiteInfo suiteInfo = new SuiteInfo();
					suiteInfo.SoulNum = i + 2;
					suiteInfo.addonLst = UEPropUtil.GetAddonPropsByAddonPackID(sUITE_CONFIG.active_addon_id[i]);
					mSuiteInfoLst.Add(suiteInfo);
				}
			}
		}
		return mSuiteInfoLst;
	}

	public List<REFINE_ADDON_CONFIG> GetAllAddonPropLst()
	{
		return GetPropLstById(DBEssence.id_addon_prop);
	}

	public List<REFINE_ADDON_CONFIG> GetAllBasePropLst()
	{
		return GetPropLstById(DBEssence.id_base_prop);
	}

	private List<REFINE_ADDON_CONFIG> GetPropLstById(uint configId)
	{
		List<REFINE_ADDON_CONFIG> list = new List<REFINE_ADDON_CONFIG>();
		uint tid = 0u;
		DATA_TYPE dt;
		EQUIPSOUL_PROP_CONFIG eQUIPSOUL_PROP_CONFIG = UEGlobal.GetDataMan().GetData(configId, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPSOUL_PROP_CONFIG;
		if (eQUIPSOUL_PROP_CONFIG != null)
		{
			for (int i = 0; i < eQUIPSOUL_PROP_CONFIG.id_prop_storage.Length; i++)
			{
				if ((GetInlayMask() & (uint)(1 << i)) != 0)
				{
					tid = eQUIPSOUL_PROP_CONFIG.id_prop_storage[i];
					break;
				}
			}
		}
		REFINE_STORAGE_CONFIG rEFINE_STORAGE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_STORAGE_CONFIG;
		if (rEFINE_STORAGE_CONFIG != null)
		{
			for (int j = 0; j < rEFINE_STORAGE_CONFIG.num; j++)
			{
				if (j < rEFINE_STORAGE_CONFIG.packages.Length)
				{
					REFINE_ADDON_CONFIG item = UEGlobal.GetDataMan().GetData((uint)rEFINE_STORAGE_CONFIG.packages[j].id_tmpl, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<int> GetReinforceLVStage()
	{
		if (mReinforceLvStage == null && DBEssence != null)
		{
			DATA_TYPE dt;
			EQUIPSOUL_REINFORCE_CONFIG eQUIPSOUL_REINFORCE_CONFIG = UEGlobal.GetDataMan().GetData(DBEssence.id_enhance_conf, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPSOUL_REINFORCE_CONFIG;
			if (eQUIPSOUL_REINFORCE_CONFIG != null)
			{
				mReinforceLvStage = new List<int>();
				for (int i = 0; i < eQUIPSOUL_REINFORCE_CONFIG.unlock_addon_prop.Length; i++)
				{
					if (eQUIPSOUL_REINFORCE_CONFIG.unlock_addon_prop[i] != 0)
					{
						mReinforceLvStage.Add((int)eQUIPSOUL_REINFORCE_CONFIG.unlock_addon_prop[i]);
					}
				}
			}
		}
		return mReinforceLvStage;
	}

	public bool IsReinforceLvStage(int lv)
	{
		List<int> reinforceLVStage = GetReinforceLVStage();
		if (reinforceLVStage == null)
		{
			return false;
		}
		for (int i = 0; i < reinforceLVStage.Count; i++)
		{
			if (lv == reinforceLVStage[i])
			{
				return true;
			}
		}
		return false;
	}

	public override uint GetStarPathId()
	{
		if (DBEssence != null)
		{
			return DBEssence.star_icon_path;
		}
		return 0u;
	}
}
