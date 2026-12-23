using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;

public class UELeagueMan
{
	public class NameInfo
	{
		public bool updated;

		public string name;

		public NameInfo()
		{
			updated = false;
		}
	}

	private Dictionary<long, UELeague> mMap;

	private Dictionary<string, long> mNameMap;

	private bool m_bHostLeagueUpdated;

	private Dictionary<long, NameInfo> mId2name;

	private UECounter mCounter;

	public uint PageNum { get; set; }

	public uint PageTotal { get; set; }

	public UELeagueMan()
	{
		mCounter = new UECounter();
		mId2name = new Dictionary<long, NameInfo>();
		mNameMap = new Dictionary<string, long>();
		mMap = new Dictionary<long, UELeague>();
		m_bHostLeagueUpdated = false;
		mCounter.period = 1000u;
	}

	private void AddPlayerNameCache(long id, Octets name)
	{
	}

	public UELeague GetLeague(long id)
	{
		if (id == 0)
		{
			return null;
		}
		UELeague value;
		if (!mMap.TryGetValue(id, out value))
		{
			value = new UELeague();
			value.mID = id;
			mMap[id] = value;
		}
		return value;
	}

	public UELeague GetLeague(string szName)
	{
		return null;
	}

	public long GetLeagueIdByName(string szName)
	{
		return -1L;
	}

	public long GetLeagueIdByCopyID(int iCopyID)
	{
		return -1L;
	}

	public string GetLeagueName(long leagueID)
	{
		if (leagueID <= 0)
		{
			return null;
		}
		NameInfo value;
		if (mId2name.TryGetValue(leagueID, out value) && value != null)
		{
			return value.name;
		}
		value = new NameInfo();
		mId2name.Add(leagueID, value);
		return string.Empty;
	}

	public int GetLeagueBaseId(long leagueId)
	{
		return -1;
	}

	public void Clear()
	{
		mMap.Clear();
		mNameMap.Clear();
		mId2name.Clear();
	}

	public void ClearDelegate()
	{
	}

	public void Tick(uint deltime)
	{
		UEGame game = UEGlobal.GetGame();
		if (!mCounter.IncCounter(deltime))
		{
			return;
		}
		Dictionary<long, NameInfo>.Enumerator enumerator = mId2name.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (!enumerator.Current.Value.updated)
			{
				UEC2SDlv.GetLeagueBriefInfo(enumerator.Current.Key);
			}
		}
		mCounter.Reset();
	}

	public void OnLeagueDataReceived(LeagueBriefInfo briefInfo)
	{
		UELeague league = GetLeague(briefInfo.league_id);
		if (league != null)
		{
			league.LoadData(briefInfo);
			if (league.GetName() != null)
			{
				mNameMap[league.GetName()] = league.GetId();
			}
			NameInfo nameInfo = new NameInfo();
			nameInfo.updated = true;
			nameInfo.name = league.GetName();
			mId2name[league.GetId()] = nameInfo;
			OnDataReceived(league);
		}
	}

	public void OnLeagueDataReceived(LeagueBasicInfo basicInfo)
	{
		UELeague league = GetLeague(basicInfo.league_id);
		if (league != null)
		{
			league.LoadData(basicInfo);
			if (league.GetName() != null)
			{
				mNameMap[league.GetName()] = league.GetId();
			}
			NameInfo nameInfo = new NameInfo();
			nameInfo.updated = true;
			nameInfo.name = league.GetName();
			mId2name[league.GetId()] = nameInfo;
			OnDataReceived(league);
		}
	}

	public List<UELeague> GetLeagueList()
	{
		List<UELeague> list = new List<UELeague>();
		List<long> list2 = new List<long>(mMap.Keys);
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(mMap[list2[i]]);
		}
		return list;
	}

	public void OnLeagueDataReceived(LeagueInfo league)
	{
		UELeague league2 = GetLeague(league.league_id);
		if (league2 == null)
		{
			return;
		}
		league2.LoadData(league);
		mNameMap[league2.GetName()] = league2.GetId();
		NameInfo nameInfo = new NameInfo();
		nameInfo.updated = true;
		nameInfo.name = league2.GetName();
		mId2name[league2.GetId()] = nameInfo;
		OnDataReceived(league2);
		UELeagueDetail detail = league2.GetDetail();
		if (detail != null)
		{
			detail.SetReputation(league.reputation);
		}
		for (int i = 0; i < league.members.Count; i++)
		{
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerInfo(league.members[i] as LeagueMemberInfo);
			}
		}
	}

	public void FireHostLeagueUpdateEvent()
	{
		m_bHostLeagueUpdated = true;
	}

	public void OnDataReceived(UELeague pLeague)
	{
	}

	public int GetCreateLeagueCostMoney()
	{
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig != null)
		{
			return (int)leagueConfig.create_require_money;
		}
		return -1;
	}

	public int GetCreateLeagueCostCash()
	{
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig != null)
		{
			return (int)leagueConfig.create_require_cash;
		}
		return -1;
	}

	public int GetCreateLeagueRequireLevel()
	{
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig != null)
		{
			return (int)leagueConfig.create_require_player_level;
		}
		return -1;
	}

	public int GetMaxAllNum(uint level)
	{
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig != null && level != 0 && level <= leagueConfig.league_level_ups.Length)
		{
			LEAGUE_CONFIG.league_level_up league_level_up = leagueConfig.league_level_ups[level - 1];
			if (league_level_up != null)
			{
				return (int)(league_level_up.member_num + league_level_up.reserve_num);
			}
		}
		return -1;
	}

	public int GetMaxReserveNum(uint level)
	{
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig != null && level != 0 && level <= leagueConfig.league_level_ups.Length)
		{
			LEAGUE_CONFIG.league_level_up league_level_up = leagueConfig.league_level_ups[level - 1];
			if (league_level_up != null)
			{
				return (int)league_level_up.reserve_num;
			}
		}
		return -1;
	}

	public int GetMaxMemberNum(uint level)
	{
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig != null && level != 0 && level <= leagueConfig.league_level_ups.Length)
		{
			LEAGUE_CONFIG.league_level_up league_level_up = leagueConfig.league_level_ups[level - 1];
			if (league_level_up != null)
			{
				return (int)league_level_up.member_num;
			}
		}
		return -1;
	}

	public void RequestGetLeagueList(int page)
	{
		UEC2SDlv.GetLeaguesList((uint)page);
	}

	public void RequestJoinLeague(long leagueID)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEC2SDlv.ApplyJoinLeague(leagueID);
		}
	}

	public void RequestLeagueAuditApply(long apply_player_id, bool isAgree)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEC2SDlv.LeagueAuditApply(apply_player_id, isAgree);
		}
	}

	public void RequestLeagueApplyList(uint page)
	{
		UEC2SDlv.GetLeagueApplyList(page);
	}

	public void RequestLeagueMemberList(uint page)
	{
		UEC2SDlv.GetLeagueMemberList(page);
	}

	public void RequestLeagueInvite(long targetPlayerID)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (UEGlobal.GetHostLeague() == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_NO_LEAGUE"));
		}
		else
		{
			UEC2SDlv.LeagueInvite(targetPlayerID);
		}
	}

	public void RequestAgreeJoinLeague(long leagueID, long inviterID, bool isAgree)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEC2SDlv.AgreeJoinLeague(leagueID, inviterID, isAgree);
		}
	}

	public void RequestLeagueLevelUp()
	{
		UEC2SDlv.LeagueLevelUp();
	}

	public void RequestHostPlayerLeague()
	{
		UEC2SDlv.GetLeague();
	}

	public void RequestWithdrawLeague()
	{
		UEC2SDlv.WithdrawLeague();
	}

	public void RequestResignLeague()
	{
		UEC2SDlv.ResignLeague();
	}

	public void RequestElsePlayerLeague(long leagueID)
	{
		UEC2SDlv.GetLeagueBriefInfo(leagueID);
	}

	public void RequestDismissLeague()
	{
		UEC2SDlv.DismissLeague();
	}

	public void RequestRecoverLeague()
	{
		UEC2SDlv.RecoverLeague();
	}

	public void RequestCommission(long targetPlayerID, byte caste)
	{
		UEC2SDlv.LeagueCommission(targetPlayerID, caste);
	}

	public void RequestResign()
	{
		UEC2SDlv.LeagueResign();
	}

	public void RequestExpel(long targetPlayerID)
	{
		UEC2SDlv.LeagueExpel(targetPlayerID);
	}

	public void RequestDemise(long targetPlayerID)
	{
		UEC2SDlv.LeagueDemise(targetPlayerID);
	}

	public void RequestLeagueAnnouce(string content)
	{
		UEC2SDlv.RequestLeagueAnnouce(content);
	}

	public void SetLeagueAutoJoin(byte level, byte auto_join_switch)
	{
		UEC2SDlv.LeagueAutoJoinLevelSet(level, auto_join_switch);
	}

	public void RefuseAllApply()
	{
		UEC2SDlv.LeagueRefuseAllApply();
	}

	public void RequestPrivilege(RpcDataVector<LeagueRightsInfo> rights)
	{
		UEC2SDlv.LeaguePrivilege(rights);
	}

	public static string ToString(RpcDataVector<LeagueRightsInfo> rights)
	{
		string text = string.Empty;
		for (int i = 0; i < rights.Count; i++)
		{
			LeagueRightsInfo leagueRightsInfo = (LeagueRightsInfo)rights[i];
			string text2 = text;
			text = text2 + "caste == " + leagueRightsInfo.caste + ", rights == " + leagueRightsInfo.rights + "\n";
		}
		return text;
	}

	public bool CheckNameNum(string name)
	{
		char[] array = name.ToCharArray();
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] >= '0' && array[i] <= '9')
			{
				num++;
			}
		}
		UELogMan.LogMsg("set league name,league name len =" + array.Length + "       num Length=" + num);
		float num2 = (float)array.Length / 2f;
		if (num > num2)
		{
			return false;
		}
		return true;
	}
}
