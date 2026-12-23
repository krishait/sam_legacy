using GNET.Rpcdata;

public class UELeagueBoss
{
	public enum BossState
	{
		Invilid = -1,
		ToTrane = 0,
		Trancing = 1,
		Doing = 2,
		NoAuthority = 3,
		Finish = 4
	}

	private UEUIMiscConf.LeagueBossConf mXmlBossConf;

	private LEAGUE_ACTIVITY_CONFIG.LeagueBoss mBossConf;

	private LeagueBossInfo mBossInfo;

	public UELeagueBoss(LEAGUE_ACTIVITY_CONFIG.LeagueBoss bossConf, UEUIMiscConf.LeagueBossConf xmlBossConf)
	{
		mBossConf = bossConf;
		mXmlBossConf = xmlBossConf;
	}

	public void SetBossInfo(LeagueBossInfo bossInfo)
	{
		mBossInfo = bossInfo;
	}

	public string GetBossName()
	{
		if (mXmlBossConf != null)
		{
			return mXmlBossConf.bossName;
		}
		return string.Empty;
	}

	public string GetBossIconPath()
	{
		if (mXmlBossConf != null)
		{
			return mXmlBossConf.bossIconPath;
		}
		return string.Empty;
	}

	public string GetAwardDesc()
	{
		if (mXmlBossConf != null)
		{
			return mXmlBossConf.awardDesc;
		}
		return string.Empty;
	}

	public int GetCostKp()
	{
		if (mBossConf != null)
		{
			return mBossConf.cost_kp;
		}
		return 0;
	}

	public int GetCostLeagueRepuMoney()
	{
		if (mBossConf != null)
		{
			return mBossConf.cost_league_repu_money;
		}
		return 0;
	}

	public int GetCurCallCount()
	{
		if (mBossInfo != null)
		{
			return mBossInfo.call_nums;
		}
		return 0;
	}

	public int GetCurKillCount()
	{
		if (mBossInfo != null)
		{
			return mBossInfo.kill_nums;
		}
		return 0;
	}

	public bool IsFinish()
	{
		if (mBossConf != null)
		{
			return GetCurKillCount() >= mBossConf.call_times_per_week;
		}
		return false;
	}

	public bool IsDoing()
	{
		if (IsFinish())
		{
			return false;
		}
		return GetCurCallCount() != GetCurKillCount();
	}

	public uint GetGuideTaskID()
	{
		if (mBossConf != null)
		{
			return mBossConf.guide_task_id;
		}
		return 0u;
	}

	public uint GetBossD()
	{
		if (mBossConf != null)
		{
			return mBossConf.boss_id;
		}
		return 0u;
	}

	public int GetBossWarTime()
	{
		if (mBossConf != null)
		{
			return mBossConf.boss_war_time;
		}
		return 0;
	}

	public BossState GetState()
	{
		UEPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null || taskMan == null || hostPlayer == null)
		{
			return BossState.Invilid;
		}
		if (IsFinish())
		{
			return BossState.Finish;
		}
		if (IsDoing())
		{
			return BossState.Doing;
		}
		if (!UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_SUMMON_BOSS))
		{
			return BossState.NoAuthority;
		}
		UEHostTask.TaskState taskState = hostTaskMan.GetTaskState(GetGuideTaskID());
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(GetGuideTaskID());
		switch (taskState)
		{
		case UEHostTask.TaskState.OnSelf_CanGetPrize:
			return BossState.Finish;
		case UEHostTask.TaskState.NotSelf_Acceptable:
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_CanTracing:
			return BossState.ToTrane;
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_Tracing:
			return BossState.Trancing;
		case UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed:
			if (taskTempByID.maxFinishCount != 0)
			{
				return BossState.Finish;
			}
			break;
		}
		return BossState.Finish;
	}
}
