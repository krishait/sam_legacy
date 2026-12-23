using System.Collections.Generic;
using UnityEngine;

public class DlgDatelyTaskBase : DlgPanel
{
	private UECounter mCounterForRedPoint;

	public UILabel _progressLabel;

	public DlgScrollView _dailyTaskScollView;

	public List<UETaskUIMan.DailyTaskParam> _innerData = new List<UETaskUIMan.DailyTaskParam>();

	public List<UETaskUIMan.DailyTaskParam> notFinishedList = new List<UETaskUIMan.DailyTaskParam>();

	public DlgDatelyTaskBase()
	{
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
	}

	public void RefreshData(UETaskUIMan.TASK_DATELY_TYPE type)
	{
		UETaskUIMan taskUIMan = UEGlobal.GetTaskUIMan();
		if (taskUIMan != null)
		{
			taskUIMan.RefreshData(_innerData, notFinishedList, type);
			UIRefresh(type);
		}
	}

	private void UIRefresh(UETaskUIMan.TASK_DATELY_TYPE type)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UETaskUIMan taskUIMan = UEGlobal.GetTaskUIMan();
		if (hostTaskMan != null && taskMan != null && taskUIMan != null)
		{
			string result = string.Empty;
			hostTaskMan.GetDailyTaskCompleteResult(ref result, type);
			_progressLabel.text = "(" + result + ")";
			_dailyTaskScollView.Init(_innerData.Count, OnCreateScrollCell);
			_dailyTaskScollView.UpdateView();
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_innerData != null)
		{
			DlgDailyTaskCell component = item.GetComponent<DlgDailyTaskCell>();
			if (component != null)
			{
				component.Init(index, _innerData[index], ClickCellBtnCallBack);
			}
		}
	}

	private void ClickCellBtnCallBack(UETaskUIMan.DailyTaskParam param)
	{
		switch (param.state)
		{
		case 0:
			switch ((UETaskUIMan.DailyTaskHelpType)param.data.help_type)
			{
			case UETaskUIMan.DailyTaskHelpType.OPEN_UI:
			{
				int result = -1;
				if (int.TryParse(param.data.help_content, out result) && UEGlobal.GetLinkOperateMan() != null)
				{
					UEGlobal.GetLinkOperateMan().LinkOperate(result, string.Empty);
				}
				break;
			}
			case UETaskUIMan.DailyTaskHelpType.NAV:
			{
				string[] array = param.data.help_content.Split(',');
				if (array.Length != 4)
				{
					break;
				}
				float[] array2 = new float[4];
				bool flag = true;
				for (int i = 0; i < array2.Length; i++)
				{
					if (!float.TryParse(array[i], out array2[i]))
					{
						flag = false;
					}
				}
				if (!flag)
				{
					break;
				}
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null)
				{
					UEHostInstr uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_TASK);
					uEHostInstr.SetTaskParam((uint)param.data.taskID);
					if (!hostPlayer.NavToPos(new Vector3(array2[1], array2[2], array2[3]), (int)array2[0], uEHostInstr))
					{
						hostPlayer.FSM.AfterMoveInstr = null;
					}
				}
				break;
			}
			}
			break;
		case 1:
			if (param.data.taskID == 185 || param.data.taskID == 186)
			{
				DlgStrengthPoint dlgStrengthPoint = UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
				if (dlgStrengthPoint != null)
				{
					dlgStrengthPoint.Free = true;
				}
			}
			else
			{
				UEC2SCmd.UEGSC2STaskNotify(1, (uint)param.data.taskID);
			}
			break;
		}
	}

	public void FocusOnTask(uint taskID)
	{
		if (_innerData == null)
		{
			return;
		}
		for (int i = 0; i < _innerData.Count; i++)
		{
			if (_innerData[i].data.taskID == taskID)
			{
				_dailyTaskScollView.SelectCell(i, false);
				break;
			}
		}
	}

	public void CheckRedPoint()
	{
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_innerData = null;
		notFinishedList = null;
	}
}
