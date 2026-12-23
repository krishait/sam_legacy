using System.Collections.Generic;
using UnityEngine;

public class DlgDungeonRandomCell : DlgGridCell
{
	private enum TaskState
	{
		Invalid = 0,
		Uncomplete = 1,
		Complete = 2,
		Final = 3
	}

	private struct AwardInfo
	{
		public uint tid;

		public uint num;
	}

	public UILabel TaskNameLabel;

	public GameObject UncompleteTip;

	public GameObject CompleteTip;

	public GameObject FinalTip;

	public DlgButton GetAwardBtn;

	public DlgGridView AwardView;

	private uint mTaskId;

	private TaskState mTaskState;

	private List<AwardInfo> mAwardList;

	public void SetInfo(uint taskId)
	{
		mTaskId = taskId;
		if (GetAwardBtn != null)
		{
			GetAwardBtn.SetOnClickCallback(GetAwardClickHandler);
		}
		RefreshTaskAward();
		RefreshTaskState();
	}

	private void RefreshTaskAward()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null || hostPlayer == null)
		{
			return;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(mTaskId);
		if (taskTempByID == null)
		{
			return;
		}
		if (mAwardList == null)
		{
			mAwardList = new List<AwardInfo>();
		}
		else
		{
			mAwardList.Clear();
		}
		for (int i = 0; i < taskTempByID.taskFinishOps.Count; i++)
		{
			if (taskTempByID.taskFinishOps[i].taskOpertaion != UETaskDef.ETaskOperation.enumTOItem || taskTempByID.taskFinishOps[i].itemParam == null)
			{
				continue;
			}
			for (int j = 0; j < taskTempByID.taskFinishOps[i].itemParam.awardItemNum; j++)
			{
				if ((taskTempByID.taskFinishOps[i].itemParam.awardItems[j].prof == hostPlayer.Profession || taskTempByID.taskFinishOps[i].itemParam.awardItems[j].prof == 0) && hostPlayer.Level >= taskTempByID.taskFinishOps[i].itemParam.awardItems[j].lvMin && (taskTempByID.taskFinishOps[i].itemParam.awardItems[j].lvMax == 0 || hostPlayer.Level <= taskTempByID.taskFinishOps[i].itemParam.awardItems[j].lvMax))
				{
					AwardInfo item = new AwardInfo
					{
						tid = taskTempByID.taskFinishOps[i].itemParam.awardItems[j].itemTemplID,
						num = taskTempByID.taskFinishOps[i].itemParam.awardItems[j].itemNum
					};
					mAwardList.Add(item);
				}
			}
		}
		if (AwardView != null)
		{
			AwardView.Init(mAwardList.Count, AwardCellCreate);
			AwardView.UpdateView();
		}
	}

	private void AwardCellCreate(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (dlgAwardCell != null)
		{
			dlgAwardCell.InitAward(AwardType.Item, mAwardList[index].num, mAwardList[index].tid);
		}
	}

	public void RefreshTaskState()
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		string text = string.Empty;
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(mTaskId);
		if (activeTaskByID != null)
		{
			text = activeTaskByID.GetCurrentScore() + "/" + activeTaskByID.taskTemp.targetTotalScore;
		}
		else
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(mTaskId);
			if (taskTempByID != null)
			{
				uint targetTotalScore = taskTempByID.targetTotalScore;
				text = ((!hostTaskMan.IsTaskComplete(mTaskId)) ? ("0/" + targetTotalScore) : (targetTotalScore + "/" + targetTotalScore));
			}
		}
		if (TaskNameLabel != null)
		{
			TaskNameLabel.text = taskMan.GetTaskDesc(mTaskId) + text;
		}
		if (hostTaskMan.CanGetTaskAward(mTaskId))
		{
			mTaskState = TaskState.Complete;
		}
		else if (hostTaskMan.IsTaskComplete(mTaskId))
		{
			mTaskState = TaskState.Final;
		}
		else
		{
			mTaskState = TaskState.Uncomplete;
		}
		if (CompleteTip != null)
		{
			CompleteTip.SetActive(mTaskState == TaskState.Complete);
		}
		if (UncompleteTip != null)
		{
			UncompleteTip.SetActive(mTaskState == TaskState.Uncomplete);
		}
		if (FinalTip != null)
		{
			FinalTip.SetActive(mTaskState == TaskState.Final);
		}
	}

	private void GetAwardClickHandler()
	{
		if (mTaskState == TaskState.Complete)
		{
			UEC2SCmd.UEGSC2STaskNotify(1, mTaskId);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mAwardList = null;
	}
}
