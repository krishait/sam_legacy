using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgWelfareTaskCell : DlgGridCell
{
	private struct AwardData
	{
		public AwardType type;

		public long num;

		public uint itemId;
	}

	public GameObject EventRoot;

	public UILabel TaskName;

	public DlgGridView AwardView;

	public DlgScrollView AwardScrollView;

	public GameObject EventCompleteNode;

	public GameObject EventNotOpenNode;

	public GameObject EventOpenNode;

	public DlgButton GetAwardBtn;

	public DlgButton LinkBtn;

	public UILabel ProLabel;

	public GameObject PurchaseRoot;

	public DlgGridView PurchaseAwardView;

	public DlgScrollView PurchaseAwardScrollView;

	public GameObject PurchaseCompleteNode;

	public GameObject PurchaseNotOpenNode;

	public GameObject PurchaseOpenNode;

	public DlgButton BuyBtn;

	public UILabel OriginalLabel;

	public UILabel CurrentLabel;

	public UILabel PurchaseNumLabel;

	private uint mTaskID;

	private UETaskDef.UETask mTaskTemp;

	private bool mIsCashType;

	private List<AwardData> AwardLst = new List<AwardData>();

	private int mOriginalCash;

	private int mCurrentCash;

	private uint mMaxFinishCount;

	private UETaskMan taskMan;

	private UECounter mRefreshCounter;

	public void InitTask(uint taskID)
	{
		mTaskID = taskID;
		mRefreshCounter = new UECounter();
		mRefreshCounter.counter = 300u;
		mRefreshCounter.pause = true;
		taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null || UEGlobal.GetHostPlayer() == null)
		{
			return;
		}
		mTaskTemp = taskMan.GetTaskTempByID(taskID);
		if (mTaskTemp == null)
		{
			return;
		}
		mIsCashType = false;
		for (int i = 0; i < mTaskTemp.taskDeliverConds.Count; i++)
		{
			if (mTaskTemp.taskDeliverConds[i].deliverCondType == UETaskDef.ETaskCondition.enumTCOnlyCash)
			{
				mIsCashType = true;
				mOriginalCash = mTaskTemp.taskDeliverConds[i].cashNumParam.originalCash;
				mCurrentCash = mTaskTemp.taskDeliverConds[i].cashNumParam.currentCash;
				mMaxFinishCount = mTaskTemp.maxFinishCount;
				break;
			}
		}
		if (mIsCashType)
		{
			if (OriginalLabel != null)
			{
				OriginalLabel.text = mOriginalCash.ToString();
			}
			if (CurrentLabel != null)
			{
				CurrentLabel.text = mCurrentCash.ToString();
			}
		}
		AwardLst.Clear();
		List<UETaskDef.TaskItemAward> itemAwards = mTaskTemp.GetItemAwards(UEGlobal.GetHostPlayer().Profession, 0, UEGlobal.GetHostPlayerLevel());
		for (int j = 0; j < itemAwards.Count; j++)
		{
			AwardData item = new AwardData
			{
				type = AwardType.Item,
				num = itemAwards[j].count,
				itemId = itemAwards[j].itemId
			};
			AwardLst.Add(item);
		}
		uint num = UETaskDef.UETask.DoGetDiamondAward(mTaskTemp.taskFinishOps);
		if (num != 0)
		{
			AwardData item2 = new AwardData
			{
				type = AwardType.BindCash,
				num = num
			};
			AwardLst.Add(item2);
		}
		long num2 = UETaskDef.UETask.DoGetGoldAward(mTaskTemp.taskFinishOps);
		if (num2 > 0)
		{
			AwardData item3 = new AwardData
			{
				type = AwardType.Money,
				num = num2
			};
			AwardLst.Add(item3);
		}
		uint num3 = UETaskDef.UETask.DoGetAchievementAward(mTaskTemp.taskFinishOps);
		if (num3 != 0)
		{
			AwardData item4 = new AwardData
			{
				type = AwardType.AchievementPoint,
				num = num3
			};
			AwardLst.Add(item4);
		}
		long num4 = UETaskDef.UETask.DoGetEXPAward(mTaskTemp.taskFinishOps);
		if (num4 > 0)
		{
			AwardData item5 = new AwardData
			{
				type = AwardType.Exp,
				num = num4
			};
			AwardLst.Add(item5);
		}
		uint num5 = UETaskDef.UETask.DoGetVitalityAward(mTaskTemp.taskFinishOps);
		if (num5 != 0)
		{
			AwardData item6 = new AwardData
			{
				type = AwardType.Vitality,
				num = num5
			};
			AwardLst.Add(item6);
		}
		if (EventRoot != null)
		{
			EventRoot.SetActive(!mIsCashType);
		}
		if (PurchaseRoot != null)
		{
			PurchaseRoot.SetActive(mIsCashType);
		}
		if (mIsCashType)
		{
			if (PurchaseAwardView != null)
			{
				PurchaseAwardView.Init(AwardLst.Count, AwardViewCellCreate);
				PurchaseAwardView.UpdateView();
			}
			if (PurchaseAwardScrollView != null)
			{
				PurchaseAwardScrollView.Init(AwardLst.Count, AwardViewCellCreate);
				PurchaseAwardScrollView.UpdateView();
			}
			if (BuyBtn != null)
			{
				BuyBtn.SetOnClickCallback(OnClickBuyBtn);
			}
		}
		else
		{
			if (AwardView != null)
			{
				AwardView.Init(AwardLst.Count, AwardViewCellCreate);
				AwardView.UpdateView();
			}
			if (AwardScrollView != null)
			{
				AwardScrollView.Init(AwardLst.Count, AwardViewCellCreate);
				AwardScrollView.UpdateView();
			}
			if (TaskName != null)
			{
				TaskName.text = taskMan.GetTaskName(mTaskID);
			}
			if (GetAwardBtn != null)
			{
				GetAwardBtn.SetOnClickCallback(OnClickGetAwardBtn);
			}
			if (LinkBtn != null)
			{
				LinkBtn.SetOnClickCallback(OnClickLinkBtn);
			}
		}
		RefreshState();
	}

	private void RefreshState()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null || mTaskTemp == null)
		{
			return;
		}
		if (mIsCashType)
		{
			bool flag = true;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			for (int i = 0; i < mTaskTemp.taskDeliverConds.Count; i++)
			{
				if (mTaskTemp.taskDeliverConds[i].deliverCondType == UETaskDef.ETaskCondition.enumTCCreateDays && mTaskTemp.taskDeliverConds[i].createTimeParam != null)
				{
					DateTime beginTime = default(DateTime);
					if (mTaskTemp.taskDeliverConds[i].createTimeParam.CreateType == UETaskDef.CreateTMType.enumOpenServer)
					{
						beginTime = UEWelfareUtil.GetServerOpenDateTime();
					}
					else if (mTaskTemp.taskDeliverConds[i].createTimeParam.CreateType == UETaskDef.CreateTMType.enumCreateRole)
					{
						beginTime = UEWelfareUtil.GetRoleCreateDateTime();
					}
					else if (mTaskTemp.taskDeliverConds[i].createTimeParam.CreateType == UETaskDef.CreateTMType.enumMergeServer)
					{
						beginTime = UEWelfareUtil.GetServerMerageDateTime();
					}
					else if (mTaskTemp.taskDeliverConds[i].createTimeParam.CreateType == UETaskDef.CreateTMType.enumReturn)
					{
						beginTime = UEGlobal.GetHostReturnTime();
					}
					DateTime servDateTime = UETimeUtil.GetServDateTime();
					int intervalDay = UETimeUtil.GetIntervalDay(beginTime, servDateTime, true);
					if (intervalDay < mTaskTemp.taskDeliverConds[i].createTimeParam.CreateDay - 1 || intervalDay >= mTaskTemp.taskDeliverConds[i].createTimeParam.EndDay - 1)
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				if (PurchaseCompleteNode != null)
				{
					PurchaseCompleteNode.SetActive(false);
				}
				if (PurchaseNotOpenNode != null)
				{
					PurchaseNotOpenNode.SetActive(true);
				}
				if (PurchaseOpenNode != null)
				{
					PurchaseOpenNode.SetActive(false);
				}
				if (PurchaseNumLabel != null)
				{
					PurchaseNumLabel.text = string.Empty;
				}
				return;
			}
			bool flag2 = hostTaskMan.IsTaskComplete(mTaskID);
			if (PurchaseCompleteNode != null)
			{
				PurchaseCompleteNode.SetActive(flag2);
			}
			if (PurchaseNotOpenNode != null)
			{
				PurchaseNotOpenNode.SetActive(false);
			}
			if (PurchaseOpenNode != null)
			{
				PurchaseOpenNode.SetActive(!flag2);
			}
			if (flag2)
			{
				if (PurchaseNumLabel != null)
				{
					PurchaseNumLabel.text = string.Empty;
				}
			}
			else if (PurchaseNumLabel != null)
			{
				PurchaseNumLabel.text = hostTaskMan.GetTaskCompleteCount(mTaskID) + "/" + mMaxFinishCount;
			}
			return;
		}
		UEHostTask.TaskState taskState = hostTaskMan.GetTaskState(mTaskID);
		switch (taskState)
		{
		case UEHostTask.TaskState.NotOnSelf_Unacceptable_NotCompleted:
			if (EventCompleteNode != null)
			{
				EventCompleteNode.SetActive(false);
			}
			if (EventNotOpenNode != null)
			{
				EventNotOpenNode.SetActive(true);
			}
			if (EventOpenNode != null)
			{
				EventOpenNode.SetActive(false);
			}
			break;
		case UEHostTask.TaskState.NotSelf_Acceptable:
		case UEHostTask.TaskState.OnSelf_CanGetPrize:
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_Tracing:
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_NoTracing:
		case UEHostTask.TaskState.OnSelf_CannotGetPrize_CanTracing:
			if (EventCompleteNode != null)
			{
				EventCompleteNode.SetActive(false);
			}
			if (EventNotOpenNode != null)
			{
				EventNotOpenNode.SetActive(false);
			}
			if (EventOpenNode != null)
			{
				EventOpenNode.SetActive(true);
			}
			if (taskState == UEHostTask.TaskState.OnSelf_CanGetPrize)
			{
				if (GetAwardBtn != null)
				{
					GetAwardBtn.Show(true);
				}
				if (LinkBtn != null)
				{
					LinkBtn.Show(false);
				}
			}
			else
			{
				if (GetAwardBtn != null)
				{
					GetAwardBtn.Show(false);
				}
				if (LinkBtn != null)
				{
					LinkBtn.Show(UETaskUtil.IsTaskHaveHelpOperation(mTaskID));
				}
			}
			break;
		case UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed:
			if (EventCompleteNode != null)
			{
				EventCompleteNode.SetActive(true);
			}
			if (EventNotOpenNode != null)
			{
				EventNotOpenNode.SetActive(false);
			}
			if (EventOpenNode != null)
			{
				EventOpenNode.SetActive(false);
			}
			break;
		}
		if (!(ProLabel != null))
		{
			return;
		}
		if (mTaskTemp.targetTotalScore <= 1)
		{
			ProLabel.text = string.Empty;
			return;
		}
		if (taskState == UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed)
		{
			ProLabel.text = string.Empty;
			return;
		}
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(mTaskID);
		if (activeTaskByID != null)
		{
			ProLabel.text = UIUtility.GetProgressText(activeTaskByID.GetCurrentScore(), mTaskTemp.targetTotalScore);
		}
		else
		{
			ProLabel.text = UIUtility.GetProgressText(0L, mTaskTemp.targetTotalScore);
		}
	}

	private void AwardViewCellCreate(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (dlgAwardCell != null)
		{
			dlgAwardCell.InitAward(AwardLst[index].type, AwardLst[index].num, AwardLst[index].itemId);
		}
	}

	private void OnClickGetAwardBtn()
	{
		UEC2SCmd.UEGSC2STaskNotify(1, mTaskID);
	}

	private void OnClickLinkBtn()
	{
		UETaskUtil.HandleTaskHelpOperation(mTaskID);
	}

	private void OnClickBuyBtn()
	{
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text = string.Format(UEGlobal.GetString("CONFIRM_BUY_ITEM"), mCurrentCash);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
			{
				if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					BuyTask();
				}
			});
		}
		else
		{
			BuyTask();
		}
	}

	private void BuyTask()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(mCurrentCash, ref unbindcost, false, true))
			{
				UEC2SCmd.UEGSC2STaskNotify(4, mTaskID);
			}
		}
	}

	public void TaskRefresh(uint taskID)
	{
		if (taskID == mTaskID && mRefreshCounter != null)
		{
			mRefreshCounter.pause = false;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mRefreshCounter != null && !mRefreshCounter.pause && UEGlobal.GetGame() != null && mRefreshCounter.IncCounter(UEGlobal.GetGame().TickTime))
		{
			RefreshState();
			mRefreshCounter.Reset();
			mRefreshCounter.pause = true;
		}
	}
}
