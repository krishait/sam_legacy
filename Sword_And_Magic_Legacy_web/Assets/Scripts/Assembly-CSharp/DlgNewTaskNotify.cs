using System.Collections.Generic;

public class DlgNewTaskNotify : DlgPanel
{
	public DlgScrollView _scrollView;

	private List<uint> newTaskList = new List<uint>();

	public void AddNewTask(uint taskId)
	{
		if (!newTaskList.Contains(taskId))
		{
			newTaskList.Add(taskId);
			RefreshUI();
		}
	}

	public void RemoveNewTask(uint taskId)
	{
		if (newTaskList.Contains(taskId))
		{
			newTaskList.Remove(taskId);
			RefreshUI();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (newTaskList.Count == 0)
		{
			Close();
		}
	}

	private void RefreshUI()
	{
		if (_scrollView != null)
		{
			_scrollView.Init(newTaskList.Count, CreateTaskCallBack);
			_scrollView.UpdateView();
		}
	}

	private void CreateTaskCallBack(DlgGridCell cell, int index)
	{
		if (!(cell == null))
		{
			DlgNewTaskNotifyCell dlgNewTaskNotifyCell = cell as DlgNewTaskNotifyCell;
			if (!(dlgNewTaskNotifyCell == null))
			{
				dlgNewTaskNotifyCell.Init(newTaskList[index], ClickCallBack);
			}
		}
	}

	private void ClickCallBack(uint taskId, bool clickYes)
	{
		if (!newTaskList.Contains(taskId))
		{
			return;
		}
		if (clickYes)
		{
			UEC2SCmd.UEGSC2STaskNotify(4, taskId);
			UEWorld curWorld = UEGlobal.GetCurWorld();
			if (curWorld != null)
			{
				curWorld.ResetRegionSlowCheck(false);
			}
		}
		newTaskList.Remove(taskId);
		RefreshUI();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		newTaskList = null;
	}
}
