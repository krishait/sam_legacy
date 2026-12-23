public class DataDef
{
	public const uint DATA_VERSION = 1u;

	public const int DATA_PATH_LEN = 128;

	public const int DATA_NAME_LEN = 32;

	public const int DATA_TEXT_LEN = 256;

	public const int DATA_SINGLE_TEXT_LEN = 16;

	public const int DATA_ANSI_TEXT_LEN = 32;

	public const int DATA_ANSI_HOOKNAME_LEN = 16;

	public const int DATA_PAGE_TITLE_LEN = 8;

	public const int DATA_ANSI_TEXT_LONG_LEN = 256;

	public const uint ITEM_PROC_TYPE_NOSELL = 1u;

	public const uint ITEM_PROC_TYPE_NOMAIL = 2u;

	public const uint ITEM_PROC_TYPE_CASHITEM = 4u;

	public const uint ITEM_PROC_TYPE_BIND2 = 8u;

	public const uint ITEM_PROC_TYPE_BIND = 16u;

	public const uint ITEM_PROC_TYPE_NODESTROY = 32u;

	public const uint ITEM_PROC_TYPE_AUTO_DEL = 64u;

	public const uint ITEM_PROC_TYPE_DROP = 128u;

	public const uint ITEM_PROC_TYPE_PICKBIND = 256u;

	public const uint ITEM_PROC_TYPE_NOAUCATION = 512u;

	public const uint ITEM_PROC_TYPE_EQUIP_INV = 1024u;

	public const uint ITEM_PROC_TYPE_GEM_INV = 2048u;

	public const uint ITEM_PROC_TYPE_MATERIAL_INV = 4096u;

	public const uint CAMP_MASK_NORMAL_PLAYER = 1u;

	public const uint CAMP_MASK_WHITE_NAME = 2u;

	public const uint CAMP_MASK_RED_NAME = 4u;

	public const uint CAMP_MASK_BLUE_NAME = 8u;

	public const uint CAMP_MASK_BATTLE_INVADER = 16u;

	public const uint CAMP_MASK_BATTLE_DEFENDER = 32u;

	public const uint CAMP_MASK_BATTLE_INVADER_FRIEND = 64u;

	public const uint CAMP_MASK_BATTLE_DEFENDER_FRIEND = 128u;

	public const uint CAMP_MASK_NORMAL_MONSTER = 256u;

	public const uint CAMP_MASK_NORMRL_SERVNPC = 512u;

	public const uint CAMP_MASK_MONSTER_FACTION_1 = 1024u;

	public const uint CAMP_MASK_MONSTER_FACTION_2 = 2048u;

	public const uint CAMP_MASK_MONSTER_ENEMY = 4096u;

	public const uint CAMP_MASK_MUTUAL_NPC = 8192u;

	public const uint CAMP_MASK_EVIL_MONSTER = 16384u;

	public const uint CAMP_MASK_NO_USE_1 = 32768u;

	public const uint CAMP_MASK_NO_USE_2 = 65536u;

	public const uint CAMP_MASK_NO_USE_3 = 131072u;

	public const uint CAMP_MASK_PLAYER_CAMP_A = 262144u;

	public const uint CAMP_MASK_PLAYER_CAMP_B = 524288u;

	public const uint CAMP_MASK_PLAYER_CAMP_C = 1048576u;

	public const uint CAMP_MASK_MONSTER_CAMP_A = 2097152u;

	public const uint CAMP_MASK_MONSTER_CAMP_B = 4194304u;

	public const uint CAMP_MASK_MONSTER_CAMP_C = 8388608u;

	public const int SIMPLE_SERVICE_MAIL = 0;

	public const int SIMPLE_SERVICE_STORAGE = 1;

	public const int SIMPLE_SERVICE_LEAGUE_STORAGE = 2;

	public const int SIMPLE_SERVICE_LEAGUE = 3;

	public const int SIMPLE_SERVICE_LEAGUE_BASE = 4;

	public const int SIMPLE_SERVICE_LEAGUE_BASE_LEAVE = 5;

	public const int SIMPLE_SERVICE_DECLARE_LEAGUE_WAR = 6;

	public const int SIMPLE_SERVICE_AUCTION = 7;

	public const int SIMPLE_SERVICE_PROF_SWITCH = 8;

	public const int SIMPLE_SERVICE_ITEM_DECOMPOSE = 9;

	public const int SIMPLE_SERVICE_EQUIP_INTENSIFY = 10;

	public const int SIMPLE_SERVICE_REFINE_TRANSFER = 11;

	public const int SIMPLE_SERVICE_EQUIP_PROCESSING = 12;

	public const int SIMPLE_SERVICE_EQUIP_MERGE_ENHANCE = 13;

	public const int SIMPLE_SERVICE_MAP_TELEPORT = 14;

	public const int SIMPLE_SERVICE_DOUBLE_EXP = 15;

	public const int SIMPLE_SERVICE_LEAVE_DUNGEON = 16;

	public const int SIMPLE_SERVICE_LEAGUE_BONUS = 17;

	public const int SIMPLE_SERVICE_SOLO_CHALLENGE_DUNGEON = 18;

	public const int SIMPLE_SERVICE_AFK_EXP = 19;

	public const int SIMPLE_SERVICE_MAGIC_SKILL_REFRESH = 20;

	public const int SIMPLE_SERVICE_GIFT_CARD = 21;

	public const int SIMPLE_SERVICE_EQUIP_BAPTIZE = 22;

	public const int SIMPLE_SERVICE_EQUIP_IMPART = 23;

	public const int SIMPLE_SERVICE_EQUIP_ENERGY = 24;

	public const int SIMPLE_SERVICE_GEM_COMPOSE = 25;

	public const int SIMPLE_SERVICE_GEM_INLAY = 26;

	public const int SIMPLE_SERVICE_GEM_UNINLAY = 27;

	public const int SIMPLE_SERVICE_LEAGUE_WAR = 28;

	public const int SIMPLE_SERVICE_MAX_NUM = 64;

	public const int PROF_INVALID = 0;

	public const int PROF_WARRIOR = 1;

	public const int PROF_DEMON = 2;

	public const int PROF_MAGE = 3;

	public const int PROF_DANCER = 4;

	public const int PROF_ARCHER = 5;

	public const int PROF_DUELIST = 6;

	public const int PROF_NUM = 7;

	public const int EXTPROF_NULL = 0;

	public const int EXTPROF_1 = 1;

	public const int EXTPROF_2 = 2;

	public const int EXTPROF_NUM = 3;

	public const int BRANCH_WATER = 0;

	public const int BRANCH_FIRE = 1;

	public const int BRANCH_WIND = 2;

	public const int BRANCH_BRIGHT = 3;

	public const int BRANCH_DARK = 4;

	public const int BRANCH_0 = 0;

	public const int BRANCH_1 = 1;

	public const int BRANCH_2 = 2;

	public const int BRANCH_NUM = 3;

	public const int TEAM_MEMBER_MAX = 5;

	public const int DECOMPOSE_MAX = 100;

	public const int PROPERTY_DIZZINESS = 5;

	public const int PROPERTY_DECELERATION = 6;

	public const int PROPERTY_HOLD = 7;

	public const int PROPERTY_SLEEP = 8;

	public const int PROPERTY_SLIENT = 9;

	public const int PROPERTY_DISARM = 10;

	public const int PROPERTY_OTHER1 = 11;

	public const int PROPERTY_OTHER2 = 12;

	public const int PROPERTY_OTHER3 = 13;

	public const int PROPERTY_OTHER4 = 14;

	public const int PROPERTY_NUM = 15;

	public const int PROP_ATTACK_BEGIN = 0;

	public const int PROP_ATTACK_END = 4;

	public const int PROP_ATTACK_NUM = 5;

	public const int PROP_SPECIAL_BEGIN = 5;

	public const int PROP_SPECIAL_END = 14;

	public const int PROP_MASTER_NUM = 10;

	public const int GENDER_MALE = 0;

	public const int GENDER_FEMALE = 1;

	public const int GENDER_BOTH = 2;

	public const int GENDER_NUM = 2;

	public const int GENERATE_NORMAL = 0;

	public const int GENERATE_FIGHT = 1;

	public const int GENERATE_NUM = 2;

	public const int TALK_PROC_TYPE_DEFAULT = 0;

	public const int TALK_PROC_TYPE_PORTRAIT = 1;

	public const int TALK_PROC_TYPE_NUM = 2;

	public const int SUBOBJTYPE_IMMOVABLE = 0;

	public const int SUBOBJTYPE_MOVABLE = 1;

	public const int SUBOBJTYPE_COUNT = 2;

	public const int SUBOBJMOVETYPE_NONE = 0;

	public const int SUBOBJMOVETYPE_TARGET = 1;

	public const int SUBOBJMOVETYPE_TRACE = 2;

	public const int SUBOBJMOVEPERFORMTYPE_LINE = 0;

	public const int SUBOBJMOVEPERFORMTYPE_CIRCLE = 1;

	public const int SUBOBJMOVETYPE_COUNT = 2;

	public const int EXP_SUBOBJ_MOVING_PARAM_COUNT = 16;

	public const int SUBOBJEFFCTTYPE_NONE = 0;

	public const int SUBOBJEFFCTTYPE_COLLIDE = 1;

	public const int SUBOBJEFFCTTYPE_TIMER = 2;

	public const int SUBOBJEFFCTTYPE_ENDING = 3;

	public const int SUBOBJEFFCTTYPE_STARTING = 4;

	public const int SUBOBJEFFCTTYPE_REMOTECTRL = 5;

	public const int SUBOBJEFFCTTYPE_GRENADE = 6;

	public const int SUBOBJEFFCTTYPE_GRENADE_COLLIDE = 7;

	public const int SUBOBJEFFCTTYPE_COUNT = 8;

	public const uint SUBOBJJUDGECOLLMASK_ATTACKABLE = 1u;

	public const uint SUBOBJJUDGECOLLMASK_UNATTACKBLE = 2u;

	public const uint SUBOBJJUDGECOLLMASK_ORNAMENT = 4u;

	public const int SUBOBJLIMITTYPE_NONE = 0;

	public const int SUBOBJLIMITTYPE_REACHMAX_NOTGEN = 1;

	public const int SUBOBJLIMITTYPE_REACHMAX_REMOVEFIRST = 2;

	public const int SUBOBJLIMITTYPE_COUNT = 3;

	public const int SUBOBJIMITATE_NONE = 0;

	public const int SUBOBJIMITATE_PLAYER_WEAPON = 1;

	public const int SUBOBJIMITATE_OWNERSELF = 2;

	public const int SUBOBJIMITATE_OWNERSELF_ALLTHEWAY = 3;

	public const int SUBOBJIMITATE_COUNT = 4;

	public const int CIRCLE_MOVE_DIR_CLOCKWISE = 0;

	public const int CIRCLE_MOVE_DIR_ANTI_CLOCKWISE = 1;

	public const int CIRCLE_MOVE_DIR_COUNT = 2;

	public const int BOOMERANG_RETURN_ORIGIN = 0;

	public const int BOOMERANG_RETURN_LAUNCHER_POS = 1;

	public const int BOOMERANG_RETURN_COUNT = 2;

	public const int MAX_SKILL_MACRO_NUM = 4;

	public const int RUNE_ST_BASE = 0;

	public const int RUNE_ST_RUNE1 = 1;

	public const int RUNE_ST_RUNE2 = 2;

	public const int RUNE_ST_RUNE3 = 3;

	public const int RUNE_ST_RUNE4 = 4;

	public const int RUNE_ST_RUNE5 = 5;

	public const int RUNE_ST_COUNT = 6;

	public const int SKILL_TYPE_AOE = 0;

	public const int SKILL_TYPE_CONTROL = 1;

	public const int SKILL_TYPE_DEFENSE = 2;

	public const int SKILL_TYPE_SMASH = 3;

	public const int SKILL_TYPE_COUNT = 4;

	public const int QUALITY_GRAY = 0;

	public const int QUALITY_WHITE = 1;

	public const int QUALITY_GREEN = 2;

	public const int QUALITY_BLUE = 3;

	public const int QUALITY_PURPLE = 4;

	public const int QUALITY_ORANGE = 5;

	public const int QUALITY_RED = 6;

	public const int QUALITY_PINK = 7;

	public const int QUALITY_NUM = 8;

	public const int SHOW_QUALITY_NUM = 7;

	public const int ADDON_TYPE_1 = 1;

	public const int ADDON_TYPE_2 = 2;

	public const int ADDON_TYPE_3 = 3;

	public const int ADDON_TYPE_4 = 4;

	public const int ADDON_TYPE_5 = 5;

	public const int ADDON_TYPE_6 = 6;

	public const int ADDON_TYPE_7 = 7;

	public const int ADDON_TYPE_8 = 8;

	public const int ADDON_TYPE_9 = 9;

	public const int ADDON_TYPE_10 = 10;

	public const int ADDON_TYPE_11 = 11;

	public const int ADDON_TYPE_12 = 12;

	public const int ADDON_TYPE_13 = 13;

	public const int ADDON_TYPE_14 = 14;

	public const int ADDON_TYPE_15 = 15;

	public const int ADDON_TYPE_16 = 16;

	public const int ADDON_TYPE_17 = 17;

	public const int ADDON_TYPE_20 = 20;

	public const int ADDON_TYPE_21 = 21;

	public const int ADDON_TYPE_22 = 22;

	public const int ADDON_TYPE_23 = 23;

	public const int ADDON_TYPE_24 = 24;

	public const int ADDON_TYPE_25 = 25;

	public const int ADDON_TYPE_26 = 26;

	public const int ADDON_TYPE_27 = 27;

	public const int ADDON_TYPE_28 = 28;

	public const int ADDON_TYPE_29 = 29;

	public const int ADDON_TYPE_30 = 30;

	public const int ADDON_TYPE_31 = 31;

	public const int ADDON_TYPE_32 = 32;

	public const int ADDON_TYPE_33 = 33;

	public const int ADDON_TYPE_34 = 34;

	public const int ADDON_TYPE_35 = 35;

	public const int ADDON_TYPE_36 = 36;

	public const int ADDON_TYPE_37 = 37;

	public const int ADDON_TYPE_38 = 38;

	public const int ADDON_TYPE_39 = 39;

	public const int ADDON_TYPE_50 = 50;

	public const int ADDON_TYPE_51 = 51;

	public const int ADDON_TYPE_52 = 52;

	public const int ADDON_TYPE_53 = 53;

	public const int ADDON_TYPE_54 = 54;

	public const int ADDON_TYPE_55 = 55;

	public const int ADDON_TYPE_56 = 56;

	public const int ADDON_TYPE_57 = 57;

	public const int ADDON_TYPE_58 = 58;

	public const int ADDON_TYPE_59 = 59;

	public const int ADDON_TYPE_60 = 60;

	public const int ADDON_TYPE_61 = 61;

	public const int ADDON_TYPE_62 = 62;

	public const int ADDON_TYPE_63 = 63;

	public const int ADDON_TYPE_64 = 64;

	public const int ADDON_TYPE_65 = 65;

	public const int ADDON_TYPE_66 = 66;

	public const int ADDON_TYPE_67 = 67;

	public const int ADDON_TYPE_68 = 68;

	public const int ADDON_TYPE_69 = 69;

	public const int ADDON_TYPE_70 = 70;

	public const int ADDON_TYPE_71 = 71;

	public const int ADDON_TYPE_72 = 72;

	public const int ADDON_TYPE_73 = 73;

	public const int ADDON_TYPE_74 = 74;

	public const int ADDON_TYPE_75 = 75;

	public const int ADDON_TYPE_76 = 76;

	public const int ADDON_TYPE_77 = 77;

	public const int ADDON_TYPE_78 = 78;

	public const int ADDON_TYPE_79 = 79;

	public const int ADDON_TYPE_80 = 80;

	public const int ADDON_TYPE_81 = 81;

	public const int ADDON_TYPE_82 = 82;

	public const int ADDON_TYPE_83 = 83;

	public const int ADDON_TYPE_84 = 84;

	public const int ADDON_TYPE_85 = 85;

	public const int ADDON_TYPE_86 = 86;

	public const int ADDON_TYPE_87 = 87;

	public const int ADDON_TYPE_88 = 88;

	public const int ADDON_TYPE_89 = 89;

	public const int ADDON_TYPE_90 = 90;

	public const int ADDON_TYPE_91 = 91;

	public const int ADDON_TYPE_92 = 92;

	public const int ADDON_TYPE_COUNT = 93;

	public const int SERVANT_MAX_SUMMON_NUM = 5;

	public const int SERVANT_MAX_STAR_NUM = 5;

	public const int SERVANT_MAX_SKILL_NUM = 4;

	public const int SERVANT_MAX_SKILL_LVL = 3;

	public const int HOURLY_RANK_OFFSET = 2000;

	public const int DAILY_RANK_OFFSET = 4000;

	public const int WEEKLY_RANK_OFFSET = 6000;

	public const int PLAYER_LEVEL_RANK = 1;

	public const int PLAYER_FIGHT_POWER_RANK = 2;

	public const int TOP_INTIME_PERSONAL_EQUIP_FIGHT_VALUE = 3;

	public const int TOP_INTIME_PERSONAL_SKILL_FIGHT_VALUE = 4;

	public const int TOP_INTIME_PERSONAL_MOUNT_FIGHT_VALUE = 5;

	public const int TOP_INTIME_PERSONAL_WING_FIGHT_VALUE = 6;

	public const int TOP_INTIME_PERSONAL_SERVANT_FIGHT_VALUE = 7;

	public const int TOP_INTIME_PERSONAL_PROF_WARRIOR_LEVEL = 8;

	public const int TOP_INTIME_PERSONAL_PROF_DEMON_LEVEL = 9;

	public const int TOP_INTIME_PERSONAL_PROF_MAGE_LEVEL = 10;

	public const int TOP_INTIME_PERSONAL_PROF_DANCER_LEVEL = 11;

	public const int TOP_INTIME_PERSONAL_PK_VALUE = 12;

	public const int TOP_INTIME_PERSONAL_FLOWER_VALUE = 13;

	public const int TOP_INTIME_PERSONAL_FLOWER_VALUE_LAST_WEEK = 6013;

	public const int TOP_INTIME_LEAGUE_LEVEL = 101;

	public const int TOP_INTIME_ACHIEVEMENT = 14;

	public const int TOP_INTIME_PERSONAL_REVERENCE = 15;

	public const int TOP_INTIME_PERSONAL_PROF_ARCHER_LEVEL = 16;

	public const int HOME_SUITABILITY_RANKLIST = 17;

	public const int TOP_INTIME_PERSONAL_HORCRUX_FIGHT_VALUE = 26;

	public const int TOP_INTIME_PERSONAL_MILITARY_TITLE_FIGHT_VALUE = 27;

	public const int TOP_INTIME_PERSONAL_PROF_DUELIST_LEVEL = 24;

	public const int TOP_INTIME_PERSONAL_CAMP_REPU = 18;

	public const int TOP_INTIME_CAMPA_LEAGUE_RANK = 102;

	public const int TOP_INTIME_CAMPB_LEAGUE_RANK = 103;

	public const int ARENA_OFFLINE_RANKLIST = 8001;

	public const int ARENA_3V3_RANKLIST = 8002;

	public const float POWER_RATIO_ATTACK = 5f;

	public const float POWER_RATIO_DEFENSE = 15f;

	public const float POWER_RATIO_HP = 0.3f;

	public const float POWER_RATIO_HIT = 12.5f;

	public const float POWER_RATIO_DODGE = 12.5f;

	public const float POWER_RATIO_CRIT = 7.5f;

	public const float POWER_RATIO_IMPAIR_CRIT = 7.5f;

	public const float PWOER_RATIO_DIRECT = 10f;

	public const float POWER_RATIO_MASTER = 39000f;

	public const float POWER_RATIO_RESIST = 39000f;

	public const float POWER_RATIO_ALL_RESIST = 39000f;

	public const int QUCIKACTION_LEVEL_LIMIT = 30;

	public const int WING_REFRESH = 17000;

	public const int WING_SHOW = 7000;

	public const int WING_HIDE = 10000;

	public const int QUICKACTION_MOUNT_ID = 2367;

	public const int FATIGUE_MAX_LEVEL = 2;

	public const int VIP_MAX_LEVEL = 20;

	public const int VIP_MAX_PRIVILEGE = 15;

	public const int VIP_AUTO_FATIGUE_CLEAR_LIMIT = 6;

	public const int JUSTICE_ITEM_ID = 1890;

	public const int RPCREQUEST_TIMEOUT = 30;

	public const int LIMIT_ID_AUCTION = 30;

	public const int LIMIT_ID_WORLD_CHAT = 51;

	public const int LIMIT_ID_FRIEND = 52;

	public const int LIMIT_ID_EQUIP_REINFORCE = 7;

	public const int LIMIT_ID_GEM = 12;

	public const int LIMIT_ID_MOUNT = 17;

	public const int LIMIT_ID_SERVANT = 3;

	public const int LIMIT_ID_SKILL = 22;

	public const int LIMIT_ID_WING = 18;

	public const int LIMIT_ID_SACRIFICE = 58;

	public const int LIMIT_ID_WINGQUENCHING = 73;

	public const int LIMIT_ID_SKILLPERFUSION = 74;

	public const int LIMIT_ID_LUCKYAWAKE = 78;

	public const int BATTLE_CHANGE_SHAP_ID = 6983;

	public const int PURGATORY_INSTANCE_ID = 9;

	public const int BATTLE_SHOP_TID = 7054;

	public const int CHAOS_WAR_SHOP_TID = 7823;

	public const int MARRY_MAIL_ID = 8358;

	public const int BADGE_SHOP_TID = 8472;

	public const int CAMPA_SHOP_TID = 9541;

	public const int CAMPB_SHOP_TID = 9542;

	public const int HOME_SHOP_TID = 10154;

	public const uint LEAGUE_ACTIVITY = 1u;

	public const uint CAMP_BATTLE = 2u;

	public const int FULLEXP_SHOP_ID = 8965;

	public const int BLOOD_SECTION_MAX_NUM = 15;

	public const int BLOOD_PLAYER_NUM = 3;

	public const int BLOOD_NPCTID_NUM = 30;

	public const int BLOOD_BUFF_MAX_NUM = 15;

	public const int BLOOD_AWARD_NUM = 4;

	public const int BLOOD_BUFF_NUM = 10;

	public const int BATTLE_BATCH_NUM = 4;

	public const int HOME_HOUSE_COIN_ID = 2523;

	public const int NORMAL_HOUSE_TID = 9701;

	public const int NORMAL_HOUSE_ID = 100;

	public const float HOUSE_SPEED = 2.8f;

	public const float HOUSE_ACCTION_SPEED = 1f;

	public const int HOME_LIVABILITY_LEVEL_MAX = 10;

	public const int HOME_LAND_WORLD_LINE = 1;

	public const int BOUNTY_SWAP_ITEM_ID = 2562;

	public const int SLOT_UPGRADE_NUM = 20;

	public const int QUENCHING_QUALITY_NUMBER = 5;

	public const int ELEMENT_WING_NUMBER = 5;

	public const int LEVEL_ONE_WING_ID = 5179;

	public const int PERFUSION_ITEM_COST_NUM = 2;

	public const int PERFUSION_LEVEL_NUM = 12;

	public const int PERFUSION_SWITCH_COST_NUM = 1;

	public const int PERFUSION_CONFIG_TID = 10603;

	public const int PERFUSION_SKILL_NORMAL = 0;

	public const int PERFUSION_SKILL_AOE = 1;

	public const int PERFUSION_SKILL_CONTROL = 2;

	public const int PERFUSION_SKILL_DEFENSE = 3;

	public const int PERFUSION_SKILL_EXPLODE = 4;

	public const int PERFUSION_SKILL_COUNT = 5;

	public const int DUNGEON_STAR_MAX_LEVEL = 3;

	public const int TOWER_LAYER_MAXNUM = 400;

	public const int TOWER_SUMMON_MONSTER_NUM = 5;

	public const int TOWER_PROF_WARRIOR_RANK = 19;

	public const int TOWER_PROF_DEMON_LEVEL = 20;

	public const int TOWER_PROF_MAGE_LEVEL = 21;

	public const int TOWER_PROF_DANCER_LEVEL = 22;

	public const int TOWER_PROF_ARCHER_LEVEL = 23;

	public const int TOWER_PROF_DUELIST_LEVEL = 25;

	public const int TOWER_MAX_DROP_NUM = 3;

	public const int TOWER_PRICE_NUM = 8;

	public const int MAPID_SKIP_PATH_FIND = -1;

	public const int MAX_GEM_LEVEL = 11;

	public const int GEM_SWITCH_INVALID = -1;

	public const int GEM_SWITCH_DARK = 0;

	public const int GEM_SWITCH_WIND = 1;

	public const int GEM_SWITCH_LIGHT = 2;

	public const int GEM_SWITCH_FIRE = 3;

	public const int GEM_SWITCH_WATER = 4;

	public const int GEM_SWITCH_NUM = 5;

	public const int GEM_DARK_TEMPLATE_TID = 12701;

	public const int GEM_WIND_TEMPLATE_TID = 12702;

	public const int GEM_LIGHT_TEMPLATE_TID = 12703;

	public const int GEM_FIRE_TEMPLATE_TID = 12704;

	public const int GEM_WATER_TEMPLATE_TID = 12705;

	public const int EACH_BIRTH_AWARD_GRADE_NUM = 5;

	public const int MAX_CHAOSMAZE_LAYER_NUM = 8;

	public const int MAX_CHAOSMAZE_AWARD_NUM = 8;

	public const int CHAOSMAZE_LAYER_TYPE_PVP = 0;

	public const int CHAOSMAZE_LAYER_TYPE_PVE = 1;

	public const int MERGE_EQUIP_RATING_DIFF_NUM = 15;

	public const int EQUIP_ADVANCE_MAX_PROP_NUM = 5;

	public const int EQUIP_ADVANCE_MAX_RANK_NUM = 10;

	public const int EQUIP_ADVANCE_RANK_EFFCT_NUM = 3;

	public const float EQUIP_ADDON_RATIO_FULL = 1f;

	public const float EQUIP_ADDON_RATIO_PRECISION = 0.0001f;

	public const float EQUIP_ADDON_PROP_EPSILON = 0.001f;

	public const int MILITARY_MEDAL_UPGRADE_NUM = 100;

	public const int MILITARY_MEDAL_UPGRADE_PROP_ADD_NUM = 100;

	public const int MILITARY_MEDAL_DECOMPOSE_NUM = 100;

	public const int MILITARY_TITLE_STAGE_NUM = 5;

	public const int MILITARY_MEDAL_PROP_MAX_NUM = 6;

	public const int MILITARY_NEED_EXPLOIT_NUM = 100;

	public const int MILITARY_NEED_MONEY_NUM = 100;

	public const int MILITARY_ADD_ATK_NUM = 100;

	public const int MILITARY_ADD_DEF_NUM = 100;

	public const int MILITARY_ADD_HP_NUM = 100;

	public const int MILITARY_UNLOCK_MEDAL_SLOT_NUM = 9;

	public const int MILITARY_TITLE_BIG_NUM = 5;

	public const int MILITARY_MEDAL_SLOT_NUM = 9;

	public const int MILITARY_MEDAL_SLOT_PERLINE = 3;

	public const int Local_CoolTime_SwtichBranch = 0;

	public const int Local_CoolTime_Max = 1;

	public const int BARRIER_ICON_MAX_NUM = 10;

	public const int APOCALYPSE_BIG_MAXP_NUM = 8;

	public const int INSTANCE_ID_MAX_NUM = 50;

	public const int EPOCH_MAX_NUM = 10;

	public const int INTERVAL_MAX_NUM = 5;

	public const int APOCALYPSE_FLOOR_MAX = 600;

	public const int APOCALYPSE_CONDITION_MAX = 5;

	public const int APOCALYPSE_GRID_NUM = 25;

	public const int APOCALYPSE_BUFF_NUM = 50;

	public const int APOCALYPSE_COST_ITEM_BUY_PRICE_NUM = 8;

	public const int APOCALYPSE_DROP_TABLE_NUM = 3;

	public const int APOCALYPSE_BLOOD_INTERVAL_MAX_NUM = 5;

	public const int SERVANT_EQUIP_ADDON_NUM = 2;

	public const int SERVANT_EQUIP_UPGRADE_INFO_NUM = 30;

	public const int SERVANT_EQUIP_UPGRADE_BLESS_ADD_RATIO_NUM = 60;

	public const int SERVANT_EQUIP_DECOMPOSE_INFO_NUM = 31;

	public const int SERVANT_EQUIP_SUIT_ADDON_NUM = 2;

	public const int COMMON_CULTIVATE_ATTR_NUM = 6;

	public const int COMMON_CULTIVATE_STORAGE_NUM = 20;

	public const int COMMON_CULTIVATE_PACKAGE_NUM = 60;

	public const int COMMON_CULTIVATE_STAGE_CONFIG_NUM = 12;
}
