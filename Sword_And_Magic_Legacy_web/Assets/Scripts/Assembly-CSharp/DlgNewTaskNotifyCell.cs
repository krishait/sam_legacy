using System;

public class DlgNewTaskNotifyCell : DlgGridCell
{
	public UILabel _content;

	public DlgButton _yesBtn;

	public DlgButton _noBtn;

	private Action<uint, bool> _btnCallBack;

	private uint _taskId;

	public void Init(uint taskId, Action<uint, bool> callBack)
	{
		ResetUI();
		_taskId = taskId;
		_btnCallBack = callBack;
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan != null)
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskId);
			if (taskTempByID != null && _content != null)
			{
				_content.text = string.Format(UEGlobal.GetString("TASK_NEW_RECEIVE_NOTIFY"), taskMan.GetTaskNameStringByID(taskTempByID.taskName, taskId));
			}
		}
		if (_yesBtn != null)
		{
			_yesBtn.SetOnClickCallback(ClickYesBtnCallBack);
		}
		if (_noBtn != null)
		{
			_noBtn.SetOnClickCallback(ClickNoBtnCallBack);
		}
	}

	private void ClickYesBtnCallBack()
	{
		if (_btnCallBack != null)
		{
			_btnCallBack(_taskId, true);
		}
	}

	private void ClickNoBtnCallBack()
	{
		if (_btnCallBack != null)
		{
			_btnCallBack(_taskId, false);
		}
	}

	private void ResetUI()
	{
		if (_content != null)
		{
			_content.text = string.Empty;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_btnCallBack = null;
	}
}
