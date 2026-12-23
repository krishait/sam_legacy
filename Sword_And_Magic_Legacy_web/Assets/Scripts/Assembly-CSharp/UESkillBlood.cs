public class UESkillBlood : UESkillBase
{
	private CHARACTER_CLASS_CONFIG.BLOOD_SKILL mSkillConf;

	private bool isRune;

	private int level;

	public bool Active { get; set; }

	public UESkillBlood(CHARACTER_CLASS_CONFIG.BLOOD_SKILL skillConf, bool bRune)
	{
		mSkillConf = skillConf;
		isRune = bRune;
	}

	public override bool IsRune()
	{
		return isRune;
	}

	public override int GetSkillID()
	{
		if (mSkillConf != null)
		{
			return mSkillConf.skill_id;
		}
		return 0;
	}

	public override int GetSkillLevel()
	{
		return level;
	}

	public void SetSkillLevel(int skillLevel)
	{
		if (skillLevel != level)
		{
			level = skillLevel;
		}
	}

	public override int GetPreSkillID()
	{
		if (mSkillConf != null)
		{
			return mSkillConf.premise_skill_id;
		}
		return 0;
	}

	public override int GetPreSkillLevel()
	{
		if (UEGlobal.GetSkillBloodMan() != null)
		{
			return UEGlobal.GetSkillBloodMan().GetSkillLevel(GetPreSkillID());
		}
		return -1;
	}

	public override int GetNeedPreSkillLevel()
	{
		if (mSkillConf != null)
		{
			return mSkillConf.premise_skill_level;
		}
		return 0;
	}

	public int GetMaxLevelLimit()
	{
		return UESkill.GetSkillLevelMax((uint)mSkillConf.skill_id);
	}
}
