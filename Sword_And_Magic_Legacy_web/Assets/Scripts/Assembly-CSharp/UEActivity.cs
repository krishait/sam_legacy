using System;
using System.Collections.Generic;
using UEEngine;

public class UEActivity
{
	public const int BOUNTY_TASK_ACTIVITY_INDEX = 0;

	public const int BLOOD_ARENA_ACTIVTIY_INDEX = 4;

	public const int MAIN_TASK_INDEX = 0;

	public const int RELATE_TASK_MAX_COUNT = 10;

	public const int TOTAL_TASK_COUNT = 11;

	public int ActivityID;

	public List<uint> StateTasks = new List<uint>();

	public List<uint>[] ArrRelateTasks = new List<uint>[11];

	public List<uint>[] ArrRelateTasksPrize = new List<uint>[11];

	private List<string> mPathList;

	private List<uint> mPrizes;

	private List<string> mErrorTips;

	private UIDataActivityInfo mData;

	private List<uint> mRelateChildTasks = new List<uint>();

	private string mBasePath = "Interface&Atlas&Textures&Texture_Activity&";

	public UEActivity(UIDataActivityInfo data)
	{
		mData = data;
		ActivityID = data.id;
		StateTasks.Clear();
		if (!string.IsNullOrEmpty(data.stateTaskID))
		{
			string[] array = data.stateTaskID.Split(',');
			uint result = 0u;
			for (int i = 0; i < array.Length; i++)
			{
				if (uint.TryParse(array[i], out result))
				{
					StateTasks.Add(result);
				}
			}
		}
		mPathList = new List<string>();
		mPathList.Add(data.path1);
		mPathList.Add(data.path2);
		mPathList.Add(data.path3);
		mPathList.Add(data.path4);
		mPathList.Add(data.path5);
		mPathList.Add(data.path6);
		mPathList.Add(data.path7);
		mPathList.Add(data.path8);
		mPathList.Add(data.path9);
		mPathList.Add(data.path10);
		mErrorTips = new List<string>();
		mErrorTips.Add(data.tips1);
		mErrorTips.Add(data.tips2);
		mErrorTips.Add(data.tips3);
		mErrorTips.Add(data.tips4);
		mErrorTips.Add(data.tips5);
		mErrorTips.Add(data.tips6);
		mErrorTips.Add(data.tips7);
		mErrorTips.Add(data.tips8);
		mErrorTips.Add(data.tips9);
		mErrorTips.Add(data.tips10);
		mPrizes = new List<uint>();
		mPrizes.Add(data.prize1);
		mPrizes.Add(data.prize2);
		mPrizes.Add(data.prize3);
		mPrizes.Add(data.prize4);
		mPrizes.Add(data.prize5);
		mPrizes.Add(data.prize6);
		mPrizes.Add(data.prize7);
		mPrizes.Add(data.prize8);
		mPrizes.Add(data.prize9);
		string text = string.Empty;
		string text2 = string.Empty;
		for (int j = 0; j < 11; j++)
		{
			switch (j)
			{
			case 0:
				text = data.mainTaskID;
				text2 = string.Empty;
				break;
			case 1:
				text = data.relateTaskID1;
				text2 = data.relateTaskPrizes1;
				break;
			case 2:
				text = data.relateTaskID2;
				text2 = data.relateTaskPrizes2;
				break;
			case 3:
				text = data.relateTaskID3;
				text2 = data.relateTaskPrizes3;
				break;
			case 4:
				text = data.relateTaskID4;
				text2 = data.relateTaskPrizes4;
				break;
			case 5:
				text = data.relateTaskID5;
				text2 = data.relateTaskPrizes5;
				break;
			case 6:
				text = data.relateTaskID6;
				text2 = data.relateTaskPrizes6;
				break;
			case 7:
				text = data.relateTaskID7;
				text2 = data.relateTaskPrizes7;
				break;
			case 8:
				text = data.relateTaskID8;
				text2 = data.relateTaskPrizes8;
				break;
			case 9:
				text = data.relateTaskID9;
				text2 = data.relateTaskPrizes9;
				break;
			case 10:
				text = data.relateTaskID10;
				text2 = data.relateTaskPrizes10;
				break;
			}
			string[] array2 = text.Split(',');
			if (array2 == null)
			{
				continue;
			}
			ArrRelateTasks[j] = new List<uint>();
			for (int k = 0; k < array2.Length; k++)
			{
				uint result2 = 0u;
				if (uint.TryParse(array2[k], out result2))
				{
					ArrRelateTasks[j].Add(result2);
				}
			}
			string[] array3 = text2.Split(',');
			if (array3 == null)
			{
				continue;
			}
			ArrRelateTasksPrize[j] = new List<uint>();
			for (int l = 0; l < array3.Length; l++)
			{
				uint result3 = 0u;
				if (uint.TryParse(array3[l], out result3))
				{
					ArrRelateTasksPrize[j].Add(result3);
				}
			}
		}
	}

	public string GetActivityName()
	{
		if (mData != null)
		{
			return mData.name;
		}
		return string.Empty;
	}

	public int GetOpenLevel()
	{
		if (mData != null)
		{
			return mData.level;
		}
		return 0;
	}

	public string GetMainTaskDes()
	{
		if (mData != null)
		{
			return mData.mainTaskDes;
		}
		return string.Empty;
	}

	public string GetMainTaskDes1()
	{
		if (mData != null)
		{
			return mData.mainTaskDes1;
		}
		return string.Empty;
	}

	public uint GetDungeonSingleLevel()
	{
		if (mData != null)
		{
			return mData.dungeonSingleLevel;
		}
		return 0u;
	}

	public uint GetDungeonTeamLevel()
	{
		if (mData != null)
		{
			return mData.dungeonTeamLevel;
		}
		return 0u;
	}

	public uint GetSingleDungeonID()
	{
		if (mData != null)
		{
			return mData.dungeonSingleID;
		}
		return 0u;
	}

	public uint GetTeamDungeonID()
	{
		if (mData != null)
		{
			return mData.dungeonTeamID;
		}
		return 0u;
	}

	public uint GetPriority()
	{
		if (mData != null)
		{
			return mData.priority;
		}
		return 0u;
	}

	public float GetShowPriorty()
	{
		if (mData != null)
		{
			return mData.showPriority;
		}
		return 0f;
	}

	public ACTIVITY_PARENT_TYPE GetParentType()
	{
		if (mData != null)
		{
			return (ACTIVITY_PARENT_TYPE)mData.parentType;
		}
		return ACTIVITY_PARENT_TYPE.NONE;
	}

	public bool IsAlwaysShow()
	{
		if (mData != null)
		{
			return mData.alwaysShow;
		}
		return false;
	}

	public string GetTaskIcon(int taskIndex)
	{
		return mPathList[taskIndex];
	}

	public string GetErrorTip(int taskIndex)
	{
		return mErrorTips[taskIndex];
	}

	public uint GetTaskPrize(int taskIndex)
	{
		return mPrizes[taskIndex];
	}

	public bool IsTaskComplete(int activityIndex)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			try
			{
				List<uint> list = ArrRelateTasks[activityIndex];
				for (int i = 0; i < list.Count; i++)
				{
					if (!hostTaskMan.IsTaskComplete(list[i]))
					{
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogError("IsTaskComplete error:" + ex.ToString());
				return true;
			}
		}
		return true;
	}

	public List<uint> GetRelateChildTasks()
	{
		mRelateChildTasks.Clear();
		for (int i = 1; i < 11; i++)
		{
			uint nowUseID = GetNowUseID(i);
			if (nowUseID != 0)
			{
				mRelateChildTasks.Add(nowUseID);
			}
		}
		return mRelateChildTasks;
	}

	public uint GetNowUseID(int index)
	{
		uint activeTaskID = GetActiveTaskID(index);
		if (activeTaskID != 0)
		{
			return activeTaskID;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return 0u;
		}
		activeTaskID = GetReceiveMannuallyTaskID(index);
		if (activeTaskID != 0)
		{
			return activeTaskID;
		}
		activeTaskID = GetLastFinishedTaskID(index);
		if (activeTaskID != 0)
		{
			return activeTaskID;
		}
		if (ArrRelateTasks[index].Count > 0)
		{
			activeTaskID = ArrRelateTasks[index][0];
		}
		return activeTaskID;
	}

	public List<uint> GetRelateTasksPrize(int index)
	{
		if (index >= 0 && index < ArrRelateTasksPrize.Length)
		{
			return ArrRelateTasksPrize[index];
		}
		return null;
	}

	public uint GetReceiveMannuallyTaskID(int index)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return 0u;
		}
		if (index < 0 || index > 10)
		{
			return 0u;
		}
		for (int i = 0; i < ArrRelateTasks[index].Count; i++)
		{
			uint num = ArrRelateTasks[index][i];
			if (hostTaskMan.CheckCanReceiveTaskMannually(num))
			{
				return num;
			}
		}
		return 0u;
	}

	public uint GetActiveTaskID(int index)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return 0u;
		}
		if (index < 0 || index > 10)
		{
			return 0u;
		}
		for (int i = 0; i < ArrRelateTasks[index].Count; i++)
		{
			uint num = ArrRelateTasks[index][i];
			if (hostTaskMan.GetActiveTaskByID(num) != null)
			{
				return num;
			}
		}
		return 0u;
	}

	public uint GetUseStateTaskID()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return 0u;
		}
		for (int i = 0; i < StateTasks.Count; i++)
		{
			if (hostTaskMan.GetActiveTaskByID(StateTasks[i]) != null)
			{
				return StateTasks[i];
			}
		}
		for (int j = 0; j < StateTasks.Count; j++)
		{
			if (hostTaskMan.CheckCanReceiveTaskMannually(StateTasks[j]))
			{
				return StateTasks[j];
			}
		}
		for (int k = 0; k < StateTasks.Count; k++)
		{
			if (hostTaskMan.IsTaskComplete(StateTasks[k]))
			{
				return StateTasks[k];
			}
		}
		return StateTasks[0];
	}

	public uint GetLastFinishedTaskID(int index)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return 0u;
		}
		if (index < 0 || index > 10)
		{
			return 0u;
		}
		int index2 = 0;
		bool flag = false;
		for (int i = 0; i < ArrRelateTasks[index].Count; i++)
		{
			uint taskID = ArrRelateTasks[index][i];
			if (hostTaskMan.IsTaskComplete(taskID))
			{
				index2 = i;
				flag = true;
			}
		}
		if (flag)
		{
			return ArrRelateTasks[index][index2];
		}
		return 0u;
	}

	public List<uint> GetMainList()
	{
		return ArrRelateTasks[0];
	}

	public int GetRelatedColNum()
	{
		int num = 0;
		for (int i = 0; i < 10; i++)
		{
			if (ArrRelateTasks[i + 1].Count == 0 || (ArrRelateTasks[i + 1].Count == 1 && ArrRelateTasks[i + 1][0] == 0))
			{
				num++;
			}
		}
		return 10 - num;
	}

	public ACTIVITY_TYPE GetOpenType()
	{
		if (mData != null)
		{
			return (ACTIVITY_TYPE)mData.openType;
		}
		return ACTIVITY_TYPE.NONE;
	}

	public uint GetWipeOutVipLevel()
	{
		if (mData != null)
		{
			return mData.wipeoutVipLevel;
		}
		return 0u;
	}

	public void CheckShowRedPointNew()
	{
		if (UEGlobal.GetActivityMan() != null && UEGlobal.GetRedPointMan() != null)
		{
			if (UEGlobal.GetActivityMan().RedPointActivity.ContainsKey(ActivityID))
			{
				UEGlobal.GetActivityMan().RedPointActivity[ActivityID] = false;
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Activity, !UEGlobal.GetActivityMan().IsAllNewFalse(ACTIVITY_PARENT_TYPE.NORMAL));
			}
			else if (UEGlobal.GetActivityMan().RedPointPVPActivity.ContainsKey(ActivityID))
			{
				UEGlobal.GetActivityMan().RedPointPVPActivity[ActivityID] = false;
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.PVPActivity, !UEGlobal.GetActivityMan().IsAllNewFalse(ACTIVITY_PARENT_TYPE.PVP));
			}
		}
	}

	public string GetBgSpriteName()
	{
		if (mData != null)
		{
			return mBasePath + mData.bgPath;
		}
		return string.Empty;
	}

	public string GetOpenDes()
	{
		if (mData != null)
		{
			return mData.openDes;
		}
		return string.Empty;
	}

	public string GetPrizeDes()
	{
		if (mData != null)
		{
			return mData.prizeDes;
		}
		return string.Empty;
	}

	public ACTIVITY_OPEN_STATE GetActivityOpenState(bool showTaskErro = false)
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (hostPlayerLevel < GetOpenLevel())
		{
			if (showTaskErro)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ACTIVITY_NOTOPEN"));
			}
			return ACTIVITY_OPEN_STATE.LOCK;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return ACTIVITY_OPEN_STATE.LOCK;
		}
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i < StateTasks.Count; i++)
		{
			if (StateTasks[i] != 0)
			{
				flag2 = false;
				if (hostTaskMan.GetActiveTaskByID(StateTasks[i]) != null || hostTaskMan.CheckCanReceiveTaskMannually(StateTasks[i], showTaskErro, false))
				{
					return ACTIVITY_OPEN_STATE.OPEN;
				}
				if (flag && !hostTaskMan.IsTaskComplete(StateTasks[i]))
				{
					flag = false;
				}
			}
		}
		if (flag2)
		{
			return ACTIVITY_OPEN_STATE.OPEN;
		}
		if (flag)
		{
			return ACTIVITY_OPEN_STATE.FINISH;
		}
		return ACTIVITY_OPEN_STATE.LOCK;
	}

	public static int GetLeagueActivityID()
	{
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			return UEGlobal.GetClientSpecialConf().LeagueActivityID;
		}
		return -1;
	}

	public static int GetLimitTimeActivityID()
	{
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			return UEGlobal.GetClientSpecialConf().LimitTimeActivityID;
		}
		return -1;
	}
}
