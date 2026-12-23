using System;
using UnityEngine;

public class DlgAdventureCell : DlgFoldingScrollCell
{
	public const uint FRESH_DELTA_TIME = 2000u;

	public UILabel _titlelabelGray;

	public UILabel _titlelabelWhite;

	public UILabel _titlelabelGold;

	public UILabel[] _awardDes;

	public UILabel _awardFp;

	public UITexture _bgSprite;

	public DlgGridView _starView;

	public DlgButton _getAwardBtn;

	public DlgScrollView _subTargetScrollView;

	public GameObject _upgradeNoticeObj;

	public GameObject _unfinishedObj;

	public GameObject _finishedObj;

	public GameObject _grayFrame;

	public GameObject _whiteFrame;

	public GameObject _goldFrame;

	public GameObject _finishedLabel;

	public GameObject _starEffectNode;

	public string _whiteCellFinishEffectPath;

	public string _goldCellFinishEffectPath;

	public string _normalStar;

	public string _goldStar;

	public string _grayStar;

	public Color _unfinishedPrizeClr;

	public Color _finishedPrizeClr;

	private UIDataAdventure _data;

	private Action<uint> _upgradeCallBack;

	private DlgAdventureLevel.AdventureStarRank _starRank;

	private bool _alreadyHaveAward;

	private UECounter mCntFreshInfo;

	public void Init(int index, UIDataAdventure data, Action<uint> upgradeCallBack, DlgAdventureLevel.AdventureStarRank starRank)
	{
		_data = data;
		_starRank = starRank;
		_upgradeCallBack = upgradeCallBack;
		base.Index = index;
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 2000u;
		mCntFreshInfo.Reset();
		RefreshData();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		RefreshData();
	}

	public override void OnExtend(bool isExtend)
	{
		base.OnExtend(isExtend);
		if (isExtend)
		{
			RefreshTargetView();
		}
	}

	private void RefreshTargetView()
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan != null)
		{
			uint taskTID = 0u;
			switch (_starRank)
			{
			case DlgAdventureLevel.AdventureStarRank.Normal:
				taskTID = (uint)_data.simple_id;
				break;
			case DlgAdventureLevel.AdventureStarRank.Gold:
				taskTID = (uint)_data.hard_id;
				break;
			}
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskTID);
			if (taskTempByID != null && _subTargetScrollView != null)
			{
				_subTargetScrollView.Init(taskTempByID.taskTargets.Count, OnCreateSubTarget);
				_subTargetScrollView.UpdateView();
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (!base.IsFolding && mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				RefreshTargetView();
				mCntFreshInfo.Reset();
			}
		}
	}

	public void RefreshData()
	{
		if (_data == null)
		{
			return;
		}
		ResetContent();
		if (_getAwardBtn != null)
		{
			_getAwardBtn.SetOnClickCallback(GetAward);
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (taskMan == null || hostTaskMan == null)
		{
			return;
		}
		_bgSprite.mainTexture = UIUtility.LoadDungeonSprite(_data.bg_name);
		_bgSprite.alpha = 1f;
		uint num = 0u;
		switch (_starRank)
		{
		case DlgAdventureLevel.AdventureStarRank.Normal:
			num = (uint)_data.simple_id;
			if (!string.IsNullOrEmpty(_data.simple_award_des1) && _awardDes != null && _awardDes.Length > 0)
			{
				_awardDes[0].text = _data.simple_award_des1;
			}
			if (!string.IsNullOrEmpty(_data.simple_award_des2) && _awardDes != null && _awardDes.Length > 1)
			{
				_awardDes[1].text = _data.simple_award_des2;
			}
			if (!string.IsNullOrEmpty(_data.simple_award_des3) && _awardDes != null && _awardDes.Length > 2)
			{
				_awardDes[2].text = _data.simple_award_des3;
			}
			if (_awardFp != null)
			{
				_awardFp.text = _data.simple_award_fp.ToString();
			}
			break;
		case DlgAdventureLevel.AdventureStarRank.Gold:
			num = (uint)_data.hard_id;
			if (!string.IsNullOrEmpty(_data.hard_award_des1) && _awardDes != null && _awardDes.Length > 0)
			{
				_awardDes[0].text = _data.hard_award_des1;
			}
			if (!string.IsNullOrEmpty(_data.hard_award_des2) && _awardDes != null && _awardDes.Length > 1)
			{
				_awardDes[1].text = _data.hard_award_des2;
			}
			if (!string.IsNullOrEmpty(_data.hard_award_des3) && _awardDes != null && _awardDes.Length > 2)
			{
				_awardDes[2].text = _data.hard_award_des3;
			}
			if (_awardFp != null)
			{
				_awardFp.text = _data.hard_award_fp.ToString();
			}
			break;
		}
		_alreadyHaveAward = hostTaskMan.IsTaskComplete(num);
		if (_alreadyHaveAward)
		{
			if (_finishedObj != null)
			{
				_finishedObj.SetActive(true);
			}
			if (_starRank == DlgAdventureLevel.AdventureStarRank.Normal)
			{
				if (_whiteFrame != null)
				{
					_whiteFrame.SetActive(true);
				}
			}
			else if (_starRank == DlgAdventureLevel.AdventureStarRank.Gold && _goldFrame != null)
			{
				_goldFrame.SetActive(true);
			}
			if (_awardDes != null)
			{
				for (int i = 0; i < _awardDes.Length; i++)
				{
					_awardDes[i].color = _finishedPrizeClr;
				}
			}
			if (_bgSprite != null)
			{
				_bgSprite.SetGray(false);
			}
			if (_finishedLabel != null)
			{
				_finishedLabel.SetActive(true);
			}
		}
		else
		{
			if (_unfinishedObj != null)
			{
				_unfinishedObj.SetActive(true);
			}
			if (_awardDes != null)
			{
				for (int j = 0; j < _awardDes.Length; j++)
				{
					_awardDes[j].color = _unfinishedPrizeClr;
				}
			}
			if (_bgSprite != null)
			{
				_bgSprite.SetGray(true);
			}
			if (_grayFrame != null)
			{
				_grayFrame.SetActive(true);
			}
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(num);
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(num);
		if (taskTempByID != null)
		{
			if (_titlelabelGray != null)
			{
				_titlelabelGray.text = _data.name;
			}
			if (_titlelabelWhite != null)
			{
				_titlelabelWhite.text = _data.name;
			}
			if (_titlelabelGold != null)
			{
				_titlelabelGold.text = _data.name;
			}
			if (_subTargetScrollView != null && base.IsFolding)
			{
				_subTargetScrollView.Init(taskTempByID.taskTargets.Count, OnCreateSubTarget);
				_subTargetScrollView.UpdateView();
			}
		}
		if (hostTaskMan.CanGetTaskAward(num))
		{
			if (_getAwardBtn != null)
			{
				_getAwardBtn.Show();
			}
		}
		else if (!_alreadyHaveAward && _upgradeNoticeObj != null)
		{
			_upgradeNoticeObj.SetActive(true);
		}
		if (_starView != null)
		{
			_starView.Init(base.Index + 1, OnCreateStar);
			_starView.UpdateView();
		}
	}

	public void PlayFinishTween(uint taskID)
	{
		if (_data != null)
		{
			if (_data.simple_id == (int)taskID)
			{
				UEGlobal.AddUIEffect(_whiteCellFinishEffectPath, _starEffectNode.transform);
			}
			else
			{
				UEGlobal.AddUIEffect(_goldCellFinishEffectPath, _starEffectNode.transform);
			}
		}
	}

	private void GetAward()
	{
		if (_upgradeCallBack != null)
		{
			_upgradeCallBack((uint)((_starRank != DlgAdventureLevel.AdventureStarRank.Normal) ? _data.hard_id : _data.simple_id));
		}
	}

	private void OnCreateSubTarget(DlgGridCell cell, int index)
	{
		if (_data == null)
		{
			return;
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID((uint)((_starRank != DlgAdventureLevel.AdventureStarRank.Normal) ? _data.hard_id : _data.simple_id));
		if (taskTempByID != null && index < taskTempByID.taskTargets.Count)
		{
			DlgAdventureTargetCell component = cell.GetComponent<DlgAdventureTargetCell>();
			if (component != null)
			{
				component.Init(index, taskTempByID.taskId);
			}
		}
	}

	private void OnCreateStar(DlgGridCell cell, int index)
	{
		if (!(cell != null))
		{
			return;
		}
		UISprite componentInChildren = cell.GetComponentInChildren<UISprite>();
		if (componentInChildren != null)
		{
			if (!_alreadyHaveAward)
			{
				UEUITools.SetSpriteName(componentInChildren, _grayStar);
			}
			else if (_starRank == DlgAdventureLevel.AdventureStarRank.Normal)
			{
				UEUITools.SetSpriteName(componentInChildren, _normalStar);
			}
			else if (_starRank == DlgAdventureLevel.AdventureStarRank.Gold)
			{
				UEUITools.SetSpriteName(componentInChildren, _goldStar);
			}
		}
	}

	private void ResetContent()
	{
		if (_upgradeNoticeObj != null)
		{
			_upgradeNoticeObj.SetActive(false);
		}
		if (_titlelabelGray != null)
		{
			_titlelabelGray.text = string.Empty;
		}
		if (_titlelabelWhite != null)
		{
			_titlelabelWhite.text = string.Empty;
		}
		if (_titlelabelGold != null)
		{
			_titlelabelGold.text = string.Empty;
		}
		if (_awardDes != null && _awardDes.Length > 0)
		{
			for (int i = 0; i < _awardDes.Length; i++)
			{
				_awardDes[i].text = string.Empty;
			}
		}
		if (_bgSprite != null)
		{
			_bgSprite.alpha = 0f;
		}
		if (_grayFrame != null)
		{
			_grayFrame.SetActive(false);
		}
		if (_whiteFrame != null)
		{
			_whiteFrame.SetActive(false);
		}
		if (_goldFrame != null)
		{
			_goldFrame.SetActive(false);
		}
		if (_finishedObj != null)
		{
			_finishedObj.SetActive(false);
		}
		if (_unfinishedObj != null)
		{
			_unfinishedObj.SetActive(false);
		}
		if (_finishedLabel != null)
		{
			_finishedLabel.SetActive(false);
		}
		if (_getAwardBtn != null)
		{
			_getAwardBtn.Hide();
		}
		_alreadyHaveAward = false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_upgradeCallBack = null;
	}
}
