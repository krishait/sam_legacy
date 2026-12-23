using System;
using UnityEngine;

public class DlgFightPointContentCell : DlgScrollCell
{
	public UILabel _taskName;

	public UILabel _taskDes;

	public UILabel _progressLabel;

	public DlgButton _moreInfoBtn;

	public GameObject _finishedBtn;

	public GameObject _normalFrame;

	public GameObject _finishedFrame;

	private DlgFightPoint.FightPointDetailParam _data;

	private UIDataFightPointConf _conf;

	private Action<uint> _getAwardBtnCallBack;

	public void Init(int index, DlgFightPoint.FightPointDetailParam data, Action<uint> getAwardBtnCallBack)
	{
		if (data != null && data.fightPointConf != null)
		{
			base.Index = index;
			_data = data;
			_conf = _data.fightPointConf;
			_getAwardBtnCallBack = getAwardBtnCallBack;
			if (_moreInfoBtn != null)
			{
				_moreInfoBtn.SetOnClickCallback(NeedMoreInfo);
			}
			RefreshData();
		}
	}

	private void RefreshData()
	{
		ResetUI();
		if (_data == null || _conf == null)
		{
			return;
		}
		if (_taskName != null)
		{
			_taskName.text = _conf.title;
		}
		if (_taskDes != null)
		{
			_taskDes.text = _conf.desc;
		}
		switch (_data.taskState)
		{
		case DlgFightPoint.FightPointTaskState.NORMAL:
		{
			if (_normalFrame != null)
			{
				_normalFrame.SetActive(true);
			}
			UELinkOperateConfig config2 = UEGlobal.GetXmlConfigMan().GetConfig<UELinkOperateConfig>(UEXmlConfigMan.ConfigType.LinkOperate);
			if (config2 != null && config2.GetLinkInfoById(_conf.link_Num) != null)
			{
				_moreInfoBtn.Show();
			}
			if (_finishedFrame != null)
			{
				_finishedFrame.SetActive(false);
			}
			if ((bool)_finishedBtn)
			{
				_finishedBtn.SetActive(false);
			}
			if (_data._maxScore != 0)
			{
				_progressLabel.text = UIUtility.GetProgressText(_data._curScore, _data._maxScore);
			}
			break;
		}
		case DlgFightPoint.FightPointTaskState.FINISHED:
			if (_normalFrame != null)
			{
				_normalFrame.SetActive(false);
			}
			if (_moreInfoBtn != null)
			{
				_moreInfoBtn.Hide();
			}
			if (_finishedFrame != null)
			{
				_finishedFrame.SetActive(true);
			}
			if ((bool)_finishedBtn)
			{
				_finishedBtn.SetActive(true);
			}
			if (_data._maxScore != 0)
			{
				_progressLabel.text = UIUtility.GetProgressText(_data._maxScore, _data._maxScore);
			}
			break;
		case DlgFightPoint.FightPointTaskState.NOTASK:
		{
			if (_normalFrame != null)
			{
				_normalFrame.SetActive(true);
			}
			UELinkOperateConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UELinkOperateConfig>(UEXmlConfigMan.ConfigType.LinkOperate);
			if (config != null && config.GetLinkInfoById(_conf.link_Num) != null)
			{
				_moreInfoBtn.Show();
			}
			if (_finishedFrame != null)
			{
				_finishedFrame.SetActive(false);
			}
			if ((bool)_finishedBtn)
			{
				_finishedBtn.SetActive(false);
			}
			if (_data._maxScore != 0)
			{
				_progressLabel.text = string.Empty;
			}
			break;
		}
		}
	}

	private void ResetUI()
	{
		if (_progressLabel != null)
		{
			_progressLabel.text = string.Empty;
		}
		if (_taskName != null)
		{
			_taskName.text = _conf.title;
		}
		if (_taskDes != null)
		{
			_taskDes.text = _conf.desc;
		}
		if (_normalFrame != null)
		{
			_normalFrame.SetActive(false);
		}
		if (_moreInfoBtn != null)
		{
			_moreInfoBtn.Hide();
		}
		if (_finishedFrame != null)
		{
			_finishedFrame.SetActive(false);
		}
		if ((bool)_finishedBtn)
		{
			_finishedBtn.SetActive(false);
		}
	}

	private void NeedMoreInfo()
	{
		if (_conf == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.Level < _conf.lv_Num)
		{
			UEGlobal.ShowNotify(_conf.taskErroDes);
			return;
		}
		UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
		if (linkOperateMan != null)
		{
			linkOperateMan.LinkOperate(_conf.link_Num, string.Empty);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_data = null;
		_conf = null;
		_getAwardBtnCallBack = null;
	}
}
