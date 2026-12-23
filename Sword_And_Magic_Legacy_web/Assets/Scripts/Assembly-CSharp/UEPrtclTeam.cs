using GNET;
using GNET.Common;
using GNET.IO;
using GNET.Rpcdata;
using UEEngine;

public class UEPrtclTeam
{
	private static int On_Protocol_TeamApply_Re(Protocol protocol)
	{
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null)
		{
			return 1;
		}
		TeamApply_Re teamApply_Re = (TeamApply_Re)protocol;
		if (teamApply_Re.retcode != 0)
		{
			if (teamApply_Re.retcode == 102)
			{
				if (teamApply_Re.applyer_id == UEGlobal.GetHostPlayerID())
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_APPLE_REFUSE"));
				}
				return 0;
			}
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)teamApply_Re.retcode));
		}
		else if (UEGlobal.GetHostPlayerID() == teamApply_Re.applyer_id)
		{
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("TEAM_JOIN_TEAM")), UENetDef.ChatChannel.TEAM, -1L, null, 1, 0, null, -1L);
		}
		return 0;
	}

	private static int On_Protocol_TeamInvite_Re(Protocol protocol)
	{
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null)
		{
			return 1;
		}
		TeamInvite_Re teamInvite_Re = (TeamInvite_Re)protocol;
		if (teamInvite_Re.retcode != 0)
		{
			if (teamInvite_Re.retcode == 102)
			{
				if (teamInvite_Re.invitee_id == UEGlobal.GetHostPlayerID())
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_REFUSE_JOIN_SElF"));
				}
				else
				{
					string playerName = UEGlobal.GetPlayerName(teamInvite_Re.invitee_id, true);
					if (string.IsNullOrEmpty(playerName))
					{
						return 2;
					}
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("TEAM_REFUSE_JOIN"), playerName));
				}
				return 0;
			}
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)teamInvite_Re.retcode));
		}
		return 0;
	}

	private static int On_Protocol_TeamApplyRqst(Protocol protocol)
	{
		TeamApplyRqst teamApplyRqst = protocol as TeamApplyRqst;
		int hrpc = UEGlobal.GetSession().AddRPC(teamApplyRqst);
		TeamApplyRqstReq argu = teamApplyRqst.GetArgument() as TeamApplyRqstReq;
		if (UEGlobal.GetTeamMan() != null)
		{
			UEGlobal.GetTeamMan().TeamApply(argu, hrpc);
		}
		return 3;
	}

	private static int On_Protocol_TeamInviteRqst(Protocol protocol)
	{
		TeamInviteRqst teamInviteRqst = protocol as TeamInviteRqst;
		int hrpc = UEGlobal.GetSession().AddRPC(teamInviteRqst);
		TeamInviteRqstReq teamInviteRqstReq = teamInviteRqst.GetArgument() as TeamInviteRqstReq;
		if (UEGlobal.IsInBlackList(teamInviteRqstReq.inviter_id))
		{
			return 3;
		}
		if (UEGlobal.GetTeamMan() != null)
		{
			UEGlobal.GetTeamMan().TeamInvited(teamInviteRqstReq, hrpc);
		}
		return 3;
	}

	private static int On_Protocol_TeamJoinMember(Protocol protocol)
	{
		TeamJoinMember teamJoinMember = protocol as TeamJoinMember;
		if (UEGlobal.GetTeamMan() == null)
		{
			return 3;
		}
		UETeam team = UEGlobal.GetTeamMan().GetTeam(teamJoinMember.team_id, true);
		if (team == null)
		{
			return 3;
		}
		UELogMan.LogError("team member join,member ==" + teamJoinMember.member.name.getString("UNICODE") + " teamId=" + teamJoinMember.team_id);
		if (!team.IsContainMember(teamJoinMember.member.roleid))
		{
			team.AddMember(teamJoinMember.member);
			UEGlobal.GetTeamMan().JoinMember(teamJoinMember.member);
			if (UEGlobal.GetHostPlayerID() == teamJoinMember.member.roleid)
			{
				UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("TEAM_JOIN_TEAM"), teamJoinMember.member.name.getString("UNICODE")), UENetDef.ChatChannel.TEAM, -1L, null, 1, 0, null, -1L);
			}
			else
			{
				UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("TEAM_JOIN_MEMBER"), teamJoinMember.member.name.getString("UNICODE")), UENetDef.ChatChannel.TEAM, -1L, null, 1, 0, null, -1L);
			}
			UELogMan.LogError("team member join ok----,member ==" + teamJoinMember.member.name.getString("UNICODE") + " teamId=" + teamJoinMember.team_id);
		}
		UEPlayer player = UEGlobal.GetPlayer(teamJoinMember.member.roleid);
		if (player != null)
		{
			player.Team = team;
			player.UpdateHeadTeamFlag();
		}
		return 0;
	}

	private static int On_Protocol_TeamLeave_Re(Protocol protocol)
	{
		TeamLeave_Re teamLeave_Re = protocol as TeamLeave_Re;
		if (teamLeave_Re.retcode != 0)
		{
			return 1;
		}
		if (UEGlobal.GetTeamMan() == null)
		{
			return 1;
		}
		UELogMan.LogError("TeamLeave,leaveId ==" + teamLeave_Re.leaver_id + " teamid =" + teamLeave_Re.team_id + "reason=" + teamLeave_Re.reason);
		UETeam team = UEGlobal.GetTeamMan().GetTeam(teamLeave_Re.team_id, false);
		switch (teamLeave_Re.reason)
		{
		case 0:
			if (team != null)
			{
				team.SetLeaderId(teamLeave_Re.new_leader_id);
				team.RemoveMember(teamLeave_Re.leaver_id);
			}
			break;
		case 1:
		{
			if (team != null)
			{
				team.SetLeaderId(teamLeave_Re.new_leader_id);
				team.RemoveMember(teamLeave_Re.leaver_id);
			}
			string playerName = UEGlobal.GetPlayerName(teamLeave_Re.leaver_id, false);
			string msg = string.Format(UEGlobal.GetString("TEAM_KICKOUT_MEMBER"), playerName);
			UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.TEAM, -1L, null, 1, 0, null, -1L);
			break;
		}
		case 2:
			if (team != null)
			{
				team.Dismiss();
			}
			UEGlobal.AddChatMessage(UEGlobal.GetString("TEAM_DISMISS"), UENetDef.ChatChannel.TEAM, -1L, null, 1, 0, null, -1L);
			break;
		case 3:
			if (team != null)
			{
				team.SetLeaderId(teamLeave_Re.new_leader_id);
				team.RemoveMember(teamLeave_Re.leaver_id);
			}
			break;
		}
		UEGlobal.GetTeamMan().TeamInfoUpdata();
		UELogMan.LogError("team member leave,leave ===" + teamLeave_Re.leaver_id);
		return 0;
	}

	private static int On_Protocol_TeamAbdicate_Re(Protocol protocol)
	{
		TeamAbdicate_Re teamAbdicate_Re = protocol as TeamAbdicate_Re;
		if (teamAbdicate_Re.retcode != 0)
		{
			return 1;
		}
		if (UEGlobal.GetTeamMan() == null)
		{
			return 1;
		}
		UETeam team = UEGlobal.GetTeamMan().GetTeam(teamAbdicate_Re.team_id, false);
		if (team == null)
		{
			return 3;
		}
		team.SetLeaderId(teamAbdicate_Re.new_leader_id);
		UETeam team2 = UEGlobal.GetHostPlayer().Team;
		if (team2 != null && team2.GetTeamId() == team.GetTeamId())
		{
			UEGlobal.GetTeamMan().TeamAbdicate(team.GetLeaderId());
		}
		return 0;
	}

	private static int On_Protocol_TeamMemberInfoNotify(Protocol protocol)
	{
		TeamMemberInfoNotify p = protocol as TeamMemberInfoNotify;
		if (UEGlobal.GetTeamMan() != null)
		{
			UEGlobal.GetTeamMan().RefreshMemberInfo(p);
		}
		return 0;
	}

	private static int On_Protocol_TeamMemberNotify(Protocol protocol)
	{
		TeamMemberNotify teamMemberNotify = protocol as TeamMemberNotify;
		UETeam team = UEGlobal.GetHostPlayer().Team;
		if (team != null)
		{
			team.RefreshMember(teamMemberNotify.roleid, teamMemberNotify.level, teamMemberNotify.league_id, teamMemberNotify.prof);
			if (UEGlobal.GetTeamMan() != null)
			{
				UEGlobal.GetTeamMan().RefreshMember(teamMemberNotify.roleid);
			}
		}
		return 0;
	}

	private static int On_Protocol_TeamPickup(Protocol protocol)
	{
		TeamPickup teamPickup = protocol as TeamPickup;
		return 0;
	}

	private static int On_Protocol_TeamLineNotify(Protocol protocol)
	{
		TeamLineNotify teamLineNotify = protocol as TeamLineNotify;
		if (UEGlobal.GetTeamMan() == null)
		{
			return 0;
		}
		TeamMember memberById = UEGlobal.GetTeamMan().GetTeam(teamLineNotify.team_id, false).GetMemberById(teamLineNotify.roleid);
		if (memberById != null)
		{
			string arg = memberById.name.getString("UNICODE");
			string empty = string.Empty;
			if (teamLineNotify.line_id == 0)
			{
				empty = string.Format(UEGlobal.GetString("TEAM_MEMBER_OFFLINE"), arg);
				UEGlobal.AddChatMessage(empty, UENetDef.ChatChannel.SYSTEM, -1L, null, 1, 0, null, -1L);
			}
			else if (memberById.line_id == 0)
			{
				empty = string.Format(UEGlobal.GetString("TEAM_MEMBER_ONLINE"), arg);
				UEGlobal.AddChatMessage(empty, UENetDef.ChatChannel.SYSTEM, -1L, null, 1, 0, null, -1L);
			}
			memberById.line_id = teamLineNotify.line_id;
		}
		UEGlobal.GetTeamMan().TeamOnOffLine(teamLineNotify.roleid, teamLineNotify.line_id);
		return 0;
	}

	private static int On_Protocol_TeamInviteNotify(Protocol protocol)
	{
		if (UEGlobal.GetTeamMan() == null)
		{
			return 0;
		}
		TeamInviteNotify teamInviteNotify = protocol as TeamInviteNotify;
		int hrpc = UEGlobal.GetSession().AddRPC(teamInviteNotify);
		TeamInviteNotifyReq teamInviteNotifyReq = teamInviteNotify.GetArgument() as TeamInviteNotifyReq;
		if (!UENetDef.IsPlayerID(teamInviteNotifyReq.inviter_id) || UEGlobal.IsInBlackList(teamInviteNotifyReq.inviter_id))
		{
			return 0;
		}
		UEGlobal.GetTeamMan().TeamRequireInvite(teamInviteNotifyReq, hrpc);
		return 0;
	}

	private static int On_Protocol_TeamInstanceReset_Re(Protocol protocol)
	{
		TeamInstanceReset_Re teamInstanceReset_Re = protocol as TeamInstanceReset_Re;
		if (teamInstanceReset_Re.retcode != 0)
		{
			return 1;
		}
		return 0;
	}

	private static int On_Protocol_TeamListNotify(Protocol protocol)
	{
		TeamListNotify teamListNotify = protocol as TeamListNotify;
		if (UEGlobal.GetTeamMan() == null)
		{
			return 0;
		}
		UETeam team = UEGlobal.GetTeamMan().GetTeam(teamListNotify.team_id, true);
		for (int i = 0; i < teamListNotify.members.Count; i++)
		{
			TeamMember teamMember = teamListNotify.members[i] as TeamMember;
			if (teamMember.roleid == UEGlobal.GetHostPlayerID())
			{
				DlgMainSendVoice dialog = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
				if (dialog != null)
				{
					dialog.SwitchToTeam();
				}
			}
			if (!team.IsContainMember(teamMember.roleid) && UEGlobal.GetHostPlayerID() != (teamListNotify.members[i] as TeamMember).roleid)
			{
				UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("TEAM_JOIN_MEMBER"), teamMember.name.getString("UNICODE")), UENetDef.ChatChannel.TEAM, -1L, null, 1, 0, null, -1L);
			}
		}
		team.TeamUpdata(teamListNotify.team_id, teamListNotify.leader_id, (UETeam.Team_Type)teamListNotify.team_type, teamListNotify.members);
		for (int j = 0; j < teamListNotify.members.Count; j++)
		{
			UEPlayer player = UEGlobal.GetPlayer((teamListNotify.members[j] as TeamMember).roleid);
			if (player != null)
			{
				player.Team = team;
				player.UpdateHeadTeamFlag();
			}
		}
		UEGlobal.GetTeamMan().TeamInfoUpdata();
		UELogMan.LogError("TeamListNotify,notify member num ==" + teamListNotify.members.Count + " teamid =" + teamListNotify.team_id);
		return 0;
	}

	private static int On_Protocol_TeamMsgNotify(Protocol protocol)
	{
		TeamMessageNotify teamMessageNotify = protocol as TeamMessageNotify;
		OctetsStream octetsStream = OctetsStream.wrap(teamMessageNotify.data);
		switch ((int)teamMessageNotify.message_type)
		{
		case 1:
		{
			string arg = octetsStream.unmarshal_String();
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("TEAM_ALREADY_IN_TEAM"), arg));
			break;
		}
		case 3:
		{
			bool flag = octetsStream.unmarshal_boolean();
			long cid = octetsStream.unmarshal_long();
			string playerName = UEGlobal.GetPlayerName(cid, false);
			if (flag)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("TEAM_INVITE_OTHER_AGREE"), playerName));
			}
			else
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("TEAM_INVITE_OTHER_REFUSE"), playerName));
			}
			break;
		}
		}
		return 0;
	}

	private static int On_Protocol_TeamNotifyAddVital(Protocol protocol)
	{
		if (UEGlobal.GetTeamMan() == null)
		{
			return 0;
		}
		TeamNotifyAddVital teamNotifyAddVital = protocol as TeamNotifyAddVital;
		UETeam team = UEGlobal.GetTeamMan().GetTeam(teamNotifyAddVital.team_id, true);
		string empty = string.Empty;
		empty = ((teamNotifyAddVital.roleid != UEGlobal.GetHostPlayerID()) ? UEGlobal.GetPlayerName(teamNotifyAddVital.roleid, false) : UEGlobal.GetHostPlayerName());
		if (teamNotifyAddVital.flag == 0)
		{
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("STRENGTHPOINT_VITAL_BROADCST"), empty, teamNotifyAddVital.cost, teamNotifyAddVital.vital), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
		}
		else if (teamNotifyAddVital.flag == 2)
		{
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("STRENGTHPOINT_VITAL_BROADCST_FREE"), empty), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
		}
		return 0;
	}

	private static int On_Protocol_ResetInstanceTimes(Protocol protocol)
	{
		TeamNotifyResetInstanceTimes teamNotifyResetInstanceTimes = protocol as TeamNotifyResetInstanceTimes;
		string empty = string.Empty;
		empty = ((teamNotifyResetInstanceTimes.roleid != UEGlobal.GetHostPlayerID()) ? UEGlobal.GetPlayerName(teamNotifyResetInstanceTimes.roleid, false) : UEGlobal.GetHostPlayerName());
		int templId = (int)teamNotifyResetInstanceTimes.tids[0];
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)templId);
		UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("INSTANCE_REST_BROADCST"), empty, teamNotifyResetInstanceTimes.cost, dungeonConfig.name), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
		return 0;
	}

	public static void RegisterPrtclTeam(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(602, new HandlerStub(On_Protocol_TeamApply_Re, 2));
			handler.RegisterHandler(605, new HandlerStub(On_Protocol_TeamApplyRqst, 2));
			handler.RegisterHandler(604, new HandlerStub(On_Protocol_TeamInvite_Re, 2));
			handler.RegisterHandler(606, new HandlerStub(On_Protocol_TeamInviteRqst, 2));
			handler.RegisterHandler(610, new HandlerStub(On_Protocol_TeamJoinMember, 2));
			handler.RegisterHandler(612, new HandlerStub(On_Protocol_TeamLeave_Re, 2));
			handler.RegisterHandler(620, new HandlerStub(On_Protocol_TeamAbdicate_Re, 2));
			handler.RegisterHandler(622, new HandlerStub(On_Protocol_TeamMemberInfoNotify, 2));
			handler.RegisterHandler(623, new HandlerStub(On_Protocol_TeamMemberNotify, 2));
			handler.RegisterHandler(624, new HandlerStub(On_Protocol_TeamPickup, 2));
			handler.RegisterHandler(608, new HandlerStub(On_Protocol_TeamLineNotify, 2));
			handler.RegisterHandler(607, new HandlerStub(On_Protocol_TeamInviteNotify, 2));
			handler.RegisterHandler(614, new HandlerStub(On_Protocol_TeamInstanceReset_Re, 2));
			handler.RegisterHandler(609, new HandlerStub(On_Protocol_TeamListNotify, 2));
			handler.RegisterHandler(626, new HandlerStub(On_Protocol_TeamMsgNotify, 2));
			handler.RegisterHandler(629, new HandlerStub(On_Protocol_TeamNotifyAddVital, 2));
			handler.RegisterHandler(630, new HandlerStub(On_Protocol_ResetInstanceTimes, 2));
		}
	}
}
