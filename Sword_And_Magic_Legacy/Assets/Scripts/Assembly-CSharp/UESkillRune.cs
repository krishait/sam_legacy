public class UESkillRune : UESkillBase
{
	public int btnId;

	public int skillType;

	public int runePos;

	private bool mIsRune;

	public int branch;

	private RuneSkill mRuneSkill;

	public void SetRuneSkill(RuneSkill runeSkill)
	{
		mRuneSkill = runeSkill;
	}

	public void SetIsRune(bool isRune)
	{
		mIsRune = isRune;
	}

	public override bool IsLocked()
	{
		return UEGlobal.GetSkillRuneMan() == null || UEGlobal.GetSkillRuneMan().IsSkillLocked(branch, GetDefaultSkillID());
	}

	public override bool IsActived()
	{
		return UEGlobal.GetSkillRuneMan() != null && UEGlobal.GetSkillRuneMan().IsRuneActived(branch, GetDefaultSkillID(), skillType);
	}

	public override int GetSkillLevel()
	{
		int skillID = GetSkillID();
		if (skillID == GetDefaultSkillID())
		{
			return (UEGlobal.GetSkillRuneMan() != null) ? UEGlobal.GetSkillRuneMan().GetSkillLevel(branch, skillID) : 0;
		}
		return (UEGlobal.GetHostUserSkill() != null) ? UEGlobal.GetHostUserSkill().GetSkillLevel(skillID) : 0;
	}

	public override int GetSkillID()
	{
		int defaultSkillID = GetDefaultSkillID();
		if (!IsRune())
		{
			return defaultSkillID;
		}
		if (UEGlobal.GetSkillRuneMan() == null || UEGlobal.GetHostUserSkill() == null)
		{
			return defaultSkillID;
		}
		if (mRuneSkill.postSkillIDs == null || mRuneSkill.postSkillIDs.Length == 0)
		{
			return defaultSkillID;
		}
		if (!UESkillUtility.IsUpgradeToMaxLevel(defaultSkillID, UEGlobal.GetSkillRuneMan().GetSkillLevel(branch, defaultSkillID)))
		{
			return defaultSkillID;
		}
		for (int i = 0; i < mRuneSkill.postSkillIDs.Length; i++)
		{
			if (i == mRuneSkill.postSkillIDs.Length - 1)
			{
				return mRuneSkill.postSkillIDs[i];
			}
			if (!UESkillUtility.IsUpgradeToMaxLevel(mRuneSkill.postSkillIDs[i], UEGlobal.GetHostUserSkill().GetSkillLevel(mRuneSkill.postSkillIDs[i])))
			{
				return mRuneSkill.postSkillIDs[i];
			}
		}
		return defaultSkillID;
	}

	public int GetDefaultSkillID()
	{
		if (mRuneSkill != null && mRuneSkill.skillCellList != null && mRuneSkill.skillCellList.Count > 0)
		{
			return mRuneSkill.skillCellList[0].skillId;
		}
		return 0;
	}

	public override bool IsRune()
	{
		return mIsRune;
	}
}
