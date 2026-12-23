using UnityEngine;

public class DlgAdventureTargetCell : DlgGridCell
{
	public UILabel _targetName;

	public UILabel _targetCount;

	public DlgButton _helpOperateBtn;

	public GameObject _doneObj;

	public GameObject _todoObj;

	private uint _taskID;

	public void Init(int index, uint taskID)
	{
		OnInit();
		base.Index = index;
		_taskID = taskID;
		RefreshTarget();
		if (_helpOperateBtn != null)
		{
			_helpOperateBtn.SetOnClickCallback(ClickOnHelpBtnCallBack);
		}
	}

	public void RefreshTarget()
	{
		ResetContent();
		if (_taskID < 1)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		bool flag = hostTaskMan.IsTaskComplete(_taskID);
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(_taskID);
		if (taskTempByID != null && base.Index < taskTempByID.taskTargets.Count && _targetName != null)
		{
			_targetName.text = taskMan.GetTaskDesStringByID(taskTempByID.taskTargets[base.Index].descriptID);
		}
		if (flag)
		{
			ShowFinishState(true);
			return;
		}
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(_taskID);
		if (activeTaskByID != null)
		{
			if (activeTaskByID.IsSubTargetFinished((uint)base.Index))
			{
				ShowFinishState(true);
				return;
			}
			string des = string.Empty;
			if (activeTaskByID.GetTargetProgressDes(ref des, base.Index))
			{
				_targetCount.text = des;
			}
			ShowFinishState(false);
			if (!UETaskUtil.IsTaskTargetHelpOperation(taskTempByID.taskTargets[base.Index]) && _helpOperateBtn != null)
			{
				_helpOperateBtn.Hide();
			}
		}
		else
		{
			ShowFinishState(false);
			if (_helpOperateBtn != null)
			{
				_helpOperateBtn.Hide();
			}
		}
	}

	private void ShowFinishState(bool isFinished)
	{
		if (_doneObj != null)
		{
			_doneObj.SetActive(isFinished);
		}
		if (_todoObj != null)
		{
			_todoObj.SetActive(!isFinished);
		}
	}

	private void ResetContent()
	{
		if (_targetName != null)
		{
			_targetName.text = string.Empty;
		}
		if (_targetCount != null)
		{
			_targetCount.text = string.Empty;
		}
		if (_helpOperateBtn != null)
		{
			_helpOperateBtn.Show();
		}
	}

	private void ClickOnHelpBtnCallBack()
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan != null)
		{
			UETaskDef.UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(_taskID, base.Index);
			UETaskUtil.HandleTaskTargetHelpOperation(taskTargetTemp);
			DlgAdventureLevel dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureLevel>();
			DlgAdventureLevel.AdventureStarRank adventureStarRank = ((dialog != null) ? dialog.GetCurRank() : DlgAdventureLevel.AdventureStarRank.Normal);
		}
	}
}
