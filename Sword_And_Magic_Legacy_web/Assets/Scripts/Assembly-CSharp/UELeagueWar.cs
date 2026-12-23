using System.Collections.Generic;

public class UELeagueWar : UELeagueActivityBase
{
	public class ScoreInfo : ActivityInfoBase
	{
		private UEGSS2CLeagueFreeWarInfo.WarInfo mWarInfo;

		public ScoreInfo(UELeagueActivityBase activity)
		{
			mLeagueActivity = activity;
		}

		public void SetCmdData(UEGSS2CLeagueFreeWarInfo.WarInfo warInfo)
		{
			mWarInfo = warInfo;
		}

		public override string GetName()
		{
			if (mWarInfo != null && UEGlobal.GetLeagueMan() != null)
			{
				return UEGlobal.GetLeagueMan().GetLeagueName(mWarInfo.league_id);
			}
			return null;
		}

		public override long GetID()
		{
			if (mWarInfo != null)
			{
				return mWarInfo.league_id;
			}
			return 0L;
		}

		public override int GetValue()
		{
			if (mWarInfo != null)
			{
				return mWarInfo.score;
			}
			return 0;
		}
	}

	private UEGSS2CLeagueFreeWarInfo mGsCmd;

	private ScoreInfo mSelfScoreInfo;

	private static List<InstanceInfo> msWarInstnaceInfos;

	public UELeagueWar(UELeagueActivityMan.LeagueActivityType type)
		: base(type)
	{
	}

	public override void SetCmd(UEGSCmd gsCmd)
	{
		mGsCmd = gsCmd as UEGSS2CLeagueFreeWarInfo;
		mInfos.Clear();
		if (mGsCmd.infos != null)
		{
			for (int i = 0; i < mGsCmd.infos.Length; i++)
			{
				ScoreInfo scoreInfo = new ScoreInfo(this);
				scoreInfo.SetCmdData(mGsCmd.infos[i]);
				mInfos.Add(scoreInfo);
			}
		}
	}

	public void SetSelfScore(UEGSS2CLEAGUE_FREEWAR_SELF cmd)
	{
		if (mSelfScoreInfo == null)
		{
			mSelfScoreInfo = new ScoreInfo(this);
		}
		UEGSS2CLeagueFreeWarInfo.WarInfo warInfo = new UEGSS2CLeagueFreeWarInfo.WarInfo();
		warInfo.league_id = cmd.league_id;
		warInfo.score = cmd.score;
		mSelfScoreInfo.SetCmdData(warInfo);
	}

	public ScoreInfo GetSelfScore()
	{
		return mSelfScoreInfo;
	}

	public override uint GetRelateTaskID()
	{
		return UELeagueActivityMan.GetLeagueRelateTaskID(UELeagueActivityMan.LeagueActivityType.War);
	}

	protected override int InitTotalSeconds()
	{
		return UETimeUtil.GetWeekdayTotalSeconds(UELeagueActivityMan.GetLeagueWarEndTime()) - UETimeUtil.GetWeekdayTotalSeconds(UELeagueActivityMan.GetLeagueWarStartTime());
	}

	protected override int InitEndTimeSeconds()
	{
		return UETimeUtil.GetWeekdayTotalSeconds(UELeagueActivityMan.GetLeagueWarEndTime());
	}

	public override long GetSelfID()
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetLeague() != null)
		{
			return UEGlobal.GetHostPlayer().GetLeagueID();
		}
		return -1L;
	}

	public override string GetDlgName()
	{
		return "DlgLeagueWar";
	}

	protected override int GetShowMaxCount()
	{
		return 3;
	}

	public override List<ActivityInfoBase> GetActivityInfos()
	{
		if (mInfos != null)
		{
			for (int i = 0; i < mInfos.Count && i < GetShowMaxCount(); i++)
			{
				if (mInfos[i] != null && mInfos[i].GetID() == GetSelfID())
				{
					return mInfos;
				}
			}
			List<ActivityInfoBase> list = new List<ActivityInfoBase>(mInfos);
			if (mSelfScoreInfo != null)
			{
				bool flag = false;
				for (int j = 0; j < mInfos.Count; j++)
				{
					if (mInfos[j] != null && mInfos[j].GetID() == mSelfScoreInfo.GetID())
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(mSelfScoreInfo);
				}
			}
			return list;
		}
		return null;
	}

	public static List<InstanceInfo> GetWarInstanceInfos()
	{
		if (msWarInstnaceInfos == null)
		{
			msWarInstnaceInfos = new List<InstanceInfo>();
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			if (insanceConf != null && insanceConf._instanceContainer != null)
			{
				Dictionary<int, InstanceInfo>.Enumerator enumerator = insanceConf._instanceContainer.GetEnumerator();
				while (enumerator.MoveNext())
				{
					InstanceInfo value = enumerator.Current.Value;
					if (value.leagueWarLine > 0)
					{
						msWarInstnaceInfos.Add(value);
					}
				}
			}
		}
		return msWarInstnaceInfos;
	}

	public override string GetPushDlgName()
	{
		return "DlgLeagueWarPush";
	}
}
