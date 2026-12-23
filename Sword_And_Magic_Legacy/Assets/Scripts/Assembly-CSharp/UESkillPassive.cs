public class UESkillPassive : UESkillBase
{
	private CHARACTER_CLASS_CONFIG.PASSIVE_SKILL mConf;

	private int level;

	public UESkillPassive(CHARACTER_CLASS_CONFIG.PASSIVE_SKILL conf)
	{
		mConf = conf;
	}

	public override int GetSkillID()
	{
		if (mConf != null)
		{
			return mConf.skill_id;
		}
		return 0;
	}

	public override bool IsRune()
	{
		return false;
	}

	public void SetSkillLevel(int level)
	{
		this.level = level;
	}

	public override int GetSkillLevel()
	{
		return level;
	}

	public CHARACTER_CLASS_CONFIG.PASSIVE_SKILL GetConf()
	{
		return mConf;
	}

	public override int GetPreSkillID()
	{
		if (mConf != null)
		{
			return mConf.premise_skill_id;
		}
		return -1;
	}

	public override int GetPreSkillLevel()
	{
		if (UEGlobal.GetPassiveSkillMan() != null)
		{
			return UEGlobal.GetPassiveSkillMan().GetSkillLevel(GetPreSkillID());
		}
		return -1;
	}

	public override int GetNeedPreSkillLevel()
	{
		if (mConf != null)
		{
			return mConf.premise_skill_level;
		}
		return -1;
	}

	public override bool CanUpgrade()
	{
		if (IsInHerentSkills())
		{
			return false;
		}
		CHARACTER_CLASS_CONFIG.PASSIVE_SKILL conf = GetConf();
		int preSkillLevel = GetPreSkillLevel();
		long upgradeCostMoney = GetUpgradeCostMoney();
		int upgradeCostLeagueContribute = GetUpgradeCostLeagueContribute();
		if (preSkillLevel >= 0 && preSkillLevel >= GetNeedPreSkillLevel() && GetSkillLevel() < UEGlobal.GetHostPlayer().Level && GetSkillLevel() < GetMaxLevelLimit() && ((upgradeCostMoney >= 0 && UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(upgradeCostMoney)) || (upgradeCostLeagueContribute > 0 && UEGlobal.GetHostUsingContribute() > upgradeCostLeagueContribute)))
		{
			return true;
		}
		return false;
	}

	public override bool CanUnlock()
	{
		if (!IsLocked())
		{
			return false;
		}
		if (IsInHerentSkills())
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() != null)
		{
			return UEGlobal.GetHostPlayer().Level >= GetUnlockLevel() && CanUpgrade();
		}
		return false;
	}

	public int GetMaxLevelLimit()
	{
		if (mConf != null && UEGlobal.GetPassiveSkillMan() != null)
		{
			return mConf.related_skill_enhance_lvl * (1 + UEGlobal.GetPassiveSkillMan().GetSkillLevel(mConf.related_skill_id));
		}
		return -1;
	}

	public bool IsInHerentSkills()
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (mConf != null && clientSpecialConf != null && clientSpecialConf.ProfessionTempPassiveSkillId1 != null && clientSpecialConf.ProfessionTempPassiveSkillId2 != null)
		{
			for (int i = 0; i < clientSpecialConf.ProfessionTempPassiveSkillId1.Length; i++)
			{
				if (mConf.skill_id == clientSpecialConf.ProfessionTempPassiveSkillId1[i])
				{
					return true;
				}
			}
			for (int j = 0; j < clientSpecialConf.ProfessionTempPassiveSkillId2.Length; j++)
			{
				if (mConf.skill_id == clientSpecialConf.ProfessionTempPassiveSkillId2[j])
				{
					return true;
				}
			}
		}
		return false;
	}
}
