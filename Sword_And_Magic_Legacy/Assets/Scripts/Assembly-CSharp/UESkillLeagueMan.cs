using GNET.Common;
using GNET.Rpcdata;

public class UESkillLeagueMan
{
	public class LeagueWelfare
	{
		private LEAGUE_CASTES mCaste;

		private LEAGUE_CONFIG.league_caste_skill_item mConf;

		private int mLeftItemNum;

		public LeagueWelfare(LEAGUE_CASTES caste, LEAGUE_CONFIG.league_caste_skill_item conf)
		{
			mCaste = caste;
			mConf = conf;
		}

		public uint GetItemID()
		{
			if (UEGlobal.GetSkillLeagueMan() != null)
			{
				return UEGlobal.GetSkillLeagueMan().GetBreakItemID();
			}
			return 0u;
		}

		public int GetItemCount()
		{
			if (mConf != null)
			{
				return mConf.item_num;
			}
			return 0;
		}

		public int GetLeagueRepu()
		{
			if (mConf != null)
			{
				return mConf.league_repu;
			}
			return 0;
		}

		public string GetCasteName()
		{
			return UELeagueUtils.GetCasteName((int)mCaste);
		}

		public bool IsHostWelfare()
		{
			if (UEGlobal.GetSkillLeagueMan() != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetLeagueID() == UEGlobal.GetSkillLeagueMan().GetCurDayLeagueId)
			{
				LEAGUE_CASTES lEAGUE_CASTES = ((!UEGlobal.GetSkillLeagueMan().HasGetLeagueAward) ? UEGlobal.GetSkillLeagueMan().GetCurDayLeagueCaste : UEGlobal.GetSkillLeagueMan().GetAwardLeagueCaste);
				return lEAGUE_CASTES == mCaste;
			}
			return false;
		}

		public LEAGUE_CASTES GetCaste()
		{
			return mCaste;
		}

		public int GetLeftAwardNum()
		{
			return mLeftItemNum;
		}

		public int GetTotalAwardNum()
		{
			if (UEGlobal.GetHostLeague() != null)
			{
				return UELeagueUtils.GetCasteMaxNum(UEGlobal.GetHostLeague().GetLevel(), mCaste);
			}
			return 0;
		}

		public void SetLeftItemNum(int num)
		{
			mLeftItemNum = num;
		}
	}

	private LeagueWelfare[] mWelfares;

	private UESkillLeague[] mSkills;

	private LEAGUE_CONFIG mConf;

	public bool HasGetLeagueAward { get; set; }

	public LEAGUE_CASTES GetAwardLeagueCaste { get; set; }

	public LEAGUE_CASTES GetCurDayLeagueCaste { get; set; }

	public long GetCurDayLeagueId { get; set; }

	private void InitWelfare()
	{
		if (mConf != null)
		{
			mWelfares = new LeagueWelfare[5];
			for (int i = 0; i < mWelfares.Length; i++)
			{
				mWelfares[i] = new LeagueWelfare((LEAGUE_CASTES)(i + 1), mConf.league_caste_skill_items[i]);
			}
		}
	}

	public bool Init()
	{
		mConf = UEDataUtil.GetLeagueConfig();
		InitWelfare();
		InitSkills();
		return true;
	}

	public void Tick(uint deltaTime)
	{
	}

	public UESkillLeague GetSkillByIndex(int index)
	{
		if (mSkills != null && index >= 0 && index < mSkills.Length)
		{
			return mSkills[index];
		}
		return null;
	}

	public void InitSkillMap(UEGSS2CHostSkillData.SkillData[] data)
	{
		InitSkills();
		for (int i = 0; i < data.Length; i++)
		{
			if (UEGlobal.GetSkillMan().IsPassiveSkill((uint)data[i].idSkill))
			{
				UESkillLeague skillByID = GetSkillByID(data[i].idSkill);
				if (skillByID != null)
				{
					skillByID.SetSkillLevel(data[i].level);
				}
			}
		}
	}

	public UESkillLeague GetSkillByID(int skillID)
	{
		if (mSkills != null)
		{
			for (int i = 0; i < mSkills.Length; i++)
			{
				if (mSkills[i].GetSkillID() == skillID)
				{
					return mSkills[i];
				}
			}
		}
		return null;
	}

	private bool InitSkills()
	{
		if (mConf != null)
		{
			mSkills = new UESkillLeague[GetSkillNum()];
			for (int i = 0; i < mSkills.Length; i++)
			{
				if (i >= 0 && i < mConf.league_skills.Length)
				{
					mSkills[i] = new UESkillLeague(mConf.league_skills[i]);
				}
			}
		}
		return true;
	}

	private int GetSkillNum()
	{
		if (mConf != null && mConf.league_skills != null)
		{
			return mConf.league_skills.Length;
		}
		return 0;
	}

	public UESkillLeague[] GetSkills()
	{
		return mSkills;
	}

	public int GetLeagueSkillLevelLimit()
	{
		if (mConf != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetLeague() != null)
		{
			int num = UEGlobal.GetHostPlayer().GetLeague().GetLevel() - 1;
			if (num >= 0 && num < mConf.league_level_skill_level_max.Length)
			{
				return mConf.league_level_skill_level_max[num];
			}
		}
		return int.MaxValue;
	}

	public void LearnSkillRe(ushort skillId, int level)
	{
		UESkillLeague skillByID = GetSkillByID(skillId);
		if (skillByID == null)
		{
			return;
		}
		DlgLeagueSkill dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueSkill>();
		if (dialog != null)
		{
			if (skillByID.IsBreak())
			{
				dialog.PlayBreakSound();
			}
			else
			{
				dialog.PlayLevelUpSound();
			}
		}
		skillByID.SetSkillLevel(level);
	}

	public bool IsLeagueSkillBuff(uint buffID)
	{
		if (mConf != null && mConf.league_skills != null)
		{
			for (int i = 0; i < mConf.league_skills.Length; i++)
			{
				if (mConf.league_skills[i].buff_id == buffID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint GetBreakItemID()
	{
		if (mConf != null)
		{
			return (uint)mConf.caste_skill_item_id;
		}
		return 0u;
	}

	public LeagueWelfare[] GetLeagueWelfares()
	{
		return mWelfares;
	}

	public int GetHostWelfareIndex()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			for (int i = 0; i < mWelfares.Length; i++)
			{
				if (mWelfares[i] != null && UEGlobal.GetHostPlayer().LeagueCaste == mWelfares[i].GetCaste())
				{
					return i;
				}
			}
		}
		return -1;
	}

	public LeagueWelfare GetHostWelfare()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			for (int i = 0; i < mWelfares.Length; i++)
			{
				if (mWelfares[i] != null && UEGlobal.GetHostPlayer().LeagueCaste == mWelfares[i].GetCaste())
				{
					return mWelfares[i];
				}
			}
		}
		return null;
	}

	public LeagueWelfare GetWelfareByCaste(LEAGUE_CASTES caste)
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			for (int i = 0; i < mWelfares.Length; i++)
			{
				if (mWelfares[i] != null && caste == mWelfares[i].GetCaste())
				{
					return mWelfares[i];
				}
			}
		}
		return null;
	}

	public bool CanUnlockOrUpgrade()
	{
		for (int i = 0; i < mSkills.Length; i++)
		{
			if (mSkills[i] != null && mSkills[i].CanUnlockOrUpgrade())
			{
				return true;
			}
		}
		return false;
	}

	public bool CanGetLeagueAward()
	{
		if (UEGlobal.GetHostLeague() == null)
		{
			return false;
		}
		if (GetCurDayLeagueCaste == LEAGUE_CASTES.CASTE_RESERVE)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetLeagueID() != GetCurDayLeagueId)
		{
			return false;
		}
		LeagueWelfare welfareByCaste = GetWelfareByCaste(GetCurDayLeagueCaste);
		if (welfareByCaste == null)
		{
			return false;
		}
		if (welfareByCaste.GetLeftAwardNum() <= 0)
		{
			return false;
		}
		if (HasGetLeagueAward)
		{
			return false;
		}
		return true;
	}

	public void SetLeagueSkillItemInfo(RpcDataVector<LeagueCasteSkillItemInfo> rpcDataVector)
	{
		for (int i = 0; i < rpcDataVector.Count; i++)
		{
			LeagueCasteSkillItemInfo leagueCasteSkillItemInfo = rpcDataVector[i] as LeagueCasteSkillItemInfo;
			if (leagueCasteSkillItemInfo != null)
			{
				ChangeLeagueSkillItemNum((LEAGUE_CASTES)leagueCasteSkillItemInfo.caste, leagueCasteSkillItemInfo.item_count);
			}
		}
	}

	public void ChangeLeagueSkillItemNum(LEAGUE_CASTES caste, int leftItemNum)
	{
		LeagueWelfare welfareByCaste = GetWelfareByCaste(caste);
		if (welfareByCaste != null)
		{
			welfareByCaste.SetLeftItemNum(leftItemNum);
		}
		DlgLeagueWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueWelfare>();
		if (dialog != null)
		{
			dialog.Refresh();
		}
	}
}
