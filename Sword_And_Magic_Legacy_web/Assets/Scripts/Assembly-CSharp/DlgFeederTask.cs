using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgFeederTask : DlgPanel
{
	public enum DailyTaskHelpType
	{
		OPEN_UI = 0,
		NAV = 1,
		NONE = 2
	}

	public class FeederTaskParam
	{
		public uint taskID;

		public uint maxScore;

		public uint curScore;

		public string name;

		public string des;

		public AwardType awardType1;

		public long awardCount1;

		public long awardID1;

		public AwardType awardType2;

		public long awardCount2;

		public long awardID2;

		public AwardType awardType3;

		public long awardCount3;

		public long awardID3;

		public int state;

		public uint timeStampReceiveTask;

		public void SetAwardValue(AwardType type, long count, long itemID = -1L)
		{
			if (awardType1 == AwardType.None)
			{
				awardType1 = type;
				awardCount1 = count;
				awardID1 = itemID;
			}
			else if (awardType2 == AwardType.None)
			{
				awardType2 = type;
				awardCount2 = count;
				awardID2 = itemID;
			}
			else if (awardType3 == AwardType.None)
			{
				awardType3 = type;
				awardCount3 = count;
				awardID3 = itemID;
			}
		}

		public bool IsMainTask()
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return false;
			}
			UETaskDef.ActiveTask activeMainTask = hostTaskMan.GetActiveMainTask();
			if (activeMainTask == null)
			{
				return false;
			}
			return taskID == activeMainTask.taskTID;
		}
	}

	private UECounter mCounterForRedPoint;

	public DlgScrollView _feederTaskScollView;

	public List<FeederTaskParam> _innerData = new List<FeederTaskParam>();

	private List<FeederTaskParam> canGetAwardList = new List<FeederTaskParam>();

	private List<FeederTaskParam> normalList = new List<FeederTaskParam>();

	public DlgFeederTask()
	{
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
	}

	public override void OnInit()
	{
		base.OnInit();
		RefreshData();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshData();
	}

	public void RefreshData()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		UELogMan.LogMsg("dlgfeedertask refreshdata 1");
		UETaskDef.ActiveTask activeMainTask = hostTaskMan.GetActiveMainTask();
		UELogMan.LogMsg("dlgfeedertask refreshdata 2");
		List<UETaskDef.ActiveTask> activeBranchTask = hostTaskMan.GetActiveBranchTask();
		UELogMan.LogMsg("dlgfeedertask refreshdata 3");
		_innerData.Clear();
		canGetAwardList.Clear();
		normalList.Clear();
		if (activeMainTask != null && activeMainTask.taskTID != 0)
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(activeMainTask.taskTID);
			if (taskTempByID != null)
			{
				FeederTaskParam feederTaskParam = new FeederTaskParam();
				feederTaskParam.taskID = activeMainTask.taskTID;
				feederTaskParam.maxScore = taskTempByID.targetTotalScore;
				feederTaskParam.name = taskMan.GetTaskNameStringByID(taskTempByID.taskName, taskTempByID.taskId);
				feederTaskParam.des = taskMan.GetTaskDesc(taskTempByID.taskId);
				feederTaskParam.state = 0;
				feederTaskParam.curScore = activeMainTask.GetCurrentScore();
				if (hostTaskMan.CanGetTaskAward(activeMainTask.taskTID))
				{
					feederTaskParam.state = 1;
					feederTaskParam.curScore = feederTaskParam.maxScore;
				}
				UETaskDef.UETask taskTempByID2 = taskMan.GetTaskTempByID(activeMainTask.taskTID);
				if (taskTempByID2 != null)
				{
					long goldAwardPoint = taskTempByID2.GetGoldAwardPoint();
					if (goldAwardPoint > 0)
					{
						feederTaskParam.SetAwardValue(AwardType.Money, goldAwardPoint, -1L);
					}
					long expAwardPoint = taskTempByID2.GetExpAwardPoint();
					if (expAwardPoint > 0)
					{
						feederTaskParam.SetAwardValue(AwardType.Exp, expAwardPoint, -1L);
					}
					long num = taskTempByID2.GetVitalityAwardPoint();
					if (num > 0)
					{
						feederTaskParam.SetAwardValue(AwardType.Vitality, num, -1L);
					}
					long num2 = taskTempByID2.GetDiamondAwardPoint();
					if (num2 > 0)
					{
						feederTaskParam.SetAwardValue(AwardType.BindCash, num2, -1L);
					}
					uint count = 1u;
					uint firstItemAwardID = taskTempByID2.GetFirstItemAwardID(UEGlobal.GetHostPlayer().Profession, ref count);
					if (firstItemAwardID != 0)
					{
						feederTaskParam.SetAwardValue(AwardType.Item, count, firstItemAwardID);
					}
				}
				feederTaskParam.timeStampReceiveTask = activeMainTask.timeStampReceiveTask;
				_innerData.Add(feederTaskParam);
			}
		}
		UELogMan.LogMsg("dlgfeedertask refreshdata 4");
		for (int i = 0; i < activeBranchTask.Count; i++)
		{
			if (activeBranchTask[i] == null)
			{
				continue;
			}
			uint taskTID = activeBranchTask[i].taskTID;
			UETaskDef.UETask taskTempByID3 = taskMan.GetTaskTempByID(taskTID);
			if (taskTempByID3 != null)
			{
				FeederTaskParam feederTaskParam2 = new FeederTaskParam();
				feederTaskParam2.taskID = taskTID;
				feederTaskParam2.maxScore = taskTempByID3.targetTotalScore;
				feederTaskParam2.name = taskMan.GetTaskNameStringByID(taskTempByID3.taskName, taskTempByID3.taskId);
				feederTaskParam2.des = taskMan.GetTaskDesc(taskTempByID3.taskId);
				feederTaskParam2.state = 0;
				feederTaskParam2.curScore = activeBranchTask[i].GetCurrentScore();
				if (hostTaskMan.CanGetTaskAward(taskTID))
				{
					feederTaskParam2.state = 1;
					feederTaskParam2.curScore = feederTaskParam2.maxScore;
				}
				long goldAwardPoint2 = taskTempByID3.GetGoldAwardPoint();
				if (goldAwardPoint2 > 0)
				{
					feederTaskParam2.SetAwardValue(AwardType.Money, goldAwardPoint2, -1L);
				}
				long expAwardPoint2 = taskTempByID3.GetExpAwardPoint();
				if (expAwardPoint2 > 0)
				{
					feederTaskParam2.SetAwardValue(AwardType.Exp, expAwardPoint2, -1L);
				}
				long num3 = taskTempByID3.GetVitalityAwardPoint();
				if (num3 > 0)
				{
					feederTaskParam2.SetAwardValue(AwardType.Vitality, num3, -1L);
				}
				long num4 = taskTempByID3.GetDiamondAwardPoint();
				if (num4 > 0)
				{
					feederTaskParam2.SetAwardValue(AwardType.BindCash, num4, -1L);
				}
				uint count2 = 1u;
				uint firstItemAwardID2 = taskTempByID3.GetFirstItemAwardID(UEGlobal.GetHostPlayer().Profession, ref count2);
				if (firstItemAwardID2 != 0)
				{
					feederTaskParam2.SetAwardValue(AwardType.Item, count2, firstItemAwardID2);
				}
				feederTaskParam2.timeStampReceiveTask = activeBranchTask[i].timeStampReceiveTask;
				switch (feederTaskParam2.state)
				{
				case 0:
					normalList.Add(feederTaskParam2);
					break;
				case 1:
					canGetAwardList.Add(feederTaskParam2);
					break;
				}
			}
		}
		UELogMan.LogMsg("dlgfeedertask refreshdata 5");
		_innerData.AddRange(canGetAwardList);
		UELogMan.LogMsg("dlgfeedertask refreshdata 6");
		_innerData.AddRange(normalList);
		UELogMan.LogMsg("dlgfeedertask refreshdata 7");
		_feederTaskScollView.Init(_innerData.Count, OnCreateScrollCell, OnSelectCell);
		UELogMan.LogMsg("dlgfeedertask refreshdata 8");
		_feederTaskScollView.UpdateView();
		UELogMan.LogMsg("dlgfeedertask refreshdata 9");
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_innerData != null)
		{
			DlgFeederTaskCell component = item.GetComponent<DlgFeederTaskCell>();
			if (component != null)
			{
				component.Init(index, _innerData[index], ClickCellBtnCallBack);
			}
		}
	}

	public void OnSelectCell(DlgGridCell item, int index)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null && UEGlobal.GetRedPointMan() != null && hostTaskMan.RedPointFeederTaskNew.ContainsKey(_innerData[index].taskID))
		{
			hostTaskMan.RedPointFeederTaskNew[_innerData[index].taskID] = false;
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.FeederTask, !IsAllNewFalse());
		}
	}

	private void ClickCellBtnCallBack(FeederTaskParam param)
	{
		if (param == null || param.taskID == 0)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		hostTaskMan.SetTraceBranchTask(param.taskID);
		if (param.state == 0)
		{
			UETaskUtil.HandleTaskHelpOperation(param.taskID, true);
		}
		else
		{
			if (param.state != 1)
			{
				return;
			}
			if (param.taskID == 185 || param.taskID == 186)
			{
				DlgStrengthPoint dlgStrengthPoint = UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
				if (dlgStrengthPoint != null)
				{
					dlgStrengthPoint.Free = true;
				}
			}
			else
			{
				UEC2SCmd.UEGSC2STaskNotify(1, param.taskID);
			}
		}
	}

	public int SortByTimeStamp(FeederTaskParam feeder1, FeederTaskParam feeder2)
	{
		return (feeder1.timeStampReceiveTask >= feeder2.timeStampReceiveTask) ? 1 : (-1);
	}

	public void FocusOnTask(uint taskID)
	{
		if (_innerData == null)
		{
			return;
		}
		for (int i = 0; i < _innerData.Count; i++)
		{
			if (_innerData[i].taskID == taskID)
			{
				_feederTaskScollView.SelectCell(i, false);
				break;
			}
		}
	}

	public void CheckRedPoint()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		Dictionary<uint, bool> redPointFeederTaskNew = hostTaskMan.RedPointFeederTaskNew;
		Dictionary<uint, bool>.Enumerator enumerator = redPointFeederTaskNew.GetEnumerator();
		while (enumerator.MoveNext())
		{
			int indexInInnerData = GetIndexInInnerData((int)enumerator.Current.Key);
			if (indexInInnerData >= 0 && !hostTaskMan.CanGetTaskAward(enumerator.Current.Key))
			{
				_feederTaskScollView.GetCell(indexInInnerData).ShowRedPoint(enumerator.Current.Value, DlgButton.RedPointType.New);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
	}

	private int GetIndexInInnerData(int taskID)
	{
		int result = -1;
		for (int i = 0; i < _innerData.Count; i++)
		{
			if (_innerData[i].taskID == taskID)
			{
				result = i;
			}
		}
		return result;
	}

	private bool IsAllNewFalse()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return false;
		}
		Dictionary<uint, bool> redPointFeederTaskNew = hostTaskMan.RedPointFeederTaskNew;
		Dictionary<uint, bool>.Enumerator enumerator = redPointFeederTaskNew.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value)
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_innerData = null;
		canGetAwardList = null;
		normalList = null;
	}
}
