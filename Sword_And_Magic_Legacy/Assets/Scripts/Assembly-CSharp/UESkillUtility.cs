using UEEngine;

public class UESkillUtility
{
	public enum UpgradeCheckType
	{
		Money = 0,
		LeagueRepu = 1,
		Item = 2
	}

	public static SkillExpTypes.SKILL_LEARN GetSkillLearn(uint skill_id)
	{
		SkillExpTypes.SKILL_ESSENCE essence = UEGlobal.GetSkillMan().GetEssence(skill_id);
		if (essence != null)
		{
			if (essence.learn_id == 0)
			{
				UELogMan.LogError("GetSkillLearn Error: skillEssence.learn_id <= 0 , skillEssence.id == " + essence.id);
				return null;
			}
			return UEGlobal.GetSkillMan().GetLearn(essence.learn_id);
		}
		return null;
	}

	public static int GetUnlockLevel(int skillId)
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn((uint)skillId);
		if (skillLearn != null)
		{
			return skillLearn.init_unlock_level;
		}
		return -1;
	}

	public static bool IsUpgradeToMaxLevel(int skillId, int skillLevel, UpgradeCheckType checkType = UpgradeCheckType.Item)
	{
		if (skillLevel <= 0)
		{
			return false;
		}
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn((uint)skillId);
		int num = skillLevel - 1;
		switch (checkType)
		{
		case UpgradeCheckType.Item:
			if (num >= 0 && num < skillLearn.upgradetool_num.Length)
			{
				return skillLearn.upgradetool_num[num] == 0;
			}
			break;
		case UpgradeCheckType.Money:
			if (num >= 0 && num < skillLearn.upgradeMoney.Length)
			{
				return skillLearn.upgradeMoney[num] == 0;
			}
			break;
		case UpgradeCheckType.LeagueRepu:
			if (num >= 0 && num < skillLearn.upgradeContribute.Length)
			{
				return skillLearn.upgradeContribute[num] == 0;
			}
			break;
		}
		return true;
	}

	public static int GetUpgradeCostItemNum(int skillId, int skillLevel)
	{
		SkillExpTypes.SKILL_LEARN skillLearn = GetSkillLearn((uint)skillId);
		int num = skillLevel - 1;
		if (num >= 0 && num < skillLearn.upgradetool_num.Length)
		{
			return skillLearn.upgradetool_num[num];
		}
		return 0;
	}
}
