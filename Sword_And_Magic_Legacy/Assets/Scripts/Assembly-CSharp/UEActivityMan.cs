using System.Collections.Generic;

public class UEActivityMan
{
	private List<UEActivity> mActivitys = new List<UEActivity>();

	public Dictionary<int, bool> RedPointActivity = new Dictionary<int, bool>();

	public Dictionary<int, bool> RedPointPVPActivity = new Dictionary<int, bool>();

	public UEActivityMan()
	{
		RedPointActivity.Clear();
		RedPointPVPActivity.Clear();
		Init();
	}

	public bool Init()
	{
		mActivitys.Clear();
		List<UIDataActivityInfo> lstActivityInfo = UIDataUtil.GetLstActivityInfo();
		for (int i = 0; i < lstActivityInfo.Count; i++)
		{
			UIDataActivityInfo uIDataActivityInfo = lstActivityInfo[i];
			if (uIDataActivityInfo != null)
			{
				UEActivity item = new UEActivity(uIDataActivityInfo);
				mActivitys.Add(item);
			}
		}
		return true;
	}

	public List<UEActivity> GetActivitys()
	{
		return mActivitys;
	}

	public List<UEActivity> GetActivitysByParentType(ACTIVITY_PARENT_TYPE parentType)
	{
		List<UEActivity> list = new List<UEActivity>();
		for (int i = 0; i < mActivitys.Count; i++)
		{
			if (mActivitys[i].GetParentType() == parentType && (mActivitys[i].IsAlwaysShow() || mActivitys[i].GetActivityOpenState() != ACTIVITY_OPEN_STATE.LOCK))
			{
				list.Add(mActivitys[i]);
			}
		}
		list.Sort(ActivitySort);
		return list;
	}

	private int ActivitySort(UEActivity First, UEActivity Second)
	{
		int activityOpenState = (int)First.GetActivityOpenState();
		int activityOpenState2 = (int)Second.GetActivityOpenState();
		if (activityOpenState != activityOpenState2)
		{
			if (activityOpenState > activityOpenState2)
			{
				return 1;
			}
			return -1;
		}
		if (First.GetShowPriorty() > Second.GetShowPriorty())
		{
			return 1;
		}
		if (First.GetShowPriorty() < Second.GetShowPriorty())
		{
			return -1;
		}
		return 0;
	}

	public UEActivity GetActivityByIndex(int index)
	{
		if (mActivitys != null && index >= 0 && index < mActivitys.Count)
		{
			return mActivitys[index];
		}
		return null;
	}

	public UEActivity GetActivity(int id)
	{
		if (mActivitys != null)
		{
			for (int i = 0; i < mActivitys.Count; i++)
			{
				if (mActivitys[i] != null && mActivitys[i].ActivityID == id)
				{
					return mActivitys[i];
				}
			}
		}
		return null;
	}

	public UEActivity GetActivityByType(ACTIVITY_TYPE activeType)
	{
		if (mActivitys != null)
		{
			for (int i = 0; i < mActivitys.Count; i++)
			{
				if (mActivitys[i] != null && mActivitys[i].GetOpenType() == activeType)
				{
					return mActivitys[i];
				}
			}
		}
		return null;
	}

	public uint GetTraceID(uint taskID = 0u)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return 0u;
		}
		if (taskID == 0)
		{
			return GetTraceIDFromAll();
		}
		UEActivity uEActivity = null;
		int num = 0;
		for (int i = 0; i < mActivitys.Count; i++)
		{
			for (int j = 0; j < 11; j++)
			{
				List<uint> list = mActivitys[i].ArrRelateTasks[j];
				for (int k = 0; k < list.Count; k++)
				{
					if (taskID == list[k])
					{
						uEActivity = mActivitys[i];
						num = j;
						break;
					}
				}
			}
		}
		if (uEActivity != null)
		{
			List<uint> list2 = uEActivity.ArrRelateTasks[num];
			for (int l = 0; l < list2.Count; l++)
			{
				UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(list2[l]);
				if (list2[l] != taskID && hostTaskMan.GetActiveTaskByID(list2[l]) != null && !hostTaskMan.IsTaskComplete(list2[l]) && taskTempByID.canBeShown)
				{
					return list2[l];
				}
			}
			for (int m = 0; m < 11; m++)
			{
				List<uint> list3 = uEActivity.ArrRelateTasks[m];
				for (int n = 0; n < list3.Count; n++)
				{
					UETaskDef.UETask taskTempByID2 = taskMan.GetTaskTempByID(list3[n]);
					if (hostTaskMan.GetActiveTaskByID(list3[n]) != null && !hostTaskMan.IsTaskComplete(list3[n]) && taskTempByID2.canBeShown)
					{
						return list3[n];
					}
				}
			}
			return GetTraceIDFromAll();
		}
		return 0u;
	}

	private uint GetTraceIDFromAll()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return 0u;
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return 0u;
		}
		List<PriotyTask> list = new List<PriotyTask>();
		for (int i = 0; i < mActivitys.Count; i++)
		{
			for (int j = 0; j < 11; j++)
			{
				List<uint> list2 = mActivitys[i].ArrRelateTasks[j];
				for (int k = 0; k < list2.Count; k++)
				{
					PriotyTask priotyTask = new PriotyTask();
					if (hostTaskMan.GetActiveTaskByID(list2[k]) != null && !hostTaskMan.IsTaskComplete(list2[k]) && !hostTaskMan.CanGetTaskAward(list2[k]))
					{
						priotyTask.id = list2[k];
						priotyTask.priority = mActivitys[i].GetPriority();
						list.Add(priotyTask);
					}
				}
			}
		}
		list.Sort(SortByPriority);
		for (int l = 0; l < list.Count; l++)
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(list[l].id);
			if (taskTempByID != null && taskTempByID.canBeShown)
			{
				return list[l].id;
			}
		}
		return 0u;
	}

	public int SortByPriority(PriotyTask item1, PriotyTask item2)
	{
		return (item1.priority <= item2.priority) ? 1 : (-1);
	}

	public void OpenLinkDialog(int taskID)
	{
		int num = -1;
		if (mActivitys == null)
		{
			return;
		}
		for (int i = 0; i < mActivitys.Count; i++)
		{
			UEActivity uEActivity = mActivitys[i];
			for (int j = 0; j < uEActivity.ArrRelateTasks.Length; j++)
			{
				List<uint> list = uEActivity.ArrRelateTasks[j];
				for (int k = 0; k < list.Count; k++)
				{
					if (list[k] == taskID)
					{
						num = i;
						break;
					}
				}
				if (num >= 0)
				{
					break;
				}
			}
			if (num > 0)
			{
				break;
			}
		}
		if (num >= 0 && num < mActivitys.Count && mActivitys[num].GetOpenType() != ACTIVITY_TYPE.NONE)
		{
			OpenByActivity(mActivitys[num]);
		}
	}

	public void OpenByActivity(UEActivity activity)
	{
		UEDungeon dungeon = UEGlobal.GetDungeon();
		switch (activity.GetOpenType())
		{
		case ACTIVITY_TYPE.BOUNTY:
		{
			DlgPanel dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgBountyTask>();
			break;
		}
		case ACTIVITY_TYPE.NORMAL_ACTIVITY:
		{
			DlgActivityInfo dlgActivityInfo = UEGlobal.GetUIMan().OpenDialog<DlgActivityInfo>();
			if (dlgActivityInfo != null)
			{
				dlgActivityInfo.SetCurTaskData(activity);
			}
			break;
		}
		case ACTIVITY_TYPE.LIMIT_ACTIVITY:
		{
			DlgActivityTimeLimit dlgActivityTimeLimit = UEGlobal.GetUIMan().OpenDialog<DlgActivityTimeLimit>();
			if (dlgActivityTimeLimit != null)
			{
				dlgActivityTimeLimit.SetCurTaskData(activity);
			}
			break;
		}
		case ACTIVITY_TYPE.LEAGUE_ACTIVITY:
		{
			DlgLeagueMain dlgLeagueMain = UEGlobal.GetUIMan().OpenDialog<DlgLeagueMain>();
			break;
		}
		case ACTIVITY_TYPE.FESTIVAL:
			UEGlobal.GetUIMan().OpenDialog<DlgActivityFestivalBattle>();
			break;
		case ACTIVITY_TYPE.Vision3V3:
			UEGlobal.GetUIMan().OpenDialog<DlgVision3V3>();
			break;
		case ACTIVITY_TYPE.BATTLE:
			UEGlobal.GetUIMan().OpenDialog<DlgBattle>();
			break;
		case ACTIVITY_TYPE.ARENA_OFFLINE:
			UEGlobal.GetUIMan().OpenDialog<DlgArenaOffLine>();
			break;
		case ACTIVITY_TYPE.ARENA_3V3:
			UEGlobal.GetUIMan().OpenDialog<DlgArena3V3>();
			break;
		case ACTIVITY_TYPE.CHAOS_BATTLE:
			UEGlobal.GetUIMan().OpenDialog<DlgChaosBattle>();
			break;
		case ACTIVITY_TYPE.LEAGUE_WAR:
			UEGlobal.GetUIMan().OpenDialog<DlgLeagueWarInfo>();
			break;
		case ACTIVITY_TYPE.CAMP_BATTLE:
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
			if (hostPlayer != null && campBattleMan != null)
			{
				if (UECampBattleMan.GetHostPlayerCamp() == UECampBattleMan.CAMP_ENUM.NONE_CAMP)
				{
					UEGlobal.GetUIMan().OpenDialog<DlgJoinTheCamp>();
				}
				else
				{
					UEGlobal.GetUIMan().OpenDialog<DlgTheCamp>();
				}
			}
			break;
		}
		case ACTIVITY_TYPE.ACTIVITY_BATTLE:
		case ACTIVITY_TYPE.ACTIVITY_CHAOS_BATTLE:
		{
			DlgActivityBattle dlgActivityBattle = UEGlobal.GetUIMan().OpenDialog<DlgActivityBattle>();
			if (dlgActivityBattle != null)
			{
				dlgActivityBattle.SetCurTaskData(activity);
			}
			break;
		}
		case ACTIVITY_TYPE.ACTIVITY_TOWER:
			UEGlobal.GetUIMan().OpenDialog<DlgHundredTower>();
			break;
		case ACTIVITY_TYPE.ACTIVITY_CHAOSMAZE:
			UEGlobal.GetUIMan().OpenDialog<DlgChaosMaze>();
			break;
		case ACTIVITY_TYPE.ACTIVITY_PLAYERTRANSFORM:
			UEGlobal.GetUIMan().OpenDialog<DlgPlayerTransform>();
			break;
		case ACTIVITY_TYPE.ACTIVITY_APOCALYPSE:
			UEGlobal.GetUIMan().OpenDialog<DlgApocalypseMaze>();
			break;
		}
	}

	public Dictionary<int, bool> GetNewOpen(int oldLv, int newLv, ACTIVITY_PARENT_TYPE parentType)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (mActivitys != null)
		{
			int num = 0;
			for (int i = 0; i < mActivitys.Count; i++)
			{
				if (mActivitys[i].GetParentType() == parentType && mActivitys[i].GetActivityOpenState() != ACTIVITY_OPEN_STATE.LOCK)
				{
					num = mActivitys[i].GetOpenLevel();
					if (num > oldLv && num <= newLv && mActivitys[i].GetActivityOpenState() == ACTIVITY_OPEN_STATE.OPEN)
					{
						dictionary[mActivitys[i].ActivityID] = true;
					}
				}
			}
		}
		return dictionary;
	}

	public void SetNewActivityRedPoint(Dictionary<int, bool> dict)
	{
		RedPointActivity.Clear();
		RedPointActivity = dict;
	}

	public void SetNewPVPActivityRedPoint(Dictionary<int, bool> dict)
	{
		RedPointPVPActivity.Clear();
		RedPointPVPActivity = dict;
	}

	public bool IsAllNewFalse(ACTIVITY_PARENT_TYPE parentType)
	{
		switch (parentType)
		{
		case ACTIVITY_PARENT_TYPE.NORMAL:
		{
			if (RedPointActivity == null)
			{
				return false;
			}
			Dictionary<int, bool>.Enumerator enumerator2 = RedPointActivity.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				if (enumerator2.Current.Value)
				{
					return false;
				}
			}
			break;
		}
		case ACTIVITY_PARENT_TYPE.PVP:
		{
			if (RedPointPVPActivity == null)
			{
				return false;
			}
			Dictionary<int, bool>.Enumerator enumerator = RedPointPVPActivity.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value)
				{
					return false;
				}
			}
			break;
		}
		}
		return true;
	}

	public List<DlgButton> GetActiveRedPoint(ACTIVITY_TYPE activityType)
	{
		List<DlgButton> list = new List<DlgButton>();
		UEActivityMan activityMan = UEGlobal.GetActivityMan();
		if (activityMan == null)
		{
			return list;
		}
		UEActivity activityByType = activityMan.GetActivityByType(activityType);
		if (activityByType == null)
		{
			return list;
		}
		if (activityByType.GetParentType() == ACTIVITY_PARENT_TYPE.NORMAL)
		{
			DlgMainMenu dialog = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog != null)
			{
				list.Add(dialog._activeButton);
			}
			DlgActivityMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgActivityMain>();
			if (dialog2 != null)
			{
				list.Add(dialog2.GetCell(DlgActivityMain.ActivityTab.ACTIVITY_NORMAL));
			}
			DlgActivity dialog3 = UEGlobal.GetUIMan().GetDialog<DlgActivity>();
			if (dialog3 != null)
			{
				DlgActivityCell activityCellByOpenType = dialog3.GetActivityCellByOpenType(activityType);
				if (activityCellByOpenType != null)
				{
					list.Add(activityCellByOpenType);
				}
			}
		}
		else if (activityByType.GetParentType() == ACTIVITY_PARENT_TYPE.NORMAL)
		{
			DlgMainMenu dialog4 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog4 != null)
			{
				list.Add(dialog4.ButtonPVP);
			}
			DlgArenaMain dialog5 = UEGlobal.GetUIMan().GetDialog<DlgArenaMain>();
			if (dialog5 != null)
			{
				list.Add(dialog5.GetTab(DlgArenaMain.TabType.COMPETITIVE));
			}
			DlgArenaChoice dialog6 = UEGlobal.GetUIMan().GetDialog<DlgArenaChoice>();
			if (dialog6 != null)
			{
				DlgActivityCell activityCellByOpenType2 = dialog6.GetActivityCellByOpenType(activityType);
				if (activityCellByOpenType2 != null)
				{
					list.Add(activityCellByOpenType2);
				}
			}
		}
		return list;
	}
}
