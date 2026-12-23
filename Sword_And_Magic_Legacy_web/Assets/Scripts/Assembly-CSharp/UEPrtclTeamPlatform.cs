using GNET;
using UEEngine;

public class UEPrtclTeamPlatform
{
	private static int On_Protocol_PlatformRegister_Re(Protocol protocol)
	{
		PlatformRegister_Re platformRegister_Re = protocol as PlatformRegister_Re;
		UETeamPlatformBaseMan teamPlatformManByType = UETeamPlatformBaseMan.GetTeamPlatformManByType((UETeamPlatformBaseMan.PlatformType)platformRegister_Re.platform_type);
		if (platformRegister_Re.retcode != 0)
		{
			if (teamPlatformManByType != null)
			{
				teamPlatformManByType.ReceiveError(platformRegister_Re);
			}
		}
		else if (teamPlatformManByType != null)
		{
			teamPlatformManByType.RegisterRe(platformRegister_Re);
		}
		DlgActivityBattle dialog = UEGlobal.GetUIMan().GetDialog<DlgActivityBattle>();
		if (dialog != null)
		{
			dialog.RefreshRegisterState();
		}
		if (platformRegister_Re.retcode != 115)
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				dungeon.ReduceAutoMathDungeon((uint)platformRegister_Re.tid);
				dungeon.AutoMatchDungeon();
			}
		}
		UELogMan.LogError("teamplatformMsg Register_Re,platform ==" + platformRegister_Re.platform_type + "p.retcode ==" + platformRegister_Re.retcode + " p.tid=" + platformRegister_Re.tid);
		return 0;
	}

	private static int On_Protocol_PlatformCancel_Re(Protocol protocol)
	{
		PlatformCancel_Re platformCancel_Re = protocol as PlatformCancel_Re;
		UETeamPlatformBaseMan.PlatformType platform_type = (UETeamPlatformBaseMan.PlatformType)platformCancel_Re.platform_type;
		switch ((NET_ERROR)platformCancel_Re.retcode)
		{
		case NET_ERROR.ERR_PLATFORM_CANCEL_TEAM_DISBAND:
			UEGlobal.NotifyNetError((NET_ERROR)platformCancel_Re.retcode);
			break;
		case NET_ERROR.ERR_PLATFORM_CANCEL_TIMEOUT:
		case NET_ERROR.ERR_PLATFORM_CANCEL_PLAYER:
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.Team == null)
			{
				UEGlobal.NotifyNetError((NET_ERROR)platformCancel_Re.retcode);
			}
			break;
		}
		}
		UETeamPlatformBaseMan teamPlatformManByType = UETeamPlatformBaseMan.GetTeamPlatformManByType(platform_type);
		if (teamPlatformManByType != null)
		{
			teamPlatformManByType.RegisterCancelRe(platformCancel_Re);
		}
		DlgActivityBattle dialog = UEGlobal.GetUIMan().GetDialog<DlgActivityBattle>();
		if (dialog != null)
		{
			dialog.RefreshRegisterState();
		}
		UELogMan.LogError("teamplatformMsg Cancel_Re,platform ==" + platformCancel_Re.platform_type + "p.retcode ==" + platformCancel_Re.retcode + " re.tid=" + platformCancel_Re.tid);
		return 0;
	}

	private static int On_Protocol_PlatformTeamInvite(Protocol protocol)
	{
		PlatformTeamInvite platformTeamInvite = protocol as PlatformTeamInvite;
		UETeamPlatformBaseMan teamPlatformManByType = UETeamPlatformBaseMan.GetTeamPlatformManByType((UETeamPlatformBaseMan.PlatformType)platformTeamInvite.platform_type);
		if (teamPlatformManByType != null)
		{
			teamPlatformManByType.MatchOKRe(platformTeamInvite);
		}
		UELogMan.LogError("PlatformTeamInvite ,platform ==" + platformTeamInvite.platform_type + "p.tid ==" + platformTeamInvite.tid);
		return 0;
	}

	private static int On_Protocol_PlatformTeamStatus(Protocol protocol)
	{
		PlatformTeamInviteStatusNotify platformTeamInviteStatusNotify = protocol as PlatformTeamInviteStatusNotify;
		UETeamPlatformBaseMan teamPlatformManByType = UETeamPlatformBaseMan.GetTeamPlatformManByType((UETeamPlatformBaseMan.PlatformType)platformTeamInviteStatusNotify.platform_type);
		if (teamPlatformManByType != null)
		{
			teamPlatformManByType.MemberStatusRe(platformTeamInviteStatusNotify);
		}
		return 0;
	}

	private static int On_Protocol_PlatformRegisterInfo_Re(Protocol protocol)
	{
		PlatformRegisterInfo_Re platformRegisterInfo_Re = protocol as PlatformRegisterInfo_Re;
		return 0;
	}

	private static int On_Protocol_PlatformInvite_RejectNotify(Protocol protocol)
	{
		PlatformTeamInviteRejectNotify platformTeamInviteRejectNotify = protocol as PlatformTeamInviteRejectNotify;
		UETeamPlatformBaseMan teamPlatformManByType = UETeamPlatformBaseMan.GetTeamPlatformManByType((UETeamPlatformBaseMan.PlatformType)platformTeamInviteRejectNotify.platform_type);
		if (teamPlatformManByType != null)
		{
			teamPlatformManByType.MemberRejectRe(platformTeamInviteRejectNotify);
		}
		UELogMan.LogError("teamplatformMsg RejectNotify,platform ==" + platformTeamInviteRejectNotify.platform_type);
		return 0;
	}

	private static int On_Protocol_ChangeCS_RE(Protocol protocol)
	{
		UELogMan.LogMsg("NET - protocol change cs 1");
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
			UELogMan.LogMsg("NET - protocol change cs 2");
			ChangeCS_Re changeCS_Re = protocol as ChangeCS_Re;
			game.OnlineType = (UEGame.ONLINE_TYPE)changeCS_Re.flag;
			UELogMan.LogMsg(string.Concat("NET - protocol change cs 2,setOnlieType=", game.OnlineType, " time=", game.GetServGMTTime()));
			game.PlayerOnlineType = (UEGame.ONLINE_TYPE)changeCS_Re.flag;
			game.reconnectInfo.flag = changeCS_Re.flag;
			game.reconnectInfo.platform_type = changeCS_Re.platform_type;
			game.reconnectInfo.dst_cluster_id = changeCS_Re.dst_cluster_id;
			game.reconnectInfo.random = changeCS_Re.random;
			UEServerInfo serverInfoByClusterID = UEGlobal.GetServerListMan().GetServerInfoByClusterID(changeCS_Re.dst_cluster_id, true);
			if (serverInfoByClusterID != null)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgLoading>();
				UEMainFrame.Get().LogoutGame(UEMainFrame.LOGOUT_TYPE.RECONNECT);
				game.reconnectInfo.changeServerInfo = serverInfoByClusterID;
				UEMainFrame.Get().Game.GameSession.Close();
				UEMainFrame.Get().Game.GameSession.Open();
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.ResetSanctuary();
			}
		}
		return 0;
	}

	public static int On_Protocol_GETARENAINFO_RE(Protocol protocol)
	{
		GetArenaInfo_Re getArenaInfo_Re = protocol as GetArenaInfo_Re;
		UEArenaMan arenaMan = UEGlobal.GetArenaMan();
		if (arenaMan != null)
		{
			arenaMan.MyRank = getArenaInfo_Re.arena_rank;
			arenaMan.SetArenaStatus(getArenaInfo_Re.arena_status);
			arenaMan.TodayWinNum = getArenaInfo_Re.arena_day_win;
			arenaMan.TodayFailNum = getArenaInfo_Re.arena_day_total - getArenaInfo_Re.arena_day_win;
			arenaMan.WeekWinNum = getArenaInfo_Re.arena_week_win;
			arenaMan.WeekFailNum = getArenaInfo_Re.arena_week_total - getArenaInfo_Re.arena_week_win;
			arenaMan.ResetTimes = getArenaInfo_Re.arena_reset_times;
			DlgArena3V3 dialog = UEGlobal.GetUIMan().GetDialog<DlgArena3V3>();
			if (dialog != null)
			{
				dialog.UpdateArenaInfo();
			}
		}
		return 0;
	}

	public static void RegisterPrtclPlatform(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(702, new HandlerStub(On_Protocol_PlatformRegister_Re, 2));
			handler.RegisterHandler(706, new HandlerStub(On_Protocol_PlatformCancel_Re, 2));
			handler.RegisterHandler(709, new HandlerStub(On_Protocol_PlatformTeamInvite, 2));
			handler.RegisterHandler(711, new HandlerStub(On_Protocol_PlatformTeamStatus, 2));
			handler.RegisterHandler(708, new HandlerStub(On_Protocol_PlatformRegisterInfo_Re, 2));
			handler.RegisterHandler(712, new HandlerStub(On_Protocol_PlatformInvite_RejectNotify, 2));
			handler.RegisterHandler(665, new HandlerStub(On_Protocol_GETARENAINFO_RE, 2));
			handler.RegisterHandler(755, new HandlerStub(On_Protocol_ChangeCS_RE, 3));
		}
	}
}
