using UEEngine;

public class UENetDef
{
	public class MOVE_FLAG
	{
		public const ushort MOVE_NONE = 0;

		public const ushort MOVE_STARTJUMP = 1;

		public const ushort MOVE_JUMPING = 2;

		public const ushort MOVE_JUMPLAND = 4;

		public const ushort MOVE_NO_OPERATE = 8;

		public const ushort MOVE_START = 16;

		public const ushort MOVE_STOP = 32;

		public const ushort MOVE_NOTIFYPOS = 64;

		public const ushort MOVE_PATHMOVE = 128;

		public const ushort MOVE_NPCRETURN = 256;

		public const ushort MOVE_NO_TRACE_GROUND = 512;

		public const ushort MOVE_MANUAL = 1024;

		public const ushort MOVE_RESERVED_3 = 2048;

		public static void SetSpecialMove(ref ushort flag, SPECIAL_MOVE spmove)
		{
			ushort num = (ushort)spmove;
			num <<= 12;
			flag &= 4095;
			flag |= num;
		}

		public static SPECIAL_MOVE GetSpecialMove(ushort flag)
		{
			return (SPECIAL_MOVE)(ushort)(flag >> 12);
		}
	}

	public class OBJ_STATE
	{
		public const ulong STATE_ZOMBIE = 1uL;

		public const ulong STATE_CHANGED = 2uL;

		public const ulong STATE_EMOTE = 4uL;

		public const ulong STATE_SNEAK = 8uL;

		public const ulong STATE_IN_PVP_COMBAT = 16uL;

		public const ulong STATE_HORCRUX = 32uL;

		public const ulong STATE_INVADER = 64uL;

		public const ulong STATE_RED_NAME = 128uL;

		public const ulong STATE_IN_DUEL_MODE = 256uL;

		public const ulong STATE_FORBIDSELECTED = 512uL;

		public const ulong STATE_BATTLE_OFFENSE = 1024uL;

		public const ulong STATE_BATTLE_DEFENCE = 2048uL;

		public const ulong STATE_FLY = 4096uL;

		public const ulong STATE_MOUNT = 8192uL;

		public const ulong STATE_DART = 16384uL;

		public const ulong STATE_IN_BIND = 32768uL;

		public const ulong STATE_TEAM = 65536uL;

		public const ulong STATE_TEAMLEADER = 131072uL;

		public const ulong STATE_RAID = 262144uL;

		public const ulong STATE_RAIDLEADER = 524288uL;

		public const ulong STATE_LEAGUE = 1048576uL;

		public const ulong STATE_TITLE = 2097152uL;

		public const ulong STATE_SPOUSE = 4194304uL;

		public const ulong STATE_LEAGUE_WAR = 8388608uL;

		public const ulong STATE_WING = 16777216uL;

		public const ulong STATE_EFFECT = 33554432uL;

		public const ulong STATE_GAMEMASTER = 67108864uL;

		public const ulong STATE_CROSS = 134217728uL;

		public const ulong STATE_ROOT = 268435456uL;

		public const ulong STATE_SLIENT = 536870912uL;

		public const ulong STATE_MELEE = 1073741824uL;

		public const ulong STATE_IDLE = 2147483648uL;

		public const ulong STATE_DYING = 4294967296uL;

		public const ulong STATE_FLOATING = 8589934592uL;

		public const ulong STATE_FORBID_SELECTED = 17179869184uL;

		public const ulong STATE_AGGRESSIVE = 68719476736uL;

		public const ulong STATE_HOOK = 137438953472uL;

		public const ulong STATE_SERVANT = 274877906944uL;

		public const ulong STATE_PATHMOVE = 549755813888uL;

		public const ulong STATE_NPC_MERCENARY = 1099511627776uL;

		public const ulong STATE_NPC_EXCLUSIVE = 2199023255552uL;

		public const ulong STATE_NPC_PET = 4398046511104uL;

		public const ulong STATE_NPC_NAME = 8796093022208uL;

		public const ulong STATE_NPC_FORCE_MOVE = 281474976710656uL;

		public const ulong STATE_NPC_AFFIX = 562949953421312uL;

		public const ulong STATE_CORPSE = 1125899906842624uL;

		public const ulong STATE_NPC_BORN_PROTECT = 2251799813685248uL;

		public const ulong STATE_LEAGUE_WAR_SCORE = 1152921504606846976uL;

		public const ulong STATE_VIP = 2305843009213693952uL;

		public const ulong STATE_SHIELD = 4611686018427387904uL;

		public const ulong TATE_EXTRA = 9223372036854775808uL;
	}

	public enum LOGOUT_TYPE
	{
		LOGOUT_CLIENT_FORCE = -1,
		LOGOUT_FULL = 0,
		LOGOUT_HALF = 1
	}

	public class MATTER_TYPE
	{
		public const ushort MINE = 0;

		public const ushort DYNOBJ = 1;

		public const ushort ITEM = 2;

		public const ushort TRANSMIT = 4;

		public const ushort LOOT = 8;

		public const ushort MONEY = 16;

		public const ushort BATTLE_FLAG = 32;

		public const ushort LEAGUE_WAR_FLAG = 64;
	}

	public class MATTER_OWNER
	{
		public const byte SINGLE = 0;

		public const byte TEAM = 1;

		public const byte TEAM_MEM = 2;
	}

	public class NPCSevType
	{
		public const ushort TRANSMIT = 1;
	}

	public class WorldType
	{
		public const byte INVALID_WORLD = 0;

		public const byte GLOBAL_WORLD = 1;

		public const byte INSTANCE = 2;

		public const byte PVPLADDER_SCENE = 3;

		public const byte ARENA3V3 = 4;

		public const byte BATTLE = 5;

		public const byte CHAORSWAR = 6;

		public const byte HOME = 7;

		public const byte BLOOD_ARENA = 8;

		public const byte CAMP_BATTLE = 9;

		public const byte PLAYER_TRANSFORM = 10;

		public const byte INSTANCE_END = 11;

		public const byte LEAGUE_WAR_SCENE = 11;

		public const byte LEAGUE_BASE = 12;

		public const byte LEAGUE_GAME = 13;

		public const byte SINGLE_CHALLENGE = 14;

		public const byte PESONAL_CONTEST = 15;

		public const byte CHAOS_MAZE = 16;

		public const byte MAX = 10;
	}

	public enum GP_SESSION_TYPE
	{
		GP_SESSION_NULL = 0,
		GP_SESSION_LOOT = 1,
		GP_SESSION_USE_ITEM = 2,
		GP_SESSION_EMOTE = 3,
		GP_SESSION_GATHER = 4,
		GP_SESSION_ENCHANT = 5,
		GP_SESSION_SERVICE = 6,
		GP_SESSION_ATTACK = 7,
		GP_SESSION_PET = 8,
		GP_SESSION_KNOCKBACK = 9,
		GP_SESSION_PRODUCE = 10,
		GP_SESSION_ONLINE_XIULIAN = 11,
		GP_SESSION_ROB_ESCORT = 12,
		GP_SESSION_EQUIP = 13,
		GP_SESSION_COUNT = 14
	}

	public class EC_CASTSKILL_EXTRAMASK
	{
		public const byte EC_CASTSKILL_EXTRAMASK_NONE = 0;

		public const byte EC_CASTSKILL_EXTRAMASK_TARGET_FIRST = 1;

		public const byte EC_CASTSKILL_EXTRAMASK_NEED_ADJUSTDIST = 2;
	}

	public enum REVIVE_TYPE
	{
		RETURN_REVPOINT = 0,
		ACCEPT_EP_REVIVE = 1,
		USE_SCROLL = 2
	}

	public enum CONTROLLED_TYPE
	{
		CONTROLLED_NONE = -1,
		CONTROLLED_BEATBACK = 0,
		CONTROLLED_MOVE = 1
	}

	public enum GP_DAMAGE_FLAG
	{
		GP_DAMAGE_SKILL = 0,
		GP_DAMAGE_IMMUNE = 1,
		GP_DAMAGE_MISS = 2,
		GP_DAMAGE_CRIT = 4,
		GP_DAMAGE_INVINCIBLE = 8,
		GP_DAMAGE_PIERCE = 0x10,
		GP_DAMAGE_SHIELD = 0x20,
		GP_DAMAGE_MOVE = 0x40,
		GP_DAMAGE_BLOCK = 0x80
	}

	public enum CURE_STOP_REASON
	{
		NORMAL = 0,
		DOCTOR_STOP = 1,
		DYING_PLAYER_DEAD = 2
	}

	public enum SPEC_STATE
	{
		DYING = 0,
		FLOATING = 1,
		LEAGUE_WAR = 2,
		DART = 3,
		COMBAT = 4,
		LEAGUE_WAR_SCORE = 5
	}

	public enum BATTLE_CAMP
	{
		NONE = 0,
		INVADER = 1,
		DEFENDER = 2
	}

	public enum ChatChannel
	{
		INVALID = 0,
		WORLD = 1,
		TEAM = 2,
		BATTLE = 3,
		LEAGUE = 4,
		FIGHT = 5,
		BROADCAST = 6,
		SYSTEM = 7,
		LOCAL = 8,
		CHAOS_WAR = 9,
		CROSS = 10,
		WHISPER = 11,
		TRADE = 12,
		VIP_WORLD = 13,
		VIP = 14,
		FRIEND = 15,
		TEMP_FRIEND = 16,
		COUNT = 17
	}

	public enum Plantform_MSG_NOTIFY_TYPE
	{
		TEAM_MSG_APPLY = 1,
		TEAM_MSG_INVITE = 2,
		TEAM_MSG_INVITENOTIFY = 3,
		TEAM_MSG_TIMEOUT = 4
	}

	public enum FRIEND_STATUS
	{
		FRIEND_ST_ADDEDBYRESPONDER = 0,
		FRIEND_ST_ADDEDTOBLACK = 1,
		FRIEND_ST_ONLINENOTICE = 2,
		FRIEND_ST_ISADDREQUESTOR = 3,
		FRIEND_ST_OBSERVED = 4
	}

	public class PVP_MASK
	{
		public static readonly sbyte PVPMASK_NONE;

		public static readonly sbyte PVPMASK_WHITE = 1;

		public static readonly sbyte PVPMASK_RED = 2;

		public static readonly sbyte PVPMASK_TEAM = 4;

		public static readonly sbyte PVPMASK_LEAGUE = 8;

		public static readonly sbyte PVPMASK_ALL = 15;
	}

	public class PVP_ATTACK_MODEL
	{
		public static readonly sbyte PVPMODEL_JUSTICE = PVP_MASK.PVPMASK_RED;

		public static readonly sbyte PVPMODEL_CONSORTIA = (sbyte)(PVP_MASK.PVPMASK_ALL & ~PVP_MASK.PVPMASK_TEAM & ~PVP_MASK.PVPMASK_LEAGUE);
	}

	public enum MoneyChangeReason
	{
		MONEY_CHANGE_REASON_UNKNOWN = 0,
		MONEY_CHANGE_REASON_KILLMONSTER = 1,
		MONEY_CHANGE_REASON_PICKUP = 2,
		MONEY_CHANGE_REASON_RESETPK = 3,
		MONEY_CHANGE_REASON_TASK = 4,
		MONEY_CHANGE_REASON_LEARN_SKILL = 5,
		MONEY_CHANGE_REASON_REINFORCE = 6,
		MONEY_CHANGE_REASON_EQUIP_COMPOSE = 7,
		MONEY_CHANGE_REASON_EQUIP_DECOMPOSE = 8,
		MONEY_CHANGE_REASON_REFINE = 9,
		MONEY_CHANGE_REASON_INSTANCE = 10,
		MONEY_CHANGE_REASON_MAIL = 11,
		MONEY_CHANGE_REASON_AUCTION_SHELF_FEE = 12,
		MONEY_CHANGE_REASON_CREATE_LEAGUE = 13,
		MONEY_CHANGE_REASON_LUCKY_DRAW = 14,
		MONEY_CHANGE_REASON_LUCKY_DRAW_PRIZE = 15,
		MONEY_CHANGE_REASON_INSTANCE_WIPEOUT = 16,
		MONEY_CHANGE_REASON_MOUNT_TRAIN = 17,
		MONEY_CHANGE_REASON_MOUNT_UPGRADE = 18,
		MONEY_CHANGE_REASON_MOUNT_UNLOCK = 19,
		MONEY_CHANGE_REASON_SERVANT_UNLOCK = 20,
		MONEY_CHANGE_REASON_MIDAS = 21,
		MONEY_CHANGE_REASON_ITEM_TO_MONEY = 22,
		MONEY_CHANGE_REASON_TXN = 23,
		MONEY_CHANGE_REASON_WING_TRAIN = 24,
		MONEY_CHANGE_REASON_WING_UPGRADE = 25,
		MONEY_CHANGE_REASON_ACTIVITY = 26,
		MONEY_CHANGE_REASON_PLAYER_EXCHANGE = 27,
		MONEY_CHANGE_REASON_PAY_ARENA_TICKET = 28,
		MONEY_CHANGE_REASON_GIFT_CARD = 29,
		MONEY_CHANGE_REASON_MAIL_FAX = 30,
		MONEY_CHANGE_REASON_SEND_FLOWERS = 31,
		MONEY_CHANGE_REASON_VIP_GIFT = 32
	}

	public class COOL_TIME
	{
		public const int CT_NULL = 0;

		public const int CT_QUERY_OTHER_EQUIP = 1;

		public const int CT_CHAT_WORLD = 2;

		public const int CT_VIP_CHAT_WOLRD = 3;

		public const int CT_VIPCHAT = 4;

		public const int CT_TEAM_RELATION = 5;

		public const int CT_FLY = 6;

		public const int CT_TRANSFORM = 7;

		public const int CT_SUMMON_SERVANT = 8;

		public const int CT_SWITCH_BACK_KILLING_MODE = 9;

		public const int CT_SORT_BACKPACK = 10;

		public const int CT_SORT_BACKPACK2 = 11;

		public const int CT_EXCHANGE_ITEM_SERVICE = 12;

		public const int CT_MOUNT_TRAIN = 13;

		public const int CT_MOUNT_UPGRADE = 14;

		public const int CT_BACK_TOWN = 15;

		public const int CT_TIMESTAMP = 16;

		public const int CT_PVPLADDER_DATA = 17;

		public const int CT_WING_TRAIN = 18;

		public const int CT_WING_UPGRADE = 19;

		public const int CT_RELEASE_SACRIFICE_HELP = 20;

		public const int CT_RELEASE_GOTO_COUPLE = 21;

		public const int CT_CHAT_CROSS = 22;

		public const int CT_RAGE_ATTACKDER = 23;

		public const int CT_RAGE_DEFENDER = 24;

		public const int CT_REPORT_CLIENT = 25;

		public const int CT_REPORT_CLIENT2 = 26;

		public const int CT_USE_ITEM = 27;

		public const int CT_MAX = 100;

		public const int CT_SKILL_START = 1024;
	}

	public const long OBJPREFLAG_PLAYER = 0L;

	public const long OBJPREFLAG_NPC = 72057594037927936L;

	public const long OBJPREFLAG_MATTER = 144115188075855872L;

	public const long OBJPREFLAG_SUBOBJ = 216172782113783808L;

	public const long OBJPREFLAG_DYNBLD = 288230376151711744L;

	public const long OBJECTFLAG_ALL = 9151314442816847872L;

	public const long ID_SPACE_START = 4096L;

	public static bool IsPlayerID(long id)
	{
		return id > 4096 && (id & 0x7F00000000000000L) == 0;
	}

	public static bool IsNPCID(long id)
	{
		return id > 4096 && (id & 0x7F00000000000000L) == 72057594037927936L;
	}

	public static bool IsMatterID(long id)
	{
		return id > 4096 && (id & 0x7F00000000000000L) == 144115188075855872L;
	}

	public static bool IsSubObjID(long id)
	{
		return id > 4096 && (id & 0x7F00000000000000L) == 216172782113783808L;
	}

	public static bool IsDynBldID(long id)
	{
		return id > 4096 && (id & 0x7F00000000000000L) == 288230376151711744L;
	}
}
