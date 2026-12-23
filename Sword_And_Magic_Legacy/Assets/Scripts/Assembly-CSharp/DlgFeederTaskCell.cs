using System;
using UnityEngine;

public class DlgFeederTaskCell : DlgScrollCell
{
	public UILabel _name;

	public UILabel _des;

	public DlgAwardCell _award1;

	public DlgAwardCell _award2;

	public DlgButton _moreInfoBtn;

	public DlgButton _getAwardBtn;

	public GameObject _frameWhite;

	public GameObject _frameGold;

	public GameObject _bgGold;

	public UILabel _scoreState;

	public GameObject MainTaskObj;

	public GameObject OtherTaskObj;

	private Action<DlgFeederTask.FeederTaskParam> _clickBtnCallBack;

	private DlgFeederTask.FeederTaskParam _data;

	public void Init(int index, DlgFeederTask.FeederTaskParam data, Action<DlgFeederTask.FeederTaskParam> callBack)
	{
		base.Index = index;
		_data = data;
		_clickBtnCallBack = callBack;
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
		switch (_data.state)
		{
		case 0:
			_frameWhite.SetActive(true);
			_frameGold.SetActive(false);
			_bgGold.SetActive(false);
			if (UETaskUtil.IsTaskHaveHelpOperation(_data.taskID))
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
			break;
		}
		if (MainTaskObj != null)
		{
			MainTaskObj.SetActive(_data.IsMainTask());
		}
		if (OtherTaskObj != null)
		{
			OtherTaskObj.SetActive(!_data.IsMainTask());
		}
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
	}

	private void ClickAwardItemCallBack1()
	{
		if (_data != null)
		{
			UIUtility.ShowIvtrItemHover((uint)_data.awardID1);
		}
	}

	private void ClickAwardItemCallBack2()
	{
		if (_data != null)
		{
			UIUtility.ShowIvtrItemHover((uint)_data.awardID2);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_clickBtnCallBack = null;
	}
}
