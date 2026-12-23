using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgMainTaskCell : DlgGridCell
{
	public UILabel _taskTitle;

	public UILabel _timeLimitLabel;

	public UILabel _taskDes;

	public DlgButton _detailInfoBtn;

	public UISlider _taskProgressSlider;

	public GameObject _subTarget1;

	public GameObject _subTarget2;

	public GameObject _titleLoad;

	public GameObject _progressLoad;

	public GameObject _taskIconLoad;

	public GameObject _progress;

	public GameObject _subLoad;

	public Transform _clickEffectParent;

	public UILabel _subTargetDes1;

	public UILabel _subTargetDes2;

	public UISprite _subTargetFinishIcon1;

	public UISprite _subTargetFinishIcon2;

	public GameObject _getAwardLabel;

	public uint _taskID;

	public int _receiveAniTweenID = 10;

	public int _finishedAniTweenID = 11;

	public int _RecoverPositionID = 13;

	public string _receiveTitleEffect;

	public string _finishTagEffect;

	public string _finishTitleEffect;

	public string _subFinishEffect;

	public string _taskProcess;

	public string _taskProcessFrame;

	public string _clickEffectPath;

	public Color _textColorD;

	public Color _textColorC;

	public Color _textColorB;

	public Color _textColorA;

	public Color _textColorS;

	public GameObject NewTipObj;

	public GameObject TaskTitleObj;

	private DlgMainTask.TaskAniParam _aniParam;

	private UIEffect _clickEffect;

	private bool _isShowClickEffect;

	private bool _isPrePareingEffect;

	private UECounter _timeLimitCnt = new UECounter();

	private int mLastToStringTaskLimitTime = -1;

	public bool isPlayingAni { get; private set; }

	protected override void Tick()
	{
		base.Tick();
		if (!(_timeLimitLabel != null))
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(_taskID);
		if (activeTaskByID != null)
		{
			if (activeTaskByID.endTime > 0)
			{
				if (!activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_GIVEUP) && !activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_FINISHED) && !activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_SUCCESS) && _timeLimitCnt.IncCounter((uint)(Time.deltaTime * 1000f)))
				{
					int num = activeTaskByID.endTime - UEGlobal.GetGame().GetServGMTTime();
					if (num < 0)
					{
						num = 0;
					}
					if (mLastToStringTaskLimitTime != num)
					{
						mLastToStringTaskLimitTime = num;
						_timeLimitLabel.text = string.Format(UEGlobal.GetString("TASK_LIMIT_TIME"), UIUtility.TimeToString(num));
					}
					_timeLimitCnt.Reset();
				}
			}
			else
			{
				_timeLimitLabel.text = string.Empty;
			}
		}
		else
		{
			_timeLimitLabel.text = string.Empty;
		}
	}

	public void PlayAni(DlgMainTask.TaskAniParam aniParam)
	{
		ShowClickEffect(false);
		UIManager uIMan = UEGlobal.GetUIMan();
		isPlayingAni = true;
		_aniParam = aniParam;
		switch (_aniParam.aniType)
		{
		case DlgMainTask.TaskAniType.TASK_RECEIVE:
		{
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan == null)
			{
				break;
			}
			bool flag = false;
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(aniParam.taskTID);
			UETaskDef.UETask taskTempByID2 = taskMan.GetTaskTempByID(_taskID);
			if (taskTempByID != null && taskTempByID2 != null && taskMan.GetTaskNameStringByID(taskTempByID.taskName, taskTempByID.taskId).Equals(taskMan.GetTaskNameStringByID(taskTempByID2.taskName, taskTempByID2.taskId)))
			{
				flag = true;
			}
			RefreshData(_aniParam.taskTID);
			if (flag)
			{
				OnReceiveAniFinished();
				break;
			}
			UEUITools.PlayTween(this, _receiveAniTweenID, true, "OnReceiveAniFinished");
			if (uIMan != null)
			{
				uIMan.AddEffect(_receiveTitleEffect, _titleLoad.transform);
			}
			break;
		}
		case DlgMainTask.TaskAniType.TASK_FINISHED:
			UEUITools.PlayTween(this, _finishedAniTweenID, true, "OnFinishedAniFinished");
			if (uIMan != null)
			{
				uIMan.AddEffect(_finishTagEffect, _taskIconLoad.transform);
				uIMan.AddEffect(_finishTitleEffect, _titleLoad.transform);
			}
			break;
		}
	}

	public void RefreshData(uint taskTID)
	{
		_taskID = taskTID;
		UpdateData();
	}

	public bool CanShowNewTip()
	{
		bool result = true;
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].daily_limit))
		{
			result = false;
		}
		return result;
	}

	public void UpdateData()
	{
		_timeLimitCnt.period = 500u;
		_timeLimitCnt.Reset();
		_isShowClickEffect = false;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(_taskID);
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		ResetContent();
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(_taskID);
		if (taskTempByID == null)
		{
			return;
		}
		if (_detailInfoBtn != null)
		{
			if (taskTempByID.IsKeyTask() || taskTempByID.IsBranch() || taskTempByID.IsBounty() || taskTempByID.IsActivity() || taskTempByID.IsTreature())
			{
				_detailInfoBtn.Show();
				_detailInfoBtn.SetOnClickCallback(ClickDetailInfoBtnCallBack);
				if (NewTipObj != null && !CanShowNewTip())
				{
					NewTipObj.SetActive(false);
				}
			}
			else
			{
				_detailInfoBtn.Hide();
			}
		}
		if (!taskTempByID.IsBounty())
		{
			_taskTitle.text = taskMan.GetTaskNameStringByID(taskTempByID.taskName, taskTempByID.taskId);
		}
		if (taskTempByID.IsBounty())
		{
			Color color = _textColorD;
			switch ((UETaskDef.TaskQuality)activeTaskByID.quality)
			{
			case UETaskDef.TaskQuality.C:
				color = _textColorC;
				break;
			case UETaskDef.TaskQuality.B:
				color = _textColorB;
				break;
			case UETaskDef.TaskQuality.A:
				color = _textColorA;
				break;
			case UETaskDef.TaskQuality.S:
				color = _textColorS;
				break;
			}
			_taskTitle.color = color;
		}
		if (UEGlobal.GetConfig().DebugSet.showID)
		{
			UILabel taskTitle = _taskTitle;
			taskTitle.text = taskTitle.text + " " + _taskID;
		}
		if (taskTempByID.targetTotalScore <= 1)
		{
			_taskProgressSlider.gameObject.SetActive(false);
		}
		else
		{
			_taskProgressSlider.gameObject.SetActive(true);
			if (activeTaskByID == null)
			{
				_taskProgressSlider.value = 1f;
			}
			else
			{
				_taskProgressSlider.value = (float)activeTaskByID.GetCurrentScore() / (float)activeTaskByID.taskTemp.targetTotalScore;
				_progressLoad.transform.localPosition = new Vector3((_taskProgressSlider.value - 0.5f) * (float)_taskProgressSlider.foregroundWidget.width, 1f, 0f);
				UIManager uIMan = UEGlobal.GetUIMan();
				if (uIMan != null && _taskProgressSlider.value > 0f)
				{
					_progressLoad.gameObject.SetActive(true);
					uIMan.AddEffect(_taskProcess, _progressLoad.transform);
					uIMan.AddEffect(_taskProcessFrame, _progress.transform);
					_progress.transform.localScale = new Vector3(175f, 107f, 0f);
				}
			}
		}
		bool flag = hostTaskMan.CanGetTaskAward(_taskID);
		if (flag)
		{
			_getAwardLabel.SetActive(true);
		}
		if (taskTempByID.taskDesc != 0 && !flag)
		{
			_taskDes.gameObject.SetActive(true);
			_taskDes.text = taskMan.GetTaskDesStringByID(taskTempByID.taskDesc, taskTempByID.taskId);
		}
		else
		{
			if (activeTaskByID == null)
			{
				return;
			}
			if (flag)
			{
				if (!taskTempByID.IsBounty() || activeTaskByID.subTargetIDList.Count <= 0)
				{
					return;
				}
				UETaskDef.UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(_taskID, (int)activeTaskByID.subTargetIDList[0]);
				if (taskTargetTemp != null)
				{
					string taskDesStringByID = taskMan.GetTaskDesStringByID(taskTargetTemp.descriptID);
					string[] array = taskDesStringByID.Split('&');
					if (array.Length != 2)
					{
						UELogMan.LogError("fake bounty task des error!");
					}
					_taskTitle.text = array[0];
				}
				return;
			}
			if (_timeLimitLabel != null && activeTaskByID.endTime > 0)
			{
				int num = activeTaskByID.endTime - UEGlobal.GetGame().GetServGMTTime();
				if (num < 0)
				{
					num = 0;
				}
				if (mLastToStringTaskLimitTime != num)
				{
					mLastToStringTaskLimitTime = num;
					_timeLimitLabel.text = string.Format(UEGlobal.GetString("TASK_LIMIT_TIME"), UIUtility.TimeToString(num));
				}
			}
			if (activeTaskByID.subTargetIDList.Count > 0)
			{
				_subTarget1.SetActive(true);
				int num2 = (int)activeTaskByID.subTargetIDList[0];
				if (!taskTempByID.IsBounty() && !taskTempByID.IsTreature() && num2 >= taskTempByID.taskTargets.Count)
				{
					UELogMan.LogError("task temp is not the same with server, id = " + taskTempByID.taskId);
				}
				else
				{
					UETaskDef.UETask.TaskTarget taskTargetTemp2 = taskMan.GetTaskTargetTemp(_taskID, num2);
					if (taskTargetTemp2 != null)
					{
						if (taskTargetTemp2.finishMethod == UETaskDef.EFinishMethod.enumTMStageVar)
						{
							_taskProgressSlider.gameObject.SetActive(true);
							float value = 0f;
							UEWorld curWorld = UEGlobal.GetCurWorld();
							if (curWorld != null && taskTargetTemp2.sceneParam != null)
							{
								int num3 = 0;
								if (curWorld.sceneVarInfo.ContainsKey(taskTargetTemp2.sceneParam.key))
								{
									num3 = curWorld.sceneVarInfo[taskTargetTemp2.sceneParam.key];
								}
								value = (float)num3 / (float)taskTargetTemp2.sceneParam.num;
							}
							_taskProgressSlider.value = value;
						}
						if (UEGlobal.IsFakeBountyTask(_taskID) || taskTempByID.IsBounty())
						{
							string taskDesStringByID2 = taskMan.GetTaskDesStringByID(taskTargetTemp2.descriptID);
							string[] array2 = taskDesStringByID2.Split('&');
							if (array2.Length != 2)
							{
								UELogMan.LogError("fake bounty task des error!");
							}
							else
							{
								_subTargetDes1.text = array2[1];
							}
							if (taskTempByID.IsBounty() || taskTempByID.IsTreature())
							{
								_taskTitle.text = array2[0];
							}
						}
						else
						{
							_subTargetDes1.text = taskMan.GetTaskDesStringByID(taskTargetTemp2.descriptID);
						}
						string des = string.Empty;
						if (activeTaskByID.GetTargetProgressDes(ref des, (int)activeTaskByID.subTargetIDList[0]))
						{
							_subTargetDes1.text += des;
						}
					}
				}
			}
			else
			{
				_subTarget1.SetActive(false);
			}
			if (activeTaskByID.subTargetIDList.Count > 1)
			{
				_subTarget2.SetActive(true);
				int num4 = (int)activeTaskByID.subTargetIDList[1];
				if (num4 >= taskTempByID.taskTargets.Count)
				{
					UELogMan.LogError("task temp is not the same with server, id = " + taskTempByID.taskId);
					return;
				}
				UETaskDef.UETask.TaskTarget taskTargetTemp3 = taskMan.GetTaskTargetTemp(_taskID, num4);
				if (taskTargetTemp3 != null)
				{
					_subTargetDes2.text = taskMan.GetTaskDesStringByID(taskTargetTemp3.descriptID);
					string des2 = string.Empty;
					if (activeTaskByID.GetTargetProgressDes(ref des2, (int)activeTaskByID.subTargetIDList[1]))
					{
						_subTargetDes2.text += des2;
					}
				}
			}
			else
			{
				_subTarget2.SetActive(false);
			}
		}
	}

	private void ResetContent()
	{
		_taskTitle.color = Color.white;
		_subTarget1.SetActive(false);
		_subTarget2.SetActive(false);
		_taskDes.gameObject.SetActive(false);
		_taskTitle.text = string.Empty;
		if (_getAwardLabel != null)
		{
			_getAwardLabel.SetActive(false);
		}
		if (_timeLimitLabel != null)
		{
			_timeLimitLabel.text = string.Empty;
		}
	}

	public override void OnClickCell()
	{
		if (base.ParentView != null)
		{
			base.ParentView.SelectCell(base.Index);
		}
	}

	public void OnReceiveAniFinished()
	{
		if (_aniParam != null && _aniParam.aniType == DlgMainTask.TaskAniType.TASK_RECEIVE)
		{
			isPlayingAni = false;
		}
		ForceRefresh();
	}

	public void OnFinishedAniFinished()
	{
		if (_aniParam != null && _aniParam.aniType == DlgMainTask.TaskAniType.TASK_FINISHED)
		{
			isPlayingAni = false;
		}
		ForceRefresh();
	}

	public void ShowClickEffect(bool trueOrFalse)
	{
		if (trueOrFalse)
		{
			_isShowClickEffect = true;
			if (_clickEffect == null && !_isPrePareingEffect)
			{
				_isPrePareingEffect = true;
				UEGlobal.AddUIEffect(_clickEffectPath, _clickEffectParent, ClickEffectCallback);
			}
		}
		else if (_clickEffect != null)
		{
			_isShowClickEffect = false;
			_clickEffect.Destory();
			_clickEffect = null;
		}
	}

	private void ClickDetailInfoBtnCallBack()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].daily_limit))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TASK_TRACE_LOW_LV"));
			return;
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(_taskID);
		if (taskTempByID == null)
		{
			return;
		}
		if (taskTempByID.IsKeyTask() || taskTempByID.IsBranch())
		{
			DlgTaskMain dlgTaskMain = UEGlobal.GetUIMan().OpenDialog<DlgTaskMain>();
			if (dlgTaskMain != null)
			{
				dlgTaskMain.ClickTab(DlgTaskMain.TaskTab.FeederTask);
			}
			DlgFeederTask dialog = UEGlobal.GetUIMan().GetDialog<DlgFeederTask>();
			if (dialog != null)
			{
				dialog.FocusOnTask(_taskID);
			}
		}
		else if (taskTempByID.IsBounty())
		{
			UEGlobal.GetUIMan().OpenDialog<DlgBountyTask>();
		}
		else if (taskTempByID.IsActivity() || taskTempByID.IsTreature() || UEGlobal.GetActivityMan() != null)
		{
			UEGlobal.GetActivityMan().OpenLinkDialog((int)_taskID);
		}
		if (NewTipObj.activeSelf)
		{
			NewTipObj.SetActive(false);
		}
	}

	private void ClickEffectCallback(UIEffect effect)
	{
		_isPrePareingEffect = false;
		if (!_isShowClickEffect)
		{
			if (effect != null)
			{
				effect.Destory();
			}
		}
		else
		{
			_clickEffect = effect;
		}
	}

	public void ResetAllAnim()
	{
		UEUITools.StopTween(base.gameObject, _receiveAniTweenID);
		UEUITools.StopTween(base.gameObject, _finishedAniTweenID);
		isPlayingAni = false;
		UEUITools.ResetTween(base.gameObject, _RecoverPositionID, true, true);
		ForceRefresh();
	}

	private void ForceRefresh()
	{
		if (TaskTitleObj != null)
		{
			TaskTitleObj.SetActive(false);
			TaskTitleObj.SetActive(true);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ResetAllAnim();
	}
}
