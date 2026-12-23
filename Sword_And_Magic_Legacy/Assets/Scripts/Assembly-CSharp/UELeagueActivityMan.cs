using System;
using System.Collections.Generic;
using GNET;
using UnityEngine;

public class UELeagueActivityMan
{
	public enum LeagueActivityType
	{
		None = -1,
		War = 0,
		Dinner = 1,
		Boss = 2
	}

	private UELeagueActivityBase mCurLeagueActivity;

	private UECounter mCheckCounter = new UECounter();

	private UECounter mRefreshCounter = new UECounter();

	private bool mIsLastCheckInWarTime;

	private bool mIsLastCheckInDinnerTime;

	private bool mIsRefreshAllLeagueOnce = true;

	private bool mIsPrepareRefresh;

	private const int LEAGUE_WAR_END_STILL = 120;

	private List<int> mLeagueWarMapList = new List<int>();

	private GetLeagueActivityCfg_Re mActivityConfig;

	private int mReceiveConfigTimeStamp;

	public bool Init()
	{
		mCheckCounter.period = 10000u;
		mRefreshCounter.period = (uint)UnityEngine.Random.Range(30000, 40000);
		mIsLastCheckInWarTime = false;
		mIsLastCheckInDinnerTime = false;
		return true;
	}

	public void OnEnterLeagueRegion(LeagueActivityType type)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.IsInLeagueWarState())
		{
			OnLeagueActivityBegin(type);
		}
	}

	public void OnLeaveLeagueRegion(LeagueActivityType type)
	{
		if (mCurLeagueActivity != null)
		{
			UEGlobal.GetUIMan().HideDialog(mCurLeagueActivity.GetDlgName());
		}
	}

	public void OnLeagueActivityBegin(LeagueActivityType type)
	{
		CreateLeagueActivity(type);
		DlgLeagueActivityBase dlgLeagueActivityBase = UEGlobal.GetUIMan().OpenDialog(mCurLeagueActivity.GetDlgName()) as DlgLeagueActivityBase;
		if (dlgLeagueActivityBase != null)
		{
			dlgLeagueActivityBase.Refresh();
		}
		switch (type)
		{
		case LeagueActivityType.War:
		{
			UEC2SDlv.GetLeagueWarMapList();
			UELeague hostLeague2 = UEGlobal.GetHostLeague();
			if (hostLeague2 != null)
			{
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.GUILD_ACTIVITY, hostLeague2.GetId(), hostLeague2.GetLevel());
			}
			break;
		}
		case LeagueActivityType.Dinner:
		{
			UELeague hostLeague = UEGlobal.GetHostLeague();
			if (hostLeague != null)
			{
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.MEMORIAL_SERVICE, hostLeague.GetId(), hostLeague.GetLevel());
			}
			break;
		}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.RecordPlayerLevel();
		}
	}

	private void CreateLeagueActivity(LeagueActivityType type)
	{
		if (mCurLeagueActivity != null && mCurLeagueActivity.GetActivityType() != type)
		{
			mCurLeagueActivity = null;
		}
		if (mCurLeagueActivity == null)
		{
			switch (type)
			{
			case LeagueActivityType.War:
				mCurLeagueActivity = new UELeagueWar(type);
				break;
			case LeagueActivityType.Dinner:
				mCurLeagueActivity = new UELeagueDinner(type);
				break;
			case LeagueActivityType.Boss:
				mCurLeagueActivity = new UELeagueBossActivity(type);
				break;
			}
		}
	}

	public void OnLeagueActivityEnd(LeagueActivityType activityType)
	{
		if (mCurLeagueActivity != null && mCurLeagueActivity.GetActivityType() == activityType)
		{
			UEPlayEndParam param = new UEPlayEndParam
			{
				ULV = UEGlobal.GetHostPlayerLevel().ToString(),
				ULVS = UEGlobal.GetHostPlayer().PlayerLevelBeginDungeon.ToString(),
				LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString()
			};
			UELeague hostLeague = UEGlobal.GetHostLeague();
			if (hostLeague != null)
			{
				param.PlayedStage = hostLeague.GetName();
				param.PGID = hostLeague.GetLevel().ToString();
				param.PID = hostLeague.GetId().ToString();
			}
			if (mCurLeagueActivity.GetActivityType() == LeagueActivityType.War)
			{
				param.Mod = GROWTHY_PLAYEND_GMOD.PVP_GUILD_VS_GUILD;
			}
			else
			{
				param.Mod = GROWTHY_PLAYEND_GMOD.GUILD_PLAY;
			}
			UEGrowthyMan.SendGrowthyPlayEndEvent(param);
			UEGlobal.GetUIMan().CloseDialog(mCurLeagueActivity.GetDlgName());
			UEGlobal.GetUIMan().CloseDialog(mCurLeagueActivity.GetPushDlgName());
			mCurLeagueActivity = null;
		}
	}

	public UELeagueActivityBase GetCurActivity()
	{
		return mCurLeagueActivity;
	}

	public UELeagueWar GetLeagueWar()
	{
		if (mCurLeagueActivity != null)
		{
			return mCurLeagueActivity as UELeagueWar;
		}
		return null;
	}

	public UELeagueDinner GetLeagueDinner()
	{
		if (mCurLeagueActivity != null)
		{
			return mCurLeagueActivity as UELeagueDinner;
		}
		return null;
	}

	public void On_GSCmd_LEAGUE_ACTIVITY_INFO(LeagueActivityType type, UEGSCmd gsCmd)
	{
		CreateLeagueActivity(type);
		if (mCurLeagueActivity != null)
		{
			mCurLeagueActivity.SetCmd(gsCmd);
			DlgLeagueActivityBase dlgLeagueActivityBase = UEGlobal.GetUIMan().OpenDialog(mCurLeagueActivity.GetDlgName()) as DlgLeagueActivityBase;
			if (dlgLeagueActivityBase != null)
			{
				dlgLeagueActivityBase.Refresh();
			}
		}
	}

	public void OnReceiveTaskExp(long exp, LeagueActivityType activityType)
	{
		CreateLeagueActivity(activityType);
		if (mCurLeagueActivity != null)
		{
			mCurLeagueActivity.AddTaskExp(exp, true);
		}
	}

	public void OnReceiveTaskExp(long exp, int taskID)
	{
		if (GetLeagueRelateTaskID(LeagueActivityType.War) == taskID)
		{
			CreateLeagueActivity(LeagueActivityType.War);
		}
		else if (GetLeagueRelateTaskID(LeagueActivityType.Dinner) == taskID)
		{
			CreateLeagueActivity(LeagueActivityType.Dinner);
		}
		if (mCurLeagueActivity != null)
		{
			mCurLeagueActivity.AddTaskExp(exp, false);
		}
	}

	public void Tick(uint deltime)
	{
		LeagueWarEndRefresh(deltime);
		if (UEGlobal.GetHostPlayer() == null || UEGlobal.GetHostPlayer().GetLeague() == null)
		{
			return;
		}
		if (mCurLeagueActivity != null)
		{
			mCurLeagueActivity.Tick(deltime);
			if (mCurLeagueActivity.GetLeftSecond() <= 0)
			{
				OnLeagueActivityEnd(mCurLeagueActivity.GetActivityType());
			}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.IsInLeagueWarState())
			{
				if (UEPlayerUtil.IsHostInLeagueWarRegion() && GetLeagueWar() == null)
				{
					OnLeagueActivityBegin(LeagueActivityType.War);
				}
			}
			else if (GetLeagueWar() != null)
			{
				OnLeagueActivityEnd(LeagueActivityType.War);
			}
		}
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetLeague() != null && mCheckCounter != null)
		{
			mCheckCounter.IncCounter(deltime);
			if (mCheckCounter.IsFull())
			{
				mCheckCounter.Reset();
				CheckActivityStartPush();
				CheckActivityStopPush();
			}
		}
	}

	public static uint GetLeagueRelateTaskID(LeagueActivityType type)
	{
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			switch (type)
			{
			case LeagueActivityType.War:
				return (uint)leagueActivityConfig.freewar_exp_task_id;
			case LeagueActivityType.Dinner:
				return (uint)leagueActivityConfig.banquet_task_id;
			}
		}
		return 0u;
	}

	private void CheckActivityStartPush()
	{
		if (HasJoinWarQualification() && !mIsLastCheckInWarTime && IsInActivityTime(LeagueActivityType.War))
		{
			UEC2SDlv.GetLeagueActivity(LeagueActivityType.War);
			UEC2SDlv.GetLeagueWarMapList();
			mIsLastCheckInWarTime = true;
		}
		if (!mIsLastCheckInDinnerTime && IsInActivityTime(LeagueActivityType.Dinner))
		{
			UEC2SDlv.GetLeagueActivity(LeagueActivityType.Dinner);
			mIsLastCheckInDinnerTime = true;
			UELeague hostLeague = UEGlobal.GetHostLeague();
			if (hostLeague != null)
			{
				UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.MEMORIAL_SERVICE, hostLeague.GetId(), hostLeague.GetLevel());
			}
		}
	}

	private void CheckActivityStopPush()
	{
		DlgLeagueDinnerPush dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueDinnerPush>();
		if (dialog != null && dialog.IsShow() && !IsInActivityTime(LeagueActivityType.Dinner))
		{
			mIsLastCheckInDinnerTime = false;
			dialog.Close();
		}
		DlgLeagueWarPush dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLeagueWarPush>();
		if (dialog2 != null && dialog2.IsShow() && !IsInActivityTime(LeagueActivityType.War))
		{
			mIsLastCheckInWarTime = false;
			dialog2.Close();
		}
	}

	private void LeagueWarEndRefresh(uint time)
	{
		if (mIsRefreshAllLeagueOnce && IsLeagueWarTimeEnd())
		{
			mIsRefreshAllLeagueOnce = false;
			mIsPrepareRefresh = true;
		}
		if (mIsPrepareRefresh && mRefreshCounter != null)
		{
			mRefreshCounter.IncCounter(time);
			if (mRefreshCounter.IsFull())
			{
				mRefreshCounter.Reset();
				mIsPrepareRefresh = false;
				UEC2SDlv.GetAllMapOwnerLeagueID();
				UEC2SDlv.GetLeagueActivityConfig(1u);
			}
		}
	}

	public bool IsLeagueWarTimeEnd()
	{
		if (IsInRightWeek(LeagueActivityType.War))
		{
			float num = UETimeUtil.GetTodayPassSeconds();
			float num2 = UETimeUtil.GetWeekdayTotalSeconds(GetLeagueWarEndTime());
			return num >= num2 && num < num2 + 120f;
		}
		return false;
	}

	public bool IsInActivityTime(LeagueActivityType type)
	{
		return IsInActivityTime(type, UETimeUtil.GetTodayPassSeconds());
	}

	public bool IsInCallBossTime(float bossWarTime)
	{
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			float passSeconds = bossWarTime + (float)UETimeUtil.GetTodayPassSeconds();
			if (UEGlobal.GetLeagueActivityMan().IsInActivityTime(LeagueActivityType.War) || UEGlobal.GetLeagueActivityMan().IsInActivityTime(LeagueActivityType.Dinner) || UEGlobal.GetLeagueActivityMan().IsInActivityTime(LeagueActivityType.War, passSeconds) || UEGlobal.GetLeagueActivityMan().IsInActivityTime(LeagueActivityType.Dinner, passSeconds))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsInActivityTime(LeagueActivityType type, float passSeconds)
	{
		if (IsInRightWeek(type))
		{
			switch (type)
			{
			case LeagueActivityType.War:
			{
				float num = UETimeUtil.GetWeekdayTotalSeconds(GetLeagueWarEndTime());
				float num2 = UETimeUtil.GetWeekdayTotalSeconds(GetLeagueWarStartTime());
				return passSeconds > num2 && passSeconds < num;
			}
			case LeagueActivityType.Dinner:
				return IsInActivityDinnerTime(passSeconds);
			default:
				return true;
			}
		}
		return false;
	}

	public bool IsInActivityDinnerTime(float passSeconds)
	{
		List<WEEKDAY_TIME> leagueDinnerEndTime = GetLeagueDinnerEndTime();
		List<WEEKDAY_TIME> leagueDinnerStartTime = GetLeagueDinnerStartTime();
		int num = Math.Min(leagueDinnerEndTime.Count, leagueDinnerStartTime.Count);
		float num2 = 0f;
		float num3 = 0f;
		int servWeekDay = UETimeUtil.GetServWeekDay();
		for (int i = 0; i < num; i++)
		{
			if (servWeekDay == leagueDinnerStartTime[i].weekday)
			{
				num2 = UETimeUtil.GetWeekdayTotalSeconds(leagueDinnerEndTime[i]);
				num3 = UETimeUtil.GetWeekdayTotalSeconds(leagueDinnerStartTime[i]);
				if (passSeconds > num3 && passSeconds < num2)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsInRightWeek(LeagueActivityType type)
	{
		int servWeekDay = UETimeUtil.GetServWeekDay();
		switch (type)
		{
		case LeagueActivityType.War:
			if (IsNormalLeagueWarWeekday(servWeekDay))
			{
				return true;
			}
			if (IsPurgatoryDay())
			{
				return true;
			}
			break;
		case LeagueActivityType.Dinner:
			return true;
		}
		return false;
	}

	private bool IsNormalLeagueWarWeekday(int dayOfWeek)
	{
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			for (int i = 0; i < leagueActivityConfig.freewar_start_week.Length; i++)
			{
				if (dayOfWeek == leagueActivityConfig.freewar_start_week[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	public static WEEKDAY_TIME GetLeagueWarEndTime()
	{
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			return leagueActivityConfig.freewar_end_time;
		}
		return default(WEEKDAY_TIME);
	}

	public static WEEKDAY_TIME GetLeagueWarStartTime()
	{
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			return leagueActivityConfig.freewar_start_time;
		}
		return default(WEEKDAY_TIME);
	}

	public static List<WEEKDAY_TIME> GetLeagueDinnerEndTime()
	{
		List<WEEKDAY_TIME> list = new List<WEEKDAY_TIME>();
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			list.Add(leagueActivityConfig.banquet_end_time);
			list.Add(leagueActivityConfig.banquet_end_time1);
		}
		return list;
	}

	public static List<WEEKDAY_TIME> GetLeagueDinnerStartTime()
	{
		List<WEEKDAY_TIME> list = new List<WEEKDAY_TIME>();
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			list.Add(leagueActivityConfig.banquet_start_time);
			list.Add(leagueActivityConfig.banquet_start_time1);
		}
		return list;
	}

	public void OnGetLeagueActivityRe(LeagueActivityType activityType, bool isReady, int line, int mapID, Vector3 pos)
	{
		DlgLeagueActivityPush dlgLeagueActivityPush = null;
		switch (activityType)
		{
		case LeagueActivityType.War:
			dlgLeagueActivityPush = UEGlobal.GetUIMan().OpenDialog<DlgLeagueWarPush>();
			mIsLastCheckInWarTime = false;
			if (UEGlobal.GetInsanceConf() != null)
			{
				InstanceInfo instanceInfo = UEGlobal.GetInsanceConf().GetInstanceInfo(mapID);
				if (instanceInfo != null)
				{
					pos = instanceInfo.leagueWarPoint;
				}
			}
			break;
		case LeagueActivityType.Dinner:
			dlgLeagueActivityPush = UEGlobal.GetUIMan().OpenDialog<DlgLeagueDinnerPush>();
			mIsLastCheckInDinnerTime = false;
			break;
		case LeagueActivityType.Boss:
			if (isReady)
			{
				dlgLeagueActivityPush = UEGlobal.GetUIMan().OpenDialog<DlgLeagueBossPush>();
				OnLeagueActivityBegin(LeagueActivityType.Boss);
			}
			else if (UEGlobal.GetLeagueActivityMan() != null)
			{
				UEGlobal.GetLeagueActivityMan().OnLeagueActivityEnd(activityType);
			}
			break;
		}
		if (dlgLeagueActivityPush != null)
		{
			dlgLeagueActivityPush.Init(isReady, line, mapID, pos);
			if (mapID != 0 && UELeagueDinner.IsWaitingNav)
			{
				UELeagueDinner.IsWaitingNav = false;
				dlgLeagueActivityPush.StartNavgate();
			}
		}
	}

	public static bool HasAuthority()
	{
		return UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_SUMMON_BOSS);
	}

	public List<InstanceInfo> GetActivedWarInstanceInfos()
	{
		List<InstanceInfo> list = new List<InstanceInfo>();
		List<InstanceInfo> warInstanceInfos = UELeagueWar.GetWarInstanceInfos();
		if (warInstanceInfos != null)
		{
			for (int i = 0; i < warInstanceInfos.Count; i++)
			{
				if (warInstanceInfos[i] != null && IsLeagueMapActived(warInstanceInfos[i].InstID))
				{
					list.Add(warInstanceInfos[i]);
				}
			}
		}
		return list;
	}

	public bool IsLeagueMapActived(int instID)
	{
		if (mLeagueWarMapList != null)
		{
			for (int i = 0; i < mLeagueWarMapList.Count; i++)
			{
				if (mLeagueWarMapList[i] == instID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void OnGetLeagueActivityConfigRe(GetLeagueActivityCfg_Re p)
	{
		mActivityConfig = p;
		if (UEGlobal.GetGame() != null)
		{
			mReceiveConfigTimeStamp = UEGlobal.GetGame().GetCurServStampTime();
		}
	}

	public bool IsPurgatoryDay()
	{
		float num = UETimeUtil.GetWeekdayTotalSeconds(GetLeagueWarStartTime());
		int leagueWarLeftSeconds = GetLeagueWarLeftSeconds(true);
		if ((float)leagueWarLeftSeconds < num)
		{
			return true;
		}
		int num2 = 1123200;
		float num3 = (float)num2 + num + 1f;
		float num4 = (float)num2 + num + (float)UETimeUtil.GetOneDayTotalSeconds() - num;
		if ((float)leagueWarLeftSeconds >= num3 && (float)leagueWarLeftSeconds <= num4)
		{
			return true;
		}
		return false;
	}

	public int GetLeagueWarLeftSeconds(bool isPurgatoryWar)
	{
		if (isPurgatoryWar)
		{
			if (mActivityConfig != null && UEGlobal.GetGame() != null)
			{
				int curServStampTime = UEGlobal.GetGame().GetCurServStampTime();
				return mActivityConfig.remain_time - (UEGlobal.GetGame().GetCurServStampTime() - mReceiveConfigTimeStamp);
			}
			return int.MaxValue;
		}
		int servWeekDay = UETimeUtil.GetServWeekDay();
		int num = 0;
		for (int i = 0; i < 7 && (!IsNormalLeagueWarWeekday((servWeekDay + i) % 7) || (i == 0 && UETimeUtil.GetTodayPassSeconds() > UETimeUtil.GetWeekdayTotalSeconds(GetLeagueWarEndTime()))); i++)
		{
			num++;
		}
		return num * UETimeUtil.GetOneDayTotalSeconds() + UETimeUtil.GetWeekdayTotalSeconds(GetLeagueWarStartTime()) - UETimeUtil.GetTodayPassSeconds();
	}

	private bool HasJoinWarQualification()
	{
		if (UEGlobal.GetHostLeague() != null && UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_FREEWAR_APPLY))
		{
			if (!IsPurgatoryDay())
			{
				return true;
			}
			if (mActivityConfig != null)
			{
				return UEGlobal.IsLeagueOccupation(UEGlobal.GetHostLeague().GetId());
			}
		}
		return false;
	}

	public void OnGetLeagueWarMapList_Re(GetLeagueWarMapList_Re p)
	{
		if (p != null && p.maps_tid != null)
		{
			mLeagueWarMapList.Clear();
			for (int i = 0; i < p.maps_tid.Count; i++)
			{
				mLeagueWarMapList.Add((int)p.maps_tid[i]);
			}
		}
	}
}
