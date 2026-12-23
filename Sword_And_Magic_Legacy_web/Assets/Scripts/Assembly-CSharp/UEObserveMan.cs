public class UEObserveMan
{
	public enum FightPowerCompareType
	{
		ALL = 0,
		EQUIP = 1,
		EQUIP_ESS = 2,
		EQUIP_ENHANCE = 3,
		EQUIP_ADDON = 4,
		EQUIP_SUIT = 5,
		EQUIP_SKILL = 6,
		EQUIP_GENERAL_GROWTH1 = 7,
		EQUIP_GENERAL_GROWTH2 = 8,
		EQUIP_GENERAL_GROWTH3 = 9,
		EQUIP_GENERAL_GROWTH4 = 10,
		EQUIP_GENERAL_GROWTH5 = 11,
		GEM_ADDON = 12,
		GEM_SKILL = 13,
		SKILL = 14,
		SKILL_SKILL = 15,
		SKILL_BLOOD_PERFUSION = 16,
		SKILL_GENERAL_GROWTH1 = 17,
		SKILL_GENERAL_GROWTH2 = 18,
		SKILL_GENERAL_GROWTH3 = 19,
		SKILL_GENERAL_GROWTH4 = 20,
		SKILL_GENERAL_GROWTH5 = 21,
		SELF_PROF = 22,
		SELF_SKILL = 23,
		SELF_LEAGUE_SKILL = 24,
		SELF_GENERAL_GROWTH1 = 25,
		SELF_GENERAL_GROWTH2 = 26,
		SELF_GENERAL_GROWTH3 = 27,
		SELF_GENERAL_GROWTH4 = 28,
		SELF_GENERAL_GROWTH5 = 29,
		MOUNT = 30,
		MOUNT_MOUNT = 31,
		MOUNT_EQUIP = 32,
		MOUNT_GENERAL_GROWTH1 = 33,
		MOUNT_GENERAL_GROWTH2 = 34,
		MOUNT_GENERAL_GROWTH3 = 35,
		MOUNT_GENERAL_GROWTH4 = 36,
		MOUNT_GENERAL_GROWTH5 = 37,
		WING = 38,
		WING_WING = 39,
		WING_GENERAL_GROWTH1 = 40,
		WING_GENERAL_GROWTH2 = 41,
		WING_GENERAL_GROWTH3 = 42,
		WING_GENERAL_GROWTH4 = 43,
		WING_GENERAL_GROWTH5 = 44,
		SERVANT = 45,
		SERVANT_SERVANT = 46,
		AWAKE_LUCKY = 47,
		SERVANT_GENERAL_GROWTH1 = 48,
		SERVANT_GENERAL_GROWTH2 = 49,
		SERVANT_GENERAL_GROWTH3 = 50,
		SERVANT_GENERAL_GROWTH4 = 51,
		SERVANT_GENERAL_GROWTH5 = 52,
		HORCRUX = 53,
		HORCRUX_HORCRUX = 54,
		HORCRUX_GENERAL_GROWTH1 = 55,
		HORCRUX_GENERAL_GROWTH2 = 56,
		HORCRUX_GENERAL_GROWTH3 = 57,
		HORCRUX_GENERAL_GROWTH4 = 58,
		HORCRUX_GENERAL_GROWTH5 = 59,
		MEDAL = 60,
		MEDAL_MEDAL = 61,
		MEDAL_GENERAL_GROWTH1 = 62,
		MEDAL_GENERAL_GROWTH2 = 63,
		MEDAL_GENERAL_GROWTH3 = 64,
		MEDAL_GENERAL_GROWTH4 = 65,
		MEDAL_GENERAL_GROWTH5 = 66,
		SELF_TITLE = 67,
		ELSE = 68,
		ELSE_GENERAL_GROWTH1 = 69,
		ELSE_GENERAL_GROWTH2 = 70,
		ELSE_GENERAL_GROWTH3 = 71,
		ELSE_GENERAL_GROWTH4 = 72,
		ELSE_GENERAL_GROWTH5 = 73,
		COUNT = 74
	}

	public class CompareInfo
	{
		public int MyFightPower;

		public int OtherFightPower;
	}

	public long ObservePlayerId;

	public UEIvtrItem[] _ivtrItems;

	public bool isGetIvtr;

	public bool isGetElsePlayerFightValue;

	public bool isGetHostPlayerFightValue;

	public UEHostDef.HostProp ExtProp;

	public DemoPlayerInfo Demoinfo;

	public int MaxHP;

	public int MaxMP;

	public string Name;

	public int Power;

	public float fatigue;

	public int level;

	public long leagueId;

	public int leagueCast;

	public int militaryBigLevel;

	public int militarySmallLevel;

	public int[] HostPlayerFightValue;

	public int[] ElsePlayerFightValue;

	private bool isGetInfo;

	private static UEObserveMan mInstance = new UEObserveMan();

	protected UEObserveMan()
	{
		Demoinfo = new DemoPlayerInfo();
		_ivtrItems = new UEIvtrItem[10];
		ExtProp = new UEHostDef.HostProp();
	}

	public static UEObserveMan Get()
	{
		if (mInstance == null)
		{
			return new UEObserveMan();
		}
		return mInstance;
	}

	public void Release()
	{
		isGetInfo = false;
		isGetIvtr = false;
		Name = string.Empty;
		Demoinfo = new DemoPlayerInfo();
		_ivtrItems = new UEIvtrItem[10];
		ExtProp = new UEHostDef.HostProp();
		isGetHostPlayerFightValue = false;
		isGetElsePlayerFightValue = false;
		HostPlayerFightValue = null;
		ElsePlayerFightValue = null;
	}

	public bool is_getAllInfo()
	{
		if (ObservePlayerId == 0)
		{
			return false;
		}
		if (!isGetIvtr)
		{
			return false;
		}
		if (!isGetInfo)
		{
			return false;
		}
		if (!ExtProp.IsInited)
		{
			return false;
		}
		if (!isGetHostPlayerFightValue)
		{
			return false;
		}
		if (!isGetElsePlayerFightValue)
		{
			return false;
		}
		return true;
	}

	public void setDemoPlayerInfo(UEGSS2CPlayerInfoForObserve cmd = null)
	{
		if (Demoinfo == null)
		{
			Demoinfo = new DemoPlayerInfo();
		}
		Demoinfo.pid = 29L;
		Demoinfo.gender = cmd.gender;
		Demoinfo.profession = cmd.info.profession;
		Demoinfo.skinId = cmd.info.skinId;
		Demoinfo.effectLvl = cmd.effectlevel;
		Demoinfo.horcruxId = cmd.info.infoState.horcruxId;
		Power = cmd.info.power;
		level = cmd.info.level;
		leagueId = cmd.leagueId;
		leagueCast = cmd.leagueCast;
		militaryBigLevel = cmd.info.title_big_level;
		militarySmallLevel = cmd.info.title_small_level;
		isGetInfo = true;
	}

	public void setExtPropInfo(UEGSS2CPlayerExtProp cmd)
	{
		ExtProp = new UEHostDef.HostProp();
		MaxHP = cmd.maxHp;
		MaxMP = cmd.maxMp;
		ExtProp.maxXP = cmd.maxXp;
		ExtProp.hpGen = cmd.hpGen;
		ExtProp.mpGen = cmd.mpGen;
		ExtProp.xpGen = cmd.xpGen;
		ExtProp.propDmg = cmd.propDmg;
		ExtProp.propDef = cmd.propDef;
		ExtProp.luckHealRate = cmd.luckHealRate;
		ExtProp.master = cmd.master;
		ExtProp.resist = cmd.resist;
		ExtProp.runSpeed = cmd.runSpeed;
		ExtProp.mountSpeed = cmd.mountSpeed;
		ExtProp.flySpeed = cmd.flySpeed;
		ExtProp.attack = cmd.attack;
		ExtProp.armor = cmd.armor;
		ExtProp.dmgLow = cmd.dmgLow;
		ExtProp.dmgHigh = cmd.dmgHigh;
		ExtProp.def = cmd.def;
		ExtProp.specDamage = cmd.specDamage;
		ExtProp.specDefense = cmd.specDefense;
		ExtProp.dmgRatio = cmd.dmgRatio;
		ExtProp.critRate = cmd.critRate;
		ExtProp.critDmgRatio = cmd.critDmgRatio;
		ExtProp.impairCritRate = cmd.impairCritRate;
		ExtProp.impairCritDmgRatio = cmd.impairCritDmgRatio;
		ExtProp.luckDmgRate = cmd.luckDmgRate;
		ExtProp.directDmgRate = cmd.directDmgRate;
		ExtProp.expAddon = cmd.expAddon;
		ExtProp.healAddon = cmd.healAddon;
		fatigue = cmd.fatigue;
		ExtProp.rout = cmd.rout;
		ExtProp.block = cmd.block;
		ExtProp.impale = cmd.impale;
		ExtProp.fortitude = cmd.fortitude;
		ExtProp.strength = cmd.strength;
		ExtProp.agility = cmd.agility;
		ExtProp.intelligence = cmd.intelligence;
		ExtProp.belief = cmd.belief;
		ExtProp.constitution = cmd.constitution;
		ExtProp.attack_master = cmd.attack_master;
		ExtProp.attack_resist = cmd.attack_resist;
		ExtProp.IsInited = true;
	}

	public void setFightValue(UEGSS2CSendDetailFightValue cmd = null)
	{
		if (cmd.player_id == UEGlobal.GetHostPlayerID())
		{
			isGetHostPlayerFightValue = true;
			HostPlayerFightValue = cmd.fight_values;
		}
		else
		{
			isGetElsePlayerFightValue = true;
			ElsePlayerFightValue = cmd.fight_values;
		}
	}

	public CompareInfo GetCompareInfoByCompareType(FightPowerCompareType type)
	{
		CompareInfo compareInfo = new CompareInfo();
		if (type < FightPowerCompareType.ALL || (int)type > HostPlayerFightValue.Length)
		{
			return compareInfo;
		}
		if (type < FightPowerCompareType.ALL || (int)type > ElsePlayerFightValue.Length)
		{
			return compareInfo;
		}
		compareInfo.MyFightPower = HostPlayerFightValue[(int)type];
		compareInfo.OtherFightPower = ElsePlayerFightValue[(int)type];
		return compareInfo;
	}

	public bool HasElsePlayerFightPower()
	{
		if (ElsePlayerFightValue.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < ElsePlayerFightValue.Length; i++)
		{
			if (ElsePlayerFightValue[i] > 0)
			{
				return true;
			}
		}
		return false;
	}
}
