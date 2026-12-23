using System.Collections.Generic;

public class UETaskUIMan
{
	public enum TASK_DATELY_TYPE
	{
		ERROR = -1,
		Daily = 0,
		Weekly = 1,
		ALL = 2
	}

	public enum DailyTaskHelpType
	{
		OPEN_UI = 0,
		NAV = 1,
		NONE = 2
	}

	public class DailyTaskParam
	{
		public UIDataDailyTask data;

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
	}

	public TASK_DATELY_TYPE GetTypeByTaskId(uint taskID)
	{
		List<UIDataDailyTask> lstDailyTask = UIDataUtil.GetLstDailyTask();
		for (int i = 0; i < lstDailyTask.Count; i++)
		{
			if (lstDailyTask[i].taskID == taskID)
			{
				return (TASK_DATELY_TYPE)lstDailyTask[i].task_type;
			}
		}
		return TASK_DATELY_TYPE.ERROR;
	}

	public void RefreshData(List<DailyTaskParam> _innerData, List<DailyTaskParam> notFinishedList, TASK_DATELY_TYPE dateType)
	{
		Dictionary<int, UIDataBase> dataDic = UEGlobal.GetUIDataMan().GetDataDic(UIDataType.DailyTask);
		List<UIDataDailyTaskConf> lstDailyTaskConf = UIDataUtil.GetLstDailyTaskConf();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null || dataDic == null || lstDailyTaskConf == null)
		{
			return;
		}
		List<UIDataDailyTask> list = new List<UIDataDailyTask>();
		for (int i = 0; i < lstDailyTaskConf.Count; i++)
		{
			string[] array = lstDailyTaskConf[i].idList.Split(',');
			if (array == null)
			{
				continue;
			}
			UIDataDailyTask uIDataDailyTask = null;
			for (int j = 0; j < array.Length; j++)
			{
				int result = 0;
				if (!int.TryParse(array[j], out result))
				{
					continue;
				}
				UIDataBase value = null;
				if (!dataDic.TryGetValue(result, out value) || value == null)
				{
					continue;
				}
				UIDataDailyTask uIDataDailyTask2 = value as UIDataDailyTask;
				if (uIDataDailyTask2 != null && uIDataDailyTask2.task_type == (int)dateType)
				{
					UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID((uint)uIDataDailyTask2.taskID);
					if (activeTaskByID != null)
					{
						uIDataDailyTask = uIDataDailyTask2;
						break;
					}
				}
			}
			if (uIDataDailyTask != null)
			{
				list.Add(uIDataDailyTask);
			}
		}
		_innerData.Clear();
		notFinishedList.Clear();
		int num = 0;
		for (int k = 0; k < list.Count; k++)
		{
			uint taskID = (uint)list[k].taskID;
			bool flag = hostTaskMan.IsTaskComplete(taskID);
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
			if (taskTempByID == null)
			{
				continue;
			}
			DailyTaskParam dailyTaskParam = new DailyTaskParam();
			dailyTaskParam.data = list[k];
			dailyTaskParam.maxScore = taskTempByID.targetTotalScore;
			dailyTaskParam.name = taskMan.GetTaskNameStringByID(taskTempByID.taskName, taskTempByID.taskId);
			dailyTaskParam.des = list[k].des;
			long num2 = taskTempByID.GetDiamondAwardPoint();
			if (num2 > 0)
			{
				dailyTaskParam.SetAwardValue(AwardType.BindCash, num2, -1L);
			}
			long expAwardPoint = taskTempByID.GetExpAwardPoint();
			if (expAwardPoint > 0)
			{
				dailyTaskParam.SetAwardValue(AwardType.Exp, expAwardPoint, -1L);
			}
			long num3 = taskTempByID.GetVitalityAwardPoint();
			if (num3 > 0)
			{
				dailyTaskParam.SetAwardValue(AwardType.Vitality, num3, -1L);
			}
			long goldAwardPoint = taskTempByID.GetGoldAwardPoint();
			if (goldAwardPoint > 0)
			{
				dailyTaskParam.SetAwardValue(AwardType.Money, goldAwardPoint, -1L);
			}
			List<UETaskDef.TaskItemAward> itemAwards = taskTempByID.GetItemAwards(UEGlobal.GetHostPlayer().Profession, 3);
			for (int l = 0; l < itemAwards.Count; l++)
			{
				dailyTaskParam.SetAwardValue(AwardType.Item, itemAwards[l].count, itemAwards[l].itemId);
			}
			dailyTaskParam.state = 0;
			if (!flag)
			{
				UETaskDef.ActiveTask activeTaskByID2 = hostTaskMan.GetActiveTaskByID(taskID);
				if (activeTaskByID2 != null)
				{
					dailyTaskParam.curScore = activeTaskByID2.GetCurrentScore();
					if (hostTaskMan.CanGetTaskAward(taskID))
					{
						dailyTaskParam.state = 1;
						dailyTaskParam.curScore = dailyTaskParam.maxScore;
					}
				}
			}
			else
			{
				dailyTaskParam.curScore = dailyTaskParam.maxScore;
				if (!string.IsNullOrEmpty(list[k].finished_name))
				{
					dailyTaskParam.name = list[k].finished_name;
				}
				dailyTaskParam.state = 2;
			}
			switch (dailyTaskParam.state)
			{
			case 0:
				notFinishedList.Add(dailyTaskParam);
				break;
			case 1:
				_innerData.Add(dailyTaskParam);
				break;
			case 2:
				num++;
				break;
			}
		}
		_innerData.AddRange(notFinishedList);
	}
}
