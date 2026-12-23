using UEEngine;

public abstract class UESkillBase
{
	public abstract int GetSkillID();

	public virtual int GetPreSkillID()
	{
		return -1;
	}

	public virtual int GetPreSkillLevel()
	{
		return -1;
	}

	public virtual int GetNeedPreSkillLevel()
	{
		return -1;
	}

	public abstract bool IsRune();

	public long GetUpgradeCostMoney()
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn();
		if (skillLearn != null)
		{
			int num = GetSkillLevel() - 1;
			if (num >= 0 && num < skillLearn.upgradeMoney.Length)
			{
				return skillLearn.upgradeMoney[num];
			}
		}
		return 0L;
	}

	public int GetUnlockCostMoney()
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn();
		if (skillLearn != null)
		{
			return skillLearn.init_unlock_money;
		}
		return 0;
	}

	public uint GetUnlockCostItemId()
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn();
		if (skillLearn != null)
		{
			return (uint)skillLearn.init_unlock_tool_id;
		}
		UELogMan.LogError("技能符文配置错误道具未填写");
		return 0u;
	}

	public int GetUnlockCostItemNum()
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn();
		if (skillLearn != null)
		{
			return skillLearn.init_unlock_tool_num;
		}
		UELogMan.LogError("技能符文配置错误道具未填写");
		return -1;
	}

	public int GetUnlockLevel()
	{
		return UESkillUtility.GetUnlockLevel(GetSkillID());
	}

	public virtual int GetSkillLevel()
	{
		return 0;
	}

	public int GetUpgradeCostItemID()
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn();
		if (skillLearn != null)
		{
			return skillLearn.upgrade_tool_id;
		}
		UELogMan.LogError("技能符文配置错误道具未填写");
		return 0;
	}

	public int GetUpgradeCostItemNum()
	{
		return UESkillUtility.GetUpgradeCostItemNum(GetSkillID(), GetSkillLevel());
	}

	public virtual bool IsUpgradeToMaxLevel()
	{
		return UESkillUtility.IsUpgradeToMaxLevel(GetSkillID(), GetSkillLevel());
	}

	public virtual bool IsLocked()
	{
		return GetSkillLevel() == 0;
	}

	public virtual bool IsActived()
	{
		return false;
	}

	public void GetDesc(out string desc, out string compDesc, out string name, out string attackType, out string actionName, out string postion, out bool useDetail, out string descDetail)
	{
		UESkill.GetDesc(GetSkillID(), GetSkillLevel(), out desc, out compDesc, out name, out attackType, out actionName, out postion, out useDetail, out descDetail);
	}

	public SkillExpTypes.SKILL_LEARN GetSkillLearn()
	{
		return UESkillUtility.GetSkillLearn((uint)GetSkillID());
	}

	public virtual bool CanUnlock()
	{
		if (!IsLocked())
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level < GetUnlockLevel())
		{
			return false;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (hostPack != null)
		{
			int itemTotalNum = hostPack.GetItemTotalNum(GetUnlockCostItemId());
			if (UEGlobal.GetHostTreasure() == null || !UEGlobal.GetHostTreasure().CheckMoney(GetUnlockCostMoney()) || itemTotalNum < GetUnlockCostItemNum())
			{
				return false;
			}
		}
		if (GetPreSkillLevel() < GetNeedPreSkillLevel())
		{
			return false;
		}
		return true;
	}

	public virtual bool CanUpgrade()
	{
		int skillLevel = GetSkillLevel();
		int num = skillLevel + 1;
		if (num < 1 || num > UESkill.GetSkillLevelMax((uint)GetSkillID()) || num <= skillLevel || num > UEGlobal.GetHostPlayerLevel())
		{
			return false;
		}
		if (UEGlobal.GetHostTreasure() == null || !UEGlobal.GetHostTreasure().CheckMoney(GetUpgradeCostMoney()))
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

	public bool CanUnlockOrUpgrade()
	{
		if (IsLocked())
		{
			return CanUnlock();
		}
		return CanUpgrade();
	}

	public int GetUpgradeCostLeagueContribute()
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn();
		if (skillLearn == null)
		{
			return 0;
		}
		int num = GetSkillLevel() - 1;
		int result = 0;
		if (num >= 0 && num < skillLearn.upgradeContribute.Length)
		{
			result = skillLearn.upgradeContribute[num];
		}
		return result;
	}
}
