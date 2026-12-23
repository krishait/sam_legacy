public class UEGSCmdS2C
{
	public const ushort PLAYER_INFO = 0;

	public const ushort WORLD_STATUS = 1;

	public const ushort PLAYER_INFO_LIST = 2;

	public const ushort SELF_INFO = 3;

	public const ushort NPC_INFO_LIST = 4;

	public const ushort MATTER_INFO_LIST = 5;

	public const ushort NPC_ENTER_SLICE = 6;

	public const ushort PLAYER_ENTER_SLICE = 7;

	public const ushort OBJECT_LEAVE_SLICE = 8;

	public const ushort NOTIFY_HOSTPOS = 9;

	public const ushort OBJECT_MOVE = 10;

	public const ushort NPC_ENTER_WORLD = 11;

	public const ushort PLAYER_ENTER_WORLD = 12;

	public const ushort MATTER_ENTER_WORLD = 13;

	public const ushort OBJECT_LEAVE_WORLD = 14;

	public const ushort NPC_DIED = 15;

	public const ushort OBJECT_DISAPPEAR = 16;

	public const ushort OBJECT_STARTATTACK = 17;

	public const ushort HOST_STOPATTACK = 18;

	public const ushort AGGRESSIVE_NOTIFY = 19;

	public const ushort ERROR_MESSAGE = 20;

	public const ushort PLAYER_EQUIPMENT_HIDE = 21;

	public const ushort PLAYER_DIED = 22;

	public const ushort HOST_DIED = 23;

	public const ushort PLAYER_REVIVE = 24;

	public const ushort MATTER_PICKUP = 25;

	public const ushort OBJECT_SNEAK = 26;

	public const ushort PLAYER_INFO_0 = 27;

	public const ushort NPC_INFO_0 = 28;

	public const ushort OUT_OF_SIGHT_LIST = 29;

	public const ushort OBJECT_STOP_MOVE = 30;

	public const ushort RECEIVE_EXP = 31;

	public const ushort HOST_EXP = 32;

	public const ushort LEVEL_UP = 33;

	public const ushort SELF_INFO_0 = 34;

	public const ushort UNSELECT = 35;

	public const ushort SELECT_TARGET = 36;

	public const ushort OWN_EXT_PROP = 37;

	public const ushort OBJECT_CHANGE_SHAPE = 38;

	public const ushort SERVER_TIMESTAMP = 39;

	public const ushort HOST_SKILL_DATA = 40;

	public const ushort HOST_LEARN_SKILL = 41;

	public const ushort OBJECT_PERFORM_SKILL = 42;

	public const ushort INTERRUPT_SKILL = 43;

	public const ushort STOP_SKILL = 44;

	public const ushort OBJECT_BE_ATTACKED = 45;

	public const ushort OBJECT_BE_HURT = 46;

	public const ushort SKILL_MOVE_NOTIFY = 47;

	public const ushort SKILL_CAST_ERROR = 48;

	public const ushort SUBOBJ_TAKE_EFFECT = 49;

	public const ushort OBJECT_BUFF_NOTIFY = 50;

	public const ushort OBJECT_BUFF_TAKE_EFFECT = 51;

	public const ushort PLAYER_EXTRA_SKILL = 52;

	public const ushort COOLDOWN_DATA = 53;

	public const ushort SET_COOLDOWN = 54;

	public const ushort SUBOBJ_INFO_LIST = 55;

	public const ushort SUBOBJ_ENTER_SLICE = 56;

	public const ushort SUBOBJ_ENTER_WORLD = 57;

	public const ushort HOST_NOTIFY_SEAL = 58;

	public const ushort HOST_DISPEL_SEAL = 59;

	public const ushort OBJECT_SEAL_CHANGE = 60;

	public const ushort UPDATE_BUFF_VISUAL = 61;

	public const ushort NPC_INFO_CHANGE = 63;

	public const ushort NPC_INFO_CHANGE_2 = 64;

	public const ushort NPC_STRONG_FACTOR_CHANGE = 65;

	public const ushort RESERVER66 = 66;

	public const ushort UPDATE_SELF_SPEED = 67;

	public const ushort NPC_FORCE_MOVE_START = 68;

	public const ushort NPC_FORCE_MOVE_END = 69;

	public const ushort MOVE_ITEM = 70;

	public const ushort SWAP_ITEM = 71;

	public const ushort MOVE_MULTI_ITEM = 72;

	public const ushort SELF_ITEM_INFO = 73;

	public const ushort SORT_INVENTORY = 74;

	public const ushort SELF_INVENTORY_DATA = 75;

	public const ushort SELF_INVENTORY_DETAIL_DATA = 76;

	public const ushort OBTAIN_ITEM = 77;

	public const ushort PICKUP_MONEY = 78;

	public const ushort PICKUP_ITEM = 79;

	public const ushort PICKUP_MONEY_IN_TRADE = 80;

	public const ushort PICKUP_ITEM_IN_TRADE = 81;

	public const ushort PICKUP_MONEY_AFTER_TRADE = 82;

	public const ushort PICKUP_ITEM_AFTER_TRADE = 83;

	public const ushort SPEND_MONEY = 84;

	public const ushort PLAYER_DROP_ITEM = 85;

	public const ushort UNLOCK_INVENTORY_SLOT = 86;

	public const ushort PLAYER_EQUIP_DETAIL = 87;

	public const ushort EQUIP_DATA = 88;

	public const ushort EQUIPMENT_INFO_CHANGED = 89;

	public const ushort PLAYER_CHANGE_INVENTORY_SIZE = 90;

	public const ushort PLAYER_GATHER_OP_START = 91;

	public const ushort PLAYER_GATHER_OP_STOP = 92;

	public const ushort PLAYER_GATHER_END = 93;

	public const ushort MINE_STATUS_NOTIRY = 94;

	public const ushort DYN_REGION_INFO = 95;

	public const ushort DYN_REGION_CHG_INFO = 96;

	public const ushort PLAYER_PATHMOVE_START = 97;

	public const ushort PLAYER_PATHMOVE_SEGMENT_END = 98;

	public const ushort PLAYER_PATHMOVE_CORRECT = 99;

	public const ushort INSTANCE_CREATE_RESULT = 100;

	public const ushort INSTANCE_CREATE_ASK = 101;

	public const ushort INSTANCE_CREATE_NOTIFY = 102;

	public const ushort INSTANCE_ENTER_RESULT = 103;

	public const ushort INSTANCE_LEAVE_TIME_NOTIFY = 104;

	public const ushort INSTANCE_AWARD = 105;

	public const ushort INSTANCE_ENTER_FIRSTTIME = 106;

	public const ushort PLAYER_INSTANCE_INFO = 107;

	public const ushort INSTANCE_GRADE = 108;

	public const ushort PLAYER_INSTANCE_GRADES_DATA = 109;

	public const ushort PLAYER_INSTANCE_TIMES_DATA = 110;

	public const ushort INSTANCE_WIPEOUT_RE = 111;

	public const ushort PLAYER_IN_TEAM = 112;

	public const ushort TEAMMATE_POS = 113;

	public const ushort TEAM_MEMBER_PICKUP = 114;

	public const ushort TASK_LIST = 115;

	public const ushort TASK_VAR_DATA = 116;

	public const ushort TASK_DELIVER_EXP = 117;

	public const ushort DELIVER_MONEY = 118;

	public const ushort TASK_DELIVER_REPUTATION = 119;

	public const ushort BATCH_LEARN_SKILL_RE = 120;

	public const ushort ACTIVATE_RUNE_SKILL_RE = 121;

	public const ushort SWITCH_BRANCH_RE = 122;

	public const ushort BRANCH_DATA = 123;

	public const ushort HOST_BIND_CASH = 124;

	public const ushort HOST_CASH = 125;

	public const ushort GET_HOST_MONEY = 126;

	public const ushort PLAYER_REINFORCE_RESULT = 127;

	public const ushort PLAYER_RENAME = 128;

	public const ushort SELF_FIGHT_VALUE = 129;

	public const ushort BROAD_FIGHT_VALUE = 130;

	public const ushort PK_LEVEL_NOTIFY = 131;

	public const ushort PK_VALUE_NOTIFY = 132;

	public const ushort PLAYER_TITLE_LIST = 133;

	public const ushort PLAYER_ADD_TITLE = 134;

	public const ushort PLAYER_DEL_TITLE = 135;

	public const ushort PLAYER_CHANGE_TITLE = 136;

	public const ushort PLAYER_ACHIEVEMENT_POINT = 137;

	public const ushort PLAYER_REPUTATION = 138;

	public const ushort PLAYER_CHANGE_REPUTATION = 139;

	public const ushort PLAYER_ACCOUNT_REPUTATION = 141;

	public const ushort PLAYER_CHANGE_ACCOUNT_REPUTATION = 142;

	public const ushort HOST_ENTER_SANCTUARY = 143;

	public const ushort HOST_LEAVE_SANCTUARY = 144;

	public const ushort LUCKY_DRAW_DATA = 145;

	public const ushort LUCKY_DRAW_RESULT = 146;

	public const ushort COMPOSE_EQUIP_RESULT = 147;

	public const ushort DECOMPOSE_EQUIP_RESULT = 148;

	public const ushort HOST_RESURRECT_INFO = 149;

	public const ushort PLAYER_UNLOCK_EFFECT_LVL_RE = 150;

	public const ushort PLAYER_SWITCH_EFFECT_LVL_RE = 151;

	public const ushort ENABLE_FREE_PVP_MODE = 152;

	public const ushort INSTANCE_EVA_TIMEOUT = 153;

	public const ushort FAST_SHOPPING_RE = 154;

	public const ushort ARENA_BATTLE_START = 155;

	public const ushort ARENA_BATTLE_RESULT = 156;

	public const ushort ITEM_TO_MONEY = 157;

	public const ushort CAMERA_CTRL_START = 158;

	public const ushort TRANSPORT_RE = 159;

	public const ushort ACTIVITY_AWARD_INFO = 160;

	public const ushort FATIGUE_INFO = 161;

	public const ushort ARENA_INFO = 162;

	public const ushort LEAGUE_FREEWAR_INFO = 163;

	public const ushort LEAGUE_FREEWAR_RESULT = 164;

	public const ushort LEAGUE_FREEWAR_SELF = 165;

	public const ushort INSTANCE_BATTLE_INFO = 166;

	public const ushort LEAGUE_ACTIVITY_EXP = 167;

	public const ushort LEAGUE_DINNER_INFO = 168;

	public const ushort PLAYER_BE_HEALED = 169;

	public const ushort NOTIFY_HEALER = 170;

	public const ushort OBJECT_IS_INVALID = 171;

	public const ushort ACCEPT_CHARGE_AWARD_RESULT = 172;

	public const ushort BATTLE_BRIEF_INFO = 174;

	public const ushort BATTLE_START = 175;

	public const ushort BATTLE_RESULT = 176;

	public const ushort LEAGUE_KILLER_TOP_LIST = 177;

	public const ushort SACRIFICE_DATA = 178;

	public const ushort SACRIFICE_RE = 179;

	public const ushort CHAOS_WAR_START = 180;

	public const ushort CHAOS_WAR_RESULT = 181;

	public const ushort LEAGUE_BOSS_ACTIVITY_INFO = 182;

	public const ushort LEAGUE_BOSS_ACTIVITY_RESULT = 183;

	public const ushort CHAOS_WAR_INFO = 184;

	public const ushort PLAYER_CRUISE_START = 185;

	public const ushort PLAYER_CRUISE_POS = 186;

	public const ushort PLAYER_CRUISE_END = 187;

	public const ushort RANDOM_STORE_DATA = 188;

	public const ushort ARENA_KILL_INFO = 189;

	public const ushort BATTLE_KILL_INFO = 190;

	public const ushort DUEL_RECV_REQUEST = 191;

	public const ushort DUEL_REJECT_REQUEST = 192;

	public const ushort DUEL_PREPARE = 193;

	public const ushort DUEL_CANCEL = 194;

	public const ushort DUEL_START = 195;

	public const ushort ELSE_DUEL_START = 196;

	public const ushort DUEL_RESULT = 197;

	public const ushort DUEL_BROADCAST_INFO = 198;

	public const ushort PLAYER_CURE_START = 200;

	public const ushort PLAYER_CURE_STOP = 201;

	public const ushort OBJECT_FIGHT_BUBBLE_NOTIFY = 202;

	public const ushort BOSS_BREAK_NOTIFY = 203;

	public const ushort PLAYER_QTE_NOTIFY = 204;

	public const ushort PLAYER_ENTER_SPEC_STATE = 205;

	public const ushort PLAYER_LEAVE_SPEC_STATE = 206;

	public const ushort PLAYER_SKIN_DATA = 207;

	public const ushort PLAYER_UNLOCK_SKIN = 208;

	public const ushort PLAYER_SWITCH_SKIN_RE = 209;

	public const ushort PLAYER_CHANGE_SERVANT_SHAPE = 210;

	public const ushort SERVANT_DATA = 211;

	public const ushort SERVANT_INFO_CHANGE = 212;

	public const ushort SERVANT_GAIN_EXP = 213;

	public const ushort SERVANT_PAYBACK = 214;

	public const ushort SERVANT_UNLOCK_SUMMON_LOCATION_RE = 215;

	public const ushort SERVANT_SUMMON_RE = 216;

	public const ushort SERVANT_UPGRADE_RE = 217;

	public const ushort SERVANT_UNLOCK_SHAPE = 218;

	public const ushort REFINE_SERVANT_RE = 219;

	public const ushort GET_OWN_BIND_CASH = 220;

	public const ushort SCENE_VAR_UPDATE = 221;

	public const ushort VITAL_INFO = 222;

	public const ushort VIP_INFO = 223;

	public const ushort MOUNT_INFO = 225;

	public const ushort MOUNT_UPGRADE = 226;

	public const ushort MOUNT_BREAK = 227;

	public const ushort MOUNT_RIDE = 228;

	public const ushort MIDAS_INFO = 230;

	public const ushort MIDAS_GET_MONEY = 231;

	public const ushort PLAYER_BIND_INVITE = 232;

	public const ushort PLAYER_BIND_INVITE_RE = 233;

	public const ushort PLAYER_BIND_START = 234;

	public const ushort PLAYER_BIND_STOP = 235;

	public const ushort PLAYER_SET_FORCE_ATTACK_RE = 236;

	public const ushort PLAYER_INVADER_STATE = 237;

	public const ushort PVPLADDER_CHALLENGE_DATA = 238;

	public const ushort PLAYER_PORTRAIT_INFO = 239;

	public const ushort PVPLADDER_COMBAT_OPEN = 240;

	public const ushort PVPLADDER_CHALLENGE_AWARD = 241;

	public const ushort LEAGUE_INFO_NOTIFY = 242;

	public const ushort SCENE_PK_MASK = 243;

	public const ushort MOUNT_TIME_LIMIT_INFO = 244;

	public const ushort WING_INFO = 245;

	public const ushort WING_TRAIN_RE = 246;

	public const ushort WING_UPGRADE_RE = 247;

	public const ushort PLAYER_WING = 248;

	public const ushort WING_TIME_LIMIT_INFO = 249;

	public const ushort LONG_COOLDOWN_DATA = 250;

	public const ushort PLAYER_PROPERTY = 251;

	public const ushort PLAYER_BASE_INFO_OBSERVE = 252;

	public const ushort SET_LONG_COOL_DOWN = 253;

	public const ushort INLAY_GEM_RESULT = 255;

	public const ushort REMOVE_GEM_RESULT = 256;

	public const ushort COMPOSE_GEM_RESULT = 257;

	public const ushort MOUNT_UNLOCK_RE = 258;

	public const ushort REFINE_RESULT = 259;

	public const ushort RECEIVE_FLOWERS = 260;

	public const ushort COMPENSATE_EXP_INFO = 261;

	public const ushort SPARE_BLOOD_SKILLS = 262;

	public const ushort MOUNT_EQUIP_RESULT = 263;

	public const ushort MOUNT_UNLOAD_EQUIP_RESULT = 264;

	public const ushort MOUNT_EQUIP_INFO = 265;

	public const ushort GAIN_LEAGUE_SKILL_ITEM_RE = 266;

	public const ushort GET_LEAGUE_SKILL_ITEM_INFO_RE = 267;

	public const ushort MOUNT_EQUIP_EMPOWER_RE = 268;

	public const ushort MOUNT_EQUIP_UPGRADE_RE = 269;

	public const ushort BROAD_BECOME_COUPLE = 270;

	public const ushort CAMP_WAR_PREPARE = 271;

	public const ushort CAMPLE_WAR_PROGRESS = 272;

	public const ushort CAMP_WAR_PVP_POINT = 273;

	public const ushort SERVER_STAGE_CHG = 274;

	public const ushort PLAYER_BIND_RIDE_INVITE = 275;

	public const ushort PLAYER_BIND_RIDE_INVITE_REPLY = 276;

	public const ushort PLAYER_BIND_RIDE_JOIN = 277;

	public const ushort PLAYER_BIND_RIDE_REQUEST = 278;

	public const ushort PLAYER_BIND_RIDE_REQUEST_REPLY = 279;

	public const ushort PLAYER_INFO_CHANGE = 280;

	public const ushort PLAYER_BIND_RIDE_LEAVE = 281;

	public const ushort OFFLINE_ROBOT_RE = 282;

	public const ushort CAMP_WAR_SELF_INFO = 283;

	public const ushort EXCHANGE_LIMIT_ITEM_INFO = 284;

	public const ushort GAIN_CAMP_REWARD_ITEM_RE = 285;

	public const ushort BLOOD_KILL_INFO = 286;

	public const ushort BLOOD_BRIEF_INFO = 287;

	public const ushort BLOOD_START = 288;

	public const ushort BLOOD_RESULT = 289;

	public const ushort BLOOD_BUFF_CHOOSE = 290;

	public const ushort SYNC_HOUSE_INFO = 291;

	public const ushort HOME_AUCTION_RE = 292;

	public const ushort BLOOD_BUFF_BUY = 293;

	public const ushort UPGRADE_EQUIP_RE = 294;

	public const ushort BUY_BACK_ACTIVITY_INFO = 295;

	public const ushort CASTING_EQUIP_RE = 296;

	public const ushort BUY_FURNITURE_RE = 297;

	public const ushort PUT_FURNITURE_RE = 298;

	public const ushort SYNC_FURNITURE_INFO = 299;

	public const ushort PLAYER_MERGE_EQUIPMENT_RESULT = 300;

	public const ushort BLOOD_PASS_DATA = 301;

	public const ushort BLOOD_PLAYER_NOT_LOGIN = 302;

	public const ushort HOME_GET_HOUSE_INFO_RE = 303;

	public const ushort HOME_GET_ALL_HOUSE_INFO_RE = 304;

	public const ushort HOME_BEGIN_DECORATION_RE = 305;

	public const ushort HOME_CANCEL_HOUSE_BID_RE = 306;

	public const ushort HOME_SYNC_HOST_HOUSE_INFO = 307;

	public const ushort HOME_INVENTORY_QUERY_RE = 308;

	public const ushort HOME_NORMAL_HOUSE_BUY_RE = 309;

	public const ushort HOME_RELEASE_RE = 310;

	public const ushort HOME_GET_MAID_RE = 311;

	public const ushort HOME_ACTIVE_MAID_RE = 312;

	public const ushort HOME_INTERACTION_RE = 313;

	public const ushort HOME_MAINTAIN_MONEY_CHANGE_RE = 314;

	public const ushort HOME_INTERACTION_END_RE = 315;

	public const ushort HORCRUX_INFO = 316;

	public const ushort HORCRUX_UNLOCK_RE = 317;

	public const ushort HORCRUX_UPGRADE_RE = 318;

	public const ushort HORCRUX_BREAK_RE = 319;

	public const ushort HORCRUX_ACTIVE_RE = 320;

	public const ushort HOME_INDOOR_UPDATE_RE = 321;

	public const ushort HOME_NORMAL_LANDMARK_ACTIVE_RE = 322;

	public const ushort WIPEOUT_TASK_INFO = 323;

	public const ushort MOUNT_EQUIP_SLOT_CLUTIVATE_RE = 324;

	public const ushort HOME_VISTOR_GATHER_RESULT = 325;

	public const ushort HOME_OWNER_OBTAIN_RESULT = 326;

	public const ushort BLOOD_PERFUSION_INFO = 327;

	public const ushort FURNITURE_UPGRADE_RE = 328;

	public const ushort WING_QUENCH_RE = 329;

	public const ushort WING_QUENCH_RESULT_CONFIRM_RE = 330;

	public const ushort CAMP_WAR_CAMP_INFO_RE = 331;

	public const ushort BLOOD_PERFUSION_ALL = 332;

	public const ushort TOWER_RE = 333;

	public const ushort TOWER_LAYER_RE = 334;

	public const ushort CHAT_SKIN_RE = 336;

	public const ushort SWITCH_PROF_RE = 335;

	public const ushort SEND_RED_PACKET_RE = 337;

	public const ushort RECEIVE_RED_PACKET_RE = 338;

	public const ushort GEM_CONVERT_RE = 339;

	public const ushort USE_CHAT_SKIN_RE = 340;

	public const ushort AWAKE_INFO_RE = 341;

	public const ushort AWAKE_LUCKY_RE = 342;

	public const ushort AWAKE_STAR_RE = 343;

	public const ushort AWAKE_ADVANCE_RE = 344;

	public const ushort EQUIPSOUL_INLAY_RESULT = 345;

	public const ushort EQUIPSOUL_REMOVE_RESULT = 346;

	public const ushort EQUIPSOUL_REINFORCE_RESULT = 347;

	public const ushort EQUIPSOUL_DECOMPOSE_RESULT = 348;

	public const ushort BUY_CHALLENGE_TOWER_COUNT_RE = 349;

	public const ushort INSTANCE_ITEM_DROP = 350;

	public const ushort PLAYER_TRANSFORM_INST_START = 352;

	public const ushort PLAYER_TRANSFORM_INST_RESULT = 353;

	public const ushort PLAYER_TRANSFORM_INST_INFO = 354;

	public const ushort PLAYER_TRANSFORM_INST_KILL_INFO = 355;

	public const ushort RETURN_HONOR_INFO = 356;

	public const ushort RETURN_INTEGRAL = 357;

	public const ushort HORCRUX_LATTICE_INFO = 359;

	public const ushort HORCRUX_LATTICE_RE = 358;

	public const ushort RETURN_STATUS = 360;

	public const ushort EQUIP_TRAIN_RE = 361;

	public const ushort EQUIP_ADVANCE_RE = 362;

	public const ushort GET_HOST_MEDAL_INFO = 363;

	public const ushort MILITARY_TITLE_UPGRADE_RE = 364;

	public const ushort MILITARY_TITLE_ADVANCE_RE = 365;

	public const ushort MILITARY_TITLE_UNLOCK_MEDAL_RE = 366;

	public const ushort MILITARY_TITLE_CHANGE = 367;

	public const ushort MILITARY_TITLE_INLAY_MEDAL_RE = 368;

	public const ushort MILITARY_TITLE_UNLAY_MEDAL_RE = 369;

	public const ushort MILITARY_MEDAL_UPGRADE_RE = 370;

	public const ushort MILITARY_MEDAL_DECOMPOSE_RE = 371;

	public const ushort USE_ITEM_RE = 372;

	public const ushort SERVANT_EQUIP_OP_RE = 373;

	public const ushort SERVANT_EQUIP_DECOMPOSE_RE = 374;

	public const ushort GENERAL_GROWTH_OP_RE = 375;

	public const ushort GENERAL_GROWTH_INFO = 376;

	public const ushort APOCALYPSE_MAZE_INFO = 377;

	public const ushort APOCALYPSE_MAZE_RE = 378;

	public const ushort APOCALYPSE_MAZE_DROP = 379;

	public const ushort SEND_DETAIL_FIGHTVALUE = 380;

	public const ushort SELF_BASE_PROP = 381;

	public const ushort ACTIVE_GENERAL_GROWTH_RE = 382;

	public const ushort PLAYER_COMPETITION_INFO = 995;

	public const ushort S2C_COMMAND_MAX = 1000;
}
