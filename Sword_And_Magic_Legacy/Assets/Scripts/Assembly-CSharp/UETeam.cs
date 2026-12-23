using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class UETeam
{
	public enum Team_Type
	{
		Team_type_Freedom = 0,
		Team_type_Platform = 1
	}

	private Dictionary<long, TeamMemberInfo> mPosDic = new Dictionary<long, TeamMemberInfo>();

	private Dictionary<long, UETeamMan.MEMBERSTATE> mMemberStatuDic = new Dictionary<long, UETeamMan.MEMBERSTATE>();

	private long mTeamID;

	private long mLeaderID;

	public List<TeamMember> memberList = new List<TeamMember>();

	public Team_Type TeamType;

	public UETeam(long _tId)
	{
		mTeamID = _tId;
		OnCreateTeam();
	}

	public long GetTeamId()
	{
		return mTeamID;
	}

	public void SetTeamId(long tid)
	{
		mTeamID = tid;
	}

	public long GetLeaderId()
	{
		return mLeaderID;
	}

	public UEElsePlayer.ELSEPLAYER_TEAMSTATE GetTeamState(long roleID)
	{
		if (roleID == mLeaderID)
		{
			return UEElsePlayer.ELSEPLAYER_TEAMSTATE.INTEAM_STATE_LEADER;
		}
		return UEElsePlayer.ELSEPLAYER_TEAMSTATE.INTEAM_STATE_MEMBER;
	}

	public void SetLeaderId(long lid)
	{
		long num = mLeaderID;
		mLeaderID = lid;
		string text = string.Empty;
		string text2 = string.Empty;
		if (num != mLeaderID)
		{
			UEPlayer player = UEGlobal.GetPlayer(num);
			if (player != null)
			{
				player.UpdateHeadTeamFlag();
				text = player.Name;
			}
			player = UEGlobal.GetPlayer(mLeaderID);
			if (player != null)
			{
				player.UpdateHeadTeamFlag();
				text2 = player.Name;
			}
			UETeam team = UEGlobal.GetHostPlayer().Team;
			if (team != null && team.GetTeamId() == mTeamID && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("TEAM_LEADER_CHANGE"), text, text2), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("TEAM_LEADER_CHANGE"), text, text2));
			}
		}
	}

	public void TeamUpdata(long teamId, long leaderId, Team_Type teamType, RpcDataVector<TeamMember> infos)
	{
		mTeamID = teamId;
		SetLeaderId(leaderId);
		TeamType = teamType;
		memberList.Clear();
		for (int i = 0; i < infos.Count; i++)
		{
			AddMember(infos[i] as TeamMember);
		}
	}

	public bool IsContainMember(long roleId)
	{
		for (int i = 0; i < memberList.Count; i++)
		{
			if (memberList[i].roleid == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public TeamMember GetMemberById(long roleId)
	{
		for (int i = 0; i < memberList.Count; i++)
		{
			if (memberList[i].roleid == roleId)
			{
				return memberList[i];
			}
		}
		return null;
	}

	public void AddMember(TeamMember member)
	{
		memberList.Add(member);
		if (UEGlobal.GetPlayerInfoCache() != null)
		{
			UEGlobal.GetPlayerInfoCache().CachePlayerName(member.roleid, member.name.getString("UNICODE"));
		}
		UELogMan.LogError("AddMemberOK,teamid=" + mTeamID + " memberId=" + member.roleid + " memberCount=" + memberList.Count);
		RefreshMemberStatus(member.roleid);
	}

	public void RefreshMember(long roleid, byte level, long league_id, byte prof)
	{
		TeamMember memberById = GetMemberById(roleid);
		if (memberById != null)
		{
			memberById.level = level;
			memberById.league_id = league_id;
			memberById.prof = prof;
		}
	}

	public void RefreshLine(long roleid, int lineId)
	{
		TeamMember memberById = GetMemberById(roleid);
		if (memberById != null)
		{
			memberById.line_id = lineId;
			RefreshMemberStatus(roleid);
		}
	}

	private void RefreshMemberStatus(long roleid)
	{
		TeamMember memberById = GetMemberById(roleid);
		TeamMemberInfo value = null;
		mPosDic.TryGetValue(roleid, out value);
		if (memberById == null && mMemberStatuDic.ContainsKey(roleid))
		{
			mMemberStatuDic.Remove(roleid);
			return;
		}
		if (memberById != null && memberById.line_id == 0)
		{
			AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.OFF_LINE);
			return;
		}
		if (memberById != null && memberById.line_id == -1)
		{
			AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.ROBOT);
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && value != null && homelandMan.IsHomeInstance(value.world_tid))
		{
			AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.HOME_LAND);
			return;
		}
		if (value != null && UEPlayerUtil.IsDungeonInstanceId(value.world_tid))
		{
			if (UEGlobal.GetCurWorld().InstanceID != value.world_tid)
			{
				AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.IN_DUNGEON);
				return;
			}
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)value.world_tid);
			if (dungeonConfig != null && dungeonConfig.type == 0)
			{
				AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.IN_DUNGEON);
				return;
			}
		}
		if (memberById != null && memberById.line_id != UEGlobal.GetServerListMan().CurLineID)
		{
			AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.OHTER_LINE);
			return;
		}
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(roleid);
		if (elsePlayer == null || elsePlayer.DistToHostH > 50f)
		{
			AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.FAR_AWAY);
		}
		else
		{
			AddMemberStatus(roleid, UETeamMan.MEMBERSTATE.NEAR);
		}
	}

	public bool RemoveMember(long playerId)
	{
		for (int i = 0; i < memberList.Count; i++)
		{
			if (memberList[i].roleid == playerId)
			{
				memberList.RemoveAt(i);
				UELogMan.LogError("removeMember ok,teamId =" + mTeamID + " leaveId=" + playerId + " leftMemberCount =" + memberList.Count);
				break;
			}
		}
		UEPlayer player = UEGlobal.GetPlayer(playerId);
		if (player != null)
		{
			player.ClearTeam();
		}
		string msg = string.Format(UEGlobal.GetString("TEAM_LEAVE_MEMBER"), UEGlobal.GetPlayerName(playerId, false));
		UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.TEAM, -1L, null, 1, 0, null, -1L);
		if (mMemberStatuDic.ContainsKey(playerId))
		{
			mMemberStatuDic.Remove(playerId);
		}
		if (memberList.Count == 0 || playerId == UEGlobal.GetHostPlayerID())
		{
			Dismiss();
		}
		else if (playerId == UEGlobal.GetHostPlayerID())
		{
			UEGlobal.GetTeamMan().DeleTeam(mTeamID);
		}
		return true;
	}

	public void AddMemberStatus(long playerId, UETeamMan.MEMBERSTATE statu)
	{
		mMemberStatuDic[playerId] = statu;
	}

	public void Dismiss()
	{
		for (int i = 0; i < memberList.Count; i++)
		{
			UEPlayer player = UEGlobal.GetPlayer(memberList[i].roleid);
			if (player != null)
			{
				player.Team = null;
				player.ClearTeam();
				if (mMemberStatuDic.ContainsKey(memberList[i].roleid))
				{
					mMemberStatuDic.Remove(memberList[i].roleid);
				}
			}
		}
		if (UEGlobal.GetTeamMan() != null)
		{
			UEGlobal.GetTeamMan().DeleTeam(mTeamID);
			OnDismissTeam();
		}
	}

	public void AddTeamMemberInfo(RpcDataVector<TeamMemberInfo> infos)
	{
		if (infos == null)
		{
			return;
		}
		for (int i = 0; i < infos.Count; i++)
		{
			TeamMemberInfo teamMemberInfo = infos[i] as TeamMemberInfo;
			if (teamMemberInfo != null)
			{
				TeamMemberInfo value;
				if (mPosDic.TryGetValue(teamMemberInfo.roleid, out value))
				{
					mPosDic.Remove(teamMemberInfo.roleid);
				}
				mPosDic.Add(teamMemberInfo.roleid, teamMemberInfo);
				RefreshMemberStatus(teamMemberInfo.roleid);
			}
		}
	}

	public void GetTeamMemberPosInfo(long playerID, out Vector3 pos, out UEElsePlayer.ELSEPLAYER_TEAMSTATE state)
	{
		pos = Vector3.zero;
		state = UEElsePlayer.ELSEPLAYER_TEAMSTATE.INTEAM_STATE_NONE;
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(playerID);
		TeamMemberInfo value;
		if (elsePlayer != null)
		{
			pos = elsePlayer.GetPos();
			state = elsePlayer.TeamState;
		}
		else if (mPosDic.TryGetValue(playerID, out value))
		{
			pos = new Vector3(value.posx, value.posy, value.posz);
			state = GetTeamState(playerID);
		}
	}

	public int GetTeamMembeMapId(long playerID)
	{
		int result = 0;
		TeamMemberInfo value;
		if (mPosDic.TryGetValue(playerID, out value))
		{
			result = value.world_tid;
		}
		return result;
	}

	public UETeamMan.MEMBERSTATE GetTeamMemberStatu(long playerID)
	{
		UETeamMan.MEMBERSTATE result = UETeamMan.MEMBERSTATE.NONE;
		if (mMemberStatuDic.ContainsKey(playerID))
		{
			result = mMemberStatuDic[playerID];
		}
		return result;
	}

	public bool MemberShowInMap(long roleId)
	{
		if (!IsContainMember(roleId))
		{
			return false;
		}
		int teamMembeMapId = GetTeamMembeMapId(roleId);
		int instanceID = UEGlobal.GetGameRun().GameWorld.InstanceID;
		if (teamMembeMapId != instanceID)
		{
			return false;
		}
		UETeamMan.MEMBERSTATE teamMemberStatu = GetTeamMemberStatu(roleId);
		if (teamMemberStatu == UETeamMan.MEMBERSTATE.OFF_LINE || teamMemberStatu == UETeamMan.MEMBERSTATE.OHTER_LINE)
		{
			return false;
		}
		return true;
	}

	public bool MemberShowInWorld(long roleId)
	{
		if (!IsContainMember(roleId))
		{
			return false;
		}
		UETeamMan.MEMBERSTATE teamMemberStatu = GetTeamMemberStatu(roleId);
		if (teamMemberStatu == UETeamMan.MEMBERSTATE.OFF_LINE || teamMemberStatu == UETeamMan.MEMBERSTATE.OHTER_LINE)
		{
			return false;
		}
		return true;
	}

	public void OnCreateTeam()
	{
		UEGlobal.GetChatMan().SetTeamChannel();
	}

	public void OnDismissTeam()
	{
		UEGlobal.GetChatMan().RevertLastChannel();
	}
}
