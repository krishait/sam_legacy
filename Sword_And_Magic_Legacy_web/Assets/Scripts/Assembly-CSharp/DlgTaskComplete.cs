using System.Collections.Generic;

public class DlgTaskComplete : DlgPanel
{
	public DlgGridView _gridView;

	private List<uint> _deleteList = new List<uint>();

	public override void OnInit()
	{
		base.OnInit();
		_gridView.Init(0, null);
		_gridView.UpdateView();
	}

	public void ShowTaskComplte(uint taskID)
	{
		DlgGridCell dlgGridCell = _gridView.AddCell();
		if (!(dlgGridCell == null))
		{
			DlgTaskCompleteCell component = dlgGridCell.GetComponent<DlgTaskCompleteCell>();
			if (!(component == null))
			{
				component.Init(taskID, OnClickCallBack);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		_deleteList.Clear();
		List<DlgGridCell> cellList = _gridView.GetCellList();
		if (cellList == null || cellList.Count <= 0)
		{
			Close();
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgGridCell dlgGridCell = cellList[i];
			if (!(dlgGridCell == null))
			{
				DlgTaskCompleteCell dlgTaskCompleteCell = dlgGridCell as DlgTaskCompleteCell;
				if (!(dlgTaskCompleteCell == null) && dlgTaskCompleteCell.CanBeDeleted())
				{
					_deleteList.Add(dlgTaskCompleteCell.GetTaskID());
				}
			}
		}
		for (int j = 0; j < _deleteList.Count; j++)
		{
			OnClickCallBack(_deleteList[j], false);
		}
		_deleteList.Clear();
	}

	public override void OnShow()
	{
		base.OnShow();
		_gridView.Reposition();
	}

	private void OnClickCallBack(uint taskID, bool isClick)
	{
		List<DlgGridCell> cellList = _gridView.GetCellList();
		if (cellList.Count <= 0)
		{
			Close();
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgGridCell dlgGridCell = cellList[i];
			if (!(dlgGridCell == null))
			{
				DlgTaskCompleteCell dlgTaskCompleteCell = dlgGridCell as DlgTaskCompleteCell;
				if (!(dlgTaskCompleteCell == null) && dlgTaskCompleteCell.GetTaskID() == taskID)
				{
					_gridView.RemoveCell(dlgGridCell);
				}
			}
		}
		if (!isClick)
		{
			return;
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
		if (taskTempByID == null)
		{
			return;
		}
		if (taskTempByID.IsDaily())
		{
			UETaskUIMan taskUIMan = UEGlobal.GetTaskUIMan();
			if (taskUIMan == null)
			{
				return;
			}
			if (taskUIMan.GetTypeByTaskId(taskID) == UETaskUIMan.TASK_DATELY_TYPE.Daily)
			{
				DlgTaskMain dlgTaskMain = UEGlobal.GetUIMan().OpenDialog<DlgTaskMain>();
				if (dlgTaskMain != null)
				{
					dlgTaskMain.ClickTab(DlgTaskMain.TaskTab.DailyTask);
				}
				DlgDailyTask dlgDailyTask = UEGlobal.GetUIMan().OpenDialog<DlgDailyTask>();
				if (dlgDailyTask != null)
				{
					dlgDailyTask.FocusOnTask(taskID);
				}
			}
			else
			{
				DlgTaskMain dlgTaskMain2 = UEGlobal.GetUIMan().OpenDialog<DlgTaskMain>();
				if (dlgTaskMain2 != null)
				{
					dlgTaskMain2.ClickTab(DlgTaskMain.TaskTab.WeeklyTask);
				}
				DlgWeeklyTask dlgWeeklyTask = UEGlobal.GetUIMan().OpenDialog<DlgWeeklyTask>();
				if (dlgWeeklyTask != null)
				{
					dlgWeeklyTask.FocusOnTask(taskID);
				}
			}
		}
		else
		{
			if (!taskTempByID.IsAchievement())
			{
				return;
			}
			DlgAdventureMain dlgAdventureMain = UEGlobal.GetUIMan().OpenDialog<DlgAdventureMain>();
			if (dlgAdventureMain != null)
			{
				dlgAdventureMain.OpenSubPanel(DlgAdventureMain.TabType.ACHIEVEMENT);
				DlgAdventureAchieve dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureAchieve>();
				if (dialog != null)
				{
					dialog.FocusOnTask(taskID);
				}
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_deleteList = null;
	}
}
