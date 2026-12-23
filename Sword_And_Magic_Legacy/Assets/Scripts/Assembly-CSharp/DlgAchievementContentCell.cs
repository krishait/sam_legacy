using System;
using UnityEngine;

public class DlgAchievementContentCell : DlgScrollCell
{
	public UILabel _achievementName;

	public UILabel _achievementDes;

	public UILabel _progressLabel;

	public DlgAwardCell award1;

	public DlgAwardCell award2;

	public DlgButton _getAwardBtn;

	public DlgButton _moreInfoBtn;

	public GameObject _finishedBtn;

	public GameObject _getAwardBg;

	public GameObject _normalFrame;

	public GameObject _getAwardFrame;

	public GameObject _finishedFrame;

	private DlgAdventureAchieve.AchievementDetailParam _data;

	private Action<uint> _getAwardBtnCallBack;

	public void Init(int index, DlgAdventureAchieve.AchievementDetailParam data, Action<uint> getAwardBtnCallBack)
	{
		base.Index = index;
		_data = data;
		_getAwardBtnCallBack = getAwardBtnCallBack;
		RefreshData();
	}

	private void RefreshData()
	{
		if (_data == null)
		{
			return;
		}
		ResetUI();
		_achievementName.text = _data._name;
		_achievementDes.text = _data._des;
		if (_data._maxScore != 0)
		{
			_progressLabel.text = UIUtility.GetProgressText(_data._curScore, _data._maxScore);
		}
		award1.InitAward(_data._awardType1, _data._awardCount1, (uint)_data._awardID1);
		award2.InitAward(_data._awardType2, _data._awardCount2, (uint)_data._awardID2);
		switch (_data._needGetAward)
		{
		case DlgAdventureAchieve.AchievementCellState.NORMAL:
			_normalFrame.SetActive(true);
			_getAwardFrame.SetActive(false);
			_finishedFrame.SetActive(false);
			_getAwardBg.SetActive(false);
			_getAwardBtn.Hide();
			if (UETaskUtil.IsTaskHaveHelpOperation(_data._achievementID))
			{
				_moreInfoBtn.Show();
				_moreInfoBtn.SetOnClickCallback(NeedMoreInfo);
			}
			else
			{
				_moreInfoBtn.Hide();
			}
			_finishedBtn.SetActive(false);
			break;
		case DlgAdventureAchieve.AchievementCellState.GET_AWARD:
			_normalFrame.SetActive(false);
			_getAwardFrame.SetActive(true);
			_finishedFrame.SetActive(false);
			_getAwardBg.SetActive(true);
			_getAwardBtn.Show();
			_moreInfoBtn.Hide();
			_finishedBtn.SetActive(false);
			_getAwardBtn.SetOnClickCallback(GetAward);
			break;
		case DlgAdventureAchieve.AchievementCellState.FINISHED:
			_normalFrame.SetActive(false);
			_getAwardFrame.SetActive(false);
			_finishedFrame.SetActive(true);
			_getAwardBg.SetActive(false);
			_getAwardBtn.Hide();
			_moreInfoBtn.Hide();
			_finishedBtn.SetActive(true);
			break;
		}
	}

	private void ResetUI()
	{
		_progressLabel.text = string.Empty;
		award1.Hide();
		award2.Hide();
	}

	private void NeedMoreInfo()
	{
		UETaskUtil.HandleTaskHelpOperation(_data._achievementID);
	}

	private void GetAward()
	{
		if (_getAwardBtnCallBack != null)
		{
			_getAwardBtnCallBack(_data._achievementID);
		}
	}

	public void SetCellFinished()
	{
		_getAwardBtn.Hide();
		_moreInfoBtn.Hide();
		_finishedBtn.SetActive(true);
		_normalFrame.SetActive(false);
		_getAwardFrame.SetActive(false);
		_finishedFrame.SetActive(true);
		_getAwardBg.SetActive(false);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_getAwardBtnCallBack = null;
	}
}
