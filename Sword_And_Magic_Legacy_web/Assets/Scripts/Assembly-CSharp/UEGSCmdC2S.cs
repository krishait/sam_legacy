public class UEGSCmdC2S
{
	public const ushort LOGOUT = 0;

	public const ushort PLAYER_MOVE = 1;

	public const ushort SELECT_TARGET = 2;

	public const ushort UNSELECT = 3;

	public const ushort BACK_TOWN = 4;

	public const ushort NPCSEV_HELLO = 5;

	public const ushort NPCSEV_GETCONTENT = 6;

	public const ushort NPCSEV_SERVE = 7;

	public const ushort GET_ALL_DATA = 8;

	public const ushort CAST_SKILL = 9;

	public const ushort DEBUG_GS_CMD = 10;

	public const ushort DEBUG_DEL_CMD = 11;

	public const ushort TIME_CHECK = 12;

	public const ushort STOP_CHARGE = 13;

	public const ushort QUERY_OBJECT_INFO = 14;

	public const ushort MOVE_ITEM = 15;

	public const ushort SWAP_ITEM = 16;

	public const ushort MOVE_MULTI_ITEM = 17;

	public const ushort SORT_INVENTORY = 18;

	public const ushort GET_INVENTORY_DATA = 19;

	public const ushort GET_ITEM_INFO = 20;

	public const ushort GET_ITEM_INFO_LIST = 21;

	public const ushort PICKUP_MATTER = 22;

	public const ushort DESTROY_ITEM = 23;

	public const ushort COMPOSE_EQUIP = 24;

	public const ushort DECOMPOSE_EQUIP = 25;

	public const ushort REINFORCE = 26;

	public const ushort MERGE_EQUIP = 27;

	public const ushort USE_ITEM_WITH_ARG = 28;

	public const ushort SET_INVENTORY_SIZE = 29;

	public const ushort GET_ELSEPLAYER_EQUIP = 30;

	public const ushort ITEM_TO_MONEY = 31;

	public const ushort GATHER_MATTER = 32;

	public const ushort GET_EXT_PROP = 33;

	public const ushort PATH_MOVE_SEGEND = 34;

	public const ushort PATH_MOVE_CHECKPOINT = 35;

	public const ushort PATH_MOVE_QTE = 36;

	public const ushort TRANSPORT = 37;

	public const ushort QUERY_LUCKY_DRAW_DATA = 38;

	public const ushort LUCKY_DRAW = 39;

	public const ushort CREATE_INSTANCE = 40;

	public const ushort LEAVE_INSTANCE = 41;

	public const ushort QUERY_INSTANCE_PLAYER = 42;

	public const ushort INSTANCE_CREATE_ACK = 43;

	public const ushort INSTANCE_CREATE_REQ = 44;

	public const ushort INSTANCE_OP = 45;

	public const ushort INSTANCE_WIPEOUT = 46;

	public const ushort TEAM_GET_TEAMMATE_POS = 47;

	public const ushort PAY_ADD_VITAL = 48;

	public const ushort GET_PLAYER_EQUIP_DETAIL = 49;

	public const ushort LEARN_SKILL = 50;

	public const ushort BATCH_LEARN_SKILL = 51;

	public const ushort ACTIVATE_RUNE_SKILL = 52;

	public const ushort SWITCH_BRANCH = 53;

	public const ushort RESET_INSTANCE_TIMES = 54;

	public const ushort TASK_NOTIFY = 55;

	public const ushort RESURRECT_AT_ONCE = 56;

	public const ushort RENAME_ROLE = 57;

	public const ushort MAIL_OP = 58;

	public const ushort CLEAR_FATIGUE = 59;

	public const ushort AUCTION_OP = 60;

	public const ushort GET_MIDAS_INFO = 61;

	public const ushort PLAYER_MIDAS = 62;

	public const ushort LEAGUE_OP = 63;

	public const ushort BIND_PLAYER_INVITE = 64;

	public const ushort BIND_PLAYER_INVITE_RE = 65;

	public const ushort BIND_PLAYER_CANCEL = 66;

	public const ushort PLAYER_UNLOCK_SKIN = 67;

	public const ushort PLAYER_SWITCH_SKIN = 68;

	public const ushort PLAYER_UNLOCK_EFFECT_LVL = 69;

	public const ushort PLAYER_SWITCH_EFFECT_LVL = 70;

	public const ushort FAST_SHOPPING = 71;

	public const ushort ACCEPT_ACTIVITY_AWARD = 72;

	public const ushort SELECT_TITLE = 73;

	public const ushort VIEW_TITLE = 74;

	public const ushort PAY_ARENA_TICKET = 75;

	public const ushort RESET_ARENA_RECORD = 76;

	public const ushort GEM_INLAY = 77;

	public const ushort GEM_REMOVE = 78;

	public const ushort GEM_COMPOSE = 79;

	public const ushort USE_GIFT_CARD = 80;

	public const ushort PAY_ACTIVITY_AWARD = 81;

	public const ushort VIP_AWARD_GIFT = 82;

	public const ushort BIND_SPREAD_CODE = 84;

	public const ushort GET_SACRIFICE_DATA = 85;

	public const ushort SACRIFICE = 86;

	public const ushort RELEASE_SACRIFICE_HELP_INFO = 87;

	public const ushort REFRESH_RANDOM_STORE = 88;

	public const ushort DUEL_REQUEST = 89;

	public const ushort DUEL_REPLY = 90;

	public const ushort OFFLINE_ROBOT = 91;

	public const ushort REFINE_SERVANT = 92;

	public const ushort CURE_FRIEND_PLAYER = 100;

	public const ushort QUICK_GOTO = 101;

	public const ushort PLAYER_FEED_SERVANT = 102;

	public const ushort PLAYER_UNLOCK_SERVANT_SHAPE = 103;

	public const ushort SUMMON_SERVANT = 104;

	public const ushort SUMMON_LOCATION_UNLOCK = 105;

	public const ushort SERVANT_UPGRADE = 106;

	public const ushort MOUNT_UNLOCK = 107;

	public const ushort MOUNT_UPGRADE = 108;

	public const ushort MOUNT_BREAK = 109;

	public const ushort MOUNT_RIDE = 110;

	public const ushort PLAYER_SET_FORCE_ATTACK = 111;

	public const ushort QUERY_PVPLADDER_DATA = 112;

	public const ushort QUERY_PORTRAIT_INFO = 113;

	public const ushort ENTER_PVPLADDER_COMBA = 114;

	public const ushort PVPLADDER_LEAVE = 115;

	public const ushort charge_PVPLADDER_COUNT = 116;

	public const ushort MOUNT_TIME_LIMIT_ACTIVE = 117;

	public const ushort WING_UNLOCK = 118;

	public const ushort WING_TRAIN = 119;

	public const ushort WING_UPGRADE = 120;

	public const ushort PLAYER_WING = 121;

	public const ushort WING_TIME_LIMIT_ACTIVE = 122;

	public const ushort PLAYER_EXCHANGE = 123;

	public const ushort LEAGUE_DINNER_DONATE = 124;

	public const ushort REFINE_EQUIP = 125;

	public const ushort SEND_FLOWERS = 126;

	public const ushort GAIN_COMPENSATE_EXP = 127;

	public const ushort RESET_PKVALUE = 128;

	public const ushort ACTIVE_SERVANT_SKILL = 129;

	public const ushort GET_LEAGUE_KILLER_TOP_LIST = 130;

	public const ushort GET_BATTLE_INFO = 131;

	public const ushort SWITCH_BLOOD_SKILL = 132;

	public const ushort BIND_ITEM = 133;

	public const ushort UI_OPEN_EVENT_NOTIFY = 134;

	public const ushort ENGAGED = 135;

	public const ushort SELECT_WEDDING = 136;

	public const ushort GET_MARRIED = 137;

	public const ushort SEND_INVITATION = 138;

	public const ushort GOTO_COUPLE = 139;

	public const ushort MOUNT_EQUIP = 140;

	public const ushort MOUNT_UNLOAD_EQUIP = 141;

	public const ushort MOUNT_EQUIP_EMPOWER = 142;

	public const ushort MOUNT_EQUIP_UPGRADE = 143;

	public const ushort GAIN_LEAGUE_SKILL_ITEM = 144;

	public const ushort GET_LEAGUE_SKILL_ITEM_INFO = 145;

	public const ushort GET_CAMP_INFO = 146;

	public const ushort GET_CAMP_WAR_PROGRESS = 147;

	public const ushort BIND_RIDE_INVITE = 148;

	public const ushort BIND_RIDE_INVITE_REPLY = 149;

	public const ushort GET_CAMP_REWARD = 150;

	public const ushort BIND_RIDE_APPLY = 151;

	public const ushort BIND_RIDE_APPLY_REPLY = 152;

	public const ushort BIND_RIDE_CANCEL = 153;

	public const ushort ENTER_HOME = 154;

	public const ushort BLOOD_ARENA_READY = 155;

	public const ushort BLOOD_ARENA_BUFF_BUY = 156;

	public const ushort HOME_AUCTION = 157;

	public const ushort UPGRADE_EQUIP = 158;

	public const ushort PAY_BUY_BACK_ACTIVITY = 159;

	public const ushort CLEAR_BUY_BACK_ACTIVITY = 160;

	public const ushort CASTING_EQUIP = 161;

	public const ushort CONFIRM_CASTING_EQUIP = 162;

	public const ushort BUY_FURNITURE = 163;

	public const ushort PUT_FURNITURE = 164;

	public const ushort BLOOD_ARENA_WIPE = 165;

	public const ushort CLEAR_OPEN_SERVER_ACTIVITY = 166;

	public const ushort HOME_GET_HOUSE_INFO = 167;

	public const ushort HOME_GET_ALL_HOUSE_INFO = 168;

	public const ushort HOME_BEGIN_DECORATION = 169;

	public const ushort HOME_END_DECORATION = 170;

	public const ushort HOME_CANCEL_BID = 171;

	public const ushort HOME_INVENTORY_QUERY = 172;

	public const ushort HOME_NORMAL_HOUSE_BUY = 173;

	public const ushort HOME_RELEASE_REQUEST = 174;

	public const ushort HOME_GET_MAID = 175;

	public const ushort HOME_ACTIVE_MAID = 176;

	public const ushort HOME_INTERACTION = 177;

	public const ushort HOME_MAINTAIN_MONEY_CHANGE = 178;

	public const ushort HOME_INTERACTION_END = 179;

	public const ushort HOME_KICHOUT_VISTOR = 180;

	public const ushort HORCRUX_UNLOCK = 181;

	public const ushort HORCRUX_UPGRADE = 182;

	public const ushort HORCRUX_BREAK = 183;

	public const ushort HORCRUX_ACTIVE = 184;

	public const ushort HOME_INDOOR_UPDATE = 185;

	public const ushort HOME_LANDMARK_ACTIVE = 186;

	public const ushort WIPEOUT_WEEK_TASK = 187;

	public const ushort MOUNT_EQUIP_SLOT_CULTIVATE = 188;

	public const ushort HOME_OWNER_GET_ALL_GIFT = 189;

	public const ushort WING_QUENCH = 190;

	public const ushort BLOOD_PERFUSION_OP = 191;

	public const ushort FURNITURE_UPGRADE = 192;

	public const ushort WING_QUENCH_RESULT_CONFIRM = 193;

	public const ushort ENTER_CAMP = 194;

	public const ushort OPEN_TOWER_LAYER = 195;

	public const ushort PLAYER_SHARE = 196;

	public const ushort SWITCH_PROF = 197;

	public const ushort CHAT_SKIN = 198;

	public const ushort CHAT_SKIN_USE_ITEM = 199;

	public const ushort SEND_RED_PACKET = 200;

	public const ushort RECEIVE_RED_PACKET = 201;

	public const ushort GEM_CONVERT = 202;

	public const ushort USE_CHAT_SKIN = 203;

	public const ushort AWAKE_INFO = 204;

	public const ushort AWAKE_LUCKY = 205;

	public const ushort AWAKE_STAR = 206;

	public const ushort AWAKE_ADVANCE = 207;

	public const ushort EQUIPSOUL_INLAY = 208;

	public const ushort EQUIPSOUL_REMOVE = 209;

	public const ushort EQUIPSOUL_REINFORCE = 210;

	public const ushort EQUIPSOUL_DECOMPOSE = 211;

	public const ushort OPEN_TOWER = 212;

	public const ushort BUY_CHALLENGE_TOWER_COUNT = 213;

	public const ushort PLAYER_PLAYING = 214;

	public const ushort HORCRUX_LATTICE_UNLOCK_NODE = 217;

	public const ushort HORCRUX_LATTICE_UPGRADE_NODE = 218;

	public const ushort HORCRUX_LATTICE_WASH_EDGE = 219;

	public const ushort BUY_RETURN_HONOR = 215;

	public const ushort CHAOSMAZE_ENTER = 216;

	public const ushort CHAOSMAZE_LEAVE = 220;

	public const ushort BIND_PATRNER = 221;

	public const ushort EQUIP_TRAIN = 222;

	public const ushort EQUIP_ADVANCE = 223;

	public const ushort MILITARY_TITLE_UPGRADE = 224;

	public const ushort MILITARY_TITLE_ADVANCE = 225;

	public const ushort MILITARY_TITLE_UNLOCK_MEDAL = 226;

	public const ushort MILITARY_TITLE_INLAY_MEDAL = 227;

	public const ushort MILITARY_TITLE_UNLAY_MEDAL = 228;

	public const ushort MILITARY_MEDAL_UPGRADE = 229;

	public const ushort MILITARY_MEDAL_DECOMPOSE = 230;

	public const ushort REPROT_CLIENT_INFO = 231;

	public const ushort TASKDICE_ITEM = 232;

	public const ushort SERVANT_EQUIP_OP = 233;

	public const ushort SERVANT_EQUIP_DECOMPOSE = 234;

	public const ushort GENERAL_GROWTH_OP = 235;

	public const ushort APOCALYPSE_SPECIAL_BARRIER_CHOOSE = 236;

	public const ushort APOCALYPSE_CHOOSE_LAYER = 237;

	public const ushort APOCALYPSE_BUY_TICKET = 238;

	public const ushort APOCALYPSE_USE_TICKET = 239;

	public const ushort APOCALYPSE_MOVE_POSITION = 240;

	public const ushort ACTIVE_GENERAL_GROWTH = 242;

	public const ushort LEAGUE_RENAME = 970;

	public const ushort C2S_COMMAND_MAX = 1000;
}
