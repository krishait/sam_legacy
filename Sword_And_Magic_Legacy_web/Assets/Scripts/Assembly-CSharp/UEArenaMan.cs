using System;
using GNET;

public class UEArenaMan : UETeamPlatformBaseMan
{
	public enum TICKET_TYPE
	{
		MONEY = 1,
		CASH = 2,
		MONEY_ITEM = 3,
		CASH_ITEM = 4
	}

	public enum TICKET_STATUS
	{
		TICKET_STATUS_NULL = 0,
		TICKET_STATUS_MONEY = 1,
		TICKET_STATUS_CASH = 2
	}

	public const int MAX_WIN_NUM = 5;

	public const int MAX_FAIL_NUM = 3;

	public const int ARENA3V3_INSTANCEID = 4301;

	public const int MaxMemberNum = 3;

	public int WeekFailNum;

	public int WeekWinNum;

	public int TodayFailNum;

	public int TodayWinNum;

	public int MyRank;

	public TICKET_STATUS ArenaTicketStatus;

	public int ResetTimes;

	public UEArenaMan()
		: base(PlatformType.ARENA_INSTANCE)
	{
	}

	public override bool CheckCanRegister(uint instanceid)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			if (hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_ONLY_LEADER_REGISTER"));
				return false;
			}
			if (hostPlayer.Team.memberList.Count > 3)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ARENA_TOOMUCH_MEMBER"), 3));
				return false;
			}
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_REGIST_ERRO_INDUNGEON"));
			return false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_ARENA_REGIST_ERRO_INDUNGEON"));
			return false;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.CheckRegister(instanceid, true) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		return true;
	}

	public override void RegisterRe(PlatformRegister_Re p)
	{
		RegisterInfoList.Clear();
		RegisterInfo registerInfo = new RegisterInfo();
		registerInfo.instanceId = 4301u;
		registerInfo.BeginTime = UETimeUtil.GetTime();
		registerInfo.type = ClientPlatformType.ARENA_INSTANCE;
		registerInfo.state = TeamPlatform_STATE.Registered;
		registerInfo.PoolId = p.pool_id;
		RegisterInfoList.Add(registerInfo);
		DlgArena3V3 dialog = UEGlobal.GetUIMan().GetDialog<DlgArena3V3>();
		if (dialog != null)
		{
			dialog.RefreshRegisterState();
		}
	}

	public override void RegisterCancelRe(PlatformCancel_Re re)
	{
		if (re.tid == 0 && RegisterInfoList.Count > 0)
		{
			re.tid = (int)RegisterInfoList[0].instanceId;
		}
		base.RegisterCancelRe(re);
		DlgArena3V3 dialog = UEGlobal.GetUIMan().GetDialog<DlgArena3V3>();
		if (dialog != null)
		{
			dialog.RefreshRegisterState();
		}
		DlgArena3V3Match dialog2 = UEGlobal.GetUIMan().GetDialog<DlgArena3V3Match>();
		if (dialog2 != null)
		{
			dialog2.Close();
		}
	}

	public override void MatchOKRe(PlatformTeamInvite teamInvite)
	{
		base.MatchOKRe(teamInvite);
		DlgArena3V3Match dlgArena3V3Match = UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Match>();
	}

	public override void MemberStatusRe(PlatformTeamInviteStatusNotify notify)
	{
		base.MemberStatusRe(notify);
		DlgArena3V3Match dialog = UEGlobal.GetUIMan().GetDialog<DlgArena3V3Match>();
		if (dialog != null)
		{
			dialog.UpdataReadyInfo();
		}
	}

	public override void MemberRejectRe(PlatformTeamInviteRejectNotify notify)
	{
		base.MemberRejectRe(notify);
		UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_MEMBER_CANCEL"));
	}

	protected override void DungeonCancel(uint tid, bool isRegist)
	{
		base.DungeonCancel(tid, isRegist);
		DlgArena3V3Match dialog = UEGlobal.GetUIMan().GetDialog<DlgArena3V3Match>();
		if (dialog != null)
		{
			dialog.Close();
		}
		DlgArena3V3 dialog2 = UEGlobal.GetUIMan().GetDialog<DlgArena3V3>();
		if (dialog2 != null)
		{
			dialog2.RefreshRegisterState();
		}
		DlgTeamWaiting dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTeamWaiting>();
		if (dialog3 != null)
		{
			dialog3.UpdateTeamInfo();
		}
	}

	public override void ClearAllInfo()
	{
		base.ClearAllInfo();
		UEGlobal.GetUIMan().CloseDialog<DlgArena3V3Match>();
		UEGlobal.GetUIMan().CloseDialog<DlgArena3V3>();
		UEGlobal.GetUIMan().CloseDialog<DlgArenaMain>();
	}

	public override void ReceiveError(PlatformRegister_Re p)
	{
		base.ReceiveError(p);
		switch (p.retcode)
		{
		case 129:
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_MAX_FAILED"));
			break;
		case 123:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		case 132:
		{
			string playerName3 = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ARENA_MEMBER_LESS_TICKET"), playerName3));
			break;
		}
		case 130:
		{
			string playerName2 = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ARENA_MEMBER_FAILED"), playerName2));
			break;
		}
		case 121:
		{
			string playerName = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(playerName + UEGlobal.GetString("ROLE_NOT_IN_LINE"));
			break;
		}
		case 115:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		default:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		}
	}

	protected override void RemoveRegisterInstace(uint tid)
	{
		RegisterInfoList.Clear();
	}

	protected override RegisterInfo GetRegisterInfo(uint tid)
	{
		if (RegisterInfoList.Count > 0)
		{
			return RegisterInfoList[0];
		}
		return null;
	}

	public override bool RegisterContain(uint tid)
	{
		if (RegisterInfoList.Count > 0)
		{
			return true;
		}
		return false;
	}

	public TeamPlatform_STATE GetArenaState()
	{
		if (RegisterInfoList.Count == 0)
		{
			return TeamPlatform_STATE.UnRegister;
		}
		return RegisterInfoList[0].state;
	}

	public void SetArenaStatus(int state)
	{
		ArenaTicketStatus = (TICKET_STATUS)state;
	}

	public string GetAwardIconSpName(int id)
	{
		if (id == -2)
		{
			return "Gold";
		}
		if (id == -1)
		{
			return "Item_Diamond_Blue";
		}
		if (id > 0)
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)id, 0u, 1);
			return uEIvtrItem.GetIconName();
		}
		return string.Empty;
	}

	public bool ArenaTimeOpen(bool showNotify = true)
	{
		ARENA_CONFIG arenaConfig = UEDataUtil.GetArenaConfig();
		if (arenaConfig == null)
		{
			return false;
		}
		if (UEGlobal.GetGame() == null)
		{
			return false;
		}
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		for (int i = 0; i < arenaConfig.openTimes.Length; i++)
		{
			WEEKDAY_TIME start = arenaConfig.openTimes[i].start;
			WEEKDAY_TIME end = arenaConfig.openTimes[i].end;
			if (start.TimeIsOver(servLocalTime) && !end.TimeIsOver(servLocalTime))
			{
				return true;
			}
		}
		if (showNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_TIME_OUT"));
		}
		return false;
	}

	public bool isAreanEnd(DateTime date)
	{
		ARENA_CONFIG arenaConfig = UEDataUtil.GetArenaConfig();
		if (arenaConfig == null)
		{
			return false;
		}
		if (UEGlobal.GetGame() == null)
		{
			return false;
		}
		for (int i = 0; i < arenaConfig.openTimes.Length; i++)
		{
			WEEKDAY_TIME end = arenaConfig.openTimes[i].end;
			if (!end.TimeIsOver(date))
			{
				return false;
			}
		}
		return true;
	}

	public DateTime GetNextOpenTime()
	{
		bool flag = false;
		DateTime dateTime = default(DateTime);
		ARENA_CONFIG arenaConfig = UEDataUtil.GetArenaConfig();
		if (arenaConfig != null)
		{
			DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
			for (int i = 0; i < arenaConfig.openTimes.Length; i++)
			{
				WEEKDAY_TIME start = arenaConfig.openTimes[i].start;
				if (!start.IsValid())
				{
					continue;
				}
				DateTime dateTime2 = new DateTime(servLocalTime.Year, servLocalTime.Month, servLocalTime.Day, start.hour, start.minute, start.second);
				if (start.weekday != -1)
				{
					int num = (int)servLocalTime.DayOfWeek;
					if (num == 0)
					{
						num = 7;
					}
					num = start.weekday - num;
					if (num < 0)
					{
						num += 7;
					}
					dateTime2 = dateTime2.AddDays(num);
				}
				if (dateTime2 < servLocalTime)
				{
					dateTime2 = dateTime2.AddDays(7.0);
				}
				if (!flag || dateTime > dateTime2)
				{
					dateTime = dateTime2;
					flag = true;
				}
			}
		}
		return dateTime;
	}
}
