using System;
using System.Collections.Generic;
using UEWelfare;

public class UEWelfareDayTask : UEWelfareBase
{
	public class DayTaskActivity
	{
		private UIDataWelfareTask mUIData;

		private int mTypeCount;

		public void Init(int id)
		{
			List<UIDataWelfareTask> lstWelfareTask = UIDataUtil.GetLstWelfareTask();
			for (int i = 0; i < lstWelfareTask.Count; i++)
			{
				if (id == lstWelfareTask[i].id)
				{
					mUIData = lstWelfareTask[i];
					mTypeCount = mUIData.lst.Count;
					break;
				}
			}
		}

		public UIDataWelfareTask GetUIData()
		{
			return mUIData;
		}

		public int GetTypeCount()
		{
			return mTypeCount;
		}

		public bool HaveAwardGet()
		{
			if (mUIData == null)
			{
				return false;
			}
			for (int i = 0; i < mUIData.lst.Count; i++)
			{
				if (HaveAwardGetByTabIndex(i))
				{
					return true;
				}
			}
			return false;
		}

		public bool HaveAwardGetByTabIndex(int typeIndex)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return false;
			}
			if (typeIndex < 0 || typeIndex >= mUIData.lst.Count)
			{
				return false;
			}
			for (int i = 0; i < mUIData.lst[typeIndex].taskIdLst.Count; i++)
			{
				if (hostTaskMan.CanGetTaskAward((uint)mUIData.lst[typeIndex].taskIdLst[i]))
				{
					return true;
				}
			}
			return false;
		}
	}

	private UIDataWelfareTaskActivity mTaskActivity;

	private List<DayTaskActivity> mDayTaskLst = new List<DayTaskActivity>();

	public UEWelfareDayTask(UIDataWelfare uidata)
		: base(uidata)
	{
		InitTask();
	}

	private void InitTask()
	{
		if (mUIData != null && mUIData.task_active_id > 0)
		{
			List<UIDataWelfareTaskActivity> lstWelfareTaskActivity = UIDataUtil.GetLstWelfareTaskActivity();
			for (int i = 0; i < lstWelfareTaskActivity.Count; i++)
			{
				if (lstWelfareTaskActivity[i].id == mUIData.task_active_id)
				{
					mTaskActivity = lstWelfareTaskActivity[i];
					break;
				}
			}
		}
		if (mTaskActivity == null)
		{
			return;
		}
		string[] array = mTaskActivity.task_content_id_list.Split(',');
		mDayTaskLst.Clear();
		for (int j = 0; j < array.Length; j++)
		{
			int result;
			if (int.TryParse(array[j], out result) && result > 0)
			{
				DayTaskActivity dayTaskActivity = new DayTaskActivity();
				dayTaskActivity.Init(result);
				mDayTaskLst.Add(dayTaskActivity);
			}
		}
	}

	public UIDataWelfareTaskActivity GetTaskActivity()
	{
		return mTaskActivity;
	}

	public List<DayTaskActivity> GetDayTaskActivity()
	{
		return mDayTaskLst;
	}

	public override bool HasUngetedAward()
	{
		if (mDayTaskLst != null && mDayTaskLst.Count > 0)
		{
			for (int i = 0; i < mDayTaskLst.Count; i++)
			{
				if (mDayTaskLst[i].HaveAwardGet())
				{
					return true;
				}
			}
			return false;
		}
		return base.HasUngetedAward();
	}

	protected override DateTime GetBeginTime()
	{
		if (mTaskActivity != null)
		{
			return GetDateTimeByStr(mTaskActivity.time_begin);
		}
		return base.GetBeginTime();
	}

	protected override DateTime GetEndTime()
	{
		if (mTaskActivity != null)
		{
			return GetDateTimeByStr(mTaskActivity.time_end);
		}
		return base.GetEndTime();
	}

	protected override int GetDelayTime()
	{
		if (mTaskActivity != null)
		{
			return mTaskActivity.delay;
		}
		return base.GetDelayTime();
	}

	protected override int GetPeriodTime()
	{
		if (mTaskActivity != null)
		{
			return mTaskActivity.period;
		}
		return base.GetPeriodTime();
	}

	protected override OpenTimeType GetOpenTimeType()
	{
		if (mTaskActivity != null)
		{
			return (OpenTimeType)mTaskActivity.open_time_type;
		}
		return base.GetOpenTimeType();
	}

	public override ActivityState GetState()
	{
		if (mTaskActivity != null)
		{
			if (!CheckSpecialLimit(mTaskActivity.GetInvisibleServer(), (ReturnServerShowType)mTaskActivity.visible_server, (ReturnRoleShowType)mTaskActivity.visible_role))
			{
				return ActivityState.OutofDate;
			}
			return GetStateByTime();
		}
		return base.GetState();
	}

	public override void GetTime(out DateTime startTime, out DateTime endTime, out DateTime previewTime, out DateTime delayEndTime)
	{
		startTime = DateTime.MinValue;
		endTime = DateTime.MaxValue;
		previewTime = DateTime.MinValue;
		delayEndTime = DateTime.MinValue;
		switch (GetOpenTimeType())
		{
		case OpenTimeType.AbsoluteTime:
			startTime = GetBeginTime();
			endTime = GetEndTime();
			break;
		case OpenTimeType.RelativeToServerOpen:
		case OpenTimeType.RelativeToRoleCreate:
		case OpenTimeType.RelativeToServerMerge:
		case OpenTimeType.RelativeToReturnTIme:
			if (GetOpenTimeType() == OpenTimeType.RelativeToServerOpen)
			{
				startTime = UEWelfareUtil.GetServerOpenDateTime();
			}
			else if (GetOpenTimeType() == OpenTimeType.RelativeToRoleCreate)
			{
				startTime = UEWelfareUtil.GetRoleCreateDateTime();
			}
			else if (GetOpenTimeType() == OpenTimeType.RelativeToServerMerge)
			{
				startTime = UEWelfareUtil.GetServerMerageDateTime();
			}
			else if (GetOpenTimeType() == OpenTimeType.RelativeToReturnTIme)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null)
				{
					startTime = UETimeUtil.MakeTime(hostPlayer.last_return_time);
				}
			}
			if (GetPeriodTime() == 0)
			{
				endTime = DateTime.MaxValue;
			}
			else
			{
				endTime = startTime.AddHours(GetPeriodTime());
			}
			if (mTaskActivity != null)
			{
				int days = 0;
				if (endTime.Hour < UETimeUtil.ONE_DAY_START_TIME)
				{
					days = -1;
				}
				TimeSpan value = new TimeSpan(days, UETimeUtil.ONE_DAY_START_TIME - endTime.Hour, -endTime.Minute, -endTime.Second, -endTime.Millisecond);
				endTime = endTime.Add(value);
			}
			break;
		}
		if (startTime != DateTime.MinValue && startTime != DateTime.MaxValue)
		{
			if (mUIData != null)
			{
				previewTime = startTime.AddHours(-mUIData.pre_notice_time);
			}
			delayEndTime = startTime.AddHours(GetDelayTime());
		}
		else
		{
			previewTime = startTime;
			delayEndTime = startTime;
		}
	}
}
