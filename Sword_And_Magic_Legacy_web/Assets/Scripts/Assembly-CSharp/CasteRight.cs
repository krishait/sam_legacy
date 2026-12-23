using GNET.Common;
using GNET.Rpcdata;

public class CasteRight
{
	public LEAGUE_CASTES Caste;

	private LeagueRight mLeagueRight;

	private bool mHasRightModify;

	public CasteRight(LeagueRight leagueRight, LEAGUE_CASTES caste)
	{
		mLeagueRight = leagueRight;
		Caste = caste;
	}

	public bool HasRight(LeagueRightType type)
	{
		switch (type)
		{
		case LeagueRightType.Saved:
		{
			LeagueRightsInfo serverRightInfo = GetServerRightInfo();
			if (serverRightInfo != null)
			{
				if ((serverRightInfo.rights & mLeagueRight.GetPrivilegeMask()) > 0)
				{
					return true;
				}
				return false;
			}
			return HasRightByDefault();
		}
		case LeagueRightType.Default:
			return HasRightByDefault();
		case LeagueRightType.Limit:
			return HasRightByLimit();
		case LeagueRightType.Modified:
			return mHasRightModify;
		default:
			return false;
		}
	}

	private bool HasRightByDefault()
	{
		if (Caste <= GetMaxCaste() && Caste >= GetDefaultCaste())
		{
			return true;
		}
		return false;
	}

	private bool HasRightByLimit()
	{
		if (Caste <= GetMaxCaste() && Caste >= GetMinCaste())
		{
			return true;
		}
		return false;
	}

	public bool IsLowerThanMin()
	{
		return Caste < GetMinCaste();
	}

	public bool IsHigherThanMax()
	{
		return Caste > GetMaxCaste();
	}

	public LEAGUE_CASTES GetMinCaste()
	{
		return (LEAGUE_CASTES)UELeagueDef.LEAGUE_RIGTH_DICT[(int)GetPrivilege(), 3];
	}

	public LEAGUE_CASTES GetDefaultCaste()
	{
		return (LEAGUE_CASTES)UELeagueDef.LEAGUE_RIGTH_DICT[(int)GetPrivilege(), 2];
	}

	public LEAGUE_CASTES GetMaxCaste()
	{
		return (LEAGUE_CASTES)UELeagueDef.LEAGUE_RIGTH_DICT[(int)GetPrivilege(), 1];
	}

	public LEAGUE_RIGHTS GetPrivilege()
	{
		if (mLeagueRight != null)
		{
			return mLeagueRight.GetPrivilege();
		}
		return LEAGUE_RIGHTS.ERROR;
	}

	public LeagueRight GetLeagueRight()
	{
		return mLeagueRight;
	}

	public LeagueRightsInfo GetServerRightInfo()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return null;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return null;
		}
		LeagueInfo leagueInfo = detail.GetLeagueInfo();
		if (leagueInfo == null)
		{
			return null;
		}
		RpcDataVector<LeagueRightsInfo> rights = leagueInfo.rights;
		if (rights == null)
		{
			return null;
		}
		for (int i = 0; i < rights.Count; i++)
		{
			LeagueRightsInfo leagueRightsInfo = rights[i] as LeagueRightsInfo;
			if (leagueRightsInfo != null && (LEAGUE_CASTES)leagueRightsInfo.caste == Caste)
			{
				return leagueRightsInfo;
			}
		}
		return null;
	}

	public void ClearModify()
	{
		mHasRightModify = HasRight(LeagueRightType.Saved);
	}

	public void SetModifiedRight(bool modifiedRight)
	{
		mHasRightModify = modifiedRight;
	}

	public bool IsModified()
	{
		return HasRight(LeagueRightType.Modified) != HasRight(LeagueRightType.Saved);
	}
}
