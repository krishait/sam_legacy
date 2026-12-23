using System;
using UnityEngine;

public class DlgTaskCompleteCell : DlgGridCell
{
	public UISprite _typeIcon;

	public UILabel _typeDes;

	public UILabel _taskName;

	public DlgButton _button;

	public UILabel _achievementPoint;

	public GameObject _dailyAniRoot;

	public GameObject _achievementAniRoot;

	public GameObject _dailyEffectRoot;

	public GameObject _achievementEffectRoot;

	public string _dailyEffectPath;

	public string _achievementEffectPath;

	private uint _taskID;

	private UETaskDef.UETask _taskTempl;

	private UECounter _cnt;

	private Action<uint, bool> _onClickCallBack;

	private UIEffect _effect;

	private bool _playedOnShowAni;

	public override bool Show()
	{
		if (!_playedOnShowAni)
		{
			UEUITools.PlayTween(base.gameObject, 1);
		}
		return base.Show();
	}

	public void Init(uint taskID, Action<uint, bool> onClickCallBack)
	{
		_cnt = new UECounter();
		_cnt.period = 10000u;
		_cnt.Reset();
		_onClickCallBack = onClickCallBack;
		ResetUI();
		_taskID = taskID;
		if (_button != null)
		{
			_button.SetOnClickCallback(OnClickCallBack);
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		_taskTempl = taskMan.GetTaskTempByID(_taskID);
		if (_taskTempl == null)
		{
			return;
		}
		if (_taskName != null)
		{
			_taskName.text = taskMan.GetTaskNameStringByID(_taskTempl.taskName, _taskTempl.taskId);
		}
		if (_taskTempl.IsAchievement())
		{
			if (_typeIcon != null)
			{
				_typeIcon.alpha = 1f;
				_typeIcon.spriteName = "AdventureAchieve_Overview_ico";
			}
			if (_typeDes != null)
			{
				_typeDes.text = UEGlobal.GetString("TASK_COMPLETE_ACHIEVEMENT");
			}
			if (_achievementPoint != null)
			{
				_achievementPoint.gameObject.SetActive(true);
				_achievementPoint.text = _taskTempl.GetAchievementAwardPoint().ToString();
			}
			if (_achievementAniRoot != null)
			{
				_achievementAniRoot.SetActive(true);
			}
			if (_achievementEffectRoot != null && !string.IsNullOrEmpty(_achievementEffectPath))
			{
				UEGlobal.AddUIEffect(_achievementEffectPath, _achievementEffectRoot.transform, EffectLoadedCallBack);
			}
		}
		else
		{
			if (!_taskTempl.IsDaily())
			{
				return;
			}
			if (_typeIcon != null)
			{
				_typeIcon.alpha = 1f;
				_typeIcon.spriteName = string.Empty;
			}
			if (_typeDes != null)
			{
				UETaskUIMan taskUIMan = UEGlobal.GetTaskUIMan();
				if (taskUIMan != null)
				{
					if (taskUIMan.GetTypeByTaskId(taskID) == UETaskUIMan.TASK_DATELY_TYPE.Daily)
					{
						_typeDes.text = UEGlobal.GetString("TASK_COMPLETE_DAILY");
					}
					else if (taskUIMan.GetTypeByTaskId(taskID) == UETaskUIMan.TASK_DATELY_TYPE.Weekly)
					{
						_typeDes.text = UEGlobal.GetString("TASK_COMPLETE_WEEKLY");
					}
				}
			}
			if (_dailyAniRoot != null)
			{
				_dailyAniRoot.SetActive(true);
			}
			if (_dailyEffectRoot != null && !string.IsNullOrEmpty(_dailyEffectPath))
			{
				UEGlobal.AddUIEffect(_dailyEffectPath, _dailyEffectRoot.transform, EffectLoadedCallBack);
			}
		}
	}

	public bool CanBeDeleted()
	{
		if (_taskTempl != null)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				if (_taskTempl.IsAchievement())
				{
					return !hostTaskMan.CanGetTaskAward(_taskTempl.taskId);
				}
				if (_taskTempl.IsDaily())
				{
					return hostTaskMan.IsTaskComplete(_taskTempl.taskId);
				}
			}
		}
		return true;
	}

	private void EffectLoadedCallBack(UIEffect effect)
	{
		if (_effect != null)
		{
			_effect.Destory();
			_effect = null;
		}
		_effect = effect;
	}

	private void OnClickCallBack()
	{
		if (_onClickCallBack != null)
		{
			_onClickCallBack(_taskID, true);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (_cnt != null && !_cnt.IsFull())
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (_cnt.IncCounter(cnt))
			{
				UEUITools.PlayTween(this, 2, true, "OnRemoveCallBack");
			}
		}
	}

	public uint GetTaskID()
	{
		return _taskID;
	}

	private void ResetUI()
	{
		if (_typeIcon != null)
		{
			_typeIcon.alpha = 0f;
		}
		if (_typeDes != null)
		{
			_typeDes.text = string.Empty;
		}
		if (_taskName != null)
		{
			_taskName.text = string.Empty;
		}
		if (_achievementPoint != null)
		{
			_achievementPoint.gameObject.SetActive(false);
		}
		if (_dailyAniRoot != null)
		{
			_dailyAniRoot.SetActive(false);
		}
		if (_achievementAniRoot != null)
		{
			_achievementAniRoot.SetActive(false);
		}
	}

	public void OnRemoveCallBack()
	{
		if (_onClickCallBack != null)
		{
			_onClickCallBack(_taskID, false);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (_effect != null)
		{
			_effect.Destory();
			_effect = null;
		}
		_onClickCallBack = null;
	}
}
