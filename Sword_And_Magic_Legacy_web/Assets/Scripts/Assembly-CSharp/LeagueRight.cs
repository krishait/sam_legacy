public class LeagueRight
{
	public CasteRight[] mCasteRights;

	private LEAGUE_RIGHTS mPrivilege;

	public LeagueRight(LEAGUE_RIGHTS privilege)
	{
		mPrivilege = privilege;
		mCasteRights = new CasteRight[5];
		for (LEAGUE_CASTES lEAGUE_CASTES = LEAGUE_CASTES.CASTE_MEMBER; lEAGUE_CASTES < LEAGUE_CASTES.CASTE_MAX; lEAGUE_CASTES++)
		{
			mCasteRights[(int)(lEAGUE_CASTES - 1)] = new CasteRight(this, lEAGUE_CASTES);
		}
	}

	public LEAGUE_RIGHTS GetPrivilege()
	{
		return mPrivilege;
	}

	public bool IsCasteHasRight(LeagueRightType type, LEAGUE_CASTES caste)
	{
		CasteRight casteRight = GetCasteRight(caste);
		if (casteRight != null)
		{
			return casteRight.HasRight(type);
		}
		return false;
	}

	public int GetRightMask(LeagueRightType type, LEAGUE_CASTES caste)
	{
		return IsCasteHasRight(type, caste) ? GetPrivilegeMask() : 0;
	}

	public int GetPrivilegeMask()
	{
		return UELeagueDef.LEAGUE_RIGHT_MASK[(int)mPrivilege];
	}

	public CasteRight GetCasteRight(LEAGUE_CASTES caste)
	{
		if (mCasteRights != null)
		{
			for (int i = 0; i < mCasteRights.Length; i++)
			{
				if (mCasteRights[i].Caste == caste)
				{
					return mCasteRights[i];
				}
			}
		}
		return null;
	}

	public bool CanEdit()
	{
		bool result = false;
		if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_PRIVILEGE))
		{
			result = true;
		}
		if (!IsEditable())
		{
			result = false;
		}
		return result;
	}

	public bool IsEditable()
	{
		if (mPrivilege == LEAGUE_RIGHTS.LEAGUE_PR_CHAT || mPrivilege == LEAGUE_RIGHTS.LEAGUE_PR_WITHDRAW || mPrivilege == LEAGUE_RIGHTS.LEAGUE_PR_ACCUSE)
		{
			return false;
		}
		return true;
	}

	public void ClearModify()
	{
		if (mCasteRights != null)
		{
			for (int i = 0; i < mCasteRights.Length; i++)
			{
				mCasteRights[i].ClearModify();
			}
		}
	}

	public string GetRightName()
	{
		return string.Format(UEGlobal.GetString("LEAGUE_POWER_NAME" + (int)mPrivilege));
	}

	public bool IsModified()
	{
		if (mCasteRights != null)
		{
			for (int i = 0; i < mCasteRights.Length; i++)
			{
				if (mCasteRights[i].IsModified())
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsHideInDialog()
	{
		if (mPrivilege == LEAGUE_RIGHTS.LEAGUE_PR_EDIT_CASTE || mPrivilege == LEAGUE_RIGHTS.LEAGUE_PR_DECLARE_WAR)
		{
			return true;
		}
		return false;
	}
}
