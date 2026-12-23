using System.Collections.Generic;
using UEEngine;
using UEServantDef;
using UnityEngine;

public class UEHostServant
{
	public class SERVANT_SKILL
	{
		public uint ServantID;

		public uint SkillID;

		public int Level;

		public int TotalPoint;

		public int GetSkillLevel(int specificStar = -1)
		{
			ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem(ServantID));
			if (servantItem != null)
			{
				return UEServantUitl.GetSkillLevel((specificStar <= 0) ? servantItem.GetShowStarNum() : specificStar);
			}
			return 0;
		}

		public int GetFightPower(int specificStar = -1)
		{
			SkillExpTypes.SKILL_ESSENCE essence = UEGlobal.GetSkillMan().GetEssence(SkillID);
			if (essence != null)
			{
				return essence.GetFightValue() * GetSkillLevel(specificStar);
			}
			return 0;
		}
	}

	public class AssistParam
	{
		public ServantAssistParamType ParamType;

		public UEIvtrServantEquip.ServantAddon Addon;

		public int Value;

		public string GetDesc()
		{
			return Addon.GetDesc();
		}
	}

	public class ServantEquipSelectInfo
	{
		public UEIvtrServantEquip ServantEquip;

		public int count;

		public bool isCheck;

		public int Index;
	}

	public class ServantItem
	{
		public class SkillPoint
		{
			public uint SkillID;

			public int Point;
		}

		private List<SkillPoint> mSkillPoints;

		private UEIvtrServantEquip[] mEquips = new UEIvtrServantEquip[4];

		private List<SERVANT_CONFIG.SERVANT_SKILL> mInitServantSkills;

		private Dictionary<int, UEIvtrServantEquip.ServantAddon> mAddonDic = new Dictionary<int, UEIvtrServantEquip.ServantAddon>();

		private Dictionary<uint, List<UEIvtrServantEquip.SuitAddon>> mSuitDic = new Dictionary<uint, List<UEIvtrServantEquip.SuitAddon>>();

		private List<int> mAddonTypeList = new List<int>();

		private List<uint> mSuitIdLst = new List<uint>();

		public SERVANT_CONFIG BaseConf { get; private set; }

		public bool Actived { get; set; }

		public int StarNum { get; set; }

		public int Level { get; set; }

		public long Exp { get; set; }

		public int FightPower { get; set; }

		public int Attack { get; set; }

		public int Defence { get; set; }

		public int HP { get; set; }

		public float AttackFactor { get; set; }

		public float DefenceFactor { get; set; }

		public float HpFactor { get; set; }

		public UEIvtrServantEquip[] Equips
		{
			get
			{
				return mEquips;
			}
			set
			{
				mEquips = value;
			}
		}

		public List<SkillPoint> SkillPoints
		{
			get
			{
				return mSkillPoints;
			}
		}

		public ServantItem(SERVANT_CONFIG conf)
		{
			Reset();
			BaseConf = conf;
		}

		public void Reset()
		{
			BaseConf = null;
			Actived = false;
			StarNum = 0;
			Level = 0;
			Exp = 0L;
			FightPower = 0;
			AttackFactor = 1f;
			DefenceFactor = 1f;
			HpFactor = 1f;
		}

		public uint GetID()
		{
			if (BaseConf != null)
			{
				return BaseConf.id;
			}
			return 0u;
		}

		public SERVANT_CONFIG.SERVANT_SKILL GetSkillConf(uint skillID)
		{
			if (BaseConf != null)
			{
				for (int i = 0; i < BaseConf.skills.Length; i++)
				{
					if (BaseConf.skills[i].skill_id == skillID)
					{
						return BaseConf.skills[i];
					}
				}
			}
			return null;
		}

		public int GetShowStarNum()
		{
			if (Actived)
			{
				return StarNum;
			}
			if (BaseConf != null)
			{
				return BaseConf.init_star;
			}
			return 0;
		}

		public int GetShowAttack()
		{
			if (Actived)
			{
				return Attack;
			}
			if (BaseConf != null)
			{
				return BaseConf.init_attack;
			}
			return 0;
		}

		public int GetAttackFactorLv()
		{
			SERVANT_REFINE_CONFIG servantRefineConfig = UEDataUtil.GetServantRefineConfig();
			if (servantRefineConfig != null)
			{
				for (int i = 0; i < servantRefineConfig.quality_factor.Length; i++)
				{
					if (AttackFactor <= servantRefineConfig.quality_factor[i])
					{
						return i;
					}
				}
				return servantRefineConfig.quality_factor.Length;
			}
			return 0;
		}

		public int GetShowDefence()
		{
			if (Actived)
			{
				return Defence;
			}
			if (BaseConf != null)
			{
				return BaseConf.init_defense;
			}
			return 0;
		}

		public int GetDefenceFactorLv()
		{
			SERVANT_REFINE_CONFIG servantRefineConfig = UEDataUtil.GetServantRefineConfig();
			if (servantRefineConfig != null)
			{
				for (int i = 0; i < servantRefineConfig.quality_factor.Length; i++)
				{
					if (DefenceFactor <= servantRefineConfig.quality_factor[i])
					{
						return i;
					}
				}
				return servantRefineConfig.quality_factor.Length;
			}
			return 0;
		}

		public int GetShowHP()
		{
			if (Actived)
			{
				return HP;
			}
			if (BaseConf != null)
			{
				return BaseConf.init_hp;
			}
			return 0;
		}

		public int GetHpFactorLv()
		{
			SERVANT_REFINE_CONFIG servantRefineConfig = UEDataUtil.GetServantRefineConfig();
			if (servantRefineConfig != null)
			{
				for (int i = 0; i < servantRefineConfig.quality_factor.Length; i++)
				{
					if (HpFactor <= servantRefineConfig.quality_factor[i])
					{
						return i;
					}
				}
				return servantRefineConfig.quality_factor.Length;
			}
			return 0;
		}

		public int GetShowFightPower()
		{
			if (Actived)
			{
				return FightPower;
			}
			List<SERVANT_SKILL> servantSkillList = UEGlobal.GetHostServant().GetServantSkillList(GetID());
			int num = 0;
			if (servantSkillList != null)
			{
				for (int i = 0; i < servantSkillList.Count; i++)
				{
					num += servantSkillList[i].GetFightPower();
				}
			}
			int servantItemProp = UEServantUitl.GetServantItemProp(BaseConf.init_attack, UEServantUitl.DefaultRateFactor, BaseConf.attack_grow, GetShowLevel(), GetShowStarNum());
			int servantItemProp2 = UEServantUitl.GetServantItemProp(BaseConf.init_defense, UEServantUitl.DefaultRateFactor, BaseConf.defense_grow, GetShowLevel(), GetShowStarNum());
			int servantItemProp3 = UEServantUitl.GetServantItemProp(BaseConf.init_hp, UEServantUitl.DefaultRateFactor, BaseConf.hp_grow, GetShowLevel(), GetShowStarNum());
			return UEServantUitl.GetServantItemFightPower(num, servantItemProp, servantItemProp2, servantItemProp3);
		}

		public int GetShowLevel()
		{
			if (Actived)
			{
				return Level;
			}
			return 1;
		}

		public List<SkillPoint> GetShowSkillPoints()
		{
			if (Actived)
			{
				return mSkillPoints;
			}
			if (BaseConf != null)
			{
				List<SkillPoint> list = new List<SkillPoint>();
				for (int i = 0; i < BaseConf.skills.Length; i++)
				{
					if (BaseConf.skills[i].skill_id != 0)
					{
						SkillPoint skillPoint = new SkillPoint();
						skillPoint.SkillID = BaseConf.skills[i].skill_id;
						skillPoint.Point = BaseConf.skills[i].init_point;
						list.Add(skillPoint);
					}
				}
				return list;
			}
			return null;
		}

		public void AddExp(long expadd)
		{
			Exp += expadd;
		}

		public void SetSkillPoint(uint skill, int point)
		{
			if (BaseConf == null)
			{
				return;
			}
			if (mSkillPoints == null)
			{
				mSkillPoints = new List<SkillPoint>();
			}
			SkillPoint skillPoint = null;
			for (int i = 0; i < mSkillPoints.Count; i++)
			{
				if (mSkillPoints[i].SkillID == skill)
				{
					skillPoint = mSkillPoints[i];
					break;
				}
			}
			if (skillPoint == null)
			{
				skillPoint = new SkillPoint();
				skillPoint.SkillID = skill;
				mSkillPoints.Add(skillPoint);
			}
			skillPoint.Point = point;
		}

		public SkillPoint GetSkillPoint(uint skill)
		{
			SkillPoint skillPoint = null;
			for (int i = 0; i < mSkillPoints.Count; i++)
			{
				skillPoint = mSkillPoints[i];
				if (skillPoint.SkillID == skill)
				{
					break;
				}
			}
			return skillPoint;
		}

		public string GetIcon()
		{
			if (BaseConf != null)
			{
				return UIUtility.GetIconName(BaseConf.icon_path);
			}
			return null;
		}

		public string GetName()
		{
			if (BaseConf != null)
			{
				return BaseConf.name;
			}
			return null;
		}

		public int GetSummonSlot()
		{
			if (UEGlobal.GetHostServant() != null)
			{
				ServantItem servantItem = null;
				for (int i = 0; i < 5; i++)
				{
					servantItem = UEGlobal.GetHostServant().GetSummonServant(i);
					if (servantItem != null && servantItem.BaseConf != null && BaseConf != null && servantItem.BaseConf.id == BaseConf.id)
					{
						return i;
					}
				}
			}
			return -1;
		}

		public bool IsSummoned()
		{
			return Actived && GetSummonSlot() >= 0;
		}

		public int GetCurStoneCount()
		{
			int result = 0;
			if (BaseConf != null && UEGlobal.GetHostPackSet() != null)
			{
				return UEGlobal.GetHostPackSet().GetItemNum(BaseConf.stone_id);
			}
			return result;
		}

		public bool CanActive()
		{
			if (!Actived && GetCurStoneCount() >= GetUpgradeCostStoneCount())
			{
				return true;
			}
			return false;
		}

		private bool CanStarUpgrade()
		{
			return GetUpgradeCostStoneCount() != -1 && !IsUpgradeStarToMax();
		}

		public bool IsUpgradeStarToMax()
		{
			return StarNum >= 5;
		}

		public bool CanUpgrade()
		{
			if (Actived && CanStarUpgrade() && GetCurStoneCount() >= GetUpgradeCostStoneCount())
			{
				return true;
			}
			return false;
		}

		public int GetUpgradeCostStoneCount()
		{
			SERVANT_COMMNON_CONFIG servantCommonConfig = UEDataUtil.GetServantCommonConfig();
			if (servantCommonConfig != null)
			{
				if (Actived)
				{
					if (servantCommonConfig.star_conf != null && StarNum >= 0 && StarNum < servantCommonConfig.star_conf.Length)
					{
						return servantCommonConfig.star_conf[StarNum].cost_stone_num;
					}
				}
				else
				{
					int num = 0;
					if (BaseConf != null)
					{
						num = BaseConf.init_star - 1;
					}
					if (servantCommonConfig.star_conf != null && num >= 0 && num < servantCommonConfig.star_conf.Length)
					{
						int num2 = 0;
						for (int i = 0; i <= num; i++)
						{
							num2 += servantCommonConfig.star_conf[i].cost_stone_num;
						}
						return num2;
					}
				}
			}
			return -1;
		}

		public int GetMaxLevel()
		{
			SERVANT_LEVELEXP_CONFIG servantLevelExpConfig = UEDataUtil.GetServantLevelExpConfig();
			if (servantLevelExpConfig != null)
			{
				return servantLevelExpConfig.need_exp.Length;
			}
			return -1;
		}

		public long GetMaxLevelExp()
		{
			SERVANT_LEVELEXP_CONFIG servantLevelExpConfig = UEDataUtil.GetServantLevelExpConfig();
			if (servantLevelExpConfig != null)
			{
				int level = Level;
				if (servantLevelExpConfig.need_exp != null && level >= 0 && level < servantLevelExpConfig.need_exp.Length)
				{
					return servantLevelExpConfig.need_exp[level];
				}
			}
			return -1L;
		}

		public List<SERVANT_CONFIG.SERVANT_SKILL> GetInitServantSkills()
		{
			if (mInitServantSkills == null)
			{
				mInitServantSkills = new List<SERVANT_CONFIG.SERVANT_SKILL>();
				if (BaseConf != null && BaseConf.skills != null)
				{
					for (int i = 0; i < BaseConf.skills.Length; i++)
					{
						if (BaseConf.skills[i].skill_id != 0)
						{
							mInitServantSkills.Add(BaseConf.skills[i]);
						}
					}
				}
			}
			return mInitServantSkills;
		}

		public bool IsMeetUnlockShapeRequire(SERVANT_SHAPE_CONFIG.SERVANT_REQ req)
		{
			return Actived && StarNum >= req.req_servant_star && Level >= req.req_servant_level;
		}

		public static ServantItem CreateServantItem(uint tid)
		{
			DATA_TYPE dt;
			SERVANT_CONFIG sERVANT_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_CONFIG;
			if (sERVANT_CONFIG == null)
			{
				return null;
			}
			return new ServantItem(sERVANT_CONFIG);
		}

		public bool CanShowUpgradeRedPoint()
		{
			if (!Actived)
			{
				return false;
			}
			if (!IsSummoned())
			{
				return false;
			}
			UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
			if (clientSpecialConf != null && Level >= GetMaxLevel() - clientSpecialConf.ServantLevelDiff)
			{
				return false;
			}
			if (GetExpStoneAllExp() < GetMaxLevelExp() - Exp)
			{
				return false;
			}
			return true;
		}

		public bool CanShowEquipInlayRedPoint()
		{
			for (int i = 0; i < Equips.Length; i++)
			{
				if (CheckCanInlay(i))
				{
					return true;
				}
			}
			return false;
		}

		public bool CheckCanInlay(int slot)
		{
			if (GetInitAssistSkill() == null)
			{
				return false;
			}
			if (slot >= Equips.Length || slot < 0)
			{
				return false;
			}
			if (Equips[slot] != null)
			{
				return false;
			}
			UEHostServant hostServant = UEGlobal.GetHostServant();
			if (hostServant == null)
			{
				return false;
			}
			List<ServantEquipSelectInfo> hostServantEquip = hostServant.GetHostServantEquip(false, (ServantEquipMask)slot);
			for (int i = 0; i < hostServantEquip.Count; i++)
			{
				if (hostServantEquip[i].ServantEquip.EquipMask == slot)
				{
					return true;
				}
			}
			return false;
		}

		public bool CanShowEquipUpgradeRedPoint()
		{
			for (int i = 0; i < Equips.Length; i++)
			{
				if (CheckCanUpgradeEquip(i))
				{
					return true;
				}
			}
			return false;
		}

		public bool CheckCanUpgradeEquip(int slot, bool notify = false)
		{
			if (GetInitAssistSkill() == null)
			{
				return false;
			}
			if (slot >= Equips.Length || slot < 0)
			{
				return false;
			}
			if (Equips[slot] == null)
			{
				return false;
			}
			if (Equips[slot].IsMaxLevel())
			{
				return false;
			}
			UEIvtrServantEquip uEIvtrServantEquip = Equips[slot];
			SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = uEIvtrServantEquip.GetUpgradeConfig();
			if (upgradeConfig == null)
			{
				return false;
			}
			SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo curUpgradeInfo = uEIvtrServantEquip.GetCurUpgradeInfo();
			if (curUpgradeInfo == null)
			{
				return false;
			}
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			if (hostPackSet == null)
			{
				return false;
			}
			uint upgrade_item_id = upgradeConfig.upgrade_item_id;
			int upgrade_item_num = curUpgradeInfo.upgrade_item_num;
			int num = 0;
			for (IVTR_TYPE iVTR_TYPE = IVTR_TYPE.IVTR_NORMAL_PACK; iVTR_TYPE < IVTR_TYPE.IVTR_NUMBER; iVTR_TYPE++)
			{
				if (iVTR_TYPE == IVTR_TYPE.IVTR_EQUIPMENT)
				{
					continue;
				}
				UEInventory hostPack = UEGlobal.GetHostPack(iVTR_TYPE);
				if (hostPack == null)
				{
					continue;
				}
				for (int i = 0; i < hostPack.GetSize(); i++)
				{
					UEIvtrItem item = hostPack.GetItem(i);
					if (item != null && item.Tid == upgradeConfig.upgrade_item_id && item.GetReinforceLv() == 0)
					{
						num++;
					}
				}
			}
			if (num < upgrade_item_num)
			{
				if (notify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_NOT_ENOUGH_MATERIAL"));
				}
				return false;
			}
			return true;
		}

		private int GetExpStoneAllExp()
		{
			int num = 0;
			for (ExpStoneType expStoneType = ExpStoneType.Stone1; expStoneType < ExpStoneType.Count; expStoneType++)
			{
				uint servantExpStoneID = UEServantUitl.GetServantExpStoneID(expStoneType);
				int num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(servantExpStoneID) : 0);
				num += num2 * UEServantUitl.GetAddExp(expStoneType);
			}
			return num;
		}

		public SERVANT_CONFIG.SERVANT_SKILL GetInitAssistSkill()
		{
			if (BaseConf != null && BaseConf.assist_skill != null && BaseConf.assist_skill.skill_id != 0)
			{
				return BaseConf.assist_skill;
			}
			return null;
		}

		public bool CanAssist()
		{
			for (int i = 0; i < mEquips.Length; i++)
			{
				if (mEquips[i] == null)
				{
					return false;
				}
			}
			return true;
		}

		public List<AssistParam> GetAssistParam()
		{
			List<AssistParam> list = new List<AssistParam>();
			mAddonDic.Clear();
			mSuitDic.Clear();
			mAddonTypeList.Clear();
			mSuitIdLst.Clear();
			AddEqiupAddonToAddonDic();
			AddSuitAddonToSuitDic();
			AddSuitDicToAddonDic();
			return ConvertAddonDicToAssistLst();
		}

		private void AddEqiupAddonToAddonDic()
		{
			for (int i = 0; i < Equips.Length; i++)
			{
				if (Equips[i] == null || Equips[i].ServantAddons == null)
				{
					continue;
				}
				for (int j = 0; j < Equips[i].ServantAddons.Count; j++)
				{
					UEIvtrServantEquip.ServantAddon value = null;
					mAddonDic.TryGetValue(Equips[i].ServantAddons[j].Type, out value);
					if (value == null)
					{
						value = Equips[i].ServantAddons[j].Clone();
						mAddonDic.Add(Equips[i].ServantAddons[j].Type, value);
						mAddonTypeList.Add(Equips[i].ServantAddons[j].Type);
					}
					else
					{
						value.Add(Equips[i].ServantAddons[j]);
					}
				}
			}
		}

		private void AddSuitAddonToSuitDic()
		{
			for (int i = 0; i < Equips.Length; i++)
			{
				if (Equips[i] == null || Equips[i].ServantAddons == null)
				{
					continue;
				}
				int num = 0;
				for (int j = 0; j < Equips.Length; j++)
				{
					if (Equips[j] != null && i != j && Equips[j].SuitId == Equips[i].SuitId)
					{
						num++;
					}
				}
				List<UEIvtrServantEquip.SuitAddon> value = null;
				mSuitDic.TryGetValue(Equips[i].SuitId, out value);
				if (value != null)
				{
					continue;
				}
				value = new List<UEIvtrServantEquip.SuitAddon>();
				for (int k = 0; k < Equips[i].SuitAddons.Count; k++)
				{
					if (Equips[i].SuitAddons[k].ActiveNeedNum <= num)
					{
						value.Add(Equips[i].SuitAddons[k]);
					}
				}
				mSuitDic.Add(Equips[i].SuitId, value);
				mSuitIdLst.Add(Equips[i].SuitId);
			}
		}

		private void AddSuitDicToAddonDic()
		{
			for (int i = 0; i < mSuitIdLst.Count; i++)
			{
				List<UEIvtrServantEquip.SuitAddon> value = null;
				mSuitDic.TryGetValue(mSuitIdLst[i], out value);
				if (value == null)
				{
					continue;
				}
				for (int j = 0; j < value.Count; j++)
				{
					if (value[j] != null && value[j].Addon != null)
					{
						UEIvtrServantEquip.ServantAddon value2 = null;
						mAddonDic.TryGetValue(value[j].Addon.Type, out value2);
						if (value2 == null)
						{
							value2 = value[j].Addon.Clone();
							mAddonDic.Add(value[j].Addon.Type, value2);
							mAddonTypeList.Add(value[j].Addon.Type);
						}
						else
						{
							value2.Add(value[j].Addon);
						}
					}
				}
			}
		}

		private List<AssistParam> ConvertAddonDicToAssistLst()
		{
			List<AssistParam> list = new List<AssistParam>();
			for (int i = 0; i < mAddonTypeList.Count; i++)
			{
				UEIvtrServantEquip.ServantAddon value = null;
				mAddonDic.TryGetValue(mAddonTypeList[i], out value);
				if (value != null)
				{
					AssistParam assistParam = new AssistParam();
					assistParam.ParamType = (ServantAssistParamType)value.Type;
					assistParam.Value = value.Value;
					assistParam.Addon = value;
					list.Add(assistParam);
				}
			}
			return list;
		}
	}

	private List<ServantItem> mLstServantItem;

	private Dictionary<uint, ServantItem> mDictServantItem;

	private ServantItem[] mArrSummonServant;

	private List<SERVANT_SHAPE_CONFIG> mLstServantShape;

	private Dictionary<uint, bool> mDictActiveShape;

	private Dictionary<uint, SERVANT_SHAPE_CONFIG.SERVANT_REQ[]> mRequireServantsCache = new Dictionary<uint, SERVANT_SHAPE_CONFIG.SERVANT_REQ[]>();

	public List<ServantItem> LstServantItem
	{
		get
		{
			return mLstServantItem;
		}
	}

	public int SummonLocationNum { get; set; }

	public List<SERVANT_SHAPE_CONFIG> LstServantShape
	{
		get
		{
			return mLstServantShape;
		}
	}

	public ServantItem[] ArrSummonedServant
	{
		get
		{
			return mArrSummonServant;
		}
	}

	public SORT_TYPE CurSortType { get; set; }

	public UEHostServant()
	{
		mLstServantItem = new List<ServantItem>();
		mDictServantItem = new Dictionary<uint, ServantItem>();
		mArrSummonServant = new ServantItem[5];
		mLstServantShape = new List<SERVANT_SHAPE_CONFIG>();
		mDictActiveShape = new Dictionary<uint, bool>();
	}

	public void Clear()
	{
		mLstServantItem.Clear();
		mDictServantItem.Clear();
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			mArrSummonServant[i] = null;
		}
		CurSortType = SORT_TYPE.SORT_NULL;
		mLstServantShape.Clear();
		mDictActiveShape.Clear();
	}

	public bool Init()
	{
		List<UIDataServantItem> lstServantItem = UIDataUtil.GetLstServantItem();
		if (lstServantItem == null)
		{
			return false;
		}
		List<UIDataServantShape> lstServantShape = UIDataUtil.GetLstServantShape();
		if (lstServantShape == null)
		{
			return false;
		}
		for (int i = 0; i < lstServantItem.Count; i++)
		{
			AddServantItem(lstServantItem[i].tid);
		}
		for (int j = 0; j < lstServantShape.Count; j++)
		{
			AddServantShape(lstServantShape[j].tid);
		}
		return true;
	}

	public ServantItem GetServantItem(uint tid)
	{
		ServantItem value = null;
		mDictServantItem.TryGetValue(tid, out value);
		return value;
	}

	public List<UIDataServantShape> GetProfServantShapes()
	{
		return UIDataUtil.GetLstServantShape();
	}

	public bool CanUnlockServantShape()
	{
		List<UIDataServantShape> profServantShapes = GetProfServantShapes();
		for (int i = 0; i < profServantShapes.Count; i++)
		{
			if (CanUnlockServantShape(profServantShapes[i].tid))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanActiveServantShape()
	{
		List<UIDataServantShape> profServantShapes = GetProfServantShapes();
		for (int i = 0; i < profServantShapes.Count; i++)
		{
			if (IsShapeActived(profServantShapes[i].tid) && UEGlobal.GetHostPlayer() != null && (UEGlobal.GetHostPlayer().Servant == null || (UEGlobal.GetHostPlayer().Servant.ShapeConf != null && profServantShapes[i].tid != UEGlobal.GetHostPlayer().Servant.ShapeConf.id)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanUnlockServantShape(uint tid)
	{
		if (IsShapeActived(tid))
		{
			return false;
		}
		SERVANT_SHAPE_CONFIG.SERVANT_REQ[] requireServants = GetRequireServants(tid);
		for (int i = 0; i < requireServants.Length; i++)
		{
			ServantItem servantItem = GetServantItem(requireServants[i].req_unlock_servant_id);
			if (servantItem != null && !servantItem.IsMeetUnlockShapeRequire(requireServants[i]))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsShapeRequireServant(uint shapeID, uint servantID)
	{
		SERVANT_SHAPE_CONFIG.SERVANT_REQ[] requireServants = GetRequireServants(shapeID);
		for (int i = 0; i < requireServants.Length; i++)
		{
			if (requireServants[i].req_unlock_servant_id == servantID)
			{
				return true;
			}
		}
		return false;
	}

	public SERVANT_SHAPE_CONFIG.SERVANT_REQ[] GetRequireServants(uint tid)
	{
		SERVANT_SHAPE_CONFIG.SERVANT_REQ[] value = null;
		if (!mRequireServantsCache.TryGetValue(tid, out value))
		{
			SERVANT_SHAPE_CONFIG shapeConf = GetShapeConf(tid);
			if (shapeConf == null)
			{
				return null;
			}
			List<SERVANT_SHAPE_CONFIG.SERVANT_REQ> list = new List<SERVANT_SHAPE_CONFIG.SERVANT_REQ>();
			for (int i = 0; i < shapeConf.servant_requires.Length; i++)
			{
				if (shapeConf.servant_requires[i].req_unlock_servant_id != 0)
				{
					list.Add(shapeConf.servant_requires[i]);
				}
			}
			value = list.ToArray();
			mRequireServantsCache.Add(tid, value);
		}
		return value;
	}

	public void AddServantItem(uint tid)
	{
		if (GetServantItem(tid) == null)
		{
			ServantItem servantItem = ServantItem.CreateServantItem(tid);
			mLstServantItem.Add(servantItem);
			mDictServantItem.Add(tid, servantItem);
		}
	}

	public void SortItemList(SORT_TYPE sorttype, bool isInCollection = false)
	{
		if (isInCollection)
		{
			if (sorttype == SORT_TYPE.SORT_NULL || sorttype == SORT_TYPE.SORT_BY_STAR)
			{
				sorttype = SORT_TYPE.SORT_BY_DEFAULT;
			}
			switch (sorttype)
			{
			case SORT_TYPE.SORT_BY_DEFAULT:
				mLstServantItem.Sort(UEServantUitl.ServantItemDefaultCampare);
				break;
			case SORT_TYPE.SORT_BY_STAR:
				mLstServantItem.Sort(UEServantUitl.ServantItemStarNumCampare);
				break;
			case SORT_TYPE.SORT_BY_FIGHTPOWER:
				mLstServantItem.Sort(UEServantUitl.ServantItemFightPowerCampare);
				break;
			case SORT_TYPE.SORT_BY_ATTACK:
				mLstServantItem.Sort(UEServantUitl.ServantItemAttackCampare);
				break;
			case SORT_TYPE.SORT_BY_DEFENCE:
				mLstServantItem.Sort(UEServantUitl.ServantItemDefenceCampare);
				break;
			case SORT_TYPE.SORT_BY_HP:
				mLstServantItem.Sort(UEServantUitl.ServantItemHPCampare);
				break;
			}
		}
		else
		{
			if (sorttype == SORT_TYPE.SORT_NULL || sorttype == SORT_TYPE.SORT_BY_DEFAULT)
			{
				sorttype = SORT_TYPE.SORT_BY_STAR;
			}
			switch (sorttype)
			{
			case SORT_TYPE.SORT_BY_DEFAULT:
				mLstServantItem.Sort(UEServantUitl.ServantItemAttackCampareForSummon);
				break;
			case SORT_TYPE.SORT_BY_STAR:
				mLstServantItem.Sort(UEServantUitl.ServantItemStarNumCampareForSummon);
				break;
			case SORT_TYPE.SORT_BY_FIGHTPOWER:
				mLstServantItem.Sort(UEServantUitl.ServantItemFightPowerCampareForSummon);
				break;
			case SORT_TYPE.SORT_BY_ATTACK:
				mLstServantItem.Sort(UEServantUitl.ServantItemAttackCampareForSummon);
				break;
			case SORT_TYPE.SORT_BY_DEFENCE:
				mLstServantItem.Sort(UEServantUitl.ServantItemDefenceCampareForSummon);
				break;
			case SORT_TYPE.SORT_BY_HP:
				mLstServantItem.Sort(UEServantUitl.ServantItemHPCampareForSummon);
				break;
			}
		}
		CurSortType = sorttype;
	}

	public void SummonServant(uint tid, int idx)
	{
		if (idx < 0 || idx >= Mathf.Min(SummonLocationNum, 5))
		{
			int summonIndex = GetSummonIndex(tid);
			if (summonIndex >= 0 && summonIndex < Mathf.Min(SummonLocationNum, 5))
			{
				mArrSummonServant[summonIndex] = null;
			}
		}
		else
		{
			ServantItem servantItem = GetServantItem(tid);
			if (servantItem == null)
			{
				UELogMan.LogError("Summon Servant Error! Cannot find:" + tid);
			}
			else
			{
				mArrSummonServant[idx] = servantItem;
			}
		}
	}

	public int GetFreeSummonSlot()
	{
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] == null && i < SummonLocationNum)
			{
				return i;
			}
		}
		return -1;
	}

	public ServantItem GetSummonServant(int idx)
	{
		if (idx < 0 || idx >= Mathf.Min(SummonLocationNum, 5))
		{
			return null;
		}
		return mArrSummonServant[idx];
	}

	public ServantItem[] GetSummonServants()
	{
		return mArrSummonServant;
	}

	public int GetSummonIndex(uint tid)
	{
		int result = -1;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null && mArrSummonServant[i].BaseConf.id == tid)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public ServantItem GetSummonServantItem(uint tid)
	{
		ServantItem result = null;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null && mArrSummonServant[i].BaseConf.id == tid)
			{
				result = mArrSummonServant[i];
				break;
			}
		}
		return result;
	}

	public int GetCurSummonNum()
	{
		int num = 0;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null)
			{
				num++;
			}
		}
		return num;
	}

	public void AddServantShape(uint tid)
	{
		SERVANT_SHAPE_CONFIG shapeConf = GetShapeConf(tid);
		if (shapeConf != null)
		{
			mLstServantShape.Add(GetShapeConf(tid));
		}
	}

	public SERVANT_SHAPE_CONFIG GetShapeConf(uint tid)
	{
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_SHAPE_CONFIG;
	}

	public bool IsShapeActived(uint tid)
	{
		return mDictActiveShape.ContainsKey(tid);
	}

	public void ActiveServantShape(uint tid)
	{
		if (!mDictActiveShape.ContainsKey(tid))
		{
			mDictActiveShape.Add(tid, true);
		}
	}

	public int GetSummonedTotalFightPower()
	{
		if (mArrSummonServant == null || mArrSummonServant.Length == 0)
		{
			return 0;
		}
		ServantItem[] arrSummonedServant = ArrSummonedServant;
		int num = 0;
		for (int i = 0; i < arrSummonedServant.Length; i++)
		{
			if (arrSummonedServant[i] != null)
			{
				num += arrSummonedServant[i].FightPower;
			}
		}
		return num;
	}

	public int GetActivedServantNum()
	{
		int num = 0;
		for (int i = 0; i < mLstServantItem.Count; i++)
		{
			if (mLstServantItem[i].Actived)
			{
				num++;
			}
		}
		return num;
	}

	public List<ServantItem> GetActivedServants()
	{
		List<ServantItem> list = new List<ServantItem>();
		for (int i = 0; i < mLstServantItem.Count; i++)
		{
			if (mLstServantItem[i].Actived)
			{
				list.Add(mLstServantItem[i]);
			}
		}
		return list;
	}

	public int GetActivedServantIndex(uint tid)
	{
		List<ServantItem> activedServants = GetActivedServants();
		for (int i = 0; i < activedServants.Count; i++)
		{
			if (activedServants[i] != null && activedServants[i].GetID() == tid)
			{
				return i;
			}
		}
		return -1;
	}

	public List<ServantItem> GetActivedAndUnsummonServants()
	{
		List<ServantItem> list = new List<ServantItem>();
		for (int i = 0; i < mLstServantItem.Count; i++)
		{
			if (mLstServantItem[i].Actived && !mLstServantItem[i].IsSummoned())
			{
				list.Add(mLstServantItem[i]);
			}
		}
		return list;
	}

	public List<ServantItem> GetCanActiveServants()
	{
		List<ServantItem> list = new List<ServantItem>();
		for (int i = 0; i < mLstServantItem.Count; i++)
		{
			if (mLstServantItem[i] != null && mLstServantItem[i].CanActive())
			{
				list.Add(mLstServantItem[i]);
			}
		}
		return list;
	}

	public List<ServantItem> GetCanUpgradeServants()
	{
		List<ServantItem> list = new List<ServantItem>();
		for (int i = 0; i < mLstServantItem.Count; i++)
		{
			if (mLstServantItem[i] != null && mLstServantItem[i].CanUpgrade())
			{
				list.Add(mLstServantItem[i]);
			}
		}
		return list;
	}

	public int GetSummonedAverageStartNum()
	{
		if (mArrSummonServant == null || mArrSummonServant.Length == 0)
		{
			return 0;
		}
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null)
			{
				num += (float)mArrSummonServant[i].StarNum;
				num2++;
			}
		}
		if (num2 == 0)
		{
			return 0;
		}
		return (int)(num / (float)num2 + 0.5f);
	}

	public int GetSummonedAverageLevel()
	{
		if (mArrSummonServant == null || mArrSummonServant.Length == 0)
		{
			return 0;
		}
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null)
			{
				num += (float)mArrSummonServant[i].Level;
				num2++;
			}
		}
		if (num2 == 0)
		{
			return 0;
		}
		return (int)(num / (float)num2 + 0.5f);
	}

	public int GetSummonedTotalAttack()
	{
		if (mArrSummonServant == null || mArrSummonServant.Length == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null)
			{
				num += mArrSummonServant[i].Attack;
			}
		}
		return num;
	}

	public int GetSummonedTotalDefence()
	{
		if (mArrSummonServant == null || mArrSummonServant.Length == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null)
			{
				num += mArrSummonServant[i].Defence;
			}
		}
		return num;
	}

	public int GetSummonedTotalHP()
	{
		if (mArrSummonServant == null || mArrSummonServant.Length == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null)
			{
				num += mArrSummonServant[i].HP;
			}
		}
		return num;
	}

	public List<SERVANT_SKILL> GetServantSkillList(uint tid)
	{
		ServantItem servantItem = GetServantItem(tid);
		if (servantItem == null || servantItem.GetShowSkillPoints() == null || servantItem.GetShowSkillPoints().Count <= 0)
		{
			return null;
		}
		SERVANT_COMMNON_CONFIG servantCommonConfig = UEDataUtil.GetServantCommonConfig();
		if (servantCommonConfig == null)
		{
			return null;
		}
		List<ServantItem.SkillPoint> showSkillPoints = servantItem.GetShowSkillPoints();
		List<SERVANT_SKILL> list = new List<SERVANT_SKILL>();
		for (int i = 0; i < showSkillPoints.Count; i++)
		{
			SERVANT_SKILL sERVANT_SKILL = new SERVANT_SKILL();
			sERVANT_SKILL.ServantID = tid;
			sERVANT_SKILL.SkillID = showSkillPoints[i].SkillID;
			sERVANT_SKILL.TotalPoint = showSkillPoints[i].Point;
			sERVANT_SKILL.Level = 0;
			for (int j = 0; j < servantCommonConfig.skill_level_point_req.Length && showSkillPoints[i].Point >= servantCommonConfig.skill_level_point_req[j]; j++)
			{
				sERVANT_SKILL.Level++;
			}
			list.Add(sERVANT_SKILL);
		}
		return list;
	}

	public SERVANT_SKILL GetServantAssistSkill(uint tid)
	{
		ServantItem servantItem = GetServantItem(tid);
		if (servantItem == null)
		{
			return null;
		}
		if (servantItem.GetInitAssistSkill() == null)
		{
			return null;
		}
		SERVANT_SKILL sERVANT_SKILL = new SERVANT_SKILL();
		sERVANT_SKILL.ServantID = tid;
		sERVANT_SKILL.SkillID = servantItem.GetInitAssistSkill().skill_id;
		sERVANT_SKILL.Level = 0;
		return sERVANT_SKILL;
	}

	public List<SERVANT_SKILL> BuildSummonedSkillList()
	{
		if (mArrSummonServant == null || mArrSummonServant.Length == 0)
		{
			return null;
		}
		List<ServantItem.SkillPoint> list = new List<ServantItem.SkillPoint>();
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			ServantItem item = mArrSummonServant[i];
			if (item == null || item.SkillPoints == null || item.SkillPoints.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < item.SkillPoints.Count; j++)
			{
				if (item.SkillPoints[j].SkillID == 0)
				{
					continue;
				}
				ServantItem.SkillPoint skillPoint = null;
				if (list != null)
				{
					skillPoint = list.Find((ServantItem.SkillPoint sp) => item != null && item.SkillPoints != null && i >= 0 && i < item.SkillPoints.Count && sp.SkillID == item.SkillPoints[i].SkillID);
				}
				if (skillPoint == null)
				{
					if (i >= 0 && i < item.SkillPoints.Count)
					{
						ServantItem.SkillPoint skillPoint2 = new ServantItem.SkillPoint();
						skillPoint2.SkillID = item.SkillPoints[i].SkillID;
						skillPoint2.Point = item.SkillPoints[i].Point;
						list.Add(skillPoint2);
					}
				}
				else
				{
					skillPoint.Point += item.SkillPoints[j].Point;
				}
			}
		}
		SERVANT_COMMNON_CONFIG servantCommonConfig = UEDataUtil.GetServantCommonConfig();
		if (list.Count <= 0 || servantCommonConfig == null)
		{
			return null;
		}
		List<SERVANT_SKILL> list2 = new List<SERVANT_SKILL>();
		for (int num = 0; num < list.Count; num++)
		{
			SERVANT_SKILL sERVANT_SKILL = new SERVANT_SKILL();
			sERVANT_SKILL.SkillID = list[num].SkillID;
			sERVANT_SKILL.TotalPoint = list[num].Point;
			sERVANT_SKILL.Level = 0;
			for (int num2 = 0; num2 < servantCommonConfig.skill_level_point_req.Length && list[num].Point >= servantCommonConfig.skill_level_point_req[num2]; num2++)
			{
				sERVANT_SKILL.Level++;
			}
			list2.Add(sERVANT_SKILL);
		}
		return list2;
	}

	public void RequestSummonServant(uint tid)
	{
		int emptySlot = GetEmptySlot();
		if (emptySlot < 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_SUMMON_SLOT_FULL"));
			return;
		}
		List<UEGSC2SSummonServant.SUMMON_INFO> list = new List<UEGSC2SSummonServant.SUMMON_INFO>();
		list.Add(new UEGSC2SSummonServant.SUMMON_INFO
		{
			tid = tid,
			location = (sbyte)emptySlot
		});
		if (list.Count > 0)
		{
			UEC2SCmd.CmdSummonServant(list.ToArray());
		}
		if (GetServantItem(tid) != null)
		{
			UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.PET, GROWTHY_USERITEM_STATETYPE.EQUIP, tid.ToString(), GetServantItem(tid).Level.ToString());
		}
	}

	public void RequestRecallServant(uint tid)
	{
		List<UEGSC2SSummonServant.SUMMON_INFO> list = new List<UEGSC2SSummonServant.SUMMON_INFO>();
		list.Add(new UEGSC2SSummonServant.SUMMON_INFO
		{
			tid = tid,
			location = -1
		});
		if (list.Count > 0)
		{
			UEC2SCmd.CmdSummonServant(list.ToArray());
		}
		if (GetServantItem(tid) != null)
		{
			UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.PET, GROWTHY_USERITEM_STATETYPE.DELETE, tid.ToString(), GetServantItem(tid).Level.ToString());
		}
	}

	public void SummonAllServant(uint[] tids)
	{
		if (tids == null || tids.Length == 0)
		{
			return;
		}
		List<uint> list = new List<uint>(tids);
		for (int i = 0; i < ArrSummonedServant.Length; i++)
		{
			if (list.Count >= 5)
			{
				break;
			}
			if (i >= SummonLocationNum || ArrSummonedServant[i] == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < tids.Length; j++)
			{
				if (ArrSummonedServant[i].GetID() == tids[j])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(ArrSummonedServant[i].GetID());
			}
		}
		RequestRecallAllServant();
		List<UEGSC2SSummonServant.SUMMON_INFO> list2 = new List<UEGSC2SSummonServant.SUMMON_INFO>();
		for (int k = 0; k < list.Count; k++)
		{
			UEGSC2SSummonServant.SUMMON_INFO item = new UEGSC2SSummonServant.SUMMON_INFO
			{
				tid = list[k],
				location = (sbyte)k
			};
			list2.Add(item);
			if (GetServantItem(item.tid) != null)
			{
				UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.PET, GROWTHY_USERITEM_STATETYPE.EQUIP, item.tid.ToString(), GetServantItem(item.tid).Level.ToString());
			}
		}
		if (list2.Count > 0)
		{
			UEC2SCmd.CmdSummonServant(list2.ToArray());
		}
	}

	private void RequestRecallAllServant()
	{
		List<UEGSC2SSummonServant.SUMMON_INFO> list = new List<UEGSC2SSummonServant.SUMMON_INFO>();
		for (int i = 0; i < ArrSummonedServant.Length; i++)
		{
			if (ArrSummonedServant[i] != null)
			{
				UEGSC2SSummonServant.SUMMON_INFO item = new UEGSC2SSummonServant.SUMMON_INFO
				{
					tid = ArrSummonedServant[i].GetID(),
					location = -1
				};
				list.Add(item);
				if (GetServantItem(item.tid) != null)
				{
					UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.PET, GROWTHY_USERITEM_STATETYPE.DELETE, item.tid.ToString(), GetServantItem(item.tid).Level.ToString());
				}
			}
		}
		if (list.Count > 0)
		{
			UEC2SCmd.CmdSummonServant(list.ToArray());
		}
	}

	private int GetEmptySlot()
	{
		for (int i = 0; i < SummonLocationNum; i++)
		{
			if (GetSummonServant(i) == null)
			{
				return i;
			}
		}
		return -1;
	}

	public void SetServantStarNum(uint tid, int starNum)
	{
		ServantItem servantItem = GetServantItem(tid);
		if (servantItem != null)
		{
			if (servantItem.StarNum == 0 && starNum > 0 && !servantItem.Actived)
			{
				servantItem.Actived = true;
			}
			servantItem.StarNum = starNum;
		}
	}

	public int GetUnlockSummonLocationCost()
	{
		SERVANT_COMMNON_CONFIG servantCommonConfig = UEDataUtil.GetServantCommonConfig();
		if (servantCommonConfig != null && servantCommonConfig.summon_pos_unlock_price != null)
		{
			int summonLocationNum = SummonLocationNum;
			if (summonLocationNum >= 0 && summonLocationNum < servantCommonConfig.summon_pos_unlock_price.Length)
			{
				return servantCommonConfig.summon_pos_unlock_price[summonLocationNum];
			}
		}
		return -1;
	}

	public int GetUnlockSummonLocationRequireLevel(int slot)
	{
		SERVANT_COMMNON_CONFIG servantCommonConfig = UEDataUtil.GetServantCommonConfig();
		if (servantCommonConfig != null && servantCommonConfig.summon_pos_unlock_level != null && slot >= 0 && slot < servantCommonConfig.summon_pos_unlock_level.Length)
		{
			return servantCommonConfig.summon_pos_unlock_level[slot];
		}
		return -1;
	}

	public bool CanShowSlotRedPoint()
	{
		if (SummonLocationNum >= 5)
		{
			return false;
		}
		if (!UIUtility.CheckPlayerLevel(GetUnlockSummonLocationRequireLevel(SummonLocationNum), false))
		{
			return false;
		}
		if (GetActivedServantNum() <= SummonLocationNum)
		{
			return false;
		}
		if (UEGlobal.GetHostTreasure() != null && !UEGlobal.GetHostTreasure().CheckMoney(GetUnlockSummonLocationCost()))
		{
			return false;
		}
		return true;
	}

	public bool CanShowServantEquipRedPoint()
	{
		if (mArrSummonServant == null)
		{
			return false;
		}
		for (int i = 0; i < mArrSummonServant.Length; i++)
		{
			if (mArrSummonServant[i] != null && (mArrSummonServant[i].CanShowEquipUpgradeRedPoint() || mArrSummonServant[i].CanShowEquipInlayRedPoint()))
			{
				return true;
			}
		}
		return false;
	}

	public ServantItem GetNearServant(uint id, bool isNext)
	{
		ServantItem servantItem = null;
		int num = GetServantItemIndex(id);
		if (num == -1)
		{
			return null;
		}
		do
		{
			num = ((!isNext) ? (num - 1) : (num + 1));
			if (num < 0 || num >= LstServantItem.Count)
			{
				break;
			}
			servantItem = GetServantItem(LstServantItem[num].BaseConf.id);
		}
		while (servantItem == null);
		return servantItem;
	}

	private int GetServantItemIndex(uint id)
	{
		for (int i = 0; i < LstServantItem.Count; i++)
		{
			if (LstServantItem[i].BaseConf.id == id)
			{
				return i;
			}
		}
		return -1;
	}

	public void AutoSummonServant(SORT_TYPE sorttype)
	{
		if (GetActivedServantNum() <= 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_NO_ACTIVE"));
			return;
		}
		SortItemList(sorttype);
		List<ServantItem> activedServants = GetActivedServants();
		if (this == null || activedServants == null || activedServants.Count <= 0)
		{
			return;
		}
		ServantItem[] arrSummonedServant = ArrSummonedServant;
		if (SummonLocationNum <= 0 || arrSummonedServant == null || arrSummonedServant.Length <= 0)
		{
			return;
		}
		List<UEGSC2SSummonServant.SUMMON_INFO> list = new List<UEGSC2SSummonServant.SUMMON_INFO>();
		UEGSC2SSummonServant.SUMMON_INFO item = default(UEGSC2SSummonServant.SUMMON_INFO);
		for (int i = 0; i < SummonLocationNum; i++)
		{
			if (i < activedServants.Count && activedServants[i].BaseConf != null)
			{
				item.tid = activedServants[i].BaseConf.id;
				if (i >= arrSummonedServant.Length || arrSummonedServant[i] == null || arrSummonedServant[i].BaseConf == null || arrSummonedServant[i].BaseConf.id != item.tid)
				{
					item.location = (sbyte)i;
					list.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			UEC2SCmd.CmdSummonServant(list.ToArray());
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_SUMMON_NO_CHANGE"));
		}
	}

	public List<ServantEquipSelectInfo> GetHostServantEquip(bool isAll, ServantEquipMask mask = ServantEquipMask.INVALID)
	{
		List<ServantEquipSelectInfo> list = new List<ServantEquipSelectInfo>();
		List<ServantEquipSelectInfo> list2 = new List<ServantEquipSelectInfo>();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_MINION_PACK);
		if (hostPack == null)
		{
			return list;
		}
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null)
			{
				UEIvtrServantEquip uEIvtrServantEquip = item as UEIvtrServantEquip;
				if (uEIvtrServantEquip != null && (isAll || (uEIvtrServantEquip.EquipMask == (int)mask && !uEIvtrServantEquip.IsPiece)))
				{
					ServantEquipSelectInfo servantEquipSelectInfo = new ServantEquipSelectInfo();
					servantEquipSelectInfo.ServantEquip = uEIvtrServantEquip;
					servantEquipSelectInfo.count = hostPack.GetItemNumBySlot(i);
					servantEquipSelectInfo.isCheck = false;
					servantEquipSelectInfo.Index = i;
					list2.Add(servantEquipSelectInfo);
				}
			}
		}
		list2.Sort(SortServantEquipSelectInfoList);
		list.AddRange(list2);
		return list;
	}

	private int SortServantEquipSelectInfoList(ServantEquipSelectInfo i, ServantEquipSelectInfo j)
	{
		if (i.ServantEquip == null || j.ServantEquip == null)
		{
			return 0;
		}
		if (i.ServantEquip.Quality > j.ServantEquip.Quality)
		{
			return -1;
		}
		if (i.ServantEquip.Quality < j.ServantEquip.Quality)
		{
			return 1;
		}
		if (i.ServantEquip.GetPower() > j.ServantEquip.GetPower())
		{
			return -1;
		}
		if (i.ServantEquip.GetPower() < j.ServantEquip.GetPower())
		{
			return 1;
		}
		return 0;
	}
}
