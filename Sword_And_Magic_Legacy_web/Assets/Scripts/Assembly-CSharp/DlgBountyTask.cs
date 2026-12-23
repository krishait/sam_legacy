using System.Collections.Generic;
using UnityEngine;

public class DlgBountyTask : DlgPanel
{
	public class InnerParam
	{
		public uint taskID;

		public string bgIcon;

		public bool isFake;

		public uint conditionTaskID;
	}

	public DlgScrollView _scrollView;

	public DlgButton _refreshBtn;

	public string itemIcon;

	public string bindCashIcon;

	public string cashIcon;

	public GameObject _unFinishedDesObj;

	public GameObject _finishedDesObj;

	public UILabel _unfinishedDes;

	public UISprite _requiredItemIcon;

	public UILabel _requiredCount;

	public DlgButton _helpBtn;

	private bool useItem;

	private List<InnerParam> _data = new List<InnerParam>();

	private UECounter _btnDisableCnt = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		_btnDisableCnt.period = 1500u;
		_btnDisableCnt.Reset(true);
		Refresh();
		if (_helpBtn != null)
		{
			_helpBtn.SetOnClickCallback(HelpBtnCallBack);
		}
	}

	private void HelpBtnCallBack()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgBountyHelp>();
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (_btnDisableCnt.IsFull())
		{
			_refreshBtn.SetGray(false);
			return;
		}
		_btnDisableCnt.IncCounter(cnt);
		_refreshBtn.SetGray(true);
	}

	private void RefreshMainUI()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			int num = 0;
			for (int i = 0; i < _data.Count; i++)
			{
				if (hostTaskMan.IsTaskComplete(_data[i].taskID))
				{
					num++;
				}
			}
			if (num >= _data.Count)
			{
				_finishedDesObj.SetActive(true);
				_unFinishedDesObj.SetActive(false);
			}
			else
			{
				_finishedDesObj.SetActive(false);
				_unFinishedDesObj.SetActive(true);
				_unfinishedDes.text = string.Format(UEGlobal.GetString("BOUNTY_COMPLETE_COUNT"), num.ToString());
			}
		}
		else
		{
			_finishedDesObj.SetActive(false);
			_unFinishedDesObj.SetActive(false);
		}
	}

	public void Refresh()
	{
		_data.Clear();
		int hostAdventureLv = UEGlobal.GetHostAdventureLv();
		List<UIDataBountyTaskFake> lstBountyTaskFake = UIDataUtil.GetLstBountyTaskFake();
		if (lstBountyTaskFake != null)
		{
			for (int i = 0; i < lstBountyTaskFake.Count; i++)
			{
				if (lstBountyTaskFake[i].adventureLV == hostAdventureLv)
				{
					InnerParam innerParam = new InnerParam();
					innerParam.taskID = (uint)lstBountyTaskFake[i].taskId;
					innerParam.isFake = true;
					innerParam.bgIcon = lstBountyTaskFake[i].bgIcon;
					innerParam.conditionTaskID = (uint)lstBountyTaskFake[i].traceCondition;
					_data.Add(innerParam);
				}
			}
		}
		if (_data.Count < 1)
		{
			List<UIDataBountyTask> lstBountyTask = UIDataUtil.GetLstBountyTask();
			if (lstBountyTask != null)
			{
				for (int j = 0; j < lstBountyTask.Count; j++)
				{
					InnerParam innerParam2 = new InnerParam();
					innerParam2.taskID = (uint)lstBountyTask[j].taskID;
					innerParam2.isFake = false;
					_data.Add(innerParam2);
				}
			}
			_refreshBtn.Show();
		}
		else
		{
			_refreshBtn.Hide();
		}
		_scrollView.Init(_data.Count, OnCreateScrollCell);
		_scrollView.UpdateView();
		RefreshMainUI();
		_refreshBtn.SetOnClickCallback(ClickForRefreshCallBack);
		UpdateRequiredItemUI();
	}

	private void UpdateRequiredItemUI()
	{
		_requiredItemIcon.alpha = 0f;
		_requiredCount.text = string.Empty;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		useItem = false;
		int num = 0;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			num = hostPackSet.GetItemNum(specialIDConfig.refresh_bounty_task_tid);
			if (num > 0)
			{
				useItem = true;
			}
		}
		if (useItem)
		{
			UEUITools.SetSpriteName(_requiredItemIcon, itemIcon);
			_requiredItemIcon.alpha = 1f;
			_requiredCount.text = "1/" + num;
			return;
		}
		long num2 = 0L;
		if (hostTreasure.CheckBindCash(specialIDConfig.refresh_bounty_task_cash))
		{
			num2 = hostTreasure.BindCash;
			UEUITools.SetSpriteName(_requiredItemIcon, bindCashIcon);
			_requiredItemIcon.alpha = 1f;
		}
		long unbindcost = 0L;
		if (num2 < 1 && hostTreasure.CheckCash(specialIDConfig.refresh_bounty_task_cash, ref unbindcost, false))
		{
			num2 = hostTreasure.Cash;
			UEUITools.SetSpriteName(_requiredItemIcon, cashIcon);
			_requiredItemIcon.alpha = 1f;
		}
		if (num2 < 1)
		{
			num2 = hostTreasure.BindCash;
			UEUITools.SetSpriteName(_requiredItemIcon, bindCashIcon);
			_requiredItemIcon.alpha = 1f;
		}
		_requiredCount.text = specialIDConfig.refresh_bounty_task_cash + "/" + num2;
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_data != null)
		{
			DlgBountyTaskCell component = item.GetComponent<DlgBountyTaskCell>();
			if (component != null)
			{
				component.Init(index, _data[index], ClickForMoreInfoCallBack, ClickForGetAwardCallBack);
			}
		}
	}

	private void ClickForMoreInfoCallBack(InnerParam bountyTask)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			hostTaskMan.SetTraceBountyTask(bountyTask.taskID);
			DlgPanel.CloseAll();
			DlgActivityMain dialog = UEGlobal.GetUIMan().GetDialog<DlgActivityMain>();
			if (dialog != null)
			{
				dialog.Close();
			}
		}
	}

	private void ClickForGetAwardCallBack(InnerParam data)
	{
		UEC2SCmd.UEGSC2STaskNotify(1, data.taskID);
	}

	private void ClickForRefreshCallBack()
	{
		if (!_btnDisableCnt.IsFull())
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		if (hostTaskMan != null)
		{
			int num = 0;
			for (int i = 0; i < _data.Count; i++)
			{
				if (hostTaskMan.IsTaskComplete(_data[i].taskID))
				{
					num++;
				}
			}
			if (num == _data.Count)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BOUNTY_NOTIFY_CAN_NOT_REFRESH"));
				return;
			}
		}
		useItem = false;
		bool flag = false;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			int itemNum = hostPackSet.GetItemNum(specialIDConfig.refresh_bounty_task_tid);
			if (itemNum > 0)
			{
				useItem = true;
				flag = true;
			}
		}
		if (!useItem)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(specialIDConfig.refresh_bounty_task_cash, ref unbindcost))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BOUNTY_NOTIFY_NOT_ENOUGH_ITEM"));
			return;
		}
		bool flag2 = false;
		for (int j = 0; j < _data.Count; j++)
		{
			if (hostTaskMan.CanGetTaskAward(_data[j].taskID))
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("BOUNTY_CONFIRM_BOX_CONTENT"), UEGlobal.GetString("BOUNTY_CONFIRM_BOX_TITLE"), DelegateRefreshCallBack);
		}
		else
		{
			JustSendRefreshMessage();
		}
	}

	private void DelegateRefreshCallBack(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			JustSendRefreshMessage();
		}
	}

	private void JustSendRefreshMessage()
	{
		if (useItem)
		{
			UEC2SCmd.UEGSC2STaskNotify(2, 0u);
			_btnDisableCnt.Reset();
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(specialIDConfig.refresh_bounty_task_cash, ref unbindcost))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BOUNTY_NOTIFY_NOT_ENOUGH_ITEM"));
			return;
		}
		string text = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_BOUNTYTASKREFRESH"), specialIDConfig.refresh_bounty_task_cash);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				UEC2SCmd.UEGSC2STaskNotify(2, 0u);
				_btnDisableCnt.Reset();
			}
		});
	}

	public void ServerFinishedCallBack(uint taskID)
	{
		if (_data == null)
		{
			return;
		}
		for (int i = 0; i < _data.Count; i++)
		{
			if (_data[i].taskID == (int)taskID)
			{
				Refresh();
				break;
			}
		}
	}

	public void ServerRefreshCallBack(uint taskID)
	{
		Refresh();
		UEUITools.PlayTween(base.gameObject, -1);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_data = null;
	}
}
