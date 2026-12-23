using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;

public class UEPlayerInfoCache
{
	public class NameInfo
	{
		public enum InfoState
		{
			ToRequest = 0,
			Requesting = 1,
			Done = 2
		}

		public InfoState state;

		public string name;

		public NameInfo()
		{
			state = InfoState.ToRequest;
		}
	}

	private Dictionary<long, UEPlayerInfo> mInfoMap;

	private Dictionary<long, NameInfo> mId2NameMap;

	private Dictionary<string, long> mName2IdMap;

	private UECounter mCounter;

	public UEPlayerInfoCache()
	{
		mInfoMap = new Dictionary<long, UEPlayerInfo>();
		mId2NameMap = new Dictionary<long, NameInfo>();
		mName2IdMap = new Dictionary<string, long>();
		mCounter = new UECounter();
		mCounter.period = 1000u;
	}

	public bool Init()
	{
		return true;
	}

	public void CachePlayerName(long cid, string playerName, bool bOverwrite = false)
	{
		if (string.IsNullOrEmpty(playerName))
		{
			return;
		}
		NameInfo value;
		if (mId2NameMap.TryGetValue(cid, out value))
		{
			if (!bOverwrite)
			{
				return;
			}
			mName2IdMap.Remove(playerName);
			mId2NameMap.Remove(cid);
		}
		NameInfo nameInfo = new NameInfo();
		nameInfo.name = playerName;
		nameInfo.state = NameInfo.InfoState.Done;
		mName2IdMap[playerName] = cid;
		mId2NameMap[cid] = nameInfo;
	}

	public void CachePlayerInfo(ElsePlayerBaseInfo baseInfo)
	{
		if (baseInfo != null)
		{
			UEPlayerInfo value;
			if (mInfoMap.TryGetValue(baseInfo.id, out value))
			{
				value.prof = baseInfo.prof;
				value.gender = baseInfo.gender;
			}
			else
			{
				UEPlayerInfo uEPlayerInfo = new UEPlayerInfo();
				uEPlayerInfo.prof = baseInfo.prof;
				uEPlayerInfo.gender = baseInfo.gender;
				uEPlayerInfo.leagueID = baseInfo.league_id;
				mInfoMap[baseInfo.id] = uEPlayerInfo;
			}
			CachePlayerName(baseInfo.id, UEDataUtil.UnmarshalString(baseInfo.name), true);
		}
	}

	public void CachePlayerInfo(GetPlayerBriefInfo_Re info)
	{
		if (info.playerlist == null || info.playerlist.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < info.playerlist.Count; i++)
		{
			PlayerBriefInfo playerBriefInfo = (PlayerBriefInfo)info.playerlist[i];
			UEPlayerInfo value;
			if (mInfoMap.TryGetValue(playerBriefInfo.roleid, out value))
			{
				value.prof = playerBriefInfo.prof;
				value.level = playerBriefInfo.level;
				value.gender = playerBriefInfo.gender;
			}
			else
			{
				UEPlayerInfo uEPlayerInfo = new UEPlayerInfo();
				uEPlayerInfo.prof = playerBriefInfo.prof;
				uEPlayerInfo.level = playerBriefInfo.level;
				uEPlayerInfo.gender = playerBriefInfo.gender;
				mInfoMap[playerBriefInfo.roleid] = uEPlayerInfo;
			}
			CachePlayerName(playerBriefInfo.roleid, UEDataUtil.UnmarshalString(playerBriefInfo.name), true);
		}
	}

	private void CachePlayerInfo(UEPlayer pPlayer)
	{
		if (pPlayer != null)
		{
			UEPlayerInfo uEPlayerInfo = new UEPlayerInfo();
			uEPlayerInfo.prof = pPlayer.Profession;
			uEPlayerInfo.level = pPlayer.Level;
			uEPlayerInfo.gender = pPlayer.Gender;
			mInfoMap[pPlayer.CID] = uEPlayerInfo;
			CachePlayerName(pPlayer.CID, pPlayer.Name, true);
		}
	}

	public UEPlayerInfo GetPlayerInfo(long cid)
	{
		return GetWritablePlayerInfo(cid);
	}

	public UEPlayerInfo GetWritablePlayerInfo(long cid)
	{
		UEPlayerInfo value;
		mInfoMap.TryGetValue(cid, out value);
		return value;
	}

	public string GetPlayerName(long cid, bool bAutoGen = false)
	{
		NameInfo value;
		if (!mId2NameMap.TryGetValue(cid, out value) && bAutoGen)
		{
			value = new NameInfo();
			mId2NameMap.Add(cid, value);
		}
		if (value != null)
		{
			return value.name;
		}
		return null;
	}

	public void CachePlayerInfo(FriendInfo friendInfo)
	{
		string playerName = UEDataUtil.UnmarshalString(friendInfo.name);
		CachePlayerName(friendInfo.roleid, playerName, true);
	}

	public void CachePlayerInfo(BlackInfo blackInfo)
	{
		string playerName = UEDataUtil.UnmarshalString(blackInfo.name);
		CachePlayerName(blackInfo.roleid, playerName, true);
	}

	public void CachePlayerInfo(TempFriendInfo tempFriendInfo)
	{
		string playerName = UEDataUtil.UnmarshalString(tempFriendInfo.name);
		CachePlayerName(tempFriendInfo.roleid, playerName, true);
	}

	public void CachePlayerInfo(LeagueMemberInfo leagueMemberInfo)
	{
		string playerName = UEDataUtil.UnmarshalString(leagueMemberInfo.name);
		CachePlayerName(leagueMemberInfo.roleid, playerName, true);
	}

	public void Tick(uint deltime)
	{
		UEGame game = UEGlobal.GetGame();
		if (!mCounter.IncCounter(deltime))
		{
			return;
		}
		Dictionary<long, NameInfo>.Enumerator enumerator = mId2NameMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.state == NameInfo.InfoState.ToRequest)
			{
				enumerator.Current.Value.state = NameInfo.InfoState.Requesting;
				UEGlobal.GetSession().RequestPlayerBriefInfo(enumerator.Current.Key);
			}
		}
		mCounter.Reset();
	}
}
