using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;

public class UETeamMan
{
	public enum MEMBERSTATE
	{
		NONE = 0,
		OFF_LINE = 1,
		IN_DUNGEON = 2,
		OHTER_LINE = 3,
		FAR_AWAY = 4,
		NEAR = 5,
		HOME_LAND = 6,
		ROBOT = 7
	}

	private Dictionary<long, UETeam> _teamDic = new Dictionary<long, UETeam>();

	public void JoinMember(TeamMember member)
	{
		TeamInfoUpdata();
	}

	public void TeamApply(TeamApplyRqstReq argu, int hrpc)
	{
		string text = string.Format(UEGlobal.GetString("TEAM_APPLE"), argu.name.getString("Unicode"));
		UEMessageCenterMan.MessageDelegate messageDelegate = null;
		messageDelegate = ((!UEPlayerUtil.IsHostInChaosMazeMap()) ? ((UEMessageCenterMan.MessageDelegate)((bool b, object obj) =>
		{
			if (b)
			{
				UEC2SDlv.TeamApplyRqst(0, hrpc);
			}
			else
			{
				UEC2SDlv.TeamApplyRqst(1, hrpc);
			}
		})) : ((UEMessageCenterMan.MessageDelegate)((bool b, object obj) =>
		{
			if (b)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAOSMAZE_TEAM_ACCEPT_FORBID"));
				UEC2SDlv.TeamApplyRqst(1, hrpc);
			}
			else
			{
				UEC2SDlv.TeamApplyRqst(1, hrpc);
			}
		})));
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		if (messageCenter.HaveRepeatInvite(text, argu.applyer_id))
		{
			UESession session = UEGlobal.GetSession();
			if (session != null)
			{
				session.DeleteRPC(hrpc);
			}
			return;
		}
		UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
		inviteInfo.Roleid = argu.applyer_id;
		inviteInfo.Name = argu.name.getString("UNICODE");
		inviteInfo.Level = argu.level;
		inviteInfo.Profession = argu.prof;
		inviteInfo.Desc = text;
		inviteInfo.time = UETimeUtil.GetTime();
		inviteInfo.InvType = UEMessageCenterMan.InviteType.TeamApply;
		messageCenter.AddMessage(text, UEMessageCenterMan.MessageType.Invite, messageDelegate, inviteInfo);
	}

	public void TeamInvited(TeamInviteRqstReq argu, int hrpc)
	{
		string text = string.Format(UEGlobal.GetString("TEAM_INVITE"), argu.name.getString("Unicode"));
		UEMessageCenterMan.MessageDelegate messageDelegate = null;
		messageDelegate = ((!UEPlayerUtil.IsHostInChaosMazeMap()) ? ((UEMessageCenterMan.MessageDelegate)((bool b, object obj) =>
		{
			if (b)
			{
				UEC2SDlv.TeamInviteRqst(0, hrpc);
			}
			else
			{
				UEC2SDlv.TeamInviteRqst(1, hrpc);
			}
		})) : ((UEMessageCenterMan.MessageDelegate)((bool b, object obj) =>
		{
			if (b)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAOSMAZE_TEAM_JOIN_FORBID"));
				UEC2SDlv.TeamInviteRqst(1, hrpc);
			}
			else
			{
				UEC2SDlv.TeamInviteRqst(1, hrpc);
			}
		})));
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		if (messageCenter.HaveRepeatInvite(text, argu.inviter_id))
		{
			UESession session = UEGlobal.GetSession();
			if (session != null)
			{
				session.DeleteRPC(hrpc);
			}
			return;
		}
		UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
		inviteInfo.Roleid = argu.inviter_id;
		inviteInfo.Name = argu.name.getString("UNICODE");
		inviteInfo.Level = argu.level;
		inviteInfo.Profession = argu.prof;
		inviteInfo.Desc = text;
		inviteInfo.InvType = UEMessageCenterMan.InviteType.TeamInvite;
		inviteInfo.time = UETimeUtil.GetTime();
		messageCenter.AddMessage(text, UEMessageCenterMan.MessageType.Invite, messageDelegate, inviteInfo);
	}

	public void TeamRequireInvite(TeamInviteNotifyReq argu, int hrpc)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.Team == null)
		{
			return;
		}
		TeamMember memberById = hostPlayer.Team.GetMemberById(argu.inviter_id);
		if (memberById == null)
		{
			return;
		}
		string text = string.Format(UEGlobal.GetString("TEAM_REQUITE_INVITE"), memberById.name.getString("Unicode"), argu.invitee_name.getString("Unicode"));
		UEMessageCenterMan.MessageDelegate messageDelegate = null;
		messageDelegate = ((!UEPlayerUtil.IsHostInChaosMazeMap()) ? ((UEMessageCenterMan.MessageDelegate)((bool b, object obj) =>
		{
			if (b)
			{
				UEC2SDlv.TeamInviteNotify(0, hrpc);
			}
			else
			{
				UEC2SDlv.TeamInviteNotify(1, hrpc);
				string hostPlayerName = UEGlobal.GetHostPlayerName();
				string msg = string.Format(UEGlobal.GetString("TEAM_LEADER_REJECT"), hostPlayerName, argu.invitee_name.getString("Unicode"));
				UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
			}
		})) : ((UEMessageCenterMan.MessageDelegate)((bool b, object obj) =>
		{
			if (b)
			{
				UEC2SDlv.TeamInviteNotify(1, hrpc);
				string hostPlayerName = UEGlobal.GetHostPlayerName();
				string msg = string.Format(UEGlobal.GetString("CHAOSMAZE_TEAM_ACCEPT_FORBID"), hostPlayerName, argu.invitee_name.getString("Unicode"));
				UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
			}
			else
			{
				UEC2SDlv.TeamInviteNotify(1, hrpc);
				string hostPlayerName2 = UEGlobal.GetHostPlayerName();
				string msg2 = string.Format(UEGlobal.GetString("TEAM_LEADER_REJECT"), hostPlayerName2, argu.invitee_name.getString("Unicode"));
				UEGlobal.AddChatMessage(msg2, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
			}
		})));
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		if (messageCenter.HaveRepeatInvite(text, argu.inviter_id))
		{
			UESession session = UEGlobal.GetSession();
			if (session != null)
			{
				session.DeleteRPC(hrpc);
			}
			return;
		}
		UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
		inviteInfo.Roleid = argu.inviter_id;
		inviteInfo.Name = memberById.name.getString("Unicode");
		inviteInfo.Level = memberById.level;
		inviteInfo.Profession = memberById.prof;
		inviteInfo.Desc = text;
		inviteInfo.InvType = UEMessageCenterMan.InviteType.TeamInviteSuggest;
		inviteInfo.time = UETimeUtil.GetTime();
		messageCenter.AddMessage(text, UEMessageCenterMan.MessageType.Invite, messageDelegate, inviteInfo);
	}

	public void TeamInfoUpdata()
	{
		DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.UpdateTeamList();
		}
	}

	public void TeamAbdicate(long leaderId)
	{
		DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshLeader(leaderId);
		}
	}

	public void RefreshMember(long roleId)
	{
		DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshMember(roleId);
		}
	}

	public void RefreshMemberInfo(TeamMemberInfoNotify p)
	{
		if (p == null)
		{
			return;
		}
		if (p.infos != null)
		{
			if (UEGlobal.GetTeamMan() == null)
			{
				return;
			}
			UETeam team = UEGlobal.GetTeamMan().GetTeam(p.team_id, false);
			if (team != null)
			{
				team.AddTeamMemberInfo(p.infos);
			}
		}
		DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshMemberInfo(p.infos);
		}
	}

	public void TeamOnOffLine(long roleId, int lineId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			hostPlayer.Team.RefreshLine(roleId, lineId);
		}
		DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.OnOffLine(roleId, lineId);
		}
	}

	public UETeam GetTeam(long teamId, bool createIfNull)
	{
		UETeam uETeam = null;
		if (_teamDic.ContainsKey(teamId))
		{
			uETeam = _teamDic[teamId];
		}
		else if (createIfNull)
		{
			uETeam = new UETeam(teamId);
			_teamDic.Add(teamId, uETeam);
		}
		return uETeam;
	}

	public void DeleTeam(long teamId)
	{
		if (_teamDic.ContainsKey(teamId))
		{
			_teamDic[teamId] = null;
			_teamDic.Remove(teamId);
		}
	}

	public UETeam GetTeamByPlayId(long playId)
	{
		Dictionary<long, UETeam>.Enumerator enumerator = _teamDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UETeam value = enumerator.Current.Value;
			for (int i = 0; i < value.memberList.Count; i++)
			{
				if (value.memberList[i].roleid == playId)
				{
					return value;
				}
			}
		}
		return null;
	}

	public void OnRallyNotifyReceived(long idPlayer, string pszMsg)
	{
	}

	public void Release()
	{
		_teamDic.Clear();
		DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
		if (dialog != null)
		{
			dialog.Clear();
		}
	}

	public static bool CheckTeamLimit(bool showNotify)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEDungeon.DUNGEON_TYPE dUNGEON_TYPE = UEDungeon.DUNGEON_TYPE.ERROR;
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				dUNGEON_TYPE = dungeon.GetDungeonType();
			}
			bool flag = false;
			UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
			if (campBattleMan != null)
			{
				flag = campBattleMan.IsInCampBattleMap();
			}
			if (dUNGEON_TYPE != UEDungeon.DUNGEON_TYPE.BATTLE && !flag)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
				}
				return true;
			}
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			}
			return true;
		}
		return false;
	}
}
