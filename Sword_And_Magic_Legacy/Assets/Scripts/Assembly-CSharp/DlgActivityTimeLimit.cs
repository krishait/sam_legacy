using System.Collections.Generic;

public class DlgActivityTimeLimit : DlgPanel
{
	public UILabel TitleLabel;

	public UILabel MainDesLabel;

	public DlgScrollView ScrollView;

	public int ITEMNUM = 10;

	private UEActivity mActivity;

	private Dictionary<int, List<string>> mTipsData = new Dictionary<int, List<string>>();

	private int mActivityIndex = -1;

	public void RefreshActivity()
	{
		uint num = mActivity.GetMainList()[0];
		mActivityIndex = mActivity.ActivityID;
		if (num != 0)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return;
			}
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan == null)
			{
				return;
			}
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(num);
			if (taskTempByID == null)
			{
				return;
			}
			TitleLabel.text = string.Format("{0}({1}/{2})", mActivity.GetActivityName(), hostTaskMan.GetTaskCompleteCount(num), taskTempByID.maxFinishCount);
		}
		else
		{
			TitleLabel.text = mActivity.GetActivityName();
		}
		mTipsData.Clear();
		List<UIDataActivityInfo> lstActivityInfo = UIDataUtil.GetLstActivityInfo();
		for (int i = 0; i < lstActivityInfo.Count; i++)
		{
			List<string> list = new List<string>();
			list.Add(lstActivityInfo[i].tips1);
			list.Add(lstActivityInfo[i].tips2);
			list.Add(lstActivityInfo[i].tips3);
			list.Add(lstActivityInfo[i].tips4);
			list.Add(lstActivityInfo[i].tips5);
			list.Add(lstActivityInfo[i].tips6);
			list.Add(lstActivityInfo[i].tips7);
			list.Add(lstActivityInfo[i].tips8);
			list.Add(lstActivityInfo[i].tips9);
			list.Add(lstActivityInfo[i].tips10);
			mTipsData[i] = list;
		}
		MainDesLabel.text = mActivity.GetMainTaskDes();
		if (ScrollView != null)
		{
			ScrollView.Init(mActivity.GetRelatedColNum(), OnCreateScrollCell, OnSelectCell);
			ScrollView.UpdateView();
		}
	}

	public void SetCurTaskData(UEActivity data)
	{
		mActivity = data;
		RefreshActivity();
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgActivityTimeLimitCell component = item.GetComponent<DlgActivityTimeLimitCell>();
		if (!(component != null))
		{
			return;
		}
		uint nowUseID = mActivity.GetNowUseID(index + 1);
		List<uint> relateTasksPrize = mActivity.GetRelateTasksPrize(index + 1);
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(nowUseID);
		if (taskTempByID == null)
		{
			return;
		}
		uint openLv = 0u;
		for (int i = 0; i < taskTempByID.taskDeliverConds.Count; i++)
		{
			if (taskTempByID.taskDeliverConds[i].deliverCondType == UETaskDef.ETaskCondition.enumTCLevel)
			{
				openLv = taskTempByID.taskDeliverConds[i].lvParam.premLvMin;
			}
		}
		component.Init(index, nowUseID, relateTasksPrize, mActivity.GetTaskIcon(index), openLv);
	}

	public void OnSelectCell(DlgGridCell item, int index)
	{
		uint nowUseID = mActivity.GetNowUseID(index + 1);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(nowUseID);
		if (taskTempByID == null || taskMan == null || hostPlayer == null)
		{
			return;
		}
		uint num = 0u;
		for (int i = 0; i < taskTempByID.taskDeliverConds.Count; i++)
		{
			if (taskTempByID.taskDeliverConds[i].deliverCondType == UETaskDef.ETaskCondition.enumTCLevel)
			{
				num = taskTempByID.taskDeliverConds[i].lvParam.premLvMin;
			}
		}
		List<UIDataActivityInfo> lstActivityInfo = UIDataUtil.GetLstActivityInfo();
		string msg = string.Empty;
		if (mActivityIndex >= 0)
		{
			msg = mTipsData[mActivityIndex][index];
		}
		if (hostPlayer.Level < num)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ACTIVITY_TIME_LEVEL_ERROR"));
		}
		else if (!TaskInOperateState(nowUseID))
		{
			UEGlobal.ShowNotify(msg);
		}
	}

	public bool TaskInOperateState(uint taskID)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return false;
		}
		UEHostTask.TaskState taskState = hostTaskMan.GetTaskState(taskID);
		bool flag = false;
		switch (taskState)
		{
		case UEHostTask.TaskState.OnSelf_CanGetPrize:
			return true;
		case UEHostTask.TaskState.NotSelf_Acceptable:
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_CanTracing:
			return true;
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_Tracing:
			return true;
		case UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed:
			return true;
		default:
			return false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mTipsData = null;
	}
}
