using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgMainTask : DlgChild
{
	public enum TaskAniType
	{
		TASK_RECEIVE = 1,
		TASK_FINISHED = 2
	}

	public class TaskAniParam
	{
		public uint taskTID;

		public TaskAniType aniType;
	}

	public class TaskCellDef
	{
		public const int INVALID = -1;

		public const int MAIN_BRANCH = 0;

		public const int REGION = 1;

		public const int OTHER = 2;

		public const int TASKCOUNT = 3;
	}

	public DlgScrollView _taskListUI;

	private List<TaskAniParam> _taskAniList = new List<TaskAniParam>();

	private bool _isNeedRefreshData;

	public void PlayTaskAni(TaskAniParam taskAniParam)
	{
		_taskAniList.Add(taskAniParam);
		_isNeedRefreshData = true;
	}

	public override void OnInit()
	{
		base.OnInit();
		_taskListUI._uiGridBase.sorting = DlgGridBase.Sorting.Vertical;
		_taskListUI._uiGridBase.hideInactive = true;
		_taskListUI.Init(3, CreateTaskCallBack, SelectTaskCallBack);
		RefreshTaskData();
	}

	public void OnWorldChanged()
	{
		RefreshTaskData();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshTaskData();
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null || !hostTaskMan.canRefreshTaskUI)
		{
			return;
		}
		if (_taskAniList.Count > 0)
		{
			bool flag = false;
			TaskAniParam taskAniParam = _taskAniList[0];
			UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(taskAniParam.taskTID);
			if (taskTempByID != null)
			{
				int num = -1;
				num = ((!taskTempByID.IsKeyTask() && !taskTempByID.IsBranch()) ? (taskTempByID.IsRegionTask() ? 1 : 2) : 0);
				DlgGridCell cell = _taskListUI.GetCell(num);
				if (cell != null)
				{
					DlgMainTaskCell dlgMainTaskCell = cell as DlgMainTaskCell;
					if (dlgMainTaskCell.IsShow())
					{
						if (!dlgMainTaskCell.isPlayingAni)
						{
							dlgMainTaskCell.PlayAni(taskAniParam);
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				_taskAniList.RemoveAt(0);
			}
		}
		else if (_isNeedRefreshData)
		{
			bool flag2 = false;
			List<DlgGridCell> cellList = _taskListUI.GetCellList();
			if (cellList != null)
			{
				for (int i = 0; i < cellList.Count; i++)
				{
					DlgMainTaskCell dlgMainTaskCell2 = cellList[i] as DlgMainTaskCell;
					if (dlgMainTaskCell2 != null && dlgMainTaskCell2.isPlayingAni)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (!flag2)
			{
				RefreshTaskData();
				_isNeedRefreshData = false;
			}
		}
		DlgGridCell cell2 = _taskListUI.GetCell(0);
		bool flag3 = false;
		if (cell2 != null)
		{
			DlgMainTaskCell dlgMainTaskCell3 = cell2 as DlgMainTaskCell;
			if (dlgMainTaskCell3 != null)
			{
				flag3 = DoNeedWaitTaskAni(dlgMainTaskCell3._taskID) || dlgMainTaskCell3.isPlayingAni;
			}
		}
		if (!flag3)
		{
			UETaskDef.ActiveTask activeTask = hostTaskMan.GetActiveTaskByID(hostTaskMan.GetTraceBranchTaskID());
			if (activeTask == null)
			{
				activeTask = hostTaskMan.GetActiveMainTask();
			}
			if (activeTask == null || UEPlayerUtil.IsHostInInstance() || UEPlayerUtil.IsHostInChaosMazeMap())
			{
				if (cell2 != null && cell2.IsShow())
				{
					cell2.Hide();
					_taskListUI.Reposition();
				}
			}
			else if (cell2 != null)
			{
				DlgMainTaskCell dlgMainTaskCell4 = cell2 as DlgMainTaskCell;
				if (dlgMainTaskCell4 != null && (dlgMainTaskCell4._taskID != activeTask.taskTID || !dlgMainTaskCell4.IsShow()))
				{
					dlgMainTaskCell4.Show();
					dlgMainTaskCell4.RefreshData(activeTask.taskTID);
					dlgMainTaskCell4.gameObject.transform.localPosition = new Vector3(0f, 10f, 0f);
					_taskListUI.Reposition();
				}
			}
		}
		DlgGridCell cell3 = _taskListUI.GetCell(1);
		flag3 = false;
		if (cell3 != null)
		{
			DlgMainTaskCell dlgMainTaskCell5 = cell3 as DlgMainTaskCell;
			if (dlgMainTaskCell5 != null)
			{
				flag3 = DoNeedWaitTaskAni(dlgMainTaskCell5._taskID) || dlgMainTaskCell5.isPlayingAni;
			}
		}
		if (!flag3)
		{
			UETaskDef.ActiveTask activeRegionTask = hostTaskMan.GetActiveRegionTask(UETaskDef.ReginShowMode.enumShowInRegin);
			if (activeRegionTask == null)
			{
				if (cell3 != null && cell3.IsShow())
				{
					cell3.Hide();
					_taskListUI.Reposition();
				}
			}
			else if (cell3 != null)
			{
				DlgMainTaskCell dlgMainTaskCell6 = cell3 as DlgMainTaskCell;
				if (dlgMainTaskCell6 != null && (dlgMainTaskCell6._taskID != activeRegionTask.taskTID || !dlgMainTaskCell6.IsShow()))
				{
					dlgMainTaskCell6.Show();
					dlgMainTaskCell6.RefreshData(activeRegionTask.taskTID);
					if (cell2 != null && cell2.IsShow())
					{
						dlgMainTaskCell6.gameObject.transform.localPosition = new Vector3(0f, 0f - _taskListUI._cellSize.y + 1f, 0f);
					}
					else
					{
						dlgMainTaskCell6.gameObject.transform.localPosition = new Vector3(0f, 10f, 0f);
					}
					_taskListUI.Reposition();
				}
			}
		}
		DlgGridCell cell4 = _taskListUI.GetCell(2);
		if (!(cell4 != null))
		{
			return;
		}
		UETaskDef.ActiveTask activeTask2 = null;
		if (UEGlobal.GetCampBattleMan() != null && UEGlobal.GetCampBattleMan().IsInCampBattleMap())
		{
			activeTask2 = hostTaskMan.GetActiveRegionTask(UETaskDef.ReginShowMode.enumShowInOther);
		}
		else if (cell3 != null && !cell3.IsShow())
		{
			activeTask2 = hostTaskMan.GetTraceTask();
			if (activeTask2 != null && (UEPlayerUtil.IsHostInInstance() || UEPlayerUtil.IsHostInChaosMazeMap() || UEGlobal.IsFakeBountyTask(activeTask2.taskTID)))
			{
				activeTask2 = null;
			}
		}
		if (activeTask2 != null)
		{
			DlgMainTaskCell dlgMainTaskCell7 = cell4 as DlgMainTaskCell;
			if (dlgMainTaskCell7 != null && (dlgMainTaskCell7._taskID != activeTask2.taskTID || !dlgMainTaskCell7.IsShow()))
			{
				dlgMainTaskCell7.Show();
				dlgMainTaskCell7.RefreshData(activeTask2.taskTID);
				dlgMainTaskCell7.gameObject.transform.localPosition = new Vector3(0f, (0f - _taskListUI._cellSize.y) * 2f, 0f);
				_taskListUI.Reposition();
			}
		}
		else if (cell4.IsShow())
		{
			cell4.Hide();
			_taskListUI.Reposition();
		}
	}

	private bool DoNeedWaitTaskAni(uint taskTID)
	{
		for (int i = 0; i < _taskAniList.Count; i++)
		{
			if (_taskAniList[i].taskTID == taskTID)
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshTaskData()
	{
		if (!(_taskListUI == null))
		{
			_taskListUI.UpdateView();
			_taskListUI.Reposition();
		}
	}

	public void RefreshTaskCell(uint taskTID)
	{
		List<DlgGridCell> cellList = _taskListUI.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgMainTaskCell dlgMainTaskCell = cellList[i] as DlgMainTaskCell;
			if (dlgMainTaskCell != null && taskTID == dlgMainTaskCell._taskID)
			{
				dlgMainTaskCell.UpdateData();
				break;
			}
		}
	}

	private void CreateTaskCallBack(DlgGridCell cell, int index)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		if (cell == null)
		{
			UELogMan.LogError("task cell is null!");
			return;
		}
		DlgMainTaskCell dlgMainTaskCell = cell as DlgMainTaskCell;
		if (dlgMainTaskCell == null)
		{
			UELogMan.LogError("task cell ui error!");
			return;
		}
		dlgMainTaskCell.ResetAllAnim();
		UETaskDef.ActiveTask activeTask = null;
		switch (index)
		{
		case 0:
			activeTask = hostTaskMan.GetActiveMainTask();
			if (UEPlayerUtil.IsHostInInstance() || UEPlayerUtil.IsHostInChaosMazeMap())
			{
				dlgMainTaskCell.Hide();
			}
			else
			{
				dlgMainTaskCell.ShowClickEffect(true);
			}
			break;
		case 1:
			activeTask = hostTaskMan.GetActiveRegionTask();
			dlgMainTaskCell.ShowClickEffect(true);
			break;
		case 2:
			activeTask = hostTaskMan.GetTraceTask();
			if (UEPlayerUtil.IsHostInInstance() || UEPlayerUtil.IsHostInChaosMazeMap())
			{
				dlgMainTaskCell.Hide();
			}
			else
			{
				dlgMainTaskCell.ShowClickEffect(true);
			}
			break;
		}
		if (activeTask == null || (index == 2 && UEGlobal.IsFakeBountyTask(activeTask.taskTID)))
		{
			dlgMainTaskCell.Hide();
		}
		else
		{
			dlgMainTaskCell.RefreshData(activeTask.taskTID);
		}
	}

	private void SelectTaskCallBack(DlgGridCell cell, int index)
	{
		if (!(cell != null))
		{
			return;
		}
		DlgMainTaskCell dlgMainTaskCell = cell as DlgMainTaskCell;
		if (!(dlgMainTaskCell != null))
		{
			return;
		}
		uint taskID = dlgMainTaskCell._taskID;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(taskID);
			if (activeTaskByID != null && activeTaskByID.taskTemp != null)
			{
				dlgMainTaskCell.ShowClickEffect(false);
			}
		}
		UETaskUtil.HandleTaskHelpOperation(taskID);
	}

	// PC hotkey: same as clicking the top visible quest in the tracker (auto-run / task help).
	public bool ActivateTopTask()
	{
		if (_taskListUI == null)
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			DlgMainTaskCell dlgMainTaskCell = _taskListUI.GetCell(i) as DlgMainTaskCell;
			if (dlgMainTaskCell != null && dlgMainTaskCell.IsShow() && dlgMainTaskCell._taskID != 0)
			{
				SelectTaskCallBack(dlgMainTaskCell, i);
				return true;
			}
		}
		return false;
	}

	public void ShowNewTip()
	{
		DlgMainTaskCell dlgMainTaskCell = _taskListUI.GetCell(0) as DlgMainTaskCell;
		if (dlgMainTaskCell != null && dlgMainTaskCell.CanShowNewTip())
		{
			dlgMainTaskCell.NewTipObj.SetActive(true);
		}
	}

	public void RefreshSceneVarData()
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		DlgMainTaskCell dlgMainTaskCell = _taskListUI.GetCell(0) as DlgMainTaskCell;
		if (dlgMainTaskCell != null && !dlgMainTaskCell.isPlayingAni)
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(dlgMainTaskCell._taskID);
			if (taskTempByID != null && taskTempByID.DoNeedFreshSceneVar())
			{
				dlgMainTaskCell.UpdateData();
			}
		}
		dlgMainTaskCell = _taskListUI.GetCell(1) as DlgMainTaskCell;
		if (dlgMainTaskCell != null && !dlgMainTaskCell.isPlayingAni)
		{
			UETaskDef.UETask taskTempByID2 = taskMan.GetTaskTempByID(dlgMainTaskCell._taskID);
			if (taskTempByID2 != null && taskTempByID2.DoNeedFreshSceneVar())
			{
				dlgMainTaskCell.UpdateData();
			}
		}
		dlgMainTaskCell = _taskListUI.GetCell(2) as DlgMainTaskCell;
		if (dlgMainTaskCell != null && !dlgMainTaskCell.isPlayingAni)
		{
			UETaskDef.UETask taskTempByID3 = taskMan.GetTaskTempByID(dlgMainTaskCell._taskID);
			if (taskTempByID3 != null && taskTempByID3.DoNeedFreshSceneVar())
			{
				dlgMainTaskCell.UpdateData();
			}
		}
	}

	public void ResetPos()
	{
		if (!(_taskListUI != null))
		{
			return;
		}
		for (int i = 0; i < _taskListUI.GetCellCount(); i++)
		{
			DlgMainTaskCell dlgMainTaskCell = _taskListUI.GetCell(i) as DlgMainTaskCell;
			if (dlgMainTaskCell != null)
			{
				dlgMainTaskCell.ResetAllAnim();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_taskAniList = null;
	}
}
