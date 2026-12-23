using System.Collections.Generic;

public class UECultivateInfo
{
	public enum VIEWPORTTYPE
	{
		INVALID = -1,
		WING = 0,
		MOUNT = 1,
		SERVANT = 2,
		SKIN = 3,
		WEAPON = 4,
		TITLE = 5,
		COUNT = 6
	}

	public enum CultivateState
	{
		None = 0,
		Lock = 1,
		Upgrade = 2,
		Break = 3,
		Max = 4
	}

	public class CultivateAttr
	{
		public bool IsOpen;

		public int OpenStage;

		public int StarNum;

		public AddonProp NowAddonProp;

		public int Power;

		public int CultivateMaxTimes;

		public AddonProp BaseAddonProp;

		public int BasePower;

		public int GetStarNum()
		{
			return StarNum;
		}

		public int GetPropType()
		{
			if (NowAddonProp != null)
			{
				return (int)NowAddonProp.type;
			}
			if (BaseAddonProp != null)
			{
				return (int)BaseAddonProp.type;
			}
			return 0;
		}

		public string GetPropTypeDesc()
		{
			if (NowAddonProp != null)
			{
				return NowAddonProp.GetPropTypeDesc();
			}
			if (BaseAddonProp != null)
			{
				return BaseAddonProp.GetPropTypeDesc();
			}
			return string.Empty;
		}

		public string GetMaxValueToString()
		{
			AddonProp maxAddon = GetMaxAddon();
			if (maxAddon != null)
			{
				return maxAddon.GetValueToString();
			}
			return string.Empty;
		}

		public AddonProp GetMaxAddon()
		{
			AddonProp addonProp = null;
			if (NowAddonProp != null)
			{
				addonProp = NowAddonProp.Clone();
				addonProp.Add(BaseAddonProp);
				return addonProp;
			}
			if (BaseAddonProp != null)
			{
				return BaseAddonProp;
			}
			return null;
		}

		public string GetDesc()
		{
			if (NowAddonProp != null)
			{
				return NowAddonProp.GetDesc();
			}
			return null;
		}

		public string GetBaseDesc()
		{
			if (BaseAddonProp != null)
			{
				return BaseAddonProp.GetDesc();
			}
			return null;
		}

		public int GetPower()
		{
			return Power + BasePower;
		}

		public bool IsMaxStar()
		{
			return StarNum >= CultivateMaxTimes;
		}
	}

	public UECommonCultivateDef.CultivateStorageType Storage;

	public uint CultivateId;

	public int CultivateStage;

	public CultivateState StateType;

	public short BreakPro;

	public uint BreakTimeStamp;

	public int ActiveStage;

	private COMMON_CULTIVATE_PACKAGE_CONFIG mPackageConfig;

	private COMMON_CULTIVATE_STAGE_CONFIG mStageConfig;

	private List<CultivateAttr> mCultivateAttrs;

	private List<UECultivateUnlockCondition> mUnlockCultivateConditions;

	private UIDataCommonCultivatePackage mUIDataCommonCultivatePackage;

	private List<BreakAttribute> mBreakAttributes;

	public UECultivateInfo(UIDataCommonCultivatePackage package, UECommonCultivateDef.CultivateStorageType storage)
	{
		Storage = storage;
		CultivateId = package.packageId;
		mUIDataCommonCultivatePackage = package;
		mPackageConfig = GetPackageConfig();
		mBreakAttributes = InitBreakAttributes();
		SetStage(0);
		InitCultivateAttr(new short[6]);
		InitCultivateUnlockConditions();
		StateType = GetState();
		if (mPackageConfig != null)
		{
			ActiveStage = mPackageConfig.active_stage;
		}
	}

	public void Init(int stage, short blessing, short[] stars)
	{
		SetStage(stage);
		InitCultivateAttr(stars);
		StateType = GetState();
		BreakPro = blessing;
	}

	private void SetStage(int stage)
	{
		CultivateStage = stage;
		mStageConfig = GetStageConfig();
		SetBreakAttributesStage(stage);
	}

	private void InitCultivateAttr(short[] stars)
	{
		mCultivateAttrs = new List<CultivateAttr>();
		if (mStageConfig != null)
		{
			mCultivateAttrs = GetStageAttr(mStageConfig, stars);
		}
	}

	private void InitCultivateUnlockConditions()
	{
		if (mPackageConfig != null)
		{
			mUnlockCultivateConditions = new List<UECultivateUnlockCondition>();
			if (mPackageConfig.unlock_task_id != 0)
			{
				UECultivateUnlockCondition uECultivateUnlockCondition = new UECultivateUnlockCondition();
				uECultivateUnlockCondition.UType = UECultivateUnlockCondition.UnlockConditionType.Task;
				uECultivateUnlockCondition.TaskId = mPackageConfig.unlock_task_id;
				mUnlockCultivateConditions.Add(uECultivateUnlockCondition);
			}
			if (mPackageConfig.unlock_item_id != 0)
			{
				UECultivateUnlockCondition uECultivateUnlockCondition2 = new UECultivateUnlockCondition();
				uECultivateUnlockCondition2.UType = UECultivateUnlockCondition.UnlockConditionType.Item;
				uECultivateUnlockCondition2.ItemId = mPackageConfig.unlock_item_id;
				uECultivateUnlockCondition2.ItemNum = mPackageConfig.unlock_item_num;
				mUnlockCultivateConditions.Add(uECultivateUnlockCondition2);
			}
			if (mPackageConfig.unlock_system_id != 0)
			{
				UECultivateUnlockCondition uECultivateUnlockCondition3 = new UECultivateUnlockCondition();
				uECultivateUnlockCondition3.UType = UECultivateUnlockCondition.UnlockConditionType.System;
				uECultivateUnlockCondition3.SystemType = (UECultivateUnlockCondition.UnlockSystemType)mPackageConfig.unlock_system_type;
				uECultivateUnlockCondition3.SystemId = mPackageConfig.unlock_system_id;
				uECultivateUnlockCondition3.SystemStatus = (UECultivateUnlockCondition.UnlockSystemStatus)mPackageConfig.unlock_system_status;
				mUnlockCultivateConditions.Add(uECultivateUnlockCondition3);
			}
		}
	}

	private List<BreakAttribute> InitBreakAttributes(int stage = 0)
	{
		List<BreakAttribute> list = new List<BreakAttribute>();
		if (mPackageConfig != null)
		{
			for (int i = 0; i < mPackageConfig.stage_addon_package_ids.Length; i++)
			{
				List<AddonProp> addonPropsByAddonPackID = UEPropUtil.GetAddonPropsByAddonPackID(mPackageConfig.stage_addon_package_ids[i]);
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

	private void SetBreakAttributesStage(int stage)
	{
		if (mBreakAttributes != null)
		{
			for (int i = 0; i < mBreakAttributes.Count; i++)
			{
				mBreakAttributes[i].Stage = stage;
			}
		}
	}

	public List<CultivateAttr> GetMaxStageAttr()
	{
		COMMON_CULTIVATE_STAGE_CONFIG maxStageConfig = GetMaxStageConfig();
		if (maxStageConfig == null)
		{
			return new List<CultivateAttr>();
		}
		short[] array = new short[maxStageConfig.cultivate_attrs.Length];
		for (int i = 0; i < maxStageConfig.cultivate_attrs.Length; i++)
		{
			array[i] = (short)maxStageConfig.cultivate_max_times;
		}
		return GetStageAttr(maxStageConfig, array);
	}

	public List<BreakAttribute> GetMaxStageBreakAttributes()
	{
		List<BreakAttribute> result = new List<BreakAttribute>();
		if (mPackageConfig == null)
		{
			return result;
		}
		return InitBreakAttributes(mPackageConfig.max_stage);
	}

	public List<CultivateAttr> GetStageAttr(COMMON_CULTIVATE_STAGE_CONFIG stageConfig, short[] arrTimes)
	{
		List<CultivateAttr> list = new List<CultivateAttr>();
		if (mPackageConfig == null)
		{
			return list;
		}
		if (stageConfig == null)
		{
			return list;
		}
		if (arrTimes.Length != stageConfig.cultivate_attrs.Length)
		{
			return list;
		}
		for (int i = 0; i < stageConfig.cultivate_attrs.Length; i++)
		{
			int times = arrTimes[i] * stageConfig.cultivate_attrs[i].upgrade_per_times;
			AddonProp addon = GetAddon(mPackageConfig.addon_open_info[i].addon_package_config_id, times);
			if (addon != null)
			{
				CultivateAttr cultivateAttr = new CultivateAttr();
				cultivateAttr.OpenStage = mPackageConfig.addon_open_info[i].open_stage;
				cultivateAttr.IsOpen = mPackageConfig.addon_open_info[i].open_stage <= CultivateStage;
				cultivateAttr.NowAddonProp = addon;
				cultivateAttr.Power = addon.GetPower();
				cultivateAttr.StarNum = arrTimes[i];
				cultivateAttr.CultivateMaxTimes = stageConfig.cultivate_max_times;
				cultivateAttr.BaseAddonProp = GetAddon(mPackageConfig.addon_open_info[i].addon_package_config_id, stageConfig.cultivate_attrs[i].base_times);
				cultivateAttr.BasePower = cultivateAttr.BaseAddonProp.GetPower();
				list.Add(cultivateAttr);
			}
		}
		return list;
	}

	private AddonProp GetAddon(uint tid, int times)
	{
		List<AddonProp> addonPropsByAddonPackID = UEPropUtil.GetAddonPropsByAddonPackID(tid);
		if (addonPropsByAddonPackID == null)
		{
			return null;
		}
		if (addonPropsByAddonPackID.Count == 0)
		{
			return null;
		}
		AddonProp addonProp = addonPropsByAddonPackID[0].Clone();
		addonProp.Multiply(times);
		return addonProp;
	}

	public COMMON_CULTIVATE_STAGE_CONFIG GetStageConfig()
	{
		if (mPackageConfig == null)
		{
			return null;
		}
		if (CultivateStage == 0)
		{
			return null;
		}
		if (CultivateStage > mPackageConfig.cultivate_stage_config_ids.Length)
		{
			return null;
		}
		return UEDataUtil.GetCommonCultivateStageConfig(mPackageConfig.cultivate_stage_config_ids[CultivateStage - 1]);
	}

	public COMMON_CULTIVATE_STAGE_CONFIG GetMaxStageConfig()
	{
		if (mPackageConfig == null)
		{
			return null;
		}
		if (mPackageConfig.max_stage > mPackageConfig.cultivate_stage_config_ids.Length)
		{
			return null;
		}
		return UEDataUtil.GetCommonCultivateStageConfig(mPackageConfig.cultivate_stage_config_ids[mPackageConfig.max_stage - 1]);
	}

	public COMMON_CULTIVATE_PACKAGE_CONFIG GetPackageConfig()
	{
		return UEDataUtil.GetCommonCultivatePackageConfig(CultivateId);
	}

	public CultivateState GetState()
	{
		if (mPackageConfig == null || CultivateStage == 0)
		{
			return CultivateState.Lock;
		}
		CultivateState result = CultivateState.Upgrade;
		if (mStageConfig != null)
		{
			bool flag = true;
			for (int i = 0; i < mCultivateAttrs.Count; i++)
			{
				if (mCultivateAttrs[i].IsOpen && !mCultivateAttrs[i].IsMaxStar())
				{
					flag = false;
				}
			}
			if (flag)
			{
				result = ((CultivateStage >= mPackageConfig.max_stage) ? CultivateState.Max : CultivateState.Break);
			}
		}
		return result;
	}

	public VIEWPORTTYPE GetViewPortType()
	{
		if (GetMountID() != 0)
		{
			return VIEWPORTTYPE.MOUNT;
		}
		if (GetWingID() != 0)
		{
			return VIEWPORTTYPE.WING;
		}
		if (GetServantID() != 0)
		{
			return VIEWPORTTYPE.SERVANT;
		}
		if (GetWeaponID() != 0 || GetHorcruxId() != 0)
		{
			return VIEWPORTTYPE.WEAPON;
		}
		if (GetSkinID() != 0)
		{
			return VIEWPORTTYPE.SKIN;
		}
		if (GetTitleId() != 0)
		{
			return VIEWPORTTYPE.TITLE;
		}
		return VIEWPORTTYPE.INVALID;
	}

	public float GetScale()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.scale;
		}
		return 1f;
	}

	public float GetYOffSet()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.yOffset;
		}
		return 0f;
	}

	public int GetWingID()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.wingId;
		}
		return 0;
	}

	public int GetMountID()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.mountId;
		}
		return 0;
	}

	public int GetServantID()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.servantId;
		}
		return 0;
	}

	public int GetSkinID()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.skinId;
		}
		return 0;
	}

	public int GetHorcruxId()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.horcruxId;
		}
		return 0;
	}

	public int GetWeaponID()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.weaponId;
		}
		return 0;
	}

	public int GetWeaponEffectLv()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.weaponEffectLv;
		}
		return 0;
	}

	public int GetTitleId()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.titleId;
		}
		return 0;
	}

	public bool IsOpenUpgradeItemBuy()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.isOpenUpgradeItemBuy;
		}
		return false;
	}

	public bool IsOpenAutoUpgrade()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.isOpenAutoUpgrade;
		}
		return false;
	}

	public bool IsOpenAutoUpgradeItemBuy()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.isOpenAutoUpgradeItemBuy;
		}
		return false;
	}

	public bool IsOpenBreakItemBuy()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.isOpenBreakItemBuy;
		}
		return false;
	}

	public bool IsOpenAutoBreak()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.isOpenAutoBreak;
		}
		return false;
	}

	public bool IsOpenAutoBreakItemBuy()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.isOpenAutoBreakItemBuy;
		}
		return false;
	}

	public int GetDisplayType()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.displayType;
		}
		return 0;
	}

	public uint GetUpgradeNeedItemId()
	{
		if (mStageConfig == null)
		{
			return 0u;
		}
		if (StateType != CultivateState.Upgrade)
		{
			return 0u;
		}
		return mStageConfig.need_item_id;
	}

	public int GetUpgradeNeedItemNum()
	{
		if (mStageConfig == null)
		{
			return -1;
		}
		if (StateType != CultivateState.Upgrade)
		{
			return -1;
		}
		return mStageConfig.need_item_num;
	}

	public int GetUpgradeNeedMoney()
	{
		if (mStageConfig == null)
		{
			return -1;
		}
		if (StateType != CultivateState.Upgrade)
		{
			return -1;
		}
		return mStageConfig.cultivate_need_money;
	}

	public uint GetBreakNeedItemId()
	{
		if (mStageConfig == null)
		{
			return 0u;
		}
		if (StateType != CultivateState.Break)
		{
			return 0u;
		}
		return mStageConfig.break_item_id;
	}

	public int GetBreakNeedItemNum()
	{
		if (mStageConfig == null)
		{
			return -1;
		}
		if (StateType != CultivateState.Break)
		{
			return -1;
		}
		return mStageConfig.break_item_num;
	}

	public int GetBreakNeedMoney()
	{
		if (mStageConfig == null)
		{
			return -1;
		}
		if (StateType != CultivateState.Break)
		{
			return -1;
		}
		return mStageConfig.break_need_money;
	}

	public string GetName()
	{
		if (mUIDataCommonCultivatePackage != null)
		{
			return mUIDataCommonCultivatePackage.name;
		}
		return string.Empty;
	}

	public List<CultivateAttr> GetCultivateAttr()
	{
		return mCultivateAttrs;
	}

	public List<UECultivateUnlockCondition> GetUnlockCondition()
	{
		return mUnlockCultivateConditions;
	}

	public List<BreakAttribute> GetBreakAttributes()
	{
		return mBreakAttributes;
	}

	public bool CanActive()
	{
		return CultivateStage >= ActiveStage;
	}

	public bool CheckUpgrade(bool showNotify = false)
	{
		if (mStageConfig == null)
		{
			return false;
		}
		if (StateType != CultivateState.Upgrade)
		{
			return false;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return false;
		}
		if (hostPackSet.GetItemNum(mStageConfig.need_item_id) < mStageConfig.need_item_num)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_UPGRADE_ERR_ITEM"));
			}
			return false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (!hostTreasure.CheckMoney(mStageConfig.cultivate_need_money, showNotify))
		{
			return false;
		}
		return true;
	}

	public bool CheckBreak(bool showNotify = false)
	{
		if (mStageConfig == null)
		{
			return false;
		}
		if (!mStageConfig.is_open_break)
		{
			return false;
		}
		if (StateType != CultivateState.Break)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return false;
		}
		if (hostPackSet.GetItemNum(mStageConfig.break_item_id) < mStageConfig.break_item_num)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_BREAK_ERRO_ITEM"));
			}
			return false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (!hostTreasure.CheckMoney(mStageConfig.break_need_money, showNotify))
		{
			return false;
		}
		return true;
	}

	public bool CheckUnlock(bool showNotify = false)
	{
		if (StateType != CultivateState.Lock)
		{
			return false;
		}
		if (mUnlockCultivateConditions != null)
		{
			for (int i = 0; i < mUnlockCultivateConditions.Count; i++)
			{
				if (!mUnlockCultivateConditions[i].CanActive())
				{
					return false;
				}
			}
		}
		return true;
	}
}
