public class UESpecialMapMan
{
	private bool mIsStartCount;

	private bool mIsFinishCount = true;

	private int peroid;

	private float usedTime;

	private bool isStartCountChaosMaze;

	public bool IsStartCount
	{
		get
		{
			return mIsStartCount;
		}
	}

	public bool IsFinishCount
	{
		get
		{
			return mIsFinishCount;
		}
	}

	public bool IsPause { get; set; }

	public bool Init()
	{
		mIsStartCount = false;
		mIsFinishCount = true;
		IsPause = false;
		return true;
	}

	public void Tick(uint delTime)
	{
	}

	public int GetChaosMazeLeftTime()
	{
		int result = 0;
		UEActivityMan activityMan = UEGlobal.GetActivityMan();
		if (activityMan == null)
		{
			return result;
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return result;
		}
		UEActivity activityByType = activityMan.GetActivityByType(ACTIVITY_TYPE.ACTIVITY_CHAOSMAZE);
		if (activityByType == null)
		{
			return result;
		}
		if (activityByType.GetActivityOpenState() != ACTIVITY_OPEN_STATE.LOCK && activityByType.StateTasks != null && activityByType.StateTasks.Count > 0)
		{
			uint num = 0u;
			UETaskDef.UETask uETask = null;
			for (int i = 0; i < activityByType.StateTasks.Count; i++)
			{
				num = activityByType.StateTasks[i];
				if (num != 0)
				{
					uETask = taskMan.GetTaskTempByID(num);
				}
				if (uETask == null || uETask.taskDeliverConds.Count <= 0)
				{
					continue;
				}
				UETaskDef.UETask.TaskCond taskCond = null;
				int num2 = 0;
				for (int j = 0; j < uETask.taskDeliverConds.Count; j++)
				{
					num2 = 0;
					taskCond = null;
					taskCond = uETask.taskDeliverConds[j];
					if (taskCond != null && taskCond.openTimeParam != null && taskCond.openTimeParam.IsInOpenTime(ref num2) && num2 > 0)
					{
						return num2;
					}
				}
			}
		}
		return result;
	}

	private void Counting()
	{
		if (mIsStartCount && !mIsFinishCount && !IsPause)
		{
			uint realTickTime = UEGlobal.GetRealTickTime();
			usedTime += (float)realTickTime * 0.001f;
			if (usedTime >= (float)peroid)
			{
				mIsFinishCount = true;
			}
		}
	}

	public void StartCountingTime(int countDownPeroid, bool forceRestart = false)
	{
		if (!mIsStartCount || forceRestart)
		{
			peroid = countDownPeroid;
			usedTime = 0f;
			mIsStartCount = true;
			IsPause = false;
			mIsFinishCount = false;
		}
	}

	public void StopCounting()
	{
		mIsFinishCount = true;
		mIsStartCount = false;
		IsPause = false;
		usedTime = 0f;
		peroid = 0;
	}

	public int GetLeftTime()
	{
		if (mIsFinishCount)
		{
			return 0;
		}
		int num = (int)((float)peroid - usedTime);
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	public void Release()
	{
	}
}
