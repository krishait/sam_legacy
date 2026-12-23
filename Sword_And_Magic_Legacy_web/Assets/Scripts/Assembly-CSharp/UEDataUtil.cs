using System.Collections.Generic;
using GNET.Common;

public class UEDataUtil
{
	public class IvtrCache
	{
		public const int MAX_SIZE = 10000;

		private Dictionary<uint, UEIvtrItem> itemDic;

		public IvtrCache()
		{
			itemDic = new Dictionary<uint, UEIvtrItem>();
		}

		public UEIvtrItem GetItemInfo(uint tid)
		{
			if (tid == 0)
			{
				return null;
			}
			UEIvtrItem value;
			if (itemDic.TryGetValue(tid, out value))
			{
				return value;
			}
			value = UEIvtrItem.CreateItem(tid, 0u, 1);
			if (value != null)
			{
				value.GetDetailDataFromLocal();
				if (itemDic.Count < 10000)
				{
					itemDic.Add(tid, value);
				}
			}
			return value;
		}
	}

	private const uint SPECIAL_ID_CONFIG_TID = 57u;

	private const uint SERVANT_COMMON_CONFIG_TID = 1122u;

	private const uint SERVANT_UPGRADE_CONFIG_TID = 1123u;

	private const uint VITAL_BUY_CONFIG_TID = 1465u;

	private const uint VITAL_MAX_CONFIG_TID = 1464u;

	private const uint MONEY_LOTTERY_CONFIG_TID = 1476u;

	private const uint DIAMOND_LOTTERY_CONFIG_TID = 1477u;

	private const uint JUSTICE_LOTTERY_CONFIG_TID = 5724u;

	private const uint HONOR_LOTTERY_CONFIG_TID = 5725u;

	private const uint MOUNT_LOTTERY_CONFIG_TID = 8618u;

	private const uint CASH_MOUNT_LOTTERY_CONFIG_TID = 8843u;

	private const uint CAMPA_LOTTERY_CONFIG_TID = 10563u;

	private const uint CAMPB_LOTTERY_CONFIG_TID = 10564u;

	private const uint MEDAL_BINDCASH_LOTTERY_CONFIG_TID = 15592u;

	private const uint MEDAL_CASH_LOTTERY_CONFIG_TID = 15593u;

	private const uint VIP_CONFIG_TID = 1478u;

	private const uint MIDAS_CONFIG_TID = 2343u;

	private const uint LEAGUE_CONFIG_TID = 1119u;

	private const uint PVP_LADDER_CONFIG_TID = 4293u;

	private const uint DUNGEON_TIMES_PRICE_CONFIG_TID = 2645u;

	private const uint PLAYER_LEVELEXP_CONFIG_TID = 385u;

	private const uint FATIGUE_CONFIG_TID = 5402u;

	private const uint LEAGUE_ACTIVITY_CONFIG_TID = 5493u;

	private const uint ARNEA3V3_CONFIG_TID = 5470u;

	public const uint OFFLINE_ARENA_DUNGEON_ID = 1447u;

	public const uint ENHANCE_LEVEL_LIMIT_CONFIG_ID = 447u;

	public const uint PROMOTION_AWARD_CONFIG_ID = 7228u;

	public const uint MARRY_CONFIG_ID = 8157u;

	public const uint REPUTATION_CONFIG_ID = 2584u;

	public const uint SERVER_PROGRESS_ID = 8578u;

	public const uint CAMP_BATTLE_ID = 8970u;

	public const uint BLOOD_ARENA_CONFIG_TID = 9672u;

	public const uint SERVANT_REFINE_CONFIG_TID = 9723u;

	public const uint WIPEOUT_WEEK_TASK_CONFIG_TID = 10229u;

	public const uint HOME_VISIT_CONFIG_TID = 10433u;

	public const uint HOME_COMFORT_CONFIG_TID = 10483u;

	public const uint TOWER_CONFIG_TID = 11042u;

	public const uint TOWER_CHALLENGE_CONFIG_TID = 12791u;

	public const uint RED_PACKET_CONFIG_TID = 12144u;

	public const uint CHAOSMAZE_CONFIG_TID = 14109u;

	public const uint APOCALYPSEMAZE_CONFIG_TID = 18282u;

	public const uint APOCALYPSEMAZE_EPOCH_CONFIG_TID = 18281u;

	public const uint LATTICE_GENERAL_CONFIG_TID = 14110u;

	public const uint LATTICE_COLOR_CONFIG_TID = 14111u;

	public const uint MERGE_EQUIP_CONFIG = 15180u;

	private static SPECIAL_ID_CONFIG mSpecialIDConf;

	private static CHARACTER_CLASS_CONFIG[] mArrayCharClassConf = new CHARACTER_CLASS_CONFIG[7];

	private static ENEMY_FACTION_CONFIG mEnemyFactionConf;

	private static SERVANT_COMMNON_CONFIG mServantCommonConf;

	private static SERVANT_LEVELEXP_CONFIG mServantLevelExpConf;

	private static VITAL_BUY_CONFIG mVitalBuyConf;

	private static LEVEL_VITAL_MAX_CONFIG mVitalMaxConf;

	private static LOTTERY_CONFIG mMoneyLotteryConf;

	private static LOTTERY_CONFIG mDiamondLotteryConf;

	private static LOTTERY_CONFIG mJusticeLotteryConf;

	private static LOTTERY_CONFIG mHonorLotteryConf;

	private static LOTTERY_CONFIG mMountLotteryConf;

	private static LOTTERY_CONFIG mCashMountLotteryConf;

	private static LOTTERY_CONFIG mCampALotteryConf;

	private static LOTTERY_CONFIG mCampBLotteryConf;

	private static LOTTERY_CONFIG mMedalBindCashLotteryConf;

	private static LOTTERY_CONFIG mMedalCashLotteryConf;

	private static LEAGUE_CONFIG mLeagueConf;

	private static PVPLADDER_CONFIG mPVPLadderConf;

	private static DUNGEON_TIMES_PRICE_CONFIG mDungeonTimesPriceConf;

	private static PLAYER_LEVELEXP_CONFIG mPlayerLevelExpConfig;

	private static FATIGUE_CONFIG mFatigueConfig;

	private static LEAGUE_ACTIVITY_CONFIG mLeagueActivityConfig;

	private static ARENA_CONFIG mArenaConfig;

	private static BLOOD_ARENA_CONFIG mBloodArenaConfig;

	private static ENHANCE_LEVEL_LIMIT_CONFIG mEnhanceLevelConfig;

	private static PROMOTION_AWARD_CONFIG mPromotionAwardConfig;

	private static MARRIED_CONFIG mMarryConfig;

	private static REPUTATION_CONFIG mReputationConfig;

	private static ServerProgressConfig mSerProgressConfig;

	private static CampBattleConfig mCampBattleConfig;

	private static CHAOSMAZE_CONFIG mChaosMazeConfig;

	private static MERGE_EQUIP_CONFIG mMergeEquipConfig;

	private static APOCALYPSE_MAZE_CONFIG mApocalypseMazeConfig;

	private static APOCALYPSE_EPOCH_CONFIG mApocalypseMazeEpochConfig;

	private static SERVANT_REFINE_CONFIG mServantRefineConfig;

	private static WIPEOUT_WEEK_TASK_CONFIG mWipeoutWeekTaskConfig;

	private static IvtrCache cache = new IvtrCache();

	private static List<FlowerInfo> msFlowerInfos;

	private static HOME_VISIT_CONFIG mHomeVisitConfig;

	private static HOME_COMFORT_CONFIG mHomeComfortConfig;

	private static TOWER_CONFIG mTowerConfig;

	private static TOWER_CONFIG mTowerChallengeConfig;

	private static RED_PACKET_CONFIG mRedPacketConfig;

	private static LATTICE_GENERAL_CONFIG mLatticeGeneralConfig;

	private static LATTICE_COLOR_CONFIG mLatticeColorConfig;

	public static PVPLADDER_CONFIG GetPVPLadderConfig()
	{
		if (mPVPLadderConf == null)
		{
			DATA_TYPE dt;
			mPVPLadderConf = UEGlobal.GetDataMan().GetData(4293u, ID_SPACE.ID_SPACE_CONFIG, out dt) as PVPLADDER_CONFIG;
		}
		return mPVPLadderConf;
	}

	public static LEAGUE_CONFIG GetLeagueConfig()
	{
		if (mLeagueConf == null)
		{
			DATA_TYPE dt;
			mLeagueConf = UEGlobal.GetDataMan().GetData(1119u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LEAGUE_CONFIG;
		}
		return mLeagueConf;
	}

	public static SPECIAL_ID_CONFIG GetSpecialIDConfig()
	{
		if (mSpecialIDConf == null)
		{
			DATA_TYPE dt;
			mSpecialIDConf = UEGlobal.GetDataMan().GetData(57u, ID_SPACE.ID_SPACE_CONFIG, out dt) as SPECIAL_ID_CONFIG;
		}
		return mSpecialIDConf;
	}

	public static CHARACTER_CLASS_CONFIG GetCharacterClassConfig(int prof)
	{
		if (prof <= 0 || prof >= 7)
		{
			return null;
		}
		if (mArrayCharClassConf[prof] == null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				DATA_TYPE dt;
				mArrayCharClassConf[prof] = UEGlobal.GetDataMan().GetData(specialIDConfig.character_class_conf_id[prof], ID_SPACE.ID_SPACE_CONFIG, out dt) as CHARACTER_CLASS_CONFIG;
			}
		}
		return mArrayCharClassConf[prof];
	}

	public static ENEMY_FACTION_CONFIG GetEnemyFactionConfig()
	{
		if (mEnemyFactionConf == null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				DATA_TYPE dt;
				mEnemyFactionConf = UEGlobal.GetDataMan().GetData(specialIDConfig.enemy_faction_conf_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as ENEMY_FACTION_CONFIG;
			}
		}
		return mEnemyFactionConf;
	}

	public static SERVANT_COMMNON_CONFIG GetServantCommonConfig()
	{
		if (mServantCommonConf == null)
		{
			DATA_TYPE dt;
			mServantCommonConf = UEGlobal.GetDataMan().GetData(1122u, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_COMMNON_CONFIG;
		}
		return mServantCommonConf;
	}

	public static SERVANT_LEVELEXP_CONFIG GetServantLevelExpConfig()
	{
		if (mServantLevelExpConf == null)
		{
			DATA_TYPE dt;
			mServantLevelExpConf = UEGlobal.GetDataMan().GetData(1123u, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_LEVELEXP_CONFIG;
		}
		return mServantLevelExpConf;
	}

	public static VITAL_BUY_CONFIG GetVitalBuyConfig()
	{
		if (mVitalBuyConf == null)
		{
			DATA_TYPE dt;
			mVitalBuyConf = UEGlobal.GetDataMan().GetData(1465u, ID_SPACE.ID_SPACE_CONFIG, out dt) as VITAL_BUY_CONFIG;
		}
		return mVitalBuyConf;
	}

	public static LEVEL_VITAL_MAX_CONFIG GetVitalMaxConfig()
	{
		if (mVitalMaxConf == null)
		{
			DATA_TYPE dt;
			mVitalMaxConf = UEGlobal.GetDataMan().GetData(1464u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LEVEL_VITAL_MAX_CONFIG;
		}
		return mVitalMaxConf;
	}

	public static LOTTERY_CONFIG GetMedalBindCashLotteryConfig()
	{
		if (mMedalBindCashLotteryConf == null)
		{
			DATA_TYPE dt;
			mMedalBindCashLotteryConf = UEGlobal.GetDataMan().GetData(15592u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mMedalBindCashLotteryConf;
	}

	public static LOTTERY_CONFIG GetMedalCashLotteryConfig()
	{
		if (mMedalCashLotteryConf == null)
		{
			DATA_TYPE dt;
			mMedalCashLotteryConf = UEGlobal.GetDataMan().GetData(15593u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mMedalCashLotteryConf;
	}

	public static LOTTERY_CONFIG GetMoneyLotteryConfig()
	{
		if (mMoneyLotteryConf == null)
		{
			DATA_TYPE dt;
			mMoneyLotteryConf = UEGlobal.GetDataMan().GetData(1476u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mMoneyLotteryConf;
	}

	public static LOTTERY_CONFIG GetDiamondLotteryConfig()
	{
		if (mDiamondLotteryConf == null)
		{
			DATA_TYPE dt;
			mDiamondLotteryConf = UEGlobal.GetDataMan().GetData(1477u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mDiamondLotteryConf;
	}

	public static LOTTERY_CONFIG GetJusticeLotteryConfig()
	{
		if (mJusticeLotteryConf == null)
		{
			DATA_TYPE dt;
			mJusticeLotteryConf = UEGlobal.GetDataMan().GetData(5724u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mJusticeLotteryConf;
	}

	public static LOTTERY_CONFIG GetHonorLotteryConfig()
	{
		if (mHonorLotteryConf == null)
		{
			DATA_TYPE dt;
			mHonorLotteryConf = UEGlobal.GetDataMan().GetData(5725u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mHonorLotteryConf;
	}

	public static LOTTERY_CONFIG GetMountLotteryConfig()
	{
		if (mMountLotteryConf == null)
		{
			DATA_TYPE dt;
			mMountLotteryConf = UEGlobal.GetDataMan().GetData(8618u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mMountLotteryConf;
	}

	public static LOTTERY_CONFIG GetCashMountLotteryConfig()
	{
		if (mCashMountLotteryConf == null)
		{
			DATA_TYPE dt;
			mCashMountLotteryConf = UEGlobal.GetDataMan().GetData(8843u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mCashMountLotteryConf;
	}

	public static LOTTERY_CONFIG GetCampALotteryConfig()
	{
		if (mCampALotteryConf == null)
		{
			DATA_TYPE dt;
			mCampALotteryConf = UEGlobal.GetDataMan().GetData(10563u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mCampALotteryConf;
	}

	public static LOTTERY_CONFIG GetCampBLotteryConfig()
	{
		if (mCampBLotteryConf == null)
		{
			DATA_TYPE dt;
			mCampBLotteryConf = UEGlobal.GetDataMan().GetData(10564u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LOTTERY_CONFIG;
		}
		return mCampBLotteryConf;
	}

	public static EQUIPMENT_ESSENCE GetEquipEssence(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		EQUIPMENT_ESSENCE eQUIPMENT_ESSENCE = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as EQUIPMENT_ESSENCE;
		if (eQUIPMENT_ESSENCE != null && dt == DATA_TYPE.DT_EQUIPMENT_ESSENCE)
		{
			return eQUIPMENT_ESSENCE;
		}
		return null;
	}

	public static GEM_ESSENCE GetGemEssence(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		GEM_ESSENCE gEM_ESSENCE = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as GEM_ESSENCE;
		if (gEM_ESSENCE != null && dt == DATA_TYPE.DT_GEM_ESSENCE)
		{
			return gEM_ESSENCE;
		}
		return null;
	}

	public static EQUIPSOUL_ESSENCE GetEquipSoulEssence(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		EQUIPSOUL_ESSENCE eQUIPSOUL_ESSENCE = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as EQUIPSOUL_ESSENCE;
		if (eQUIPSOUL_ESSENCE != null && dt == DATA_TYPE.DT_EQUIPSOUL_ESSENCE)
		{
			return eQUIPSOUL_ESSENCE;
		}
		return null;
	}

	public static MOUNT_EQUIP_ESSENCE GetMountEquipEssence(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MOUNT_EQUIP_ESSENCE mOUNT_EQUIP_ESSENCE = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MOUNT_EQUIP_ESSENCE;
		if (mOUNT_EQUIP_ESSENCE != null && dt == DATA_TYPE.DT_MOUNT_EQUIP_ESSENCE)
		{
			return mOUNT_EQUIP_ESSENCE;
		}
		return null;
	}

	public static MOUNT_EQUIP_UPGRADE_CONFIG GetMountEquipUpgradeTable(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MOUNT_EQUIP_UPGRADE_CONFIG mOUNT_EQUIP_UPGRADE_CONFIG = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_EQUIP_UPGRADE_CONFIG;
		if (mOUNT_EQUIP_UPGRADE_CONFIG != null && dt == DATA_TYPE.DT_MOUNT_EQUIP_UPGRADE_CONFIG)
		{
			return mOUNT_EQUIP_UPGRADE_CONFIG;
		}
		return null;
	}

	public static PATH_MOVE_CONFIG GetPathMoveConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		PATH_MOVE_CONFIG pATH_MOVE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as PATH_MOVE_CONFIG;
		if (pATH_MOVE_CONFIG != null && dt == DATA_TYPE.DT_PATH_MOVE_CONFIG)
		{
			return pATH_MOVE_CONFIG;
		}
		return null;
	}

	public static MOUNT_CONFIG GetMountConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MOUNT_CONFIG mOUNT_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_CONFIG;
		if (mOUNT_CONFIG != null && dt == DATA_TYPE.DT_MOUNT_CONFIG)
		{
			return mOUNT_CONFIG;
		}
		return null;
	}

	public static MOUNT_STAGE_CONFIG GetMountStageConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MOUNT_STAGE_CONFIG mOUNT_STAGE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_STAGE_CONFIG;
		if (mOUNT_STAGE_CONFIG != null && dt == DATA_TYPE.DT_MOUNT_STAGE_CONFIG)
		{
			return mOUNT_STAGE_CONFIG;
		}
		return null;
	}

	public static MOUNT_STAR_CONFIG GetMountStarConfig(int tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MOUNT_STAR_CONFIG mOUNT_STAR_CONFIG = UEGlobal.GetDataMan().GetData((uint)tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MOUNT_STAR_CONFIG;
		if (mOUNT_STAR_CONFIG != null && dt == DATA_TYPE.DT_MOUNT_STAR_CONFIG)
		{
			return mOUNT_STAR_CONFIG;
		}
		return null;
	}

	public static MIDAS_CONFIG GetMidasConfig()
	{
		DATA_TYPE dt;
		MIDAS_CONFIG mIDAS_CONFIG = UEGlobal.GetDataMan().GetData(2343u, ID_SPACE.ID_SPACE_CONFIG, out dt) as MIDAS_CONFIG;
		if (mIDAS_CONFIG != null && dt == DATA_TYPE.DT_MIDAS_CONFIG)
		{
			return mIDAS_CONFIG;
		}
		return null;
	}

	public static VIP_CONFIG GetVipConfig()
	{
		DATA_TYPE dt;
		VIP_CONFIG vIP_CONFIG = UEGlobal.GetDataMan().GetData(1478u, ID_SPACE.ID_SPACE_CONFIG, out dt) as VIP_CONFIG;
		if (vIP_CONFIG != null && dt == DATA_TYPE.DT_VIP_CONFIG)
		{
			return vIP_CONFIG;
		}
		return null;
	}

	public static DYNAMIC_INSTANCE_CONFIG GetDungeonConfig(uint templId)
	{
		DATA_TYPE dt;
		DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = UEGlobal.GetDataMan().GetData(templId, ID_SPACE.ID_SPACE_CONFIG, out dt) as DYNAMIC_INSTANCE_CONFIG;
		if (dYNAMIC_INSTANCE_CONFIG != null && dt == DATA_TYPE.DT_DYNAMIC_INSTANCE_CONFIG)
		{
			return dYNAMIC_INSTANCE_CONFIG;
		}
		return null;
	}

	public static COPY_WIPEOUT_CONFIG GetDungeonWipeoutConfig(uint templId)
	{
		DATA_TYPE dt;
		COPY_WIPEOUT_CONFIG cOPY_WIPEOUT_CONFIG = UEGlobal.GetDataMan().GetData(templId, ID_SPACE.ID_SPACE_CONFIG, out dt) as COPY_WIPEOUT_CONFIG;
		if (cOPY_WIPEOUT_CONFIG != null && dt == DATA_TYPE.DT_COPY_WIPEOUT_CONFIG)
		{
			return cOPY_WIPEOUT_CONFIG;
		}
		return null;
	}

	public static PLAYER_LEVELEXP_CONFIG GetPlayerLevelExpConfig()
	{
		if (mPlayerLevelExpConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mPlayerLevelExpConfig = UEGlobal.GetDataMan().GetData(385u, ID_SPACE.ID_SPACE_CONFIG, out dt) as PLAYER_LEVELEXP_CONFIG;
		}
		return mPlayerLevelExpConfig;
	}

	public static WING_CONFIG GetWingConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		WING_CONFIG wING_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as WING_CONFIG;
		if (wING_CONFIG != null && dt == DATA_TYPE.DT_WING_CONFIG)
		{
			return wING_CONFIG;
		}
		return null;
	}

	public static WING_QUENCHING_CONFIG GetWingQuenchingConfig(uint WingId)
	{
		if (WingId == 0)
		{
			return null;
		}
		WING_CONFIG wingConfig = GetWingConfig(WingId);
		if (wingConfig == null)
		{
			return null;
		}
		DATA_TYPE dt;
		WING_QUENCHING_CONFIG wING_QUENCHING_CONFIG = UEGlobal.GetDataMan().GetData(wingConfig.quenching_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as WING_QUENCHING_CONFIG;
		if (wING_QUENCHING_CONFIG != null && dt == DATA_TYPE.DT_WING_QUENCHING_CONFIG)
		{
			return wING_QUENCHING_CONFIG;
		}
		return null;
	}

	public static WING_UPGRADE_CONFIG GetWingUpgradeConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		WING_UPGRADE_CONFIG wING_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as WING_UPGRADE_CONFIG;
		if (wING_UPGRADE_CONFIG != null && dt == DATA_TYPE.DT_WING_UPGRADE_CONFIG)
		{
			return wING_UPGRADE_CONFIG;
		}
		return null;
	}

	public static FATIGUE_CONFIG GetFatigueConfig()
	{
		if (mFatigueConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mFatigueConfig = UEGlobal.GetDataMan().GetData(5402u, ID_SPACE.ID_SPACE_CONFIG, out dt) as FATIGUE_CONFIG;
		}
		return mFatigueConfig;
	}

	public static LEAGUE_ACTIVITY_CONFIG GetLeagueActivityConfig()
	{
		if (mLeagueActivityConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mLeagueActivityConfig = UEGlobal.GetDataMan().GetData(5493u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LEAGUE_ACTIVITY_CONFIG;
		}
		return mLeagueActivityConfig;
	}

	public static ARENA_CONFIG GetArenaConfig()
	{
		if (mArenaConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mArenaConfig = UEGlobal.GetDataMan().GetData(5470u, ID_SPACE.ID_SPACE_CONFIG, out dt) as ARENA_CONFIG;
		}
		return mArenaConfig;
	}

	public static BLOOD_ARENA_CONFIG GetBloodArenaConfig()
	{
		if (mBloodArenaConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mBloodArenaConfig = UEGlobal.GetDataMan().GetData(9672u, ID_SPACE.ID_SPACE_CONFIG, out dt) as BLOOD_ARENA_CONFIG;
		}
		return mBloodArenaConfig;
	}

	public static ENHANCE_LEVEL_LIMIT_CONFIG GetEnhanceLevelConfig()
	{
		if (mEnhanceLevelConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mEnhanceLevelConfig = UEGlobal.GetDataMan().GetData(447u, ID_SPACE.ID_SPACE_CONFIG, out dt) as ENHANCE_LEVEL_LIMIT_CONFIG;
		}
		return mEnhanceLevelConfig;
	}

	public static PROMOTION_AWARD_CONFIG GetPromotionAwardConfig()
	{
		if (mPromotionAwardConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mPromotionAwardConfig = UEGlobal.GetDataMan().GetData(7228u, ID_SPACE.ID_SPACE_CONFIG, out dt) as PROMOTION_AWARD_CONFIG;
		}
		return mPromotionAwardConfig;
	}

	public static MARRIED_CONFIG GetMarryConfig()
	{
		if (mMarryConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mMarryConfig = UEGlobal.GetDataMan().GetData(8157u, ID_SPACE.ID_SPACE_CONFIG, out dt) as MARRIED_CONFIG;
		}
		return mMarryConfig;
	}

	public static REPUTATION_CONFIG GetReputationConfig()
	{
		if (mReputationConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mReputationConfig = UEGlobal.GetDataMan().GetData(2584u, ID_SPACE.ID_SPACE_CONFIG, out dt) as REPUTATION_CONFIG;
		}
		return mReputationConfig;
	}

	public static ServerProgressConfig GetServerProgressConfig()
	{
		if (mSerProgressConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mSerProgressConfig = UEGlobal.GetDataMan().GetData(8578u, ID_SPACE.ID_SPACE_CONFIG, out dt) as ServerProgressConfig;
		}
		return mSerProgressConfig;
	}

	public static CampBattleConfig GetCampBattleConfig()
	{
		if (mCampBattleConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mCampBattleConfig = UEGlobal.GetDataMan().GetData(8970u, ID_SPACE.ID_SPACE_CONFIG, out dt) as CampBattleConfig;
		}
		return mCampBattleConfig;
	}

	public static SERVANT_REFINE_CONFIG GetServantRefineConfig()
	{
		if (mServantRefineConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mServantRefineConfig = UEGlobal.GetDataMan().GetData(9723u, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_REFINE_CONFIG;
		}
		return mServantRefineConfig;
	}

	public static WIPEOUT_WEEK_TASK_CONFIG GetWipeoutWeekTaskConfig()
	{
		if (mWipeoutWeekTaskConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mWipeoutWeekTaskConfig = UEGlobal.GetDataMan().GetData(10229u, ID_SPACE.ID_SPACE_CONFIG, out dt) as WIPEOUT_WEEK_TASK_CONFIG;
		}
		return mWipeoutWeekTaskConfig;
	}

	public static APOCALYPSE_MAZE_CONFIG GetApocalypseMazeConfig()
	{
		if (mApocalypseMazeConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mApocalypseMazeConfig = UEGlobal.GetDataMan().GetData(18282u, ID_SPACE.ID_SPACE_CONFIG, out dt) as APOCALYPSE_MAZE_CONFIG;
		}
		return mApocalypseMazeConfig;
	}

	public static APOCALYPSE_MYSTIC_CONFIG GetApocalypseMysticConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		APOCALYPSE_MYSTIC_CONFIG aPOCALYPSE_MYSTIC_CONFIG = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as APOCALYPSE_MYSTIC_CONFIG;
		if (aPOCALYPSE_MYSTIC_CONFIG != null && dt == DATA_TYPE.DT_APOCALYPSE_MYSTIC_CONFIG)
		{
			return aPOCALYPSE_MYSTIC_CONFIG;
		}
		return null;
	}

	public static APOCALYPSE_EPOCH_CONFIG GetApocalypseEpochConfig()
	{
		if (mApocalypseMazeEpochConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mApocalypseMazeEpochConfig = UEGlobal.GetDataMan().GetData(18281u, ID_SPACE.ID_SPACE_CONFIG, out dt) as APOCALYPSE_EPOCH_CONFIG;
		}
		return mApocalypseMazeEpochConfig;
	}

	public static APOCALYPSE_MONSTER_CONFIG GetApocalypseMonstConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		APOCALYPSE_MONSTER_CONFIG aPOCALYPSE_MONSTER_CONFIG = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as APOCALYPSE_MONSTER_CONFIG;
		if (aPOCALYPSE_MONSTER_CONFIG != null && dt == DATA_TYPE.DT_APOCALYPSE_MONSTER_CONFIG)
		{
			return aPOCALYPSE_MONSTER_CONFIG;
		}
		return null;
	}

	public static UEIvtrItem GetIvrtInfo(uint tid)
	{
		return cache.GetItemInfo(tid);
	}

	public static string GetDropSound(uint tid)
	{
		return null;
	}

	public static string GetPickSound(uint tid)
	{
		return null;
	}

	public static string GetDropModel(uint tid)
	{
		UEIvtrItem ivrtInfo = GetIvrtInfo(tid);
		return (ivrtInfo == null) ? string.Empty : ivrtInfo.GetDropModel();
	}

	public static string GetFileIcon(uint tid)
	{
		UEIvtrItem ivrtInfo = GetIvrtInfo(tid);
		return (ivrtInfo == null) ? string.Empty : ivrtInfo.GetIconName();
	}

	public static int GetItemQuality(uint tid)
	{
		UEIvtrItem ivrtInfo = GetIvrtInfo(tid);
		return (ivrtInfo != null) ? ivrtInfo.Quality : 0;
	}

	public static uint GetProcType(uint tid)
	{
		UEIvtrItem ivrtInfo = GetIvrtInfo(tid);
		return (ivrtInfo != null) ? ivrtInfo.ProcType : 0u;
	}

	public static string GetItemName(uint tid)
	{
		UEIvtrItem ivrtInfo = GetIvrtInfo(tid);
		return (ivrtInfo == null) ? string.Empty : ivrtInfo.Name;
	}

	public static void MarshalString(string str, ref OctetsStreamLE os, bool marshalSize = true)
	{
		if (str == null)
		{
			str = string.Empty;
		}
		byte[] buffer = Octets.wrap(str, "UNICODE").buffer;
		if (marshalSize)
		{
			os.marshal(buffer.Length);
		}
		for (int i = 0; i < buffer.Length; i++)
		{
			os.push_back(buffer[i]);
		}
	}

	public static void MarshalStringUTF8(string str, ref OctetsStreamLE os, bool marshalSize = true)
	{
		if (str == null)
		{
			str = string.Empty;
		}
		byte[] buffer = Octets.wrap(str, "UTF8").buffer;
		if (marshalSize)
		{
			os.marshal(buffer.Length);
		}
		for (int i = 0; i < buffer.Length; i++)
		{
			os.push_back(buffer[i]);
		}
	}

	public static OctetsStreamLE MarshalString(string str, bool marshalSize = true)
	{
		OctetsStreamLE os = new OctetsStreamLE();
		MarshalString(str, ref os, false);
		return os;
	}

	public static string UnmarshalString(Octets os)
	{
		return os.getString("UNICODE");
	}

	public static string UnmarshalStringByUTF8(Octets os)
	{
		return os.getString("UTF-8");
	}

	public static OctetsStreamLE ConvertOctetsToLE(Octets os)
	{
		if (os != null)
		{
			OctetsStreamLE octetsStreamLE = new OctetsStreamLE();
			octetsStreamLE.replace(os.getBytes());
			return octetsStreamLE;
		}
		return null;
	}

	public static int GetEquipLvByPlayerLv(int playerLv)
	{
		int num = 20;
		int num2 = playerLv / num * num;
		if (num2 == 0)
		{
			num2 = 1;
		}
		return num2;
	}

	public static List<FlowerInfo> GetFlowerInfos()
	{
		if (msFlowerInfos == null)
		{
			msFlowerInfos = new List<FlowerInfo>();
			for (int i = 0; i < GetSpecialIDConfig().send_flowers.Length; i++)
			{
				FlowerInfo flowerInfo = new FlowerInfo();
				flowerInfo.flowerNum = GetSpecialIDConfig().send_flowers[i];
				msFlowerInfos.Add(flowerInfo);
			}
		}
		return msFlowerInfos;
	}

	public static HOME_VISIT_CONFIG GetHomeVistConfig()
	{
		if (mHomeVisitConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mHomeVisitConfig = UEGlobal.GetDataMan().GetData(10433u, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_VISIT_CONFIG;
		}
		return mHomeVisitConfig;
	}

	public static FURNITURE_SUITE_CONFIG GetHomeFurnitureSuitConfig(uint suitTid)
	{
		FURNITURE_SUITE_CONFIG result = null;
		if (UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			result = UEGlobal.GetDataMan().GetData(suitTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_SUITE_CONFIG;
		}
		return result;
	}

	public static HOME_COMFORT_CONFIG GetHomeComfortConfig()
	{
		if (mHomeComfortConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mHomeComfortConfig = UEGlobal.GetDataMan().GetData(10483u, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_COMFORT_CONFIG;
		}
		return mHomeComfortConfig;
	}

	public static FURNITURE_UPGRADE_CONFIG GetHomeFurnitureUpGradeConfig(uint upgradeTid)
	{
		FURNITURE_UPGRADE_CONFIG result = null;
		if (UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			result = UEGlobal.GetDataMan().GetData(upgradeTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_UPGRADE_CONFIG;
		}
		return result;
	}

	public static TOWER_CONFIG GetTowerConfig()
	{
		if (mTowerConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mTowerConfig = UEGlobal.GetDataMan().GetData(11042u, ID_SPACE.ID_SPACE_CONFIG, out dt) as TOWER_CONFIG;
		}
		return mTowerConfig;
	}

	public static TOWER_CONFIG GetTowerChallengeConfig()
	{
		if (mTowerChallengeConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mTowerChallengeConfig = UEGlobal.GetDataMan().GetData(12791u, ID_SPACE.ID_SPACE_CONFIG, out dt) as TOWER_CONFIG;
		}
		return mTowerChallengeConfig;
	}

	public static RED_PACKET_CONFIG GetRedPacketConfig()
	{
		if (mRedPacketConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mRedPacketConfig = UEGlobal.GetDataMan().GetData(12144u, ID_SPACE.ID_SPACE_CONFIG, out dt) as RED_PACKET_CONFIG;
		}
		return mRedPacketConfig;
	}

	public static LATTICE_GENERAL_CONFIG GetLatticeGeneralConfig()
	{
		if (mLatticeGeneralConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mLatticeGeneralConfig = UEGlobal.GetDataMan().GetData(14110u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LATTICE_GENERAL_CONFIG;
		}
		return mLatticeGeneralConfig;
	}

	public static LATTICE_COLOR_CONFIG GetLatticeColorConfig()
	{
		if (mLatticeColorConfig == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			mLatticeColorConfig = UEGlobal.GetDataMan().GetData(14111u, ID_SPACE.ID_SPACE_CONFIG, out dt) as LATTICE_COLOR_CONFIG;
		}
		return mLatticeColorConfig;
	}

	public static PROPERTY_ADDON GetPropertyConfigByAddOnID(uint AddOnID)
	{
		ADDON_PACKAGE_CONFIG aDDON_PACKAGE_CONFIG = null;
		PROPERTY_ADDON result = null;
		if (UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			aDDON_PACKAGE_CONFIG = UEGlobal.GetDataMan().GetData(AddOnID, ID_SPACE.ID_SPACE_CONFIG, out dt) as ADDON_PACKAGE_CONFIG;
		}
		if (aDDON_PACKAGE_CONFIG != null)
		{
			int tid = aDDON_PACKAGE_CONFIG.id_addon_prop[0];
			DATA_TYPE dt2;
			result = UEGlobal.GetDataMan().GetData((uint)tid, ID_SPACE.ID_SPACE_ADDON, out dt2) as PROPERTY_ADDON;
		}
		return result;
	}

	public static PROPERTY_ADDON GetPropertyConfigByPropID(uint propID)
	{
		PROPERTY_ADDON result = null;
		if (UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			result = UEGlobal.GetDataMan().GetData(propID, ID_SPACE.ID_SPACE_ADDON, out dt) as PROPERTY_ADDON;
		}
		return result;
	}

	public static CHAOSMAZE_CONFIG GetChaosMazeConfig()
	{
		if (mChaosMazeConfig == null)
		{
			DATA_TYPE dt;
			mChaosMazeConfig = UEGlobal.GetDataMan().GetData(14109u, ID_SPACE.ID_SPACE_CONFIG, out dt) as CHAOSMAZE_CONFIG;
		}
		return mChaosMazeConfig;
	}

	public static MERGE_EQUIP_CONFIG GetMergeEquipConfig()
	{
		if (mMergeEquipConfig == null)
		{
			DATA_TYPE dt;
			mMergeEquipConfig = UEGlobal.GetDataMan().GetData(15180u, ID_SPACE.ID_SPACE_CONFIG, out dt) as MERGE_EQUIP_CONFIG;
		}
		return mMergeEquipConfig;
	}

	public static MILITARY_MEDAL_ESSENCE GetMilitaryMedalEssence(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MILITARY_MEDAL_ESSENCE mILITARY_MEDAL_ESSENCE = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MILITARY_MEDAL_ESSENCE;
		if (mILITARY_MEDAL_ESSENCE != null && dt == DATA_TYPE.DT_MILITARY_MEDAL_ESSENCE)
		{
			return mILITARY_MEDAL_ESSENCE;
		}
		return null;
	}

	public static MILITARY_TITLE_CONFIG GetMilitaryTitleConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MILITARY_TITLE_CONFIG;
		if (mILITARY_TITLE_CONFIG != null && dt == DATA_TYPE.DT_MILITARY_TITLE_CONFIG)
		{
			return mILITARY_TITLE_CONFIG;
		}
		return null;
	}

	public static MILITARY_MEDAL_UPGRADE_CONFIG GetMilitaryUpgradeConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MILITARY_MEDAL_UPGRADE_CONFIG mILITARY_MEDAL_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MILITARY_MEDAL_UPGRADE_CONFIG;
		if (mILITARY_MEDAL_UPGRADE_CONFIG != null && dt == DATA_TYPE.DT_MILITARY_MEDAL_UPGRADE_CONFIG)
		{
			return mILITARY_MEDAL_UPGRADE_CONFIG;
		}
		return null;
	}

	public static MILITARY_MEDAL_DECOMPOSE_CONFIG GetMilitaryDecomposeConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		MILITARY_MEDAL_DECOMPOSE_CONFIG mILITARY_MEDAL_DECOMPOSE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MILITARY_MEDAL_DECOMPOSE_CONFIG;
		if (mILITARY_MEDAL_DECOMPOSE_CONFIG != null && dt == DATA_TYPE.DT_MILITARY_MEDAL_DECOMPOSE_CONFIG)
		{
			return mILITARY_MEDAL_DECOMPOSE_CONFIG;
		}
		return null;
	}

	public static ADDON_STORAGE_CONFIG GetAddonStorageConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		ADDON_STORAGE_CONFIG aDDON_STORAGE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as ADDON_STORAGE_CONFIG;
		if (aDDON_STORAGE_CONFIG != null && dt == DATA_TYPE.DT_ADDON_STORAGE_CONFIG)
		{
			return aDDON_STORAGE_CONFIG;
		}
		return null;
	}

	public static TASKDICE_ESSENCE GetQuickUseItemConfig(uint tid)
	{
		if (tid != 0)
		{
			DATA_TYPE dt;
			TASKDICE_ESSENCE tASKDICE_ESSENCE = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as TASKDICE_ESSENCE;
			if (tASKDICE_ESSENCE != null && dt == DATA_TYPE.DT_TASKDICE_ESSENCE)
			{
				return tASKDICE_ESSENCE;
			}
		}
		return null;
	}

	public static SERVANT_EQUIP_ESSENCE GetServantEquipEssence(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		SERVANT_EQUIP_ESSENCE sERVANT_EQUIP_ESSENCE = UEGlobal.GetGame().DataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as SERVANT_EQUIP_ESSENCE;
		if (sERVANT_EQUIP_ESSENCE != null && dt == DATA_TYPE.DT_SERVANT_EQUIP_ESSENCE)
		{
			return sERVANT_EQUIP_ESSENCE;
		}
		return null;
	}

	public static SERVANT_EQUIP_UPGRADE_CONFIG GetServantEquipUpgradeConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		SERVANT_EQUIP_UPGRADE_CONFIG sERVANT_EQUIP_UPGRADE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_EQUIP_UPGRADE_CONFIG;
		if (sERVANT_EQUIP_UPGRADE_CONFIG != null && dt == DATA_TYPE.DT_SERVANT_EQUIP_UPGRADE_CONFIG)
		{
			return sERVANT_EQUIP_UPGRADE_CONFIG;
		}
		return null;
	}

	public static SERVANT_EQUIP_UPGRADE_BLESS_CONFIG GetServantEquipUpgradeBlessConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		SERVANT_EQUIP_UPGRADE_BLESS_CONFIG sERVANT_EQUIP_UPGRADE_BLESS_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_EQUIP_UPGRADE_BLESS_CONFIG;
		if (sERVANT_EQUIP_UPGRADE_BLESS_CONFIG != null && dt == DATA_TYPE.DT_SERVANT_EQUIP_UPGRADE_BLESS_CONFIG)
		{
			return sERVANT_EQUIP_UPGRADE_BLESS_CONFIG;
		}
		return null;
	}

	public static SERVANT_EQUIP_SUIT_CONFIG GetServantEquipSuitConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		SERVANT_EQUIP_SUIT_CONFIG sERVANT_EQUIP_SUIT_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_EQUIP_SUIT_CONFIG;
		if (sERVANT_EQUIP_SUIT_CONFIG != null && dt == DATA_TYPE.DT_SERVANT_EQUIP_SUIT_CONFIG)
		{
			return sERVANT_EQUIP_SUIT_CONFIG;
		}
		return null;
	}

	public static SERVANT_EQUIP_DECOMPOSE_CONFIG GetServantEquipDecomposeConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		SERVANT_EQUIP_DECOMPOSE_CONFIG sERVANT_EQUIP_DECOMPOSE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_EQUIP_DECOMPOSE_CONFIG;
		if (sERVANT_EQUIP_DECOMPOSE_CONFIG != null && dt == DATA_TYPE.DT_SERVANT_EQUIP_DECOMPOSE_CONFIG)
		{
			return sERVANT_EQUIP_DECOMPOSE_CONFIG;
		}
		return null;
	}

	public static COMMON_CULTIVATE_STORAGE_OPEN_CONFIG GetCommonCultivateStorageOpenConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		COMMON_CULTIVATE_STORAGE_OPEN_CONFIG cOMMON_CULTIVATE_STORAGE_OPEN_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as COMMON_CULTIVATE_STORAGE_OPEN_CONFIG;
		if (cOMMON_CULTIVATE_STORAGE_OPEN_CONFIG != null && dt == DATA_TYPE.DT_COMMON_CULTIVATE_STORAGE_OPEN_CONFIG)
		{
			return cOMMON_CULTIVATE_STORAGE_OPEN_CONFIG;
		}
		return null;
	}

	public static COMMON_CULTIVATE_STORAGE_CONFIG GetCommonCultivateStorageConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		COMMON_CULTIVATE_STORAGE_CONFIG cOMMON_CULTIVATE_STORAGE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as COMMON_CULTIVATE_STORAGE_CONFIG;
		if (cOMMON_CULTIVATE_STORAGE_CONFIG != null && dt == DATA_TYPE.DT_COMMON_CULTIVATE_STORAGE_CONFIG)
		{
			return cOMMON_CULTIVATE_STORAGE_CONFIG;
		}
		return null;
	}

	public static COMMON_CULTIVATE_PACKAGE_CONFIG GetCommonCultivatePackageConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		COMMON_CULTIVATE_PACKAGE_CONFIG cOMMON_CULTIVATE_PACKAGE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as COMMON_CULTIVATE_PACKAGE_CONFIG;
		if (cOMMON_CULTIVATE_PACKAGE_CONFIG != null && dt == DATA_TYPE.DT_COMMON_CULTIVATE_PACKAGE_CONFIG)
		{
			return cOMMON_CULTIVATE_PACKAGE_CONFIG;
		}
		return null;
	}

	public static COMMON_CULTIVATE_STAGE_CONFIG GetCommonCultivateStageConfig(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		COMMON_CULTIVATE_STAGE_CONFIG cOMMON_CULTIVATE_STAGE_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as COMMON_CULTIVATE_STAGE_CONFIG;
		if (cOMMON_CULTIVATE_STAGE_CONFIG != null && dt == DATA_TYPE.DT_COMMON_CULTIVATE_STAGE_CONFIG)
		{
			return cOMMON_CULTIVATE_STAGE_CONFIG;
		}
		return null;
	}
}
