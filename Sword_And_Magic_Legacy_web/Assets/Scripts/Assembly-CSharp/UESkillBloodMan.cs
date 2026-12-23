public class UESkillBloodMan
{
	private UESkillBlood[] mBloodSkills;

	private CHARACTER_CLASS_CONFIG mConf;

	private DlgSkillPerfusion.SkillPerfusionInfo curSkillPerfusionInfo = new DlgSkillPerfusion.SkillPerfusionInfo();

	private BLOOD_PERFUSION_CONFIG mconfig;

	private bool isWaitingCmd;

	private BLOOD_PERFUSION_CONFIG perfusion_config
	{
		get
		{
			if (mconfig == null)
			{
				DATA_TYPE dt;
				mconfig = UEGlobal.GetDataMan().GetData(10603u, ID_SPACE.ID_SPACE_CONFIG, out dt) as BLOOD_PERFUSION_CONFIG;
				return mconfig;
			}
			return mconfig;
		}
	}

	public bool Init()
	{
		curSkillPerfusionInfo.cur_skill_type = -1;
		return true;
	}

	public void InitSkillPerfusion()
	{
		curSkillPerfusionInfo.cur_skill_type = -1;
		isWaitingCmd = true;
		UEC2SCmd.SkillPerfusion(0, -1);
	}

	public void InitSkillMap(UEGSS2CHostSkillData.SkillData[] data)
	{
		InitBloodSkills();
		for (int i = 0; i < data.Length; i++)
		{
			if (UEGlobal.GetSkillMan().IsPassiveSkill((uint)data[i].idSkill))
			{
				UESkillBlood skillByID = GetSkillByID(data[i].idSkill);
				if (skillByID != null)
				{
					skillByID.SetSkillLevel(data[i].level);
					skillByID.Active = (skillByID.IsRune() ? true : false);
				}
			}
		}
	}

	public UESkillBlood[] GetSkills()
	{
		UESkillBlood[] array = new UESkillBlood[mConf.blood_skill_stage_num];
		int num = 0;
		for (int i = 0; i < mBloodSkills.Length; i++)
		{
			if (!mBloodSkills[i].IsRune())
			{
				array[num] = mBloodSkills[i];
				num++;
			}
		}
		return array;
	}

	public void InitSpareSkill(UEGSS2CSpareBloodSkills.SkillData[] data)
	{
		for (int i = 0; i < data.Length; i++)
		{
			if (UEGlobal.GetSkillMan().IsPassiveSkill((uint)data[i].id))
			{
				UESkillBlood skillByID = GetSkillByID(data[i].id);
				if (skillByID != null)
				{
					skillByID.SetSkillLevel(data[i].level);
					skillByID.Active = false;
				}
			}
		}
	}

	public void OnBloodPerfusionCmd(UEGSS2CBloodPerfusionInfo cmd)
	{
		if (cmd != null && cmd.cur_skill_type == cmd.choose_skill_type)
		{
			isWaitingCmd = false;
			curSkillPerfusionInfo.cur_skill_type = cmd.cur_skill_type;
			curSkillPerfusionInfo.cur_choose_skill_addon = cmd.choose_skill_addon;
			curSkillPerfusionInfo.cur_choose_skill_perfusion_times = cmd.choose_skill_perfusion_times;
			curSkillPerfusionInfo.cur_choose_skill_type = cmd.choose_skill_type;
			curSkillPerfusionInfo.cur_perfusion_value = cmd.cur_perfusion_value;
			curSkillPerfusionInfo.last_refresh_skill_time = cmd.last_refresh_skill_time;
		}
	}

	private bool InitBloodSkills()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			mConf = UEDataUtil.GetCharacterClassConfig(UEGlobal.GetHostPlayer().Profession);
		}
		if (mConf != null)
		{
			mBloodSkills = new UESkillBlood[GetBloodSkillNum()];
			for (int i = 0; i < mBloodSkills.Length; i++)
			{
				if (i >= 0 && i < mConf.blood_skill.Length)
				{
					mBloodSkills[i] = new UESkillBlood(mConf.blood_skill[i], i % (GetRuneNum() + 1) != 0);
				}
			}
		}
		return true;
	}

	public void Tick(uint delTime)
	{
		UpdateSkillPerfusionTime();
	}

	public int GetStageNum()
	{
		if (mConf != null)
		{
			return mConf.blood_skill_stage_num;
		}
		return -1;
	}

	public int GetRuneNum()
	{
		if (mConf != null)
		{
			return mConf.blood_skill_rune_num;
		}
		return -1;
	}

	public int GetBloodSkillNum()
	{
		return GetStageNum() * (GetRuneNum() + 1);
	}

	public UESkillBlood GetSkillByID(int skillID)
	{
		if (mBloodSkills != null)
		{
			for (int i = 0; i < mBloodSkills.Length; i++)
			{
				if (mBloodSkills[i].GetSkillID() == skillID)
				{
					return mBloodSkills[i];
				}
			}
		}
		return null;
	}

	public UESkillBlood GetBloodSkillByIndex(int index)
	{
		if (mBloodSkills != null && index >= 0 && index < mBloodSkills.Length)
		{
			return mBloodSkills[index];
		}
		return null;
	}

	public int GetSkillLevel(int skillId)
	{
		UESkillBlood skillByID = GetSkillByID(skillId);
		if (skillByID == null)
		{
			return 0;
		}
		return skillByID.GetSkillLevel();
	}

	public void LearnSkillRe(ushort skillId, int level)
	{
		UESkillBlood skillByID = GetSkillByID(skillId);
		if (skillByID == null)
		{
			return;
		}
		skillByID.SetSkillLevel(level);
		DlgSkillBlood dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillBlood>();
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

	public bool IsRuneActived(int skillId)
	{
		UESkillBlood skillByID = GetSkillByID(skillId);
		if (skillByID == null)
		{
			return false;
		}
		return skillByID.IsRune() && skillByID.IsActived();
	}

	public uint GetRelateRune(uint runeID)
	{
		if (mConf == null)
		{
			return 0u;
		}
		UESkillBlood skillByID = GetSkillByID((int)runeID);
		if (skillByID == null)
		{
			return 0u;
		}
		for (int i = 0; i < mConf.blood_skill.Length; i++)
		{
			if (skillByID.GetPreSkillID() == mConf.blood_skill[i].premise_skill_id && skillByID.GetSkillID() != mConf.blood_skill[i].skill_id)
			{
				return (uint)mConf.blood_skill[i].skill_id;
			}
		}
		return 0u;
	}

	public bool CanUnlockOrUpgrade()
	{
		for (int i = 0; i < mBloodSkills.Length; i++)
		{
			if (mBloodSkills[i] != null && mBloodSkills[i].CanUnlockOrUpgrade())
			{
				return true;
			}
		}
		return false;
	}

	public bool CanDoSkillPerfusion()
	{
		return IsCanFuse();
	}

	private bool IsCanFuse()
	{
		if (curSkillPerfusionInfo == null || curSkillPerfusionInfo.cur_skill_type < 0)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		num2 = UEGlobal.GetHostPlayer().Branch;
		num2 = ((num2 > 0) ? (num2 - 1) : 0);
		num = UEGlobal.GetHostPlayer().Profession;
		num = ((num > 0) ? (num - 1) : 0);
		if (perfusion_config == null)
		{
			return false;
		}
		int num3 = num * 2 + num2;
		float[] filling_level_coefficient = perfusion_config.filling_level_coefficient;
		float[] filling_times_coefficient = perfusion_config.filling_times_coefficient;
		if (filling_level_coefficient == null || filling_times_coefficient == null || filling_level_coefficient.Length <= 2 || filling_times_coefficient.Length <= 2)
		{
			return false;
		}
		int perfusionLevel = GetPerfusionLevel(curSkillPerfusionInfo.cur_choose_skill_addon);
		int num4 = perfusionLevel - 1;
		for (int i = 0; i < 2; i++)
		{
			if (num3 >= 0 && perfusion_config != null && perfusion_config.costItems[i] != null && perfusion_config.costItems[i].id != null && num3 < perfusion_config.costItems[i].id.Length)
			{
				int num5 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)perfusion_config.costItems[i].id[num3]) : 0);
				int num6 = (int)((float)perfusion_config.costItems[i].num * (1f + filling_times_coefficient[i] * (float)curSkillPerfusionInfo.cur_choose_skill_perfusion_times + filling_level_coefficient[i] * (float)perfusionLevel) + 0.501f);
				if (num5 < num6)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		long num7 = (int)((float)perfusion_config.perfusion_cost_money * (1f + filling_times_coefficient[2] * (float)curSkillPerfusionInfo.cur_choose_skill_perfusion_times + filling_level_coefficient[2] * (float)perfusionLevel) + 0.501f);
		long money = UEGlobal.GetHostTreasure().Money;
		if (num7 > money)
		{
			return false;
		}
		if (curSkillPerfusionInfo != null && curSkillPerfusionInfo.cur_perfusion_value == perfusion_config.max_filling_value)
		{
			return false;
		}
		int max_addon = perfusion_config.fillingLevelUps[perfusion_config.fillingLevelUps.Length - 1].max_addon;
		if (curSkillPerfusionInfo.cur_choose_skill_addon >= max_addon)
		{
			return false;
		}
		return true;
	}

	private bool IsCanPerfusion()
	{
		if (curSkillPerfusionInfo == null)
		{
			return false;
		}
		if (perfusion_config == null)
		{
			return false;
		}
		int max_addon = perfusion_config.fillingLevelUps[perfusion_config.fillingLevelUps.Length - 1].max_addon;
		if (curSkillPerfusionInfo.cur_choose_skill_addon >= max_addon)
		{
			return false;
		}
		if (curSkillPerfusionInfo.cur_perfusion_value == 0)
		{
			return false;
		}
		return true;
	}

	private int GetPerfusionLevel(int value)
	{
		if (perfusion_config == null)
		{
			return 1;
		}
		for (int i = 0; i < perfusion_config.fillingLevelUps.Length; i++)
		{
			int max_addon = perfusion_config.fillingLevelUps[i].max_addon;
			if (value <= max_addon)
			{
				return i + 1;
			}
		}
		return perfusion_config.fillingLevelUps.Length;
	}

	private void UpdateSkillPerfusionTime()
	{
		DlgSkillPerfusion dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillPerfusion>();
		if (!(dialog != null) && perfusion_config != null && curSkillPerfusionInfo != null && curSkillPerfusionInfo.cur_skill_type >= 0 && !isWaitingCmd)
		{
			int num = perfusion_config.refresh_skill_type_interval + curSkillPerfusionInfo.last_refresh_skill_time;
			int num2 = num - UEGlobal.GetGame().GetCurServStampTime();
			if (num2 < 0)
			{
				isWaitingCmd = true;
				UEC2SCmd.SkillPerfusion(0, -1);
			}
		}
	}
}
