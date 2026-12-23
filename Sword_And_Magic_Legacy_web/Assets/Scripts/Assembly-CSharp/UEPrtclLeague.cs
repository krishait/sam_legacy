using GNET;
using GNET.Common;
using GNET.Rpcdata;

public class UEPrtclLeague
{
	private static int On_Protocol_CreateLeague_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		CreateLeague_Re createLeague_Re = (CreateLeague_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)createLeague_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		if (createLeague_Re.league_info != null)
		{
			UEHostUser hostUser = UEGlobal.GetHostUser();
			if (hostUser == null)
			{
				return 0;
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_CREATE_SUCCES"), DlgTipMan.MessageType.SPECIAL);
			hostUser.LeagueMan.OnLeagueDataReceived(createLeague_Re.league_info);
			UEGlobal.GetHostPlayer().LeagueCaste = LEAGUE_CASTES.CASTE_CHAIRMAN;
			UELeague league = hostUser.LeagueMan.GetLeague(createLeague_Re.league_info.league_id);
			if (league != null)
			{
				UEGlobal.GetHostPlayer().SetLeague(league);
				if (UEGlobal.GetLeagueMan() != null)
				{
					UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
				}
				UEGlobal.GetUIMan().CloseDialog<DlgLeagueCreate>();
				UEGlobal.GetUIMan().OpenDialog<DlgLeagueMain>();
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.CREATE, league.GetId(), league.GetLevel());
			}
		}
		return 0;
	}

	private static int On_Protocol_LeagueGet_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueGet_Re leagueGet_Re = (LeagueGet_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueGet_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			if (leagueGet_Re.league_info.league_id != 0)
			{
				UEGlobal.NotifyNetError(retcode);
			}
			return 0;
		}
		if (leagueGet_Re.league_info.league_id == 0)
		{
			return 0;
		}
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser == null)
		{
			return 0;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		hostUser.LeagueMan.OnLeagueDataReceived(leagueGet_Re.league_info);
		UELeague league = UEGlobal.GetLeagueMan().GetLeague(leagueGet_Re.league_info.league_id);
		league.SetHostInfo(leagueGet_Re.league_info.members[0] as LeagueMemberInfo);
		UEGlobal.GetHostPlayer().SetLeague(league);
		if (UEGlobal.GetLeagueBossMan() != null)
		{
			UEGlobal.GetLeagueBossMan().SetLeagueBossInfo(leagueGet_Re.league_info.boss_infos);
		}
		if (UEGlobal.GetSkillLeagueMan() != null)
		{
			UEGlobal.GetSkillLeagueMan().SetLeagueSkillItemInfo(leagueGet_Re.league_info.skill_info);
		}
		UEGlobal.GetLeagueMan().RequestLeagueApplyList(0u);
		DlgLeague dialog = UEGlobal.GetUIMan().GetDialog<DlgLeague>();
		if (dialog != null)
		{
			dialog.SetData();
		}
		return 0;
	}

	private static int On_Protocol_GetLeagueList_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetLeagueBasicInfoList_Re getLeagueBasicInfoList_Re = (GetLeagueBasicInfoList_Re)protocol;
		if (getLeagueBasicInfoList_Re.leagues.Count <= 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_NONE"));
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog<DlgLeagueJoinOrCreate>();
			if (UEGlobal.GetHostUser() != null)
			{
				UEGlobal.GetHostUser().LeagueMan.Clear();
				UEGlobal.GetHostUser().LeagueMan.PageNum = getLeagueBasicInfoList_Re.page_num;
				UEGlobal.GetHostUser().LeagueMan.PageTotal = getLeagueBasicInfoList_Re.page_total;
				for (int i = 0; i < getLeagueBasicInfoList_Re.leagues.Count; i++)
				{
					UEGlobal.GetHostUser().LeagueMan.OnLeagueDataReceived(getLeagueBasicInfoList_Re.leagues[i] as LeagueBasicInfo);
				}
			}
			DlgLeagueJoin dlgLeagueJoin = UEGlobal.GetUIMan().OpenDialog<DlgLeagueJoin>();
			if (dlgLeagueJoin != null && dlgLeagueJoin.IsShow())
			{
				dlgLeagueJoin.Init(getLeagueBasicInfoList_Re.leagues, getLeagueBasicInfoList_Re.page_num, getLeagueBasicInfoList_Re.page_total);
			}
		}
		return 0;
	}

	private static int On_Protocol_ApplyJoinLeague_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		ApplyJoinLeague_Re applyJoinLeague_Re = (ApplyJoinLeague_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)applyJoinLeague_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		UELeague league = UEGlobal.GetLeagueMan().GetLeague(applyJoinLeague_Re.league_id);
		if (league != null)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_APPLY_SUCCESS"), league.GetName()));
		}
		DlgLeagueCreate dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueCreate>();
		if (dialog != null)
		{
			dialog.Close();
		}
		return 0;
	}

	private static int On_Protocol_LeagueAuditApply_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		LeagueAuditApply_Re leagueAuditApply_Re = (LeagueAuditApply_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueAuditApply_Re.retcode;
		switch (retcode)
		{
		case NET_ERROR.ERR_LEAGUE_ROLE_NOT_IN_APPLICANTS:
		{
			UEGlobal.NotifyNetError(retcode);
			DlgLeagueApplyList dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLeagueApplyList>();
			if (dialog2 != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueApplyList(dialog2.Page);
			}
			return 0;
		}
		case NET_ERROR.ERR_SUCCESS:
		{
			if (leagueAuditApply_Re.bAgree != 1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_AUDIT_REFUSE"));
			}
			else
			{
				UEPlayer player = UEGlobal.GetPlayer(leagueAuditApply_Re.apply_player_id);
				if (player != null)
				{
					player.LeagueCaste = LEAGUE_CASTES.CASTE_RESERVE;
				}
			}
			DlgLeagueApplyList dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueApplyList>();
			if (dialog != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueApplyList(dialog.Page);
			}
			UEGlobal.GetLeagueMan().RequestLeagueMemberList(0u);
			break;
		}
		default:
			UEGlobal.NotifyNetError(retcode);
			break;
		}
		return 0;
	}

	private static int On_Protocol_NewApplyJoinLeague_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		NewApplyJoinLeague newApplyJoinLeague = (NewApplyJoinLeague)protocol;
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			hostLeague.NewRequestJoin = true;
		}
		return 0;
	}

	private static int On_Protocol_NotifyLeagueKickout(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		NotifyLeagueKickout notifyLeagueKickout = (NotifyLeagueKickout)protocol;
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_EXPELED"));
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.BANISHMENT, hostLeague.GetId(), hostLeague.GetLevel());
		}
		UELeagueUtils.ClearPlayerLeague(UEGlobal.GetPlayer(notifyLeagueKickout.roleid));
		DlgLeagueMain dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMain>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.Close();
		}
		return 0;
	}

	private static int On_Protocol_GetLeagueApplyList_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null || hostLeague.mID == 0)
		{
			return 0;
		}
		GetLeagueApplyList_Re getLeagueApplyList_Re = (GetLeagueApplyList_Re)protocol;
		if (getLeagueApplyList_Re.retcode != 0)
		{
			return 0;
		}
		if (hostLeague != null)
		{
			hostLeague.GetDetail().SetLeagueApplyList(getLeagueApplyList_Re.applyinfos);
			hostLeague.ApplyPageNow = getLeagueApplyList_Re.page_num;
			hostLeague.ApplyPageTotal = getLeagueApplyList_Re.page_total;
		}
		DlgLeagueApplyList dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueApplyList>();
		if (dialog != null)
		{
			dialog.SetData();
		}
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.LeagueApply, hostLeague.IsShowRedPointLeagueApply());
		}
		return 0;
	}

	private static int On_Protocol_LeagueInvite_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueInvite_Re leagueInvite_Re = (LeagueInvite_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueInvite_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_INVITE_SUCCESS"));
		return 0;
	}

	private static int On_Protocol_JoinLeagueResult(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		JoinLeagueResult joinLeagueResult = (JoinLeagueResult)protocol;
		if (joinLeagueResult.bAgree == 1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_JOIN_SUCCESS"));
			DlgLeagueJoin dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueJoin>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.Close();
			}
			UEPlayer player = UEGlobal.GetPlayer(joinLeagueResult.roleid);
			if (player != null)
			{
				player.LeagueCaste = LEAGUE_CASTES.CASTE_RESERVE;
			}
			UELeague hostLeague = UEGlobal.GetHostLeague();
			if (hostLeague != null)
			{
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.JOIN, hostLeague.GetId(), hostLeague.GetLevel());
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_JOIN_FAIL"));
		}
		return 0;
	}

	private static int On_Protocol_NotifyLeagueInvite(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		NotifyLeagueInvite notifyLeagueInvite = (NotifyLeagueInvite)protocol;
		if (UEGlobal.IsInBlackList(notifyLeagueInvite.inviter_id))
		{
			return 3;
		}
		string arg = UEDataUtil.UnmarshalString(notifyLeagueInvite.inviter_name);
		string arg2 = UEDataUtil.UnmarshalString(notifyLeagueInvite.league_name);
		string text = string.Format(UEGlobal.GetString("LEAGUE_JOIN_NOTIFY"), arg, arg2);
		UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
		inviteInfo.Desc = text;
		inviteInfo.Roleid = notifyLeagueInvite.inviter_id;
		inviteInfo.Name = notifyLeagueInvite.inviter_name.getString("UNICODE");
		inviteInfo.Profession = notifyLeagueInvite.inviter_prof;
		inviteInfo.Level = notifyLeagueInvite.inviter_level;
		inviteInfo.obj = notifyLeagueInvite;
		inviteInfo.time = UETimeUtil.GetTime();
		inviteInfo.InvType = UEMessageCenterMan.InviteType.LeagueInvite;
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null && !messageCenter.HaveRepeatInvite(text, inviteInfo.Roleid))
		{
			messageCenter.AddMessage(text, UEMessageCenterMan.MessageType.Invite, AddRequestorCallback, inviteInfo);
		}
		return 0;
	}

	private static void AddRequestorCallback(bool b, object obj)
	{
		UEMessageCenterMan.InviteInfo inviteInfo = obj as UEMessageCenterMan.InviteInfo;
		if (inviteInfo != null)
		{
			NotifyLeagueInvite notifyLeagueInvite = (NotifyLeagueInvite)inviteInfo.obj;
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestAgreeJoinLeague(notifyLeagueInvite.league_id, notifyLeagueInvite.inviter_id, b);
			}
		}
	}

	private static int On_Protocol_AgreeJoinLeague_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		AgreeJoinLeague_Re agreeJoinLeague_Re = (AgreeJoinLeague_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)agreeJoinLeague_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		if (agreeJoinLeague_Re.agree == 1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_JOIN_SUCCESS"), DlgTipMan.MessageType.SUCCES);
			DlgLeagueJoin dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueJoin>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.Close();
				if (UEGlobal.GetLeagueMan() != null)
				{
					UEGlobal.GetLeagueMan().RequestLeagueMemberList(0u);
				}
			}
			UELeague hostLeague = UEGlobal.GetHostLeague();
			if (hostLeague != null)
			{
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.JOIN, hostLeague.GetId(), hostLeague.GetLevel());
			}
		}
		else if (agreeJoinLeague_Re.roleid == UEGlobal.GetHostPlayer().CID)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_JOIN_FAIL"));
		}
		return 0;
	}

	private static int On_Protocol_LeagueResign_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueResign_Re leagueResign_Re = (LeagueResign_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueResign_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UELeagueDetail detail = hostLeague.GetDetail();
			if (detail != null)
			{
				detail.SetCaste(leagueResign_Re.roleid, 1);
			}
		}
		DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
		if (dialog != null)
		{
			dialog.OnCasteChanged(leagueResign_Re.roleid, 1);
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_RESIGN_SUCCESS"));
		return 0;
	}

	private static int On_Protocol_WithdrawLeague_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		WithdrawLeague_Re withdrawLeague_Re = (WithdrawLeague_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)withdrawLeague_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeagueUtils.ClearPlayerLeague(UEGlobal.GetHostPlayer());
		UEGlobal.GetUIMan().CloseDialog<DlgLeagueMain>();
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_WITHDRAW_SUCCESS"));
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.WITHDRAWAL, hostLeague.GetId(), hostLeague.GetLevel());
		}
		return 0;
	}

	private static int On_Protocol_LeagueAddMember(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return 0;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return 0;
		}
		LeagueAddMember leagueAddMember = (LeagueAddMember)protocol;
		detail.AddMember(leagueAddMember.member_info);
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(leagueAddMember.member_info.roleid);
		if (elsePlayer != null)
		{
			elsePlayer.SetLeague(hostLeague);
		}
		DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
		if (dialog != null)
		{
			dialog.OnMemberChanged(leagueAddMember.member_info);
		}
		return 0;
	}

	private static int On_Protocol_LeagueSyncMember(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return 0;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return 0;
		}
		LeagueSyncMember leagueSyncMember = (LeagueSyncMember)protocol;
		detail.SyncMemberInfo(leagueSyncMember.member_change_info);
		DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
		if (dialog != null)
		{
			dialog.OnMemberChanged(detail.GetLeagueMemberInfo(leagueSyncMember.member_change_info.roleid));
		}
		return 0;
	}

	private static int On_Protocol_GetLeagueBriefInfo_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetLeagueBriefInfo_Re getLeagueBriefInfo_Re = (GetLeagueBriefInfo_Re)protocol;
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().OnLeagueDataReceived(getLeagueBriefInfo_Re.league_info);
		}
		return 0;
	}

	private static int On_Protocol_GetLeagueMemberInfo_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetLeagueMemberInfo_Re getLeagueMemberInfo_Re = (GetLeagueMemberInfo_Re)protocol;
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			hostLeague.GetDetail().SetLeagueMemberList(getLeagueMemberInfo_Re.members);
			hostLeague.MemberPageNow = getLeagueMemberInfo_Re.page;
			hostLeague.MemberPageTotal = getLeagueMemberInfo_Re.page_total;
		}
		DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
		if (dialog != null)
		{
			dialog.SetData();
		}
		DlgLeague dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLeague>();
		if (dialog2 != null)
		{
			dialog2.SetData();
		}
		return 0;
	}

	private static int On_Protocol_LeagueBroadcast(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		LeagueBroadcast leagueBroadcast = (LeagueBroadcast)protocol;
		string text = UELeagueUtils.FormatLeagueMessage(leagueBroadcast.msginfo);
		if (!string.IsNullOrEmpty(text))
		{
			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.LEAGUE, -1L, null, 0, 0, null, -1L);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		LEAGUE_MESSAGE_CATEGORY category = (LEAGUE_MESSAGE_CATEGORY)leagueBroadcast.msginfo.category;
		OctetsStream octetsStream = new OctetsStream(leagueBroadcast.msginfo.data);
		int v = 0;
		octetsStream.unmarshal(ref v);
		switch (category)
		{
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_JOINED_BY_REQUEST:
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_AUTO_JOIN:
		{
			DlgLeagueMember dialog7 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
			if (dialog7 != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueMemberList(dialog7.Page);
			}
			else
			{
				UEGlobal.GetLeagueMan().RequestLeagueMemberList(0u);
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_NEW_JOIN_REQUEST:
		{
			DlgLeagueCreate dialog5 = UEGlobal.GetUIMan().GetDialog<DlgLeagueCreate>();
			if (dialog5 != null && dialog5.IsShow())
			{
				dialog5.Close();
				UEGlobal.GetUIMan().OpenDialog<DlgLeagueMain>();
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_ANNOUNCEMENT:
		{
			Octets octets = octetsStream.unmarshal_Octets();
			UELeague league = hostPlayer.GetLeague();
			if (league != null)
			{
				league.SetAnnounce_Inner(octets.getString("UNICODE"));
			}
			DlgLeague dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLeague>();
			if (dialog3 != null && dialog3.IsShow())
			{
				dialog3.SetAnnounce(octets.getString("UNICODE"));
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_DISMISSED:
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RECYCLE:
		{
			UELeague league2 = hostPlayer.GetLeague();
			if (league2 != null)
			{
				if (league2.GetDataState() == UELeague.LeagueDataState.DATA_DETAILED && league2.GetDetail() != null)
				{
					for (int i = 0; i < league2.GetDetail().GetMembers().Count; i++)
					{
						LeagueMemberInfo leagueMemberInfo = league2.GetDetail().GetMembers()[i] as LeagueMemberInfo;
						if (leagueMemberInfo != null && leagueMemberInfo.roleid != hostPlayer.CID)
						{
							UELeagueUtils.ClearPlayerLeague(UEGlobal.GetPlayer(leagueMemberInfo.roleid));
						}
					}
				}
				league2.ClearData();
			}
			UELeagueUtils.ClearPlayerLeague(hostPlayer);
			DlgLeagueMain dialog8 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMain>();
			if (dialog8 != null && dialog8.IsShow())
			{
				dialog8.Close();
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CHAIRMAN_DIVERTED:
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CHAIRMAN_DEMISED:
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RESIGN:
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_AUTO_CASTE_CHANGED:
		{
			DlgLeagueMember dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
			if (dialog2 != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueMemberList(dialog2.Page);
			}
			UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CASTE_CHANGED:
			UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_MEMBER_QUIT:
		{
			UELeagueUtils.ClearPlayerLeague(UEGlobal.GetPlayer(leagueBroadcast.msginfo.roleid));
			DlgLeagueMember dialog6 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
			if (dialog6 != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueMemberList(dialog6.Page);
			}
			UELeague hostLeague2 = UEGlobal.GetHostLeague();
			if (hostLeague2 != null)
			{
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.WITHDRAWAL, hostLeague2.GetId(), hostLeague2.GetLevel());
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_LEVELUP:
		{
			UELeague hostLeague3 = UEGlobal.GetHostLeague();
			if (hostLeague3 != null)
			{
				ushort num2 = octetsStream.unmarshal_ushort();
				int reputation_exp = octetsStream.unmarshal_int();
				int reputation_money = octetsStream.unmarshal_int();
				if (leagueBroadcast.msginfo.roleid == UEGlobal.GetHostPlayerID())
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_LEVEL_UP_SUCCES"), DlgTipMan.MessageType.SPECIAL);
				}
				hostLeague3.LeagueLevelUp((short)num2, reputation_exp, reputation_money);
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.LEVEL_UP, hostLeague3.GetId(), hostLeague3.GetLevel());
			}
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RENAME:
		{
			Octets octets2 = octetsStream.unmarshal_Octets();
			DlgLeague dialog4 = UEGlobal.GetUIMan().GetDialog<DlgLeague>();
			if (dialog4 != null && dialog4.IsShow())
			{
				dialog4.SetName(octets2.getString("UNICODE"));
			}
			UELeague hostLeague = UEGlobal.GetHostLeague();
			if (hostLeague != null)
			{
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.CHANGE_NAME, hostLeague.GetId(), hostLeague.GetLevel());
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_SKILL_ITEM_NUM_CHANGED:
		{
			LEAGUE_CASTES caste = (LEAGUE_CASTES)octetsStream.unmarshal_byte();
			int leftItemNum = octetsStream.unmarshal_byte();
			if (UEGlobal.GetSkillLeagueMan() != null)
			{
				UEGlobal.GetSkillLeagueMan().ChangeLeagueSkillItemNum(caste, leftItemNum);
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_ADD_CAMP:
		{
			int num = octetsStream.unmarshal_byte();
			UECampBattleMan.CAMP_ENUM camp = (UECampBattleMan.CAMP_ENUM)num;
			UECampBattleMan.SetHostCamp(hostPlayer, camp);
			DlgJoinTheCamp dialog = UEGlobal.GetUIMan().GetDialog<DlgJoinTheCamp>();
			if (dialog != null)
			{
				UEGlobal.GetUIMan().CloseDialog<DlgJoinTheCamp>();
				UEGlobal.GetUIMan().OpenDialog<DlgTheCamp>();
			}
			string msg = string.Format(UEGlobal.GetString("LEAGUE_ADD_CAMP"), UECampBattleMan.GetCampName(camp));
			UEChatMan.AddChatMessage(msg, UENetDef.ChatChannel.LEAGUE, -1L, null, 0, 0, null, -1L);
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_IMPEACH_SUCCES:
			UEC2SDlv.GetLeagueAccuseInfo();
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_IMPEACH_START:
			UEC2SDlv.GetLeagueAccuseInfo();
			break;
		default:
			UEGlobal.ShowNotify(text);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_DISMISS_START:
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RECOVERED:
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_SET_ACTIVITY:
			break;
		}
		return 0;
	}

	private static int On_Protocol_DismissLeague_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		DismissLeague_Re dismissLeague_Re = (DismissLeague_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)dismissLeague_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			hostLeague.SetLeagueStatus(hostLeague.GetLeagueStatus() | 0x20);
			DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
			if (dialog != null)
			{
				dialog.SetData();
			}
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.BREAK_UP, hostLeague.GetId(), hostLeague.GetLevel());
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_DISMISSED_SUCCESS"));
		return 0;
	}

	private static int On_Protocol_UndoDismissLeague_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		UndoDismissLeague_Re undoDismissLeague_Re = (UndoDismissLeague_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)undoDismissLeague_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			hostLeague.SetLeagueStatus(hostLeague.GetLeagueStatus() & 0xFFFFFFDFu);
			DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
			if (dialog != null)
			{
				dialog.SetData();
			}
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.CANCEL_BREAK_UP, hostLeague.GetId(), hostLeague.GetLevel());
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_UNDODISMISSED_SUCCESS"));
		return 0;
	}

	private static int On_Protocol_LeagueCommission_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueCommission_Re leagueCommission_Re = (LeagueCommission_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueCommission_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UELeagueDetail detail = hostLeague.GetDetail();
			if (detail != null)
			{
				detail.SetCaste(leagueCommission_Re.target_player_id, leagueCommission_Re.caste);
			}
		}
		DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
		if (dialog != null)
		{
			dialog.OnCasteChanged(leagueCommission_Re.target_player_id, leagueCommission_Re.caste);
		}
		return 0;
	}

	private static int On_Protocol_LeagueExpel_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		LeagueExpel_Re leagueExpel_Re = (LeagueExpel_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueExpel_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
		if (dialog != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueMemberList(dialog.Page);
		}
		return 0;
	}

	private static int On_Protocol_LeagueDemise_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		LeagueDemise_Re leagueDemise_Re = (LeagueDemise_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueDemise_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
		if (dialog != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueMemberList(dialog.Page);
		}
		UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
		return 0;
	}

	private static int On_Protocol_LeagueReputationNotify(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueReputationNotify leagueReputationNotify = (LeagueReputationNotify)protocol;
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null && hostLeague.GetId() == leagueReputationNotify.leagueid)
		{
			UELeagueDetail detail = hostLeague.GetDetail();
			if (detail != null && leagueReputationNotify.category == 0)
			{
				detail.SetReputation(leagueReputationNotify.reputation);
			}
		}
		return 0;
	}

	private static int On_Protocol_SyncLeagueName(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		SyncLeagueName syncLeagueName = (SyncLeagueName)protocol;
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null && hostLeague.GetId() == syncLeagueName.leagueid)
		{
			hostLeague.SetName(UEDataUtil.UnmarshalString(syncLeagueName.league_name));
		}
		UELeagueMan leagueMan = UEGlobal.GetLeagueMan();
		if (leagueMan != null)
		{
			UELeague league = leagueMan.GetLeague(syncLeagueName.leagueid);
			if (league != null)
			{
				league.SetName(UEDataUtil.UnmarshalString(syncLeagueName.league_name));
			}
		}
		return 0;
	}

	private static int On_Protocol_LeagueTaskCounterNotify(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueTaskCounterNotify leagueTaskCounterNotify = (LeagueTaskCounterNotify)protocol;
		return 0;
	}

	private static int On_Protocol_LeagueAnnounceChange(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		ModifyLeagueAnnounce_Re modifyLeagueAnnounce_Re = (ModifyLeagueAnnounce_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)modifyLeagueAnnounce_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		return 0;
	}

	private static int On_Protocol_LeagueRename_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueRename_Re leagueRename_Re = (LeagueRename_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueRename_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.CHANGE_NAME, hostLeague.GetId(), hostLeague.GetLevel());
		}
		return 0;
	}

	private static int On_Protocol_RefuseAllApply_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		LeagueRefuseAllApply_Re leagueRefuseAllApply_Re = (LeagueRefuseAllApply_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueRefuseAllApply_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		DlgLeagueApplyList dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueApplyList>();
		if (dialog != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueApplyList(dialog.Page);
		}
		return 0;
	}

	private static int On_Protocol_ModifyRights_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueModifyRights_Re leagueModifyRights_Re = (LeagueModifyRights_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueModifyRights_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return 0;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return 0;
		}
		LeagueInfo leagueInfo = detail.GetLeagueInfo();
		if (leagueInfo == null)
		{
			return 0;
		}
		leagueInfo.rights = leagueModifyRights_Re.rights;
		DlgLeaguePower dialog = UEGlobal.GetUIMan().GetDialog<DlgLeaguePower>();
		if (dialog != null)
		{
			dialog.SetData();
		}
		return 0;
	}

	private static int On_Protocol_GetAllMapOwnerLeagueID_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetAllMapOwnerLeague_Re getAllMapOwnerLeague_Re = (GetAllMapOwnerLeague_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getAllMapOwnerLeague_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null && gameRun.MapIDLeagugeOccupationID == null)
		{
			return 1;
		}
		UELeagueActivityMan leagueActivityMan = UEGlobal.GetLeagueActivityMan();
		gameRun.MapIDLeagugeOccupationID.Clear();
		for (int i = 0; i < getAllMapOwnerLeague_Re.owner_infos.Count; i++)
		{
			MapOwnerLeague mapOwnerLeague = getAllMapOwnerLeague_Re.owner_infos[i] as MapOwnerLeague;
			if (gameRun.MapIDLeagugeOccupationID == null || mapOwnerLeague == null)
			{
				continue;
			}
			gameRun.MapIDLeagugeOccupationID.Add((int)mapOwnerLeague.map_tid, mapOwnerLeague);
			if (leagueActivityMan == null || !leagueActivityMan.IsLeagueWarTimeEnd())
			{
				continue;
			}
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			if (insanceConf == null)
			{
				continue;
			}
			InstanceInfo instanceInfo = insanceConf.GetInstanceInfo((int)mapOwnerLeague.map_tid);
			if (instanceInfo == null)
			{
				continue;
			}
			UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
			if (clientSpecialConf == null)
			{
				continue;
			}
			if (mapOwnerLeague.map_tid == clientSpecialConf.SpecialLeagueWarMapid)
			{
				if (leagueActivityMan.IsPurgatoryDay())
				{
					UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("CHAT_LEAGUE_WAR_WIN"), mapOwnerLeague.league_name.getString("UNICODE"), instanceInfo.Name), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
				}
			}
			else if (!leagueActivityMan.IsPurgatoryDay())
			{
				UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("CHAT_LEAGUE_WAR_WIN"), mapOwnerLeague.league_name.getString("UNICODE"), instanceInfo.Name), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			}
		}
		return 0;
	}

	private static int On_Protocol_SetAutoJoinLeagueCFG_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		SetAutoJoinLeagueCfg_Re setAutoJoinLeagueCfg_Re = (SetAutoJoinLeagueCfg_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)setAutoJoinLeagueCfg_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return 0;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return 0;
		}
		LeagueInfo leagueInfo = detail.GetLeagueInfo();
		if (leagueInfo != null)
		{
			leagueInfo.auto_join_level_min = setAutoJoinLeagueCfg_Re.level_min;
			leagueInfo.auto_join_switch = setAutoJoinLeagueCfg_Re.auto_join_switch;
		}
		return 0;
	}

	private static int On_Protocol_LeagueUpgrade_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueUpgrade_Re leagueUpgrade_Re = (LeagueUpgrade_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueUpgrade_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.LEVEL_UP, hostLeague.GetId(), hostLeague.GetLevel());
		}
		return 0;
	}

	private static int On_Protocol_HELPSACRIFICE_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		HelpSacrifice_Re helpSacrifice_Re = (HelpSacrifice_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)helpSacrifice_Re.retcode;
		switch (retcode)
		{
		case NET_ERROR.ERR_LEAGUE_HELP_INFO_OK:
		{
			if (UEGlobal.IsLimited(58))
			{
				UEGlobal.ShowNotify(UEGlobal.GetLimitedErrorTip(58));
				return 0;
			}
			UEHostPlayer hostPlayer2 = UEGlobal.GetHostPlayer();
			UESacrificeMan sacrificeMan = UEGlobal.GetSacrificeMan();
			if (hostPlayer2 == null || sacrificeMan == null)
			{
				return 0;
			}
			if (hostPlayer2.HelpSacrificeTime >= sacrificeMan.GetMaxHelpNum())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_HELP_ERRO_NUM"));
				return 0;
			}
			DlgLeagueSacrificeAssist dlgLeagueSacrificeAssist = UEGlobal.GetUIMan().OpenDialog<DlgLeagueSacrificeAssist>();
			if (dlgLeagueSacrificeAssist != null)
			{
				dlgLeagueSacrificeAssist.SetHelpInfo(helpSacrifice_Re.target_rid, helpSacrifice_Re.sacrifice_tid, helpSacrifice_Re.token, helpSacrifice_Re.altar_id);
			}
			break;
		}
		default:
			UEGlobal.NotifyNetError(retcode);
			return 0;
		case NET_ERROR.ERR_SUCCESS:
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_HELP_RE_OK"));
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.HelpSacrificeTime++;
			}
			break;
		}
		}
		return 0;
	}

	private static int On_Protocol_LeagueAccuse_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		LeagueImpeachApply_Re leagueImpeachApply_Re = (LeagueImpeachApply_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)leagueImpeachApply_Re.retcode;
		if (leagueImpeachApply_Re != null)
		{
			if (retcode != NET_ERROR.ERR_SUCCESS)
			{
				UEGlobal.NotifyNetError(retcode);
				return 0;
			}
			DlgLeague dialog = UIManager.Instance.GetDialog<DlgLeague>();
			if (dialog != null)
			{
				dialog.OnAccuseDataRe(leagueImpeachApply_Re);
			}
			DlgLeagueMember dialog2 = UIManager.Instance.GetDialog<DlgLeagueMember>();
			if (dialog2 != null)
			{
				dialog2.OnAccuseDataRe(leagueImpeachApply_Re);
			}
		}
		return 0;
	}

	public static void RegisterPrtclLeague(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(901, new HandlerStub(On_Protocol_CreateLeague_Re, 2));
			handler.RegisterHandler(949, new HandlerStub(On_Protocol_LeagueGet_Re, 2));
			handler.RegisterHandler(938, new HandlerStub(On_Protocol_GetLeagueList_Re, 2));
			handler.RegisterHandler(913, new HandlerStub(On_Protocol_ApplyJoinLeague_Re, 2));
			handler.RegisterHandler(915, new HandlerStub(On_Protocol_LeagueAuditApply_Re, 2));
			handler.RegisterHandler(951, new HandlerStub(On_Protocol_NewApplyJoinLeague_Re, 2));
			handler.RegisterHandler(940, new HandlerStub(On_Protocol_GetLeagueApplyList_Re, 2));
			handler.RegisterHandler(911, new HandlerStub(On_Protocol_LeagueInvite_Re, 2));
			handler.RegisterHandler(952, new HandlerStub(On_Protocol_JoinLeagueResult, 2));
			handler.RegisterHandler(954, new HandlerStub(On_Protocol_NotifyLeagueInvite, 2));
			handler.RegisterHandler(944, new HandlerStub(On_Protocol_AgreeJoinLeague_Re, 2));
			handler.RegisterHandler(917, new HandlerStub(On_Protocol_WithdrawLeague_Re, 2));
			handler.RegisterHandler(919, new HandlerStub(On_Protocol_LeagueResign_Re, 2));
			handler.RegisterHandler(955, new HandlerStub(On_Protocol_LeagueAddMember, 2));
			handler.RegisterHandler(956, new HandlerStub(On_Protocol_LeagueSyncMember, 2));
			handler.RegisterHandler(958, new HandlerStub(On_Protocol_GetLeagueBriefInfo_Re, 2));
			handler.RegisterHandler(932, new HandlerStub(On_Protocol_LeagueBroadcast, 2));
			handler.RegisterHandler(909, new HandlerStub(On_Protocol_DismissLeague_Re, 2));
			handler.RegisterHandler(923, new HandlerStub(On_Protocol_LeagueCommission_Re, 2));
			handler.RegisterHandler(934, new HandlerStub(On_Protocol_UndoDismissLeague_Re, 2));
			handler.RegisterHandler(921, new HandlerStub(On_Protocol_LeagueDemise_Re, 2));
			handler.RegisterHandler(929, new HandlerStub(On_Protocol_LeagueExpel_Re, 2));
			handler.RegisterHandler(959, new HandlerStub(On_Protocol_NotifyLeagueKickout, 2));
			handler.RegisterHandler(947, new HandlerStub(On_Protocol_GetLeagueMemberInfo_Re, 2));
			handler.RegisterHandler(966, new HandlerStub(On_Protocol_LeagueReputationNotify, 2));
			handler.RegisterHandler(969, new HandlerStub(On_Protocol_LeagueTaskCounterNotify, 2));
			handler.RegisterHandler(961, new HandlerStub(On_Protocol_LeagueAnnounceChange, 2));
			handler.RegisterHandler(971, new HandlerStub(On_Protocol_LeagueRename_Re, 2));
			handler.RegisterHandler(973, new HandlerStub(On_Protocol_SyncLeagueName, 2));
			handler.RegisterHandler(977, new HandlerStub(On_Protocol_RefuseAllApply_Re, 2));
			handler.RegisterHandler(925, new HandlerStub(On_Protocol_ModifyRights_Re, 2));
			handler.RegisterHandler(983, new HandlerStub(On_Protocol_GetAllMapOwnerLeagueID_Re, 2));
			handler.RegisterHandler(975, new HandlerStub(On_Protocol_SetAutoJoinLeagueCFG_Re, 2));
			handler.RegisterHandler(936, new HandlerStub(On_Protocol_LeagueUpgrade_Re, 2));
			handler.RegisterHandler(990, new HandlerStub(On_Protocol_HELPSACRIFICE_Re, 2));
			handler.RegisterHandler(1152, new HandlerStub(On_Protocol_LeagueAccuse_Re, 2));
		}
	}
}
