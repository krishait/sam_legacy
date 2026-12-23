using System;
using UEEngine;
using UnityEngine;

public class DlgDailyTaskCell : DlgScrollCell
{
	public GameObject WipeoutNode;

	public UISprite WipeoutItemIcon;

	public UILabel WipeoutItemLabel;

	public DlgButton WipeoutBtn;

	public DlgButton WipeOutGoBtn;

	public UILabel _name;

	public UILabel _des;

	public DlgAwardCell _award1;

	public DlgAwardCell _award2;

	public DlgAwardCell _award3;

	public DlgButton _moreInfoBtn;

	public DlgButton _getAwardBtn;

	public GameObject _frameWhite;

	public GameObject _frameGold;

	public GameObject _bgGold;

	public UILabel _scoreState;

	private Action<UETaskUIMan.DailyTaskParam> _clickBtnCallBack;

	private UETaskUIMan.DailyTaskParam _data;

	public void Init(int index, UETaskUIMan.DailyTaskParam data, Action<UETaskUIMan.DailyTaskParam> callBack)
	{
		base.Index = index;
		_data = data;
		_clickBtnCallBack = callBack;
		if (WipeoutBtn != null)
		{
			WipeoutBtn.SetOnClickCallback(WipeoutBtnOnClick);
		}
		if (WipeOutGoBtn != null)
		{
			WipeOutGoBtn.SetOnClickCallback(ClickBtnCallBack);
		}
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (_data == null)
		{
			return;
		}
		ResetUI();
		_name.text = _data.name;
		if (!string.IsNullOrEmpty(_data.des))
		{
			_des.text = _data.des;
		}
		if (_data.maxScore != 0)
		{
			_scoreState.text = _data.curScore + "/" + _data.maxScore;
		}
		if (_award1 != null)
		{
			_award1.InitAward(_data.awardType1, _data.awardCount1, (uint)_data.awardID1);
		}
		if (_award2 != null)
		{
			_award2.InitAward(_data.awardType2, _data.awardCount2, (uint)_data.awardID2);
		}
		if (_award3 != null)
		{
			_award3.InitAward(_data.awardType3, _data.awardCount3, (uint)_data.awardID3);
		}
		switch (_data.state)
		{
		case 0:
			_frameWhite.SetActive(true);
			_frameGold.SetActive(false);
			_bgGold.SetActive(false);
			if (CheckWipeoutOpen())
			{
				if (WipeoutNode != null)
				{
					WipeoutNode.SetActive(true);
				}
				if (_data.data.help_type != 2)
				{
					WipeOutGoBtn.Show();
				}
			}
			else if (_data.data.help_type != 2)
			{
				_moreInfoBtn.Show();
				_moreInfoBtn.SetOnClickCallback(ClickBtnCallBack);
			}
			break;
		case 1:
			_frameWhite.SetActive(false);
			_frameGold.SetActive(true);
			_bgGold.SetActive(true);
			_getAwardBtn.Show();
			_getAwardBtn.SetOnClickCallback(ClickBtnCallBack);
			if (WipeoutNode != null)
			{
				WipeoutNode.SetActive(false);
			}
			break;
		case 2:
			UELogMan.LogError("finished daily task should not be displayed!");
			break;
		}
	}

	private bool CheckWipeoutOpen()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (hostTaskMan != null && homelandMan != null)
		{
			if (!homelandMan.IsHostHaveLandMark())
			{
				return false;
			}
			if (!homelandMan.GetHostHomeInfo().ishavemaid)
			{
				return false;
			}
			if (_data.data.task_type != 1)
			{
				return false;
			}
			WIPEOUT_WEEK_TASK_CONFIG.TASK_INFO taskInfo = default(WIPEOUT_WEEK_TASK_CONFIG.TASK_INFO);
			if (!hostTaskMan.GetWeekTaskWipeOutInfo((uint)_data.data.taskID, ref taskInfo))
			{
				return false;
			}
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(taskInfo.item_tid);
			if (ivrtInfo != null)
			{
				if (WipeoutItemIcon != null)
				{
					UEUITools.SetSpriteName(WipeoutItemIcon, ivrtInfo.GetIconName());
				}
				if (WipeoutItemLabel != null)
				{
					WipeoutItemLabel.text = taskInfo.item_num.ToString();
				}
			}
		}
		return true;
	}

	private bool CheckCanWipeout(bool showNotify = false)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (hostTaskMan != null && homelandMan != null)
		{
			HOME_LIVABLE_LEVEL_CONFIG.livable_info livableInfo = default(HOME_LIVABLE_LEVEL_CONFIG.livable_info);
			int livabilityLv = homelandMan.GetLivabilityLv(ref livableInfo);
			if (livabilityLv == -1)
			{
				return false;
			}
			if (hostTaskMan.WipeoutWeekTaskTime >= livableInfo.wipeout_week_task_max_num)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("WIPEOUT_WEEK_ERRO_TIME"));
				}
				return false;
			}
			WIPEOUT_WEEK_TASK_CONFIG.TASK_INFO taskInfo = default(WIPEOUT_WEEK_TASK_CONFIG.TASK_INFO);
			if (!hostTaskMan.GetWeekTaskWipeOutInfo((uint)_data.data.taskID, ref taskInfo))
			{
				return false;
			}
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			if (hostPackSet != null)
			{
				int itemNum = hostPackSet.GetItemNum(taskInfo.item_tid);
				if (itemNum >= taskInfo.item_num)
				{
					return true;
				}
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("WIPEOUT_WEEK_ERRO_ITEM"));
				}
				return false;
			}
		}
		return false;
	}

	private void ClickBtnCallBack()
	{
		if (_clickBtnCallBack != null)
		{
			_clickBtnCallBack(_data);
		}
	}

	private void ResetUI()
	{
		_moreInfoBtn.Hide();
		_getAwardBtn.Hide();
		_name.text = string.Empty;
		_award1.Hide();
		_award2.Hide();
		_des.text = string.Empty;
		_scoreState.text = string.Empty;
		if (WipeoutNode != null)
		{
			WipeoutNode.SetActive(false);
		}
		if (WipeOutGoBtn != null)
		{
			WipeOutGoBtn.Hide();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_clickBtnCallBack = null;
	}

	private void WipeoutBtnOnClick()
	{
		if (CheckCanWipeout(true))
		{
			UEC2SCmd.WipeoutWeekTask(_data.data.taskID);
		}
	}
}
