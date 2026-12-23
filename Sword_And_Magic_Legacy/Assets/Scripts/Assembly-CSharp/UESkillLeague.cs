public class UESkillLeague : UESkillBase
{
	private int mLevel;

	private LEAGUE_CONFIG.league_skill mLeagueSkillConf;

	public UESkillLeague(LEAGUE_CONFIG.league_skill league_skill)
	{
		mLeagueSkillConf = league_skill;
	}

	public override int GetSkillID()
	{
		if (mLeagueSkillConf != null)
		{
			return (int)mLeagueSkillConf.skill_id;
		}
		return 0;
	}

	public override bool IsRune()
	{
		return false;
	}

	public override int GetSkillLevel()
	{
		return mLevel;
	}

	public void SetSkillLevel(int skillLevel)
	{
		mLevel = skillLevel;
	}

	public bool IsActive()
	{
		return false;
	}

	public int GetMaxLevelLimit()
	{
		if (UEGlobal.GetSkillLeagueMan() != null)
		{
			return UEGlobal.GetSkillLeagueMan().GetLeagueSkillLevelLimit();
		}
		return int.MaxValue;
	}

	public LEAGUE_CASTES GetNeedLeagueCaste()
	{
		if (mLeagueSkillConf != null)
		{
			return (LEAGUE_CASTES)mLeagueSkillConf.require_league_caste;
		}
		return LEAGUE_CASTES.CASTE_RESERVE;
	}

	public uint GetActiveBuffID()
	{
		if (mLeagueSkillConf != null)
		{
			return mLeagueSkillConf.buff_id;
		}
		return 0u;
	}

	public override bool IsLocked()
	{
		if (base.IsLocked())
		{
			return true;
		}
		if (UEGlobal.GetHostPlayer() != null)
		{
			return !UEGlobal.GetHostPlayer().DoHaveBuff(GetActiveBuffID());
		}
		return false;
	}

	public override bool CanUnlock()
	{
		return false;
	}

	public bool IsBreak()
	{
		return GetUpgradeCostItemNum() > 0;
	}

	public override bool CanUpgrade()
	{
		int skillLevel = GetSkillLevel();
		int num = skillLevel + 1;
		if (num < 1 || num > UESkill.GetSkillLevelMax((uint)GetSkillID()) || num <= skillLevel || num > GetMaxLevelLimit())
		{
			return false;
		}
		if (UEGlobal.GetHostUsingContribute() < GetUpgradeCostLeagueContribute())
		{
			return false;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (hostPack != null)
		{
			int itemTotalNum = hostPack.GetItemTotalNum((uint)GetUpgradeCostItemID());
			if (itemTotalNum < GetUpgradeCostItemNum())
			{
				return false;
			}
		}
		return true;
	}

	public override bool IsUpgradeToMaxLevel()
	{
		return UESkillUtility.IsUpgradeToMaxLevel(GetSkillID(), GetSkillLevel(), UESkillUtility.UpgradeCheckType.LeagueRepu);
	}
}
