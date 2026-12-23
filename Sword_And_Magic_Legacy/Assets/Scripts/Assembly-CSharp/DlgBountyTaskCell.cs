using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgBountyTaskCell : DlgScrollCell
{
	public UILabel _qualityText;

	public UILabel _qualityBackText;

	public UITexture _bgIcon;

	public UILabel _targetQualityDes;

	public UILabel _targetName;

	public UILabel _targetDes;

	public UILabel _rewardExp;

	public DlgButton _infoBtn;

	public DlgButton _getRewardBtn;

	public DlgButton WipeoutBtn;

	public DlgButton WipeoutItemBtn;

	public UILabel WipeoutItemCostLabel;

	public UILabel WipeoutCostLabel;

	public UILabel _doneLabel;

	public UILabel _doingLabel;

	public Color _colorD;

	public Color _colorC;

	public Color _colorB;

	public Color _colorA;

	public Color _colorS;

	public Color _textColorD;

	public Color _textColorC;

	public Color _textColorB;

	public Color _textColorA;

	public Color _textColorS;

	public float _textBackAlpha = 0.5f;

	public UISprite _vipIcon;

	public UILabel _vipExpAddLabel;

	private DlgBountyTask.InnerParam _data;

	private Action<DlgBountyTask.InnerParam> _getAwardCallBack;

	private Action<DlgBountyTask.InnerParam> _moreInfoCallBack;

	public void Init(int index, DlgBountyTask.InnerParam data, Action<DlgBountyTask.InnerParam> moreInfoCallBack, Action<DlgBountyTask.InnerParam> getAwardCallBack)
	{
		base.Index = index;
		_data = data;
		_moreInfoCallBack = moreInfoCallBack;
		_getAwardCallBack = getAwardCallBack;
		RefreshData();
		if (WipeoutBtn != null)
		{
			WipeoutBtn.SetOnClickCallback(WipeoutBtnOnClick);
		}
		if (WipeoutItemBtn != null)
		{
			WipeoutItemBtn.SetOnClickCallback(WipeoutItemBtnOnClick);
		}
		if (WipeoutCostLabel != null && UEDataUtil.GetSpecialIDConfig() != null)
		{
			WipeoutCostLabel.text = UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_cash.ToString();
		}
	}

	private void WipeoutBtnOnClick()
	{
		if (UEGlobal.GetHostTreasure() != null && UEDataUtil.GetSpecialIDConfig() != null && _data != null)
		{
			long unbindcost = 0L;
			if (UEGlobal.GetHostTreasure().CheckCash(UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_cash, ref unbindcost, true, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("WIPEOUT_BOUNTY_COST_CASH"), UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_cash), string.Empty, CallbackBuy, _data.taskID);
			}
		}
	}

	private void CallbackBuy(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK && _data != null)
		{
			UEC2SCmd.UEGSC2STaskNotify(3, (uint)info1);
		}
	}

	private void WipeoutItemBtnOnClick()
	{
		if (UEGlobal.GetHostTreasure() != null && UEDataUtil.GetSpecialIDConfig() != null && _data != null)
		{
			int hostItemWipeOutNum = GetHostItemWipeOutNum();
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_item_id);
			string arg = null;
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_item_id);
			if (ivrtInfo != null)
			{
				arg = ivrtInfo.Name;
			}
			if (itemNum >= hostItemWipeOutNum)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("WIPEOUT_BOUNTY_COST_ITEM"), hostItemWipeOutNum, arg), string.Empty, CallbackItemBuy, _data.taskID);
			}
		}
	}

	private void CallbackItemBuy(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK && _data != null)
		{
			UEC2SCmd.UEGSC2STaskNotify(3, (uint)info1);
		}
	}

	public void RefreshData()
	{
		ResetData();
		if (_data == null)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		uint num = 0u;
		uint num2 = 0u;
		UETaskDef.UETask.TaskTarget taskTarget = null;
		bool flag = hostTaskMan.GetTraceTaskID() == _data.taskID;
		if (_data.isFake && !hostTaskMan.IsTaskComplete(_data.taskID) && !hostTaskMan.CanGetTaskAward(_data.taskID))
		{
			ShowWipeoutBtn(false);
			if (hostTaskMan.IsTaskComplete(_data.conditionTaskID))
			{
				if (flag)
				{
					_doingLabel.alpha = 1f;
				}
				else
				{
					_infoBtn.Show();
					_infoBtn.SetOnClickCallback(OnClickMoreInfo);
				}
			}
			else
			{
				_infoBtn.SetGray(true);
				_infoBtn.SetOnClickCallback(OnClickFakeMoreInfo);
			}
			ShowWipeoutBtn(false);
		}
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(_data.taskID);
		if (activeTaskByID != null)
		{
			num = activeTaskByID.quality;
			num2 = 0u;
			if (_data.isFake)
			{
				taskTarget = activeTaskByID.taskTemp.taskTargets[0];
				if (hostTaskMan.CanGetTaskAward(_data.taskID))
				{
					_getRewardBtn.Show();
					_getRewardBtn.SetOnClickCallback(OnClickGetAward);
				}
				ShowWipeoutBtn(false);
			}
			else
			{
				num2 = activeTaskByID.subTargetIDList[0];
				if (hostTaskMan.CanGetTaskAward(_data.taskID))
				{
					_getRewardBtn.Show();
					_getRewardBtn.SetOnClickCallback(OnClickGetAward);
					ShowWipeoutBtn(false);
				}
				else
				{
					ShowWipeoutBtn(true);
					if (flag)
					{
						_doingLabel.alpha = 1f;
					}
					else
					{
						_infoBtn.Show();
						_infoBtn.SetOnClickCallback(OnClickMoreInfo);
					}
				}
			}
		}
		else if (_data.isFake)
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(_data.taskID);
			if (taskTempByID != null)
			{
				num = taskTempByID.taskQuality;
				num2 = 0u;
				taskTarget = taskTempByID.taskTargets[(int)num2];
				if (hostTaskMan.IsTaskComplete(_data.taskID))
				{
					_doneLabel.alpha = 1f;
				}
			}
			ShowWipeoutBtn(false);
		}
		else
		{
			UETaskDef.BountyFinishState bountyFinishState = hostTaskMan.GetBountyFinishState(_data.taskID);
			if (bountyFinishState == null)
			{
				UELogMan.LogError("do not have bounty task, id = " + _data.taskID + " and this bounty task is not finished!");
			}
			else
			{
				num = bountyFinishState.quality;
				num2 = bountyFinishState.subTargetIndex;
				_doneLabel.alpha = 1f;
			}
		}
		bool flag2 = false;
		switch ((UETaskDef.TaskQuality)num)
		{
		case UETaskDef.TaskQuality.D:
			_qualityText.text = "D";
			_qualityBackText.text = "D";
			_qualityText.color = _textColorD;
			_qualityBackText.color = new Color(_textColorD.r, _textColorD.g, _textColorD.b, _textBackAlpha);
			break;
		case UETaskDef.TaskQuality.C:
			_qualityText.text = "C";
			_qualityBackText.text = "C";
			_qualityText.color = _textColorC;
			_qualityBackText.color = new Color(_textColorC.r, _textColorC.g, _textColorC.b, _textBackAlpha);
			break;
		case UETaskDef.TaskQuality.B:
			_qualityText.text = "B";
			_qualityBackText.text = "B";
			_qualityText.color = _textColorB;
			_qualityBackText.color = new Color(_textColorB.r, _textColorB.g, _textColorB.b, _textBackAlpha);
			break;
		case UETaskDef.TaskQuality.A:
			_qualityText.text = "A";
			_qualityBackText.text = "A";
			_qualityText.color = _textColorA;
			_qualityBackText.color = new Color(_textColorA.r, _textColorA.g, _textColorA.b, _textBackAlpha);
			break;
		case UETaskDef.TaskQuality.S:
			_qualityText.text = "S";
			_qualityBackText.text = "S";
			_qualityText.color = _textColorS;
			_qualityBackText.color = new Color(_textColorS.r, _textColorS.g, _textColorS.b, _textBackAlpha);
			flag2 = true;
			break;
		}
		int level = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		if (_vipIcon != null && _vipExpAddLabel != null)
		{
			if (flag2)
			{
				_vipExpAddLabel.active = true;
				_vipIcon.active = true;
				_vipExpAddLabel.text = UEHostVip.GetShowExpString(UEHostVip.EXP_RATIO.BOUNTY_EXP_RATIO);
				if (UEHostVip.IsMyVipHaveExpAddtion(UEHostVip.EXP_RATIO.BOUNTY_EXP_RATIO))
				{
					UEUITools.SetSpriteName(_vipIcon, UEHostVip.GetVipIconName(level));
					_vipIcon.SetGray(false);
					_vipExpAddLabel.SetGray(false);
				}
				else
				{
					UEUITools.SetSpriteName(_vipIcon, UEHostVip.GetVipIconName(UEHostVip.GetFirstExpHaveAddition(UEHostVip.EXP_RATIO.BOUNTY_EXP_RATIO)));
					_vipIcon.SetGray(true);
					_vipExpAddLabel.SetGray(true);
				}
			}
			else
			{
				_vipExpAddLabel.active = false;
				_vipIcon.active = false;
			}
		}
		if (!_data.isFake)
		{
			taskTarget = taskMan.GetBountyTarget((int)num2);
			Dictionary<int, UIDataBase> dataDic = UEGlobal.GetUIDataMan().GetDataDic(UIDataType.BountyTaskTarget);
			if (dataDic != null && dataDic.ContainsKey((int)num2))
			{
				UIDataBountyTaskTarget uIDataBountyTaskTarget = dataDic[(int)num2] as UIDataBountyTaskTarget;
				if (uIDataBountyTaskTarget != null)
				{
					_bgIcon.mainTexture = UIUtility.LoadDungeonSprite(uIDataBountyTaskTarget.bgIcon);
				}
			}
		}
		else
		{
			_bgIcon.mainTexture = UIUtility.LoadDungeonSprite(_data.bgIcon);
		}
		if (taskTarget != null)
		{
			UETaskDef.UETask taskTempByID2 = taskMan.GetTaskTempByID(_data.taskID);
			_targetQualityDes.text = taskTarget.level.ToString();
			if (taskTempByID2 != null)
			{
				if (!_data.isFake)
				{
					long num3 = (long)((float)taskTempByID2.GetExpAwardPoint() * UETaskDef.GetBountyTaskExpFactor((UETaskDef.TaskQuality)num) * (2.5f + (float)(int)taskTarget.level * 1.6f));
					_rewardExp.text = num3.ToString();
				}
				else
				{
					_rewardExp.text = taskTempByID2.GetExpAwardPoint().ToString();
				}
			}
			string taskDesStringByID = taskMan.GetTaskDesStringByID(taskTarget.descriptID);
			string[] array = taskDesStringByID.Split('&');
			if (array.Length != 2)
			{
				UELogMan.LogError("bounty task des error! target index = " + num2);
				return;
			}
			_targetName.text = array[0];
			_targetDes.text = array[1];
		}
		else
		{
			UELogMan.LogError("bounty task error! can not find target, index = " + num2 + " is fake: " + _data.isFake);
		}
	}

	private void ResetData()
	{
		_qualityText.text = string.Empty;
		_targetQualityDes.text = string.Empty;
		_targetName.text = string.Empty;
		_targetDes.text = string.Empty;
		_rewardExp.text = string.Empty;
		_infoBtn.SetGray(false);
		_infoBtn.Hide();
		_getRewardBtn.Hide();
		_doingLabel.alpha = 0f;
		_doneLabel.alpha = 0f;
		ShowWipeoutBtn(false);
	}

	private void OnClickFakeMoreInfo()
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("BOUNTY_FAKE_CONDITION_NOTIFY"));
	}

	private void OnClickMoreInfo()
	{
		if (_data != null && _moreInfoCallBack != null)
		{
			_moreInfoCallBack(_data);
		}
	}

	private void OnClickGetAward()
	{
		if (_data != null && _getAwardCallBack != null)
		{
			_getAwardCallBack(_data);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_getAwardCallBack = null;
		_moreInfoCallBack = null;
	}

	private void ShowWipeoutBtn(bool isShow)
	{
		if (!(WipeoutBtn != null))
		{
			return;
		}
		if (isShow)
		{
			UEHostUser hostUser = UEGlobal.GetHostUser();
			if (hostUser == null || UEDataUtil.GetSpecialIDConfig() == null)
			{
				return;
			}
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_item_id);
			int wipeout_bounty_swap_item_novip = UEDataUtil.GetSpecialIDConfig().wipeout_bounty_swap_item_novip;
			int wipeout_bounty_swap_item_vip = UEDataUtil.GetSpecialIDConfig().wipeout_bounty_swap_item_vip;
			if (hostUser.VipInfo.VipLevel < UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_min_vip_level)
			{
				if (itemNum < wipeout_bounty_swap_item_novip)
				{
					ShowWiptoutBtnInternal(false);
				}
				else
				{
					ShowWiptoutBtnInternal(true, false, wipeout_bounty_swap_item_novip);
				}
			}
			else if (itemNum < wipeout_bounty_swap_item_vip)
			{
				ShowWiptoutBtnInternal(true);
			}
			else
			{
				ShowWiptoutBtnInternal(true, false, wipeout_bounty_swap_item_vip);
			}
		}
		else
		{
			ShowWiptoutBtnInternal(false);
		}
	}

	private void ShowWiptoutBtnInternal(bool isShow, bool isBindCash = true, int itemNum = 0)
	{
		if (WipeoutBtn == null || WipeoutItemBtn == null || WipeoutItemCostLabel == null || WipeoutCostLabel == null)
		{
			return;
		}
		if (isShow)
		{
			if (isBindCash)
			{
				WipeoutBtn.Show(true);
				WipeoutItemBtn.Show(false);
			}
			else
			{
				WipeoutBtn.Show(false);
				WipeoutItemBtn.Show(true);
				WipeoutItemCostLabel.text = itemNum.ToString();
			}
		}
		else
		{
			WipeoutItemBtn.Show(false);
			WipeoutBtn.Show(false);
		}
	}

	private int GetHostItemWipeOutNum()
	{
		int result = -1;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null && UEDataUtil.GetSpecialIDConfig() != null)
		{
			int wipeout_bounty_swap_item_novip = UEDataUtil.GetSpecialIDConfig().wipeout_bounty_swap_item_novip;
			int wipeout_bounty_swap_item_vip = UEDataUtil.GetSpecialIDConfig().wipeout_bounty_swap_item_vip;
			result = ((hostUser.VipInfo.VipLevel >= UEDataUtil.GetSpecialIDConfig().wipeout_bounty_task_min_vip_level) ? wipeout_bounty_swap_item_vip : wipeout_bounty_swap_item_novip);
		}
		return result;
	}
}
