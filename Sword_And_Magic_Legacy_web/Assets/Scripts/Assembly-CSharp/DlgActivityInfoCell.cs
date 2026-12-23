using UnityEngine;

public class DlgActivityInfoCell : DlgScrollCell
{
	public UILabel TaskName;

	public UILabel TaskTitle;

	public GameObject IngObj;

	public GameObject OverObj;

	public GameObject NormalObj;

	public GameObject LockObj;

	public DlgSimpleGridView GridView;

	protected uint mTaskID;

	protected UEActivity mActivity;

	public void Init(UEActivity activity, uint taskID)
	{
		mActivity = activity;
		mTaskID = taskID;
		UpdateTask();
	}

	protected virtual void UpdateTask()
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(mTaskID);
		if (taskTempByID != null)
		{
			if (TaskTitle != null)
			{
				TaskTitle.text = UEGlobal.GetTaskMan().GetTaskDesc(mTaskID);
			}
			if (TaskName != null)
			{
				TaskName.text = UEGlobal.GetTaskMan().GetTaskName(mTaskID);
			}
			if (GridView != null)
			{
				GridView.Init(OnCreateGridCell, OnSelectCell);
				GridView.UpdateView();
			}
			UpdateBtnRelate();
		}
	}

	public void OnCreateGridCell(DlgGridCell item, int index)
	{
		DlgInventoryItem component = item.GetComponent<DlgInventoryItem>();
		if (component != null && mActivity != null)
		{
			component.SetItem(mActivity.GetTaskPrize(index + base.Index * 3));
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			UIUtility.ShowIvtrItemHover(component.IvtrItem);
		}
	}

	private void UpdateBtnRelate()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			switch (hostTaskMan.GetTaskState(mTaskID))
			{
			case UEHostTask.TaskState.NotOnSelf_Unacceptable_NotCompleted:
				ShowDoing(false);
				ShowOver(false);
				break;
			case UEHostTask.TaskState.NotSelf_Acceptable:
				ShowDoing(true);
				ShowOver(false);
				break;
			case UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed:
				ShowDoing(false);
				ShowOver(true);
				break;
			case UEHostTask.TaskState.OnSelf_CanGetPrize:
				ShowDoing(false);
				ShowOver(true);
				break;
			case UEHostTask.TaskState.OnSelf_CannotGetPrize_Tracing:
				ShowDoing(false);
				ShowOver(false);
				break;
			case UEHostTask.TaskState.OnSelf_CannotGetPrize_NoTracing:
				ShowDoing(false);
				ShowOver(false);
				break;
			default:
				ShowDoing(true);
				ShowOver(false);
				break;
			}
		}
	}

	protected virtual void ShowOver(bool isShow)
	{
		if (OverObj != null)
		{
			OverObj.gameObject.SetActive(isShow);
		}
		if (NormalObj != null)
		{
			NormalObj.SetActive(!isShow);
		}
		if (isShow && LockObj != null)
		{
			LockObj.SetActive(false);
		}
	}

	protected virtual void ShowDoing(bool isShow)
	{
		if (IngObj != null)
		{
			IngObj.SetActive(isShow);
		}
		if (LockObj != null)
		{
			LockObj.SetActive(!isShow);
		}
	}

	private void DoTracing(uint taskID)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgMain>();
			hostTaskMan.SetTraceBountyTask(mTaskID);
			UpdateBtnRelate();
			UETaskUtil.HandleTaskHelpOperation(mTaskID);
			CloseParentDlg();
		}
	}

	public override void OnClickCell()
	{
		base.OnClickCell();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		switch (hostTaskMan.GetTaskState(mTaskID))
		{
		case UEHostTask.TaskState.NotSelf_Acceptable:
			if (hostTaskMan.CheckCanReceiveTaskMannually(mTaskID, true))
			{
				UEC2SCmd.UEGSC2STaskNotify(4, mTaskID);
				DoTracing(mTaskID);
			}
			break;
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_CanTracing:
			DoTracing(mTaskID);
			break;
		case UEHostTask.TaskState.NotOnSelf_Unacceptable_NotCompleted:
			UEGlobal.ShowNotify(mActivity.GetErrorTip(base.Index));
			break;
		case UEHostTask.TaskState.OnSelf_CanGetPrize:
			UEC2SCmd.UEGSC2STaskNotify(1, mTaskID);
			break;
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_NoTracing:
			break;
		case UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed:
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_Tracing:
			break;
		}
	}

	protected virtual void CloseParentDlg()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgActivityInfo>();
	}

	protected virtual int GetTaskIndex()
	{
		return base.Index;
	}
}
