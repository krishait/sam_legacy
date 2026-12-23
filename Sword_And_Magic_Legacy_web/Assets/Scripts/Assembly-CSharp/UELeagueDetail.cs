using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;

public class UELeagueDetail
{
	private LeagueInfo mLeague;

	private List<int> mLstReputation;

	private string[] mLstCasteNames;

	public int Contribution { get; set; }

	public int Exploit { get; set; }

	public UELeagueDetail(LeagueInfo league)
	{
		mLstReputation = new List<int>();
		mLstCasteNames = new string[6];
		LoadData(league);
	}

	public void SetReputation(Octets data)
	{
		mLstReputation.Clear();
		OctetsStream octetsStream = new OctetsStream(data);
		int v = 0;
		int v2 = 0;
		octetsStream.unmarshal(ref v);
		octetsStream.unmarshal(ref v2);
		for (int i = 0; i < v2; i++)
		{
			int v3 = 0;
			octetsStream.unmarshal(ref v3);
			mLstReputation.Add(v3);
		}
	}

	public void LoadCastePrivilege(RpcDataVector<LeagueRightsInfo> rights)
	{
	}

	public void LoadCasteName(RpcDataVector<LeagueCasteNameInfo> castenames)
	{
		for (int i = 0; i < 6; i++)
		{
			bool flag = false;
			for (int j = 0; j < castenames.Count; j++)
			{
				LeagueCasteNameInfo leagueCasteNameInfo = castenames[j] as LeagueCasteNameInfo;
				if (leagueCasteNameInfo != null && leagueCasteNameInfo.caste == i)
				{
					flag = true;
					mLstCasteNames[i] = UEDataUtil.UnmarshalString(leagueCasteNameInfo.name);
					break;
				}
			}
			if (!flag)
			{
				string[] array = mLstCasteNames;
				int num = i;
				LEAGUE_CASTES lEAGUE_CASTES = (LEAGUE_CASTES)i;
				array[num] = UEGlobal.GetString("LEAGUE_" + lEAGUE_CASTES);
			}
		}
	}

	public RpcDataVector<LeagueMemberInfo> GetMembers()
	{
		return mLeague.members;
	}

	public LeagueMemberInfo GetChairman()
	{
		LeagueMemberInfo result = null;
		for (int i = 0; i < mLeague.members.Count; i++)
		{
			LeagueMemberInfo leagueMemberInfo = mLeague.members[i] as LeagueMemberInfo;
			if (leagueMemberInfo.roleid == mLeague.chairman_id)
			{
				result = leagueMemberInfo;
			}
		}
		return result;
	}

	public void ChangeChairman(long chairmanID)
	{
		if (chairmanID == mLeague.chairman_id)
		{
			return;
		}
		mLeague.chairman_id = chairmanID;
		for (int i = 0; i < mLeague.members.Count; i++)
		{
			LeagueMemberInfo leagueMemberInfo = mLeague.members[i] as LeagueMemberInfo;
			if (leagueMemberInfo != null && leagueMemberInfo.caste == 5)
			{
				leagueMemberInfo.caste = 1;
				mLeague.members[i] = leagueMemberInfo;
				break;
			}
		}
		for (int j = 0; j < mLeague.members.Count; j++)
		{
			LeagueMemberInfo leagueMemberInfo2 = mLeague.members[j] as LeagueMemberInfo;
			if (leagueMemberInfo2 != null && leagueMemberInfo2.roleid == chairmanID)
			{
				leagueMemberInfo2.caste = 5;
				mLeague.members[j] = leagueMemberInfo2;
				break;
			}
		}
	}

	public long GetChairmanID()
	{
		return mLeague.chairman_id;
	}

	public LEAGUE_CASTES GetCaste(long playerID)
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			if (playerID == UEGlobal.GetHostPlayerID() && hostLeague.GetHostMemberInfo() != null)
			{
				return (LEAGUE_CASTES)hostLeague.GetHostMemberInfo().caste;
			}
			LeagueMemberInfo leagueMemberInfo = GetLeagueMemberInfo(playerID);
			if (leagueMemberInfo != null)
			{
				return (LEAGUE_CASTES)leagueMemberInfo.caste;
			}
		}
		return LEAGUE_CASTES.CASTE_RESERVE;
	}

	public void SetCaste(long playerID, byte caste)
	{
		if (mLeague.members == null)
		{
			return;
		}
		for (int i = 0; i < mLeague.members.Count; i++)
		{
			LeagueMemberInfo leagueMemberInfo = mLeague.members[i] as LeagueMemberInfo;
			if (leagueMemberInfo == null || leagueMemberInfo.roleid != playerID)
			{
				continue;
			}
			leagueMemberInfo.caste = caste;
			mLeague.members[i] = leagueMemberInfo;
			if (playerID == UEGlobal.GetHostPlayer().CID)
			{
				UELeague hostLeague = UEGlobal.GetHostLeague();
				if (hostLeague != null && hostLeague.GetHostMemberInfo() != null)
				{
					hostLeague.GetHostMemberInfo().caste = caste;
				}
			}
			break;
		}
	}

	public LeagueMemberInfo GetLeagueMemberInfo(long playerID)
	{
		if (mLeague.members != null)
		{
			for (int i = 0; i < mLeague.members.Count; i++)
			{
				LeagueMemberInfo leagueMemberInfo = mLeague.members[i] as LeagueMemberInfo;
				if (leagueMemberInfo != null && leagueMemberInfo.roleid == playerID)
				{
					return leagueMemberInfo;
				}
			}
		}
		return null;
	}

	public string GetCasteName(LEAGUE_CASTES caste)
	{
		return mLstCasteNames[(int)caste];
	}

	public int GetCastePrivilege(LEAGUE_CASTES caste)
	{
		return -1;
	}

	public int GetReputation(int index)
	{
		if (index < mLstReputation.Count)
		{
			return mLstReputation[index];
		}
		return 0;
	}

	public void SetReputation(int index, int value)
	{
		if (index < mLstReputation.Count)
		{
			mLstReputation[index] = value;
		}
	}

	public void LoadData(LeagueInfo league)
	{
		mLeague = league;
		mLeague.dismiss_time += 1296000L;
		mLstReputation.Clear();
		SetReputation(league.reputation);
		LoadCasteName(league.castenames);
		LoadCastePrivilege(league.rights);
	}

	public void AddMember(LeagueMemberInfo leagueMemberInfo)
	{
		if (leagueMemberInfo != null)
		{
			LeagueMemberInfo leagueMemberInfo2 = GetLeagueMemberInfo(leagueMemberInfo.roleid);
			if (leagueMemberInfo2 == null)
			{
				mLeague.members.Add(leagueMemberInfo);
			}
		}
	}

	public void RemoveMember(long roleID)
	{
		LeagueMemberInfo leagueMemberInfo = GetLeagueMemberInfo(roleID);
		if (leagueMemberInfo != null)
		{
			mLeague.members.Remove(leagueMemberInfo);
		}
	}

	public void SyncMemberInfo(LeagueMemberChangeInfo changeInfo)
	{
		if (changeInfo != null)
		{
			LeagueMemberInfo leagueMemberInfo = GetLeagueMemberInfo(changeInfo.roleid);
			if (leagueMemberInfo != null)
			{
				leagueMemberInfo.caste = changeInfo.caste;
				leagueMemberInfo.level = changeInfo.level;
				leagueMemberInfo.offline_time = changeInfo.offline_time;
				leagueMemberInfo.status = changeInfo.status;
				leagueMemberInfo.contribution = changeInfo.contribution;
				leagueMemberInfo.contribution_total = changeInfo.contribution_total;
			}
		}
	}

	public void SetLeagueApplyList(RpcDataVector<LeagueApplyInfo> rpcDataVector)
	{
		if (rpcDataVector != null)
		{
			mLeague.applys = rpcDataVector;
		}
	}

	public RpcDataVector<LeagueApplyInfo> GetLeagueApplyList()
	{
		return mLeague.applys;
	}

	public void SetLeagueMemberList(RpcDataVector<LeagueMemberInfo> rpcDataVector)
	{
		if (rpcDataVector == null)
		{
			return;
		}
		mLeague.members = rpcDataVector;
		for (int i = 0; i < mLeague.members.Count; i++)
		{
			LeagueMemberInfo leagueMemberInfo = mLeague.members[i] as LeagueMemberInfo;
			if (leagueMemberInfo.roleid == UEGlobal.GetHostPlayer().CID)
			{
				UEGlobal.GetHostPlayer().LeagueCaste = (LEAGUE_CASTES)leagueMemberInfo.caste;
				break;
			}
		}
	}

	public RpcDataVector<LeagueMemberInfo> GetLeagueMemberList()
	{
		return mLeague.members;
	}

	public LeagueInfo GetLeagueInfo()
	{
		return mLeague;
	}
}
