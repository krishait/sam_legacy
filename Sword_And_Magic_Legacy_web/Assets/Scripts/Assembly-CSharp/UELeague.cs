using GNET.Common;
using GNET.Rpcdata;

public class UELeague
{
	public enum LeagueDataState
	{
		DATA_NOT_READY = 0,
		DATA_BRIEF = 1,
		DATA_BASIC = 2,
		DATA_DETAILED = 3
	}

	public enum STATUS_LEAGUE
	{
		STATUS_LEAGUE_NORMAL = 1,
		STATUS_LEAGUE_UPDATE = 2,
		STATUS_LEAGUE_LOCK = 4,
		STATUS_LEAGUE_APPLY = 8,
		STATUS_LEAGUE_DELETING = 0x20,
		STATUS_LEAGUE_EXPEL_COOLING = 0x40
	}

	private LeagueDataState mDataState;

	private bool mIsDataRetrieving;

	private int mLastRequestTime;

	public long mID;

	private string mStrName;

	private UECampBattleMan.CAMP_ENUM mCamp;

	private long mCharmanID;

	private string mStrCharmanName;

	private string mStrAnnounce;

	private string mStrAnnounce_Inner;

	private short mLevel;

	private int mDevelopment;

	private int mOnlineMembers;

	private int mInformalNum;

	private int mOnlineInformals;

	private bool mIsFirstAnnouce;

	private uint mLeagueStatus;

	private RpcDataVector<LeagueApplyInfo> mApplyList;

	private RpcDataVector<LeagueMemberInfo> mMemberList;

	private UELeagueDetail mLeagueDetail;

	private LeagueMemberInfo mHostMemberInfo;

	public int MemberCount { get; set; }

	public bool NewRequestJoin { get; set; }

	public uint ApplyPageNow { get; set; }

	public uint ApplyPageTotal { get; set; }

	public uint MemberPageNow { get; set; }

	public uint MemberPageTotal { get; set; }

	public bool RedPointLeagueApply { get; set; }

	public UELeague()
	{
		NewRequestJoin = false;
		RedPointLeagueApply = false;
	}

	public bool IsBriefReady()
	{
		return mDataState >= LeagueDataState.DATA_BRIEF;
	}

	public bool IsDetialed()
	{
		return mDataState >= LeagueDataState.DATA_DETAILED;
	}

	public LeagueDataState GetDataState()
	{
		return mDataState;
	}

	public long GetId()
	{
		return mID;
	}

	public string GetName()
	{
		return mStrName;
	}

	public void SetName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			mStrName = name;
		}
	}

	public UECampBattleMan.CAMP_ENUM GetCamp()
	{
		return mCamp;
	}

	public void SetCamp(UECampBattleMan.CAMP_ENUM newCamp)
	{
		mCamp = newCamp;
	}

	public short GetLevel()
	{
		return mLevel;
	}

	public void SetLevel(short level)
	{
		if (level != mLevel)
		{
			mLevel = level;
		}
	}

	public int GetDevelopment()
	{
		return mDevelopment;
	}

	public long GetChairmanId()
	{
		return mCharmanID;
	}

	public string GetChairmanName()
	{
		return mStrCharmanName;
	}

	public string GetAnnounce()
	{
		return mStrAnnounce;
	}

	public string GetAnnounce_Inner()
	{
		return mStrAnnounce_Inner;
	}

	public void SetAnnounce_Inner(string announce)
	{
		mStrAnnounce_Inner = announce;
	}

	public int GetOnlineMembers()
	{
		return mOnlineMembers;
	}

	public int GetInformals()
	{
		return mInformalNum;
	}

	public int GetOnlineInformals()
	{
		return mOnlineInformals;
	}

	public bool IsHostPlayersLeague()
	{
		return UEGlobal.GetHostPlayer().GetLeagueID() == GetId();
	}

	public void ReloadData(bool forceReload = false)
	{
		if (UEGlobal.GetGame() == null)
		{
			return;
		}
		if (forceReload)
		{
			mLastRequestTime = UEGlobal.GetGame().GetServGMTTime();
			if (UEGlobal.GetLeagueMan() != null)
			{
				if (IsHostPlayersLeague() || IsDetialed())
				{
					UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
				}
				else
				{
					UEGlobal.GetLeagueMan().RequestElsePlayerLeague(mID);
				}
			}
		}
		else
		{
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			if (mDataState == LeagueDataState.DATA_NOT_READY && servGMTTime - mLastRequestTime > 60)
			{
				ReloadData(true);
			}
		}
	}

	public void ClearData()
	{
		mDataState = LeagueDataState.DATA_NOT_READY;
		mLastRequestTime = 0;
		mStrName = UEGlobal.GetString("LEAGUE_UNKNOWN");
		mLevel = 0;
		mDevelopment = 0;
		mCharmanID = 0L;
		mStrCharmanName = null;
		MemberCount = 0;
		mOnlineMembers = 0;
		mLeagueDetail = null;
		mCamp = UECampBattleMan.CAMP_ENUM.NONE_CAMP;
	}

	public UELeagueDetail GetDetail()
	{
		return mLeagueDetail;
	}

	public bool IsSkillLocked(int iSkillID)
	{
		return false;
	}

	public void SetFirstAnnouce(bool b)
	{
		mIsFirstAnnouce = b;
	}

	public bool GetFirstAnnouce()
	{
		return mIsFirstAnnouce;
	}

	public void LoadData(LeagueBriefInfo league)
	{
		if (league.league_id == mID)
		{
			mStrName = UEDataUtil.UnmarshalString(league.league_name);
			mLevel = (short)league.level;
			if (mDataState < LeagueDataState.DATA_BRIEF)
			{
				mDataState = LeagueDataState.DATA_BRIEF;
			}
			OnLoadData();
		}
	}

	public void LoadData(LeagueBasicInfo league)
	{
		if (league.league_id == mID)
		{
			mStrName = UEDataUtil.UnmarshalString(league.league_name);
			mStrCharmanName = UEDataUtil.UnmarshalString(league.chairman_name);
			mLevel = (short)league.level;
			mDevelopment = (int)league.development;
			MemberCount = league.member_num;
			if (mDataState < LeagueDataState.DATA_BASIC)
			{
				mDataState = LeagueDataState.DATA_BASIC;
			}
			mLeagueStatus = league.status;
			OnLoadData();
		}
	}

	public void LoadData(LeagueInfo league)
	{
		if (league.league_id != mID)
		{
			return;
		}
		mCamp = (UECampBattleMan.CAMP_ENUM)league.camp_id;
		mStrName = UEDataUtil.UnmarshalString(league.league_name);
		mCharmanID = league.chairman_id;
		mStrAnnounce_Inner = UEDataUtil.UnmarshalString(league.announce);
		if (!string.IsNullOrEmpty(mStrAnnounce_Inner) && GetFirstAnnouce())
		{
			string msg = string.Format(UEGlobal.GetString("LEAGUE_ANNOUNCEMENT"), mStrAnnounce_Inner);
			UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.LEAGUE, -1L, null, 0, 0, null, -1L);
			SetFirstAnnouce(false);
		}
		mStrAnnounce = UEDataUtil.UnmarshalString(league.announce);
		mLevel = (short)league.level;
		mDevelopment = (int)league.development;
		MemberCount = 0;
		mOnlineMembers = 0;
		mInformalNum = 0;
		mOnlineInformals = 0;
		mLeagueStatus = league.status;
		for (int i = 0; i < league.members.Count; i++)
		{
			MemberCount++;
			LeagueMemberInfo leagueMemberInfo = league.members[i] as LeagueMemberInfo;
			if (leagueMemberInfo != null && leagueMemberInfo.status != 0)
			{
				mOnlineMembers++;
			}
		}
		if (mLeagueDetail == null)
		{
			mLeagueDetail = new UELeagueDetail(league);
		}
		else
		{
			mLeagueDetail.LoadData(league);
		}
		if (mDataState < LeagueDataState.DATA_DETAILED)
		{
			mDataState = LeagueDataState.DATA_DETAILED;
		}
		OnLoadData();
	}

	public uint GetLeagueStatus()
	{
		return mLeagueStatus;
	}

	public void SetLeagueStatus(uint status)
	{
		mLeagueStatus = status;
	}

	protected virtual void OnLoadData()
	{
	}

	public void LeagueLevelUp(short level, int reputation_exp, int reputation_money)
	{
		SetLevel(level);
		UELeagueDetail detail = GetDetail();
		if (detail != null)
		{
			detail.SetReputation(1, reputation_exp);
			detail.SetReputation(2, reputation_money);
		}
	}

	public bool IsShowRedPointLeagueApply()
	{
		if (mLeagueDetail != null && mLeagueDetail.GetLeagueApplyList() != null && mLeagueDetail.GetLeagueApplyList().Count > 0 && UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_RECRUIT) && !RedPointLeagueApply)
		{
			return true;
		}
		return false;
	}

	public void SetHostInfo(LeagueMemberInfo info)
	{
		mHostMemberInfo = info;
	}

	public LeagueMemberInfo GetHostMemberInfo()
	{
		return mHostMemberInfo;
	}
}
