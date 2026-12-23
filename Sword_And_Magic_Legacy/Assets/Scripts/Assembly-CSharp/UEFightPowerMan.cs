using System.Collections.Generic;
using System.Linq;

public class UEFightPowerMan
{
	public enum FPType
	{
		EQUIP = 0,
		SKILL = 1,
		SERVANT = 2,
		MOUNT = 3,
		WING = 4,
		GEM = 5,
		COUNT = 6
	}

	public enum OpenType
	{
		NOTTRIGGER = -1,
		DUNGEON = 0,
		PKLOSEPVP = 1,
		PKLOSE3V3 = 2,
		REVIVE = 3,
		COUNT = 4
	}

	public Dictionary<FPType, int> mFightPower;

	public Dictionary<FPType, float> mFightPowerDifferList;

	private OpenType mOpenType = OpenType.NOTTRIGGER;

	private UECounter mUpdateCnt = new UECounter();

	private bool isCool;

	private List<UIDataFPHelper> uiDataFPHelper;

	public bool Init()
	{
		mFightPower = new Dictionary<FPType, int>();
		mFightPowerDifferList = new Dictionary<FPType, float>();
		uiDataFPHelper = UIDataUtil.GetLstFPHelper();
		return true;
	}

	public void SetCoolDownFightPower()
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			if (hostPlayerLevel <= clientSpecialConf.FightPowerHelpLvLimit)
			{
				mUpdateCnt.period = clientSpecialConf.FightPowerHelpLowLvTime * 1000;
			}
			else
			{
				mUpdateCnt.period = clientSpecialConf.FightPowerHelpHighLvTime * 1000;
			}
		}
	}

	public int GetDialogLimitID(FPType type)
	{
		int result = 0;
		switch (type)
		{
		case FPType.EQUIP:
			result = 7;
			break;
		case FPType.GEM:
			result = 12;
			break;
		case FPType.MOUNT:
			result = 17;
			break;
		case FPType.SERVANT:
			result = 3;
			break;
		case FPType.SKILL:
			result = 22;
			break;
		case FPType.WING:
			result = 18;
			break;
		}
		return result;
	}

	public int getStarNum(FPType type)
	{
		int fightPowerStarLength = getFightPowerStarLength(type);
		float fightPowerDiffer = getFightPowerDiffer(type);
		if (fightPowerStarLength == 0)
		{
			return 5;
		}
		if (fightPowerDiffer <= (float)(-(fightPowerStarLength * 2)))
		{
			return 0;
		}
		if (fightPowerDiffer <= (float)(-fightPowerStarLength) && fightPowerDiffer > (float)(-(fightPowerStarLength * 2)))
		{
			return 1;
		}
		if (fightPowerDiffer <= 0f && fightPowerDiffer > (float)(-fightPowerStarLength))
		{
			return 2;
		}
		if (fightPowerDiffer <= (float)fightPowerStarLength && fightPowerDiffer > 0f)
		{
			return 3;
		}
		if (fightPowerDiffer <= (float)(fightPowerStarLength * 2) && fightPowerDiffer > (float)fightPowerStarLength)
		{
			return 4;
		}
		if (fightPowerDiffer > (float)(fightPowerStarLength * 2))
		{
			return 5;
		}
		return 0;
	}

	public void setFPDifferList()
	{
		mFightPowerDifferList = new Dictionary<FPType, float>();
		for (int i = 0; i < 6; i++)
		{
			float fightPowerDiffer = getFightPowerDiffer((FPType)i);
			mFightPowerDifferList.Add((FPType)i, fightPowerDiffer);
		}
		mFightPowerDifferList = mFightPowerDifferList.OrderBy((KeyValuePair<FPType, float> o) => o.Value).ToDictionary((KeyValuePair<FPType, float> o) => o.Key, (KeyValuePair<FPType, float> p) => p.Value);
	}

	public int getFightMyPower(FPType type)
	{
		return mFightPower[type];
	}

	private float getFightPowerDiffer(FPType type)
	{
		int fightPowerNorm = getFightPowerNorm(type);
		return (float)(getFightMyPower(type) - fightPowerNorm) * getFightPowerWeight(type);
	}

	private int getFightPowerNorm(FPType type)
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (uiDataFPHelper != null && hostPlayerLevel >= 1 && uiDataFPHelper.Count >= hostPlayerLevel && uiDataFPHelper[hostPlayerLevel - 1] != null)
		{
			switch (type)
			{
			case FPType.EQUIP:
				return uiDataFPHelper[hostPlayerLevel - 1].equipFP;
			case FPType.GEM:
				return uiDataFPHelper[hostPlayerLevel - 1].gemFP;
			case FPType.MOUNT:
				return uiDataFPHelper[hostPlayerLevel - 1].mountFP;
			case FPType.SERVANT:
				return uiDataFPHelper[hostPlayerLevel - 1].servantFP;
			case FPType.SKILL:
				return uiDataFPHelper[hostPlayerLevel - 1].skillFP;
			case FPType.WING:
				return uiDataFPHelper[hostPlayerLevel - 1].wingFP;
			default:
				return 0;
			}
		}
		return 0;
	}

	private float getFightPowerWeight(FPType type)
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (uiDataFPHelper != null && hostPlayerLevel >= 1 && uiDataFPHelper.Count >= hostPlayerLevel && uiDataFPHelper[hostPlayerLevel - 1] != null)
		{
			switch (type)
			{
			case FPType.EQUIP:
				return uiDataFPHelper[hostPlayerLevel - 1].equipFPWeight;
			case FPType.GEM:
				return uiDataFPHelper[hostPlayerLevel - 1].gemFPWeight;
			case FPType.MOUNT:
				return uiDataFPHelper[hostPlayerLevel - 1].mountFPWeight;
			case FPType.SERVANT:
				return uiDataFPHelper[hostPlayerLevel - 1].servantFPWeight;
			case FPType.SKILL:
				return uiDataFPHelper[hostPlayerLevel - 1].skillFPWeight;
			case FPType.WING:
				return uiDataFPHelper[hostPlayerLevel - 1].wingFPWeight;
			default:
				return 0f;
			}
		}
		return 0f;
	}

	private int getFightPowerStarLength(FPType type)
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (uiDataFPHelper != null && hostPlayerLevel >= 1 && uiDataFPHelper.Count >= hostPlayerLevel && uiDataFPHelper[hostPlayerLevel - 1] != null)
		{
			switch (type)
			{
			case FPType.EQUIP:
				return uiDataFPHelper[hostPlayerLevel - 1].equipFPStarLength;
			case FPType.GEM:
				return uiDataFPHelper[hostPlayerLevel - 1].gemFPStarLength;
			case FPType.MOUNT:
				return uiDataFPHelper[hostPlayerLevel - 1].mountFPStarLength;
			case FPType.SERVANT:
				return uiDataFPHelper[hostPlayerLevel - 1].servantFPStarLength;
			case FPType.SKILL:
				return uiDataFPHelper[hostPlayerLevel - 1].skillFPStarLength;
			case FPType.WING:
				return uiDataFPHelper[hostPlayerLevel - 1].wingFPStarLength;
			default:
				return 0;
			}
		}
		return 0;
	}

	private bool CanShowDialog(OpenType type)
	{
		if (UEGlobal.GetDungeon() == null)
		{
			return false;
		}
		switch (type)
		{
		case OpenType.REVIVE:
		{
			UEWorld curWorld = UEGlobal.GetCurWorld();
			if (curWorld != null && curWorld.InstanceID == 177)
			{
				return false;
			}
			return true;
		}
		case OpenType.DUNGEON:
			if ((UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && (UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.SINGLE || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.TEAM || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BLOODARENA)) || UEPlayerUtil.IsHostInChaosMazeMap())
			{
				return false;
			}
			return true;
		case OpenType.PKLOSE3V3:
			if (UEGlobal.IsServerCentral() || UEPlayerUtil.IsHostInChaosMazeMap())
			{
				return false;
			}
			return true;
		case OpenType.PKLOSEPVP:
			if ((UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.PVP) || UEPlayerUtil.IsHostInChaosMazeMap())
			{
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	public void setOpenType(OpenType type, object param = null)
	{
		switch (type)
		{
		case OpenType.REVIVE:
			if (mOpenType == OpenType.NOTTRIGGER && (param == null || (int)param != 1))
			{
				mOpenType = type;
			}
			break;
		case OpenType.DUNGEON:
			mOpenType = type;
			break;
		case OpenType.PKLOSE3V3:
			mOpenType = type;
			break;
		case OpenType.PKLOSEPVP:
			mOpenType = type;
			break;
		}
	}

	public void Tick(uint delTime)
	{
		if (mOpenType != OpenType.NOTTRIGGER)
		{
			if (isCool)
			{
				mOpenType = OpenType.NOTTRIGGER;
			}
			else if (CanShowDialog(mOpenType))
			{
				mOpenType = OpenType.NOTTRIGGER;
				isCool = true;
				UEGlobal.GetUIMan().OpenDialog<DlgFightPointNotice>();
			}
		}
		if (isCool && mUpdateCnt != null)
		{
			mUpdateCnt.IncCounter(delTime);
			if (mUpdateCnt.IsFull())
			{
				isCool = false;
				mUpdateCnt.Reset();
			}
		}
		if (UEGlobal.IsServerCentral() || UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.GetUIMan().CloseDialog<DlgFightPointNotice>();
		}
	}
}
