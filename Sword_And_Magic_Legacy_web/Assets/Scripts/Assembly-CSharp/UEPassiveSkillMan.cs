public class UEPassiveSkillMan
{
	public const int SPECIAL_PASSIVE_SKILL_COUNT = 2;

	public const int PASSIVE_SKILL_COUNT = 10;

	public UESkillPassive[] mPassiveSkills { get; set; }

	public UEPassiveSkillMan()
	{
		mPassiveSkills = new UESkillPassive[12];
	}

	public bool Init()
	{
		return true;
	}

	public void InitSkillMap(UEGSS2CHostSkillData.SkillData[] data)
	{
		InitPassiveSkills(UEGlobal.GetHostPlayer().Profession);
		for (int i = 0; i < data.Length; i++)
		{
			if (UEGlobal.GetSkillMan().IsPassiveSkill((uint)data[i].idSkill))
			{
				UESkillPassive skillByID = GetSkillByID(data[i].idSkill);
				if (skillByID != null)
				{
					skillByID.SetSkillLevel(data[i].level);
				}
			}
		}
	}

	public UESkillPassive GetSkillByID(int skillID)
	{
		if (mPassiveSkills != null)
		{
			for (int i = 0; i < mPassiveSkills.Length; i++)
			{
				if (mPassiveSkills[i] != null && mPassiveSkills[i].GetSkillID() == skillID)
				{
					return mPassiveSkills[i];
				}
			}
		}
		return null;
	}

	public UESkillPassive GetSkillByIndex(int index)
	{
		if (mPassiveSkills != null && index >= 0 && index < mPassiveSkills.Length)
		{
			return mPassiveSkills[index];
		}
		return null;
	}

	private bool InitPassiveSkills(int prof)
	{
		CHARACTER_CLASS_CONFIG characterClassConfig = UEDataUtil.GetCharacterClassConfig(prof);
		if (characterClassConfig != null)
		{
			for (int i = 0; i < 10; i++)
			{
				mPassiveSkills[i] = new UESkillPassive(characterClassConfig.passive_skill[i]);
			}
			UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
			if (clientSpecialConf != null)
			{
				if (clientSpecialConf != null && clientSpecialConf.ProfessionTempPassiveSkillId1 != null && clientSpecialConf.ProfessionTempPassiveSkillId1.Length > prof && prof >= 0)
				{
					CHARACTER_CLASS_CONFIG.PASSIVE_SKILL pASSIVE_SKILL = new CHARACTER_CLASS_CONFIG.PASSIVE_SKILL();
					pASSIVE_SKILL.skill_id = clientSpecialConf.ProfessionTempPassiveSkillId1[prof];
					pASSIVE_SKILL.premise_skill_id = -1;
					pASSIVE_SKILL.premise_skill_level = -1;
					pASSIVE_SKILL.related_skill_id = -1;
					pASSIVE_SKILL.related_skill_enhance_lvl = 0;
					mPassiveSkills[10] = new UESkillPassive(pASSIVE_SKILL);
				}
				if (clientSpecialConf != null && clientSpecialConf.ProfessionTempPassiveSkillId2 != null && clientSpecialConf.ProfessionTempPassiveSkillId2.Length > prof && prof >= 0)
				{
					CHARACTER_CLASS_CONFIG.PASSIVE_SKILL pASSIVE_SKILL2 = new CHARACTER_CLASS_CONFIG.PASSIVE_SKILL();
					pASSIVE_SKILL2.skill_id = clientSpecialConf.ProfessionTempPassiveSkillId2[prof];
					pASSIVE_SKILL2.premise_skill_id = -1;
					pASSIVE_SKILL2.premise_skill_level = -1;
					pASSIVE_SKILL2.related_skill_id = -1;
					pASSIVE_SKILL2.related_skill_enhance_lvl = 0;
					mPassiveSkills[11] = new UESkillPassive(pASSIVE_SKILL2);
				}
			}
		}
		return true;
	}

	public int GetSkillLevel(int skillId)
	{
		UESkillPassive skillByID = GetSkillByID(skillId);
		if (skillByID == null)
		{
			return 0;
		}
		return skillByID.GetSkillLevel();
	}

	public void LearnSkillRe(ushort skillId, int level)
	{
		UESkillPassive skillByID = GetSkillByID(skillId);
		if (skillByID == null)
		{
			return;
		}
		skillByID.SetSkillLevel(level);
		DlgSkillPassive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillPassive>();
		if (dialog != null)
		{
			if (level > 1)
			{
				dialog.playLevelUpSound();
			}
			else
			{
				dialog.playUnlockSound();
			}
		}
	}

	public bool CheckPassiveSkillUpGrade(int offlv)
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		for (int i = 0; i < mPassiveSkills.Length; i++)
		{
			if (mPassiveSkills[i] != null && mPassiveSkills[i].CanUnlockOrUpgrade())
			{
				UESkillPassive skillByID = GetSkillByID(mPassiveSkills[i].GetSkillID());
				if (skillByID == null || skillByID.IsLocked())
				{
					return true;
				}
				if (hostPlayerLevel - skillByID.GetSkillLevel() >= offlv)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsInHerentSkills(int skillId)
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (skillId > 0 && clientSpecialConf != null && clientSpecialConf.ProfessionTempPassiveSkillId1 != null && clientSpecialConf.ProfessionTempPassiveSkillId2 != null)
		{
			for (int i = 0; i < clientSpecialConf.ProfessionTempPassiveSkillId1.Length; i++)
			{
				if (skillId == clientSpecialConf.ProfessionTempPassiveSkillId1[i])
				{
					return true;
				}
			}
			for (int j = 0; j < clientSpecialConf.ProfessionTempPassiveSkillId2.Length; j++)
			{
				if (skillId == clientSpecialConf.ProfessionTempPassiveSkillId2[j])
				{
					return true;
				}
			}
		}
		return false;
	}
}
