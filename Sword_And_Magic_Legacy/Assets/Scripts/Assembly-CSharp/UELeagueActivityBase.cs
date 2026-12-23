using System.Collections.Generic;

public abstract class UELeagueActivityBase
{
	public abstract class ActivityInfoBase
	{
		protected UELeagueActivityBase mLeagueActivity;

		public abstract string GetName();

		public abstract long GetID();

		public abstract int GetValue();

		public UELeagueActivityBase GetActivity()
		{
			return mLeagueActivity;
		}
	}

	protected UELeagueActivityMan.LeagueActivityType mType;

	protected List<ActivityInfoBase> mInfos = new List<ActivityInfoBase>();

	protected long mTaskExp;

	protected uint mAddedTickTime;

	protected int mTotalSeconds;

	protected int mEndTimeSeconds;

	public UELeagueActivityBase(UELeagueActivityMan.LeagueActivityType type)
	{
		mType = type;
		mTotalSeconds = InitTotalSeconds();
		mEndTimeSeconds = InitEndTimeSeconds();
	}

	public abstract void SetCmd(UEGSCmd gsCmd);

	public virtual List<ActivityInfoBase> GetActivityInfos()
	{
		return mInfos;
	}

	protected abstract int InitTotalSeconds();

	protected abstract int InitEndTimeSeconds();

	public UELeagueActivityMan.LeagueActivityType GetActivityType()
	{
		return mType;
	}

	public abstract uint GetRelateTaskID();

	public long GetRalateTaskExp()
	{
		return mTaskExp;
	}

	public float GetRalateTaskProgress()
	{
		if (UEGlobal.GetHostTaskMan() != null && UEGlobal.GetTaskMan() != null)
		{
			UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(GetRelateTaskID());
			if (taskTempByID != null && taskTempByID.maxFinishCount != 0)
			{
				return (float)UEGlobal.GetHostTaskMan().GetTaskCompleteCount(GetRelateTaskID()) / (float)taskTempByID.maxFinishCount;
			}
		}
		return 0f;
	}

	public virtual int GetLeftSecond()
	{
		return mEndTimeSeconds - UETimeUtil.GetTodayPassSeconds();
	}

	public virtual int GetTotalSeconds()
	{
		return mTotalSeconds;
	}

	public void AddTaskExp(long exp, bool reset)
	{
		if (reset)
		{
			mTaskExp = 0L;
		}
		mTaskExp += exp;
	}

	public virtual void Tick(uint deltime)
	{
		mAddedTickTime += deltime;
		if (mAddedTickTime > 1000)
		{
			mAddedTickTime = 0u;
		}
	}

	public abstract long GetSelfID();

	public abstract string GetDlgName();

	public abstract string GetPushDlgName();

	protected virtual int GetShowMaxCount()
	{
		return int.MaxValue;
	}
}
