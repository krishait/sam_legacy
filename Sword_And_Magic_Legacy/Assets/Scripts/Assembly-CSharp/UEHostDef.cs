public class UEHostDef
{
	public class HostProp
	{
		public long exp;

		public int curXP;

		public int maxXP;

		public int[] hpGen = new int[2];

		public int[] mpGen = new int[2];

		public int[] xpGen = new int[2];

		public int[] propDmg = new int[5];

		public int[] propDef = new int[5];

		public int luckHealRate;

		public int[] master = new int[15];

		public int[] resist = new int[15];

		public float runSpeed;

		public float mountSpeed;

		public float flySpeed;

		public int attack;

		public int armor;

		public int dmgLow;

		public int dmgHigh;

		public int def;

		public int specDamage;

		public int specDefense;

		public float dmgRatio;

		public int critRate;

		public float critDmgRatio;

		public int impairCritRate;

		public float impairCritDmgRatio;

		public int luckDmgRate;

		public int directDmgRate;

		public int expAddon;

		public int healAddon;

		public int rout;

		public int block;

		public int impale;

		public int fortitude;

		public int strength;

		public int agility;

		public int intelligence;

		public int belief;

		public int constitution;

		public int attack_master;

		public int attack_resist;

		public int hitVal;

		public int extraDmg;

		public int extraDef;

		public float dmpRate;

		public float critDmgRate;

		public int deCritRate;

		public float deCritDmgRate;

		private bool mIsInited;

		public bool IsInited
		{
			get
			{
				return mIsInited;
			}
			set
			{
				mIsInited = value;
			}
		}
	}

	public enum ReputationIndex
	{
		PLAYER_REPU_APOCALYPSE_MONEY = 46,
		PLAYER_REPU_APOCALYPSE_MAZE = 47,
		PLAYER_FEATS = 48,
		PLAYER_MILITARY_EXPLOIT = 49,
		PLAYER_REPU_CAMP_PRIVATE_ALL = 51,
		PLAYER_REPU_EFFORT_ALL = 52,
		PLAYER_REPU_CAMP_PRIVATE = 53,
		PLAYER_REPU_EFFORT_DAILY = 54,
		PLAYER_REPU_OFFLINE_ROBOT = 55,
		PLAYER_REPU_LOVE = 56,
		PLAYER_REPU_ENGAGED = 57,
		PLAYER_REPU_SPREAD = 58,
		PLAYER_REPU_CONTRIBUTION_TOTAL = 60,
		PLAYER_REPU_CONTRIBUTION = 61,
		PLAYER_REPU_ADVENTURE_LEVEL = 62
	}

	public class HostBaseProp
	{
		public int max_hp;

		public int def;

		public int dmg_low_high;

		public int dmg_high;

		public int hit;

		public int evade;
	}

	public class SpecialBaseProp
	{
		public int dmg;

		public int def;

		public int max_hp;
	}

	public enum SpecialBasePropType
	{
		INVALID = -1,
		MOUNT = 0,
		SERVANT = 1,
		AWAKE_LUCKY = 2,
		WING = 3,
		HORCRUX = 4,
		COUNT = 5
	}

	public const float MIN_MOVELEN = 0.5f;

	public const uint MOVECMD_INTER_INIT = 100u;

	public const uint MOVECMD_INTER_MAX = 500u;
}
