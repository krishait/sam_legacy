using System;
using System.Collections.Generic;
using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEHostTask
{
	public enum TaskState
	{
		Invalid = 0,
		NotOnSelf_Unacceptable_NotCompleted = 1,
		NotSelf_Acceptable = 2,
		NotOnSelf_Unacceptable_Completed = 3,
		OnSelf_CanGetPrize = 4,
		OnSelf_CannotGetPrize_Tracing = 5,
		OnSelf_CannotGetPrize_NoTracing = 6,
		OnSelf_CannotGetPrize_CanTracing = 7
	}

	public int WipeoutWeekTaskTime;

	private UETaskDef.ActiveTaskList _activeTaskList = new UETaskDef.ActiveTaskList();

	private UETaskDef.FinishedTaskList _finishedTaskList = new UETaskDef.FinishedTaskList();

	private UETaskDef.TaskFinishCounterMap _finishCntMap = new UETaskDef.TaskFinishCounterMap();

	private List<UETaskDef.TaskFinishCounterEntry> _recentFinishedAchievements = new List<UETaskDef.TaskFinishCounterEntry>();

	private Dictionary<uint, WIPEOUT_WEEK_TASK_CONFIG.TASK_INFO> mWipeOutWeekTaksDic;

	private const int RECENT_ACHIEVEMENT_COUNT = 10;

	private UEActivityMan mActivity;

	private UECounter mCounter;

	public Dictionary<uint, bool> RedPointFeederTaskNew = new Dictionary<uint, bool>();

	public uint mShowMainTaskId;

	private GameObject mTaskSign;

	public bool canRefreshTaskUI { get; set; }

	public UEHostTask()
	{
		canRefreshTaskUI = true;
		RedPointFeederTaskNew.Clear();
		mCounter = new UECounter();
		mCounter.period = 500u;
	}

	public List<UETaskDef.TaskFinishCounterEntry> GetRecentFinishedAchievement()
	{
		return _recentFinishedAchievements;
	}

	public bool IsAchieveIdInXML(uint id)
	{
		Dictionary<int, UIDataBase> dataDic = UEGlobal.GetUIDataMan().GetDataDic(UIDataType.Achievement);
		if (dataDic == null)
		{
			return false;
		}
		Dictionary<int, UIDataBase>.Enumerator enumerator = dataDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UIDataAchievement uIDataAchievement = enumerator.Current.Value as UIDataAchievement;
			if (string.IsNullOrEmpty(uIDataAchievement.included_achievements))
			{
				continue;
			}
			string[] array = uIDataAchievement.included_achievements.Split(',');
			if (array == null)
			{
				continue;
			}
			for (int i = 0; i < array.Length; i++)
			{
				int result = -1;
				if (int.TryParse(array[i], out result) && result == id)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SetTraceBranchTask(uint taskID)
	{
		UETaskDef.ActiveTask activeTaskByID = GetActiveTaskByID(taskID);
		if (activeTaskByID != null && activeTaskByID.taskTID != GetTraceBranchTaskID())
		{
			UEGlobal.GetGame().Config.GameSet.traceBranchTask = taskID;
			DlgFeederTask dialog = UEGlobal.GetUIMan().GetDialog<DlgFeederTask>();
			if (dialog != null)
			{
				dialog.RefreshData();
			}
		}
	}

	public uint GetTraceBranchTaskID()
	{
		return UEGlobal.GetGame().Config.GameSet.traceBranchTask;
	}

	public void SetTraceBountyTask(uint taskID)
	{
		if (UEGlobal.IsFakeBountyTask(taskID))
		{
			return;
		}
		UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(taskID);
		if (taskTempByID != null && taskTempByID.canBeShown)
		{
			UEGlobal.GetGame().Config.GameSet.traceTask = taskID;
			DlgBountyTask dialog = UEGlobal.GetUIMan().GetDialog<DlgBountyTask>();
			if (dialog != null)
			{
				dialog.Refresh();
			}
		}
	}

	public void ResetTraceBranchTask()
	{
		UEGlobal.GetGame().Config.GameSet.traceBranchTask = 0u;
	}

	public uint GetTraceTaskID()
	{
		return UEGlobal.GetGame().Config.GameSet.traceTask;
	}

	public void ResetTraceTask()
	{
		UEGlobal.GetGame().Config.GameSet.traceTask = 0u;
	}

	public bool IsTaskMonster(uint monsterTID)
	{
		if (_activeTaskList != null)
		{
			return _activeTaskList.IsTaskMonster(monsterTID);
		}
		return false;
	}

	private void CalculateEndTime(ref UETaskDef.ActiveTask activeTask)
	{
		if (activeTask == null || activeTask.taskTemp == null || activeTask.taskTemp.timeLimit == 0)
		{
			return;
		}
		if (activeTask.taskTemp.absTime)
		{
			activeTask.endTime = (int)(activeTask.timeStampReceiveTask + activeTask.taskTemp.timeLimit);
			return;
		}
		activeTask.endTime = (int)(activeTask.taskTemp.timeLimit - activeTask.timeUsedOnLastIO) + UEGlobal.GetGame().GetServGMTTime();
		if (activeTask.endTime < 0)
		{
			activeTask.endTime = 0;
		}
	}

	public void OnCmdActiveTaskList(UEGSS2CTaskList cmd)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return;
		}
		if (_activeTaskList == null)
		{
			_activeTaskList = new UETaskDef.ActiveTaskList();
		}
		_activeTaskList.Clear();
		for (int i = 0; i < cmd._taskList.Count; i++)
		{
			InfoTask infoTask = cmd._taskList[i];
			if (taskMan.GetTaskTempByID(infoTask.taskTID) == null)
			{
				UELogMan.LogError("task template cann't find the right task data,id = " + infoTask.taskTID);
				continue;
			}
			UETaskDef.ActiveTask activeTask = new UETaskDef.ActiveTask(infoTask.taskTID);
			activeTask.taskState = infoTask.taskState;
			activeTask.quality = infoTask.quality;
			activeTask.timeStampReceiveTask = infoTask.timeStampReceiveTask;
			activeTask.timeStampLastIO = infoTask.timeStampLastIO;
			activeTask.timeUsedOnLastIO = infoTask.timeUsedOnLastIO;
			activeTask.timeLimit = infoTask.timeLimit;
			activeTask.finishedSubTargetList = infoTask.finishedSubTargetList;
			activeTask.NPCID = infoTask.NPCID;
			activeTask.subTargetIDList = infoTask.subTargetIDList;
			activeTask.summonedUniteList = infoTask.summonedUniteList;
			activeTask.slotNumMap = infoTask.slotNumMap;
			_activeTaskList.AddActiveTask(activeTask);
			CalculateEndTime(ref activeTask);
			if (activeTask.IsRenameTask() && !activeTask.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_SUCCESS))
			{
				UEGlobal.GetUIMan().OpenDialog<DlgHostRename>();
				SDKMan.GetInstance().SendTuneSDKEvent("tutorial_complete");
			}
		}
		_activeTaskList.InitAwardTaskData(cmd._achievementList);
		if (taskMan != null && !UEGlobal.GetServerListMan().IsCrossServer(UEGlobal.GetSession().curSever.OrigClusterId) && !UEPlayerUtil.IsHostInSpecialMapForbidShowTaskFinish())
		{
			for (int j = 0; j < cmd._achievementList.Count; j++)
			{
				UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(cmd._achievementList[j]);
				if (taskTempByID != null && taskTempByID.canBeShown && !UEGlobal.IsServerCentral() && IsAchieveIdInXML(cmd._achievementList[j]))
				{
					DlgTaskComplete dlgTaskComplete = UEGlobal.GetUIMan().OpenDialog<DlgTaskComplete>();
					if (dlgTaskComplete != null)
					{
						dlgTaskComplete.ShowTaskComplte(taskTempByID.taskId);
					}
				}
			}
		}
		for (int k = 0; k < cmd._bountyFinishState.Count; k++)
		{
			_activeTaskList.AddBountyFinishData(cmd._bountyFinishState[k].taskID, cmd._bountyFinishState[k].quality, cmd._bountyFinishState[k].subTargetIndex);
		}
		_finishedTaskList.InitData(cmd._finishedTaskList.taskCount, cmd._finishedTaskList.arrBitset);
		_recentFinishedAchievements.Clear();
		for (int l = 0; l < cmd._taskFinishCounterInfo.count; l++)
		{
			UETaskDef.TaskFinishCounterEntry taskFinishCounterEntry = _finishCntMap.SearchOrCreate(cmd._taskFinishCounterInfo.dataList[l].groupID);
			if (taskFinishCounterEntry == null)
			{
				continue;
			}
			taskFinishCounterEntry.updateTime = cmd._taskFinishCounterInfo.dataList[l].updateTime;
			taskFinishCounterEntry.timeStampComplete = cmd._taskFinishCounterInfo.dataList[l].timeStampComplete;
			taskFinishCounterEntry.finishCount = cmd._taskFinishCounterInfo.dataList[l].finishCount;
			taskFinishCounterEntry.timeStampDeliver = cmd._taskFinishCounterInfo.dataList[l].timeStampDeliver;
			uint achievementID = 0u;
			if (taskMan == null || !taskMan.IsGroupIDPointToAchievementTask((int)cmd._taskFinishCounterInfo.dataList[l].groupID, ref achievementID))
			{
				continue;
			}
			UETaskDef.UETask taskTempByID2 = taskMan.GetTaskTempByID(achievementID);
			if (taskTempByID2 == null || !taskTempByID2.canBeShown)
			{
				continue;
			}
			if (_recentFinishedAchievements.Count < 10)
			{
				_recentFinishedAchievements.Add(taskFinishCounterEntry);
				if (_recentFinishedAchievements.Count == 10)
				{
					SortRecentAchievementList();
				}
			}
			else if (_recentFinishedAchievements.Count == 10)
			{
				HandleNewFinishedAchievement(taskFinishCounterEntry);
			}
		}
		DlgMainTask dialog = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
		if (dialog != null)
		{
			dialog.RefreshTaskData();
		}
		if (!CheckSetTraceBountyTask())
		{
			SetActivityOnTrace();
		}
		UIUnlockMan.GetInstance().CheckLock();
	}

	public void SetActivityOnTrace(uint taskID = 0u)
	{
		if (mActivity == null)
		{
			mActivity = new UEActivityMan();
		}
		if (mActivity.GetTraceID(taskID) != 0)
		{
			UEGlobal.GetGame().Config.GameSet.traceTask = mActivity.GetTraceID(taskID);
		}
	}

	public bool CheckSetTraceBountyTask()
	{
		UETaskDef.ActiveTask activeTaskByID = GetActiveTaskByID(UEGlobal.GetGame().Config.GameSet.traceTask);
		if (activeTaskByID != null)
		{
			return false;
		}
		List<uint> list = new List<uint>();
		int hostAdventureLv = UEGlobal.GetHostAdventureLv();
		List<UIDataBountyTaskFake> lstBountyTaskFake = UIDataUtil.GetLstBountyTaskFake();
		if (lstBountyTaskFake != null)
		{
			for (int i = 0; i < lstBountyTaskFake.Count; i++)
			{
				if (lstBountyTaskFake[i].adventureLV == hostAdventureLv)
				{
					list.Add((uint)lstBountyTaskFake[i].taskId);
				}
			}
		}
		if (list.Count < 1)
		{
			List<UIDataBountyTask> lstBountyTask = UIDataUtil.GetLstBountyTask();
			if (lstBountyTask != null)
			{
				for (int j = 0; j < lstBountyTask.Count; j++)
				{
					list.Add((uint)lstBountyTask[j].taskID);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (!IsTaskComplete(list[k]))
				{
					UETaskDef.ActiveTask activeTaskByID2 = GetActiveTaskByID(list[k]);
					if (activeTaskByID2 != null && !CanGetTaskAward(list[k]))
					{
						SetTraceBountyTask(list[k]);
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private bool IsEntryInRecentFinishedAchievements(UETaskDef.TaskFinishCounterEntry entry)
	{
		for (int i = 0; i < _recentFinishedAchievements.Count; i++)
		{
			if (_recentFinishedAchievements[i] == entry)
			{
				return true;
			}
		}
		return false;
	}

	private void SortRecentAchievementList()
	{
		if (_recentFinishedAchievements == null)
		{
			return;
		}
		for (int i = 0; i < _recentFinishedAchievements.Count - 1; i++)
		{
			for (int j = 0; j < _recentFinishedAchievements.Count - 1 - i; j++)
			{
				if (_recentFinishedAchievements[j].timeStampDeliver < _recentFinishedAchievements[j + 1].timeStampDeliver)
				{
					UETaskDef.TaskFinishCounterEntry value = _recentFinishedAchievements[j + 1];
					_recentFinishedAchievements[j + 1] = _recentFinishedAchievements[j];
					_recentFinishedAchievements[j] = value;
				}
			}
		}
	}

	private void HandleNewFinishedAchievement(UETaskDef.TaskFinishCounterEntry newEntry)
	{
		if (_recentFinishedAchievements == null)
		{
			return;
		}
		if (_recentFinishedAchievements.Count > 0)
		{
			for (int i = 0; i < _recentFinishedAchievements.Count; i++)
			{
				if (_recentFinishedAchievements[i].timeStampComplete < newEntry.timeStampComplete)
				{
					_recentFinishedAchievements.Insert(i, newEntry);
					if (_recentFinishedAchievements.Count > 10)
					{
						_recentFinishedAchievements.RemoveAt(_recentFinishedAchievements.Count - 1);
					}
					return;
				}
			}
			if (_recentFinishedAchievements.Count < 10)
			{
				_recentFinishedAchievements.Add(newEntry);
			}
		}
		else
		{
			_recentFinishedAchievements.Add(newEntry);
		}
	}

	public void OnCmdVARTaskData(UEGSS2CTaskVARData cmd)
	{
		bool flag = false;
		uint taskTID = 0u;
		switch (cmd.taskBase.reason)
		{
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_NEW:
		{
			if (cmd.notifyNewTask == null)
			{
				break;
			}
			UETaskMan taskMan2 = UEGlobal.GetTaskMan();
			if (taskMan2 == null)
			{
				return;
			}
			UETaskDef.UETask taskTempByID2 = taskMan2.GetTaskTempByID(cmd.taskBase.id);
			if (taskTempByID2 == null)
			{
				UELogMan.LogError("task template cann't find the right task data,id = " + cmd.taskBase.id);
				return;
			}
			SDKMan.GetInstance().DataBreakPoint("Game_Task_Accept", string.Format("type:{0} id:{1}", taskTempByID2.taskType.ToString(), cmd.taskBase.id.ToString()));
			GROWTHY_ACHIEVEMENT_CAT cat = GROWTHY_ACHIEVEMENT_CAT.DEFAULT;
			if (taskTempByID2.taskType == UETaskDef.TaskType.TASK_DAILY)
			{
				cat = GROWTHY_ACHIEVEMENT_CAT.DAILY;
			}
			UEGrowthyMan.SendGrowthyAchievementEvent(GROWTHY_ACHIEVEMENT_TAG.QUEST, cat, taskTempByID2.taskName.ToString(), taskTempByID2.taskId);
			if (UEGlobal.GetHelpMan() != null)
			{
				UEGlobal.GetHelpMan().OnHelpEvent(1, (int)cmd.taskBase.id);
			}
			UETaskDef.ActiveTask activeTask = new UETaskDef.ActiveTask(cmd.taskBase.id);
			activeTask.timeStampReceiveTask = cmd.notifyNewTask.curTime;
			activeTask.quality = cmd.notifyNewTask.quality;
			activeTask.taskState = 0;
			for (int i = 0; i < cmd.notifyNewTask.subTags.size; i++)
			{
				activeTask.subTargetIDList.Add(cmd.notifyNewTask.subTags.tagsIndex[i]);
			}
			CalculateEndTime(ref activeTask);
			_activeTaskList.AddActiveTask(activeTask);
			if (activeTask.IsRenameTask())
			{
				UEGlobal.GetUIMan().OpenDialog<DlgHostRename>();
			}
			activeTask.HandleNewTaskOpertation();
			if (activeTask.taskTemp.forceTrace)
			{
				if (activeTask.taskTemp.IsKeyTask() || activeTask.taskTemp.IsBranch())
				{
					SetTraceBranchTask(activeTask.taskTID);
				}
				else if (!activeTask.taskTemp.IsRegionTask())
				{
					SetTraceBountyTask(activeTask.taskTID);
				}
			}
			if (activeTask.taskTemp.IsBounty())
			{
				if (_activeTaskList != null && _activeTaskList.GetBountyFinishState(cmd.taskBase.id) != null)
				{
					_activeTaskList.CleanBountyFinishState(cmd.taskBase.id);
				}
				flag = true;
				taskTID = activeTask.taskTID;
				CheckSetTraceBountyTask();
				DlgBountyTask dialog12 = UEGlobal.GetUIMan().GetDialog<DlgBountyTask>();
				if (dialog12 != null)
				{
					dialog12.ServerRefreshCallBack(activeTask.taskTID);
				}
			}
			else if (activeTask.taskTemp.IsAdventure())
			{
				flag = true;
				taskTID = activeTask.taskTID;
				CheckSetTraceBountyTask();
			}
			else if (activeTask.taskTemp.IsKeyTask() || activeTask.taskTemp.IsBranch())
			{
				DlgMainTask dialog13 = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
				if (dialog13 != null)
				{
					dialog13.ShowNewTip();
				}
				DlgFeederTask dialog14 = UEGlobal.GetUIMan().GetDialog<DlgFeederTask>();
				if (dialog14 != null)
				{
					dialog14.RefreshData();
				}
				if (UEGlobal.GetRedPointMan() != null && activeTask.taskTemp.canBeShown && activeTask.taskTemp.IsBranch())
				{
					List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
					int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
					if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && !UEGlobal.IsLimited(lstRedPointLevel[0].task_limit))
					{
						RedPointFeederTaskNew[cmd.taskBase.id] = true;
						UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.FeederTask, true);
					}
				}
			}
			if (activeTask != _activeTaskList.GetActiveMainTask() && activeTask != _activeTaskList.GetActiveRegionTask())
			{
				break;
			}
			DlgMainTask dialog15 = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
			if (!(dialog15 != null))
			{
				break;
			}
			DlgMainTask.TaskAniParam taskAniParam = new DlgMainTask.TaskAniParam();
			taskAniParam.aniType = DlgMainTask.TaskAniType.TASK_RECEIVE;
			taskAniParam.taskTID = cmd.taskBase.id;
			dialog15.PlayTaskAni(taskAniParam);
			UERobot robot = UEGlobal.GetRobot();
			if (robot == null || !robot.IsRunning() || !robot.IsSourceFromMannual() || activeTask.IsTaskHelpTransInstance())
			{
				break;
			}
			if (!UEPlayerUtil.IsHostInInstance() && !UEPlayerUtil.IsHostInChaosMazeMap())
			{
				if (activeTask.taskTemp.IsKeyTask())
				{
					UETaskUtil.HandleTaskHelpOperation(cmd.taskBase.id);
				}
			}
			else if (activeTask.taskTemp.IsRegionTask())
			{
				UETaskUtil.HandleTaskHelpOperation(cmd.taskBase.id);
			}
			break;
		}
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_SLOT_SET_NUM:
		{
			if (cmd.notifySlotSetNum == null)
			{
				break;
			}
			UETaskDef.ActiveTask activeTaskByID6 = GetActiveTaskByID(cmd.taskBase.id);
			if (activeTaskByID6 != null)
			{
				if (activeTaskByID6.slotNumMap.ContainsKey(cmd.notifySlotSetNum.slotID))
				{
					activeTaskByID6.slotNumMap[cmd.notifySlotSetNum.slotID] = cmd.notifySlotSetNum.slotNum;
				}
				else
				{
					activeTaskByID6.slotNumMap.Add(cmd.notifySlotSetNum.slotID, cmd.notifySlotSetNum.slotNum);
				}
				flag = true;
				taskTID = activeTaskByID6.taskTID;
			}
			break;
		}
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_GIVE_UP:
		{
			UETaskDef.ActiveTask activeTaskByID2 = GetActiveTaskByID(cmd.taskBase.id);
			if (activeTaskByID2 != null)
			{
				_activeTaskList.RemoveActiveTask(activeTaskByID2);
			}
			break;
		}
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_COMPLETE:
		{
			UETaskDef.ActiveTask activeTaskByID4 = GetActiveTaskByID(cmd.taskBase.id);
			if (activeTaskByID4 == null)
			{
				break;
			}
			SDKMan.GetInstance().DataBreakPoint("Game_Task_Clear", string.Format("type:{0} id:{1}", activeTaskByID4.taskTemp.taskType.ToString(), cmd.taskBase.id.ToString()));
			if (UEDistrictConf.IsJapanBreakPoint())
			{
				UEJapanUtil.ReportTaskComplete(cmd.taskBase.id);
			}
			List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
			for (int j = 0; j < lstMount.Count; j++)
			{
				UIDataMount uIDataMount = lstMount[j];
				MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig(uIDataMount.tid);
				if (mountConfig != null)
				{
					if (mountConfig.id == 2367 && mountConfig.unlock_req_mount_task_id1 == activeTaskByID4.taskTID && UEGlobal.GetQuickActionMan() != null)
					{
						UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.MOUNT_UNLOCK, mountConfig.id);
					}
					if (mountConfig.time_limit_active_task_tid == activeTaskByID4.taskTID && UEGlobal.GetQuickActionMan() != null)
					{
						UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.MOUNT_TIME_LIMIT_ACTIVE, mountConfig.id);
						break;
					}
				}
			}
			if (!activeTaskByID4.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_SUCCESS))
			{
				flag = true;
				taskTID = activeTaskByID4.taskTID;
				activeTaskByID4.HandleTaskFailedOperation();
				_activeTaskList.RemoveActiveTask(activeTaskByID4);
				break;
			}
			if (cmd.taskBase.id == 214)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("af_success", "succed");
				string value = UEGlobal.GetSession().curSever.ServerClusterId.ToString();
				string value2 = UEGlobal.GetSession().CharacterID.ToString();
				string uid = SDKMan.GetInstance().uid;
				dictionary.Add("af_server", value);
				dictionary.Add("af_account", uid);
				dictionary.Add("af_char", value2);
				SDKMan.GetInstance().AnalyticsTask("NewBie", dictionary);
			}
			if (UEGlobal.GetHelpMan() != null)
			{
				UEGlobal.GetHelpMan().OnHelpEvent(2, (int)cmd.taskBase.id);
			}
			if (activeTaskByID4.taskTemp.needRecord)
			{
				_finishedTaskList.SetTaskFinish(cmd.taskBase.id, true);
			}
			if (activeTaskByID4.taskTemp.IsAchievement())
			{
				if (activeTaskByID4.taskTemp.DoNeedClientGetAward())
				{
					_activeTaskList.AddAwardTask(cmd.taskBase.id);
				}
				UEGrowthyMan.SendGrowthyAchievementEvent(GROWTHY_ACHIEVEMENT_TAG.ACHIEVEMENT, GROWTHY_ACHIEVEMENT_CAT.EXPERIENCE, activeTaskByID4.taskTemp.taskName.ToString(), activeTaskByID4.taskTemp.taskId);
			}
			_activeTaskList.RemoveActiveTask(activeTaskByID4);
			activeTaskByID4.HandleTaskCompleteOperation();
			if (activeTaskByID4.IsRenameTask())
			{
				DlgHostRename dialog16 = UEGlobal.GetUIMan().GetDialog<DlgHostRename>();
				if (dialog16 != null)
				{
					dialog16.Close();
				}
			}
			if (activeTaskByID4.taskTemp.IsAchievement())
			{
				if (!UEGlobal.IsServerCentral() && !UEGlobal.GetServerListMan().IsCrossServer(UEGlobal.GetSession().curSever.OrigClusterId) && !UEPlayerUtil.IsHostInSpecialMapForbidShowTaskFinish() && activeTaskByID4.taskTemp.canBeShown && IsAchieveIdInXML(activeTaskByID4.taskTemp.taskId))
				{
					DlgTaskComplete dlgTaskComplete = UEGlobal.GetUIMan().OpenDialog<DlgTaskComplete>();
					if (dlgTaskComplete != null)
					{
						dlgTaskComplete.ShowTaskComplte(activeTaskByID4.taskTemp.taskId);
					}
				}
				DlgAdventureAchieve dialog17 = UEGlobal.GetUIMan().GetDialog<DlgAdventureAchieve>();
				if (dialog17 != null)
				{
					dialog17.AchievementDataUpdateCallBack(cmd.taskBase.id);
				}
			}
			else if (activeTaskByID4.taskTemp.IsAdventure())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ADVENTURE_COMPLETE"), DlgTipMan.MessageType.SPECIAL);
				DlgAdventureLevel dialog18 = UEGlobal.GetUIMan().GetDialog<DlgAdventureLevel>();
				if (dialog18 != null)
				{
					dialog18.RefreshTaskCell(cmd.taskBase.id, true);
				}
			}
			else if (activeTaskByID4.taskTemp.IsBounty())
			{
				if (UEGlobal.GetGame().Config.GameSet.traceTask == activeTaskByID4.taskTID && !CheckSetTraceBountyTask())
				{
					SetActivityOnTrace();
				}
				if (activeTaskByID4.subTargetIDList.Count >= 1)
				{
					_activeTaskList.AddBountyFinishData(activeTaskByID4.taskTID, activeTaskByID4.quality, activeTaskByID4.subTargetIDList[0]);
				}
				else
				{
					UELogMan.LogError("bounty task do not have any sub target!");
				}
				DlgBountyTask dialog19 = UEGlobal.GetUIMan().GetDialog<DlgBountyTask>();
				if (dialog19 != null)
				{
					dialog19.ServerFinishedCallBack(cmd.taskBase.id);
				}
			}
			else if (activeTaskByID4.taskTemp.IsActivity())
			{
				DlgActivityInfo dialog20 = UEGlobal.GetUIMan().GetDialog<DlgActivityInfo>();
				if (dialog20 != null)
				{
					dialog20.RefreshActivity();
				}
				DlgActivityTimeLimit dialog21 = UEGlobal.GetUIMan().GetDialog<DlgActivityTimeLimit>();
				if (dialog21 != null)
				{
					dialog21.RefreshActivity();
				}
				DlgLeagueActivity dialog22 = UEGlobal.GetUIMan().GetDialog<DlgLeagueActivity>();
				if (dialog22 != null)
				{
					dialog22.RefreshActivity();
				}
				if (UEGlobal.GetGame().Config.GameSet.traceTask == activeTaskByID4.taskTID)
				{
					SetActivityOnTrace(activeTaskByID4.taskTID);
				}
				DlgLeagueDonation dialog23 = UEGlobal.GetUIMan().GetDialog<DlgLeagueDonation>();
				if (dialog23 != null && (activeTaskByID4.taskTID == 736 || activeTaskByID4.taskTID == 884 || activeTaskByID4.taskTID == 885))
				{
					dialog23.RefreshTimes();
				}
				DlgActivityInfo dialog24 = UEGlobal.GetUIMan().GetDialog<DlgActivityInfo>();
				if (dialog24 != null && activeTaskByID4.taskTID == 1382)
				{
					dialog24.RefreshActivity();
				}
			}
			else if (activeTaskByID4.taskTemp.IsBranch() || activeTaskByID4.taskTemp.IsKeyTask())
			{
				UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
				if (hostTaskMan != null && hostTaskMan.GetTraceBranchTaskID() == activeTaskByID4.taskTID)
				{
					hostTaskMan.ResetTraceBranchTask();
				}
				DlgFeederTask dialog25 = UEGlobal.GetUIMan().GetDialog<DlgFeederTask>();
				if (dialog25 != null)
				{
					dialog25.RefreshData();
				}
			}
			if (UEGlobal.IsFakeBountyTask(cmd.taskBase.id))
			{
				if (UEGlobal.GetGame().Config.GameSet.traceTask == activeTaskByID4.taskTID)
				{
					CheckSetTraceBountyTask();
				}
				DlgBountyTask dialog26 = UEGlobal.GetUIMan().GetDialog<DlgBountyTask>();
				if (dialog26 != null)
				{
					dialog26.ServerFinishedCallBack(cmd.taskBase.id);
				}
			}
			UIUnlockMan.GetInstance().CheckLock();
			UEPreviewPush previewPush = UEGlobal.GetPreviewPush();
			if (previewPush != null)
			{
				previewPush.TriggerPush(UEPreviewPush.TRIGGER_TYPE.TRIGGER_COMPLETE_TASK, (int)cmd.taskBase.id);
			}
			break;
		}
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_COMPLETE_AWARD:
		{
			UETaskMan taskMan3 = UEGlobal.GetTaskMan();
			if (taskMan3 == null)
			{
				return;
			}
			UETaskDef.UETask taskTempByID3 = taskMan3.GetTaskTempByID(cmd.taskBase.id);
			if (taskTempByID3 == null)
			{
				return;
			}
			_activeTaskList.RemoveAwardTask(cmd.taskBase.id);
			if (taskTempByID3.IsAchievement())
			{
				DlgAdventureAchieve dialog30 = UEGlobal.GetUIMan().GetDialog<DlgAdventureAchieve>();
				if (dialog30 != null)
				{
					dialog30.AchievementDataUpdateCallBack(cmd.taskBase.id);
				}
			}
			if (taskTempByID3.IsBranch() || taskTempByID3.IsKeyTask())
			{
				DlgFeederTask dialog31 = UEGlobal.GetUIMan().GetDialog<DlgFeederTask>();
				if (dialog31 != null)
				{
					dialog31.RefreshData();
				}
			}
			break;
		}
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_ERROR_CODE:
			if (cmd.notifyTaskError != null)
			{
				NotifyTaskError((UETaskDef.TaskErrorCode)cmd.notifyTaskError.errCode);
			}
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_FINISHED:
		{
			if (cmd.notifyTaskFinished == null)
			{
				break;
			}
			UETaskDef.ActiveTask activeTaskByID7 = GetActiveTaskByID(cmd.taskBase.id);
			if (activeTaskByID7 == null)
			{
				break;
			}
			UERobot robot2 = UEGlobal.GetRobot();
			if (robot2 != null)
			{
				robot2.EndForTask(cmd.taskBase.id);
			}
			activeTaskByID7.taskState = cmd.notifyTaskFinished.state;
			if (activeTaskByID7.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_SUCCESS))
			{
				SDKMan.GetInstance().DataBreakPoint("Game_Task_Success", string.Format("type:{0} id:{1}", activeTaskByID7.taskTemp.taskType.ToString(), cmd.taskBase.id.ToString()));
				if ((activeTaskByID7.taskTemp.IsKeyTask() || activeTaskByID7.taskTemp.IsRegionTask()) && activeTaskByID7.taskTemp.canBeShown)
				{
					DlgMainTask dialog27 = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
					if (dialog27 != null)
					{
						DlgMainTask.TaskAniParam taskAniParam2 = new DlgMainTask.TaskAniParam();
						taskAniParam2.aniType = DlgMainTask.TaskAniType.TASK_FINISHED;
						taskAniParam2.taskTID = cmd.taskBase.id;
						dialog27.PlayTaskAni(taskAniParam2);
					}
				}
				if (activeTaskByID7.taskTemp.IsDaily())
				{
					if (!UEGlobal.IsServerCentral() && !UEGlobal.GetServerListMan().IsCrossServer(UEGlobal.GetSession().curSever.OrigClusterId) && !UEPlayerUtil.IsHostInSpecialMapForbidShowTaskFinish())
					{
						DlgTaskComplete dlgTaskComplete2 = UEGlobal.GetUIMan().OpenDialog<DlgTaskComplete>();
						if (dlgTaskComplete2 != null)
						{
							dlgTaskComplete2.ShowTaskComplte(activeTaskByID7.taskTemp.taskId);
						}
					}
				}
				else if (activeTaskByID7.taskTemp.IsAdventure())
				{
					DlgAdventureLevel dialog28 = UEGlobal.GetUIMan().GetDialog<DlgAdventureLevel>();
					if (dialog28 != null)
					{
						dialog28.RefreshTaskCell(cmd.taskBase.id);
					}
					if (UEGlobal.GetQuickActionMan() != null)
					{
						UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.UPGRADE_ADVENTURE, cmd.taskBase.id);
					}
				}
				else if (activeTaskByID7.taskTemp.IsBounty() && GetTraceTaskID() == activeTaskByID7.taskTID)
				{
					flag = true;
					taskTID = activeTaskByID7.taskTID;
				}
				else if ((activeTaskByID7.taskTemp.IsBranch() || activeTaskByID7.taskTemp.IsKeyTask()) && GetTraceBranchTaskID() == activeTaskByID7.taskTID)
				{
					flag = true;
					taskTID = activeTaskByID7.taskTID;
					DlgFeederTask dialog29 = UEGlobal.GetUIMan().GetDialog<DlgFeederTask>();
					if (dialog29 != null)
					{
						dialog29.RefreshData();
					}
				}
			}
			else
			{
				SDKMan.GetInstance().DataBreakPoint("Game_Task_Failed", string.Format("type:{0} id:{1}", activeTaskByID7.taskTemp.taskType.ToString(), cmd.taskBase.id.ToString()));
			}
			break;
		}
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_SUB_FINISHED:
			if (cmd.notifySubTargetFinished != null)
			{
				UETaskDef.ActiveTask activeTaskByID5 = GetActiveTaskByID(cmd.taskBase.id);
				if (activeTaskByID5 != null)
				{
					activeTaskByID5.SetSubTargetFinishedState(cmd.notifySubTargetFinished.subTargetIdx);
					activeTaskByID5.HandleSubTargetCompleteOperation((int)cmd.notifySubTargetFinished.subTargetIdx);
					flag = true;
					taskTID = activeTaskByID5.taskTID;
				}
			}
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_PROTECT_OBJ:
			if (cmd.notifyProtectObj != null)
			{
				UETaskDef.ActiveTask activeTaskByID3 = GetActiveTaskByID(cmd.taskBase.id);
				if (activeTaskByID3 != null)
				{
					activeTaskByID3.NPCID = cmd.notifyProtectObj.objID;
				}
			}
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_REMOVE_FINISH_RECORD:
			_finishedTaskList.RemoveTask(cmd.taskBase.id);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_FINISH_TIME:
		{
			if (cmd.notifyFinishTime == null)
			{
				break;
			}
			UETaskDef.ActiveTask activeTaskByID = GetActiveTaskByID(cmd.taskBase.id);
			if (activeTaskByID != null && (activeTaskByID.taskTemp.IsBounty() || activeTaskByID.taskTemp.IsDaily() || activeTaskByID.taskTemp.IsActivity() || activeTaskByID.taskTemp.IsTreature() || activeTaskByID.taskTemp.IsBranch()))
			{
				_activeTaskList.RemoveActiveTask(activeTaskByID);
			}
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan != null)
			{
				int groupOrderIDByTaskID = taskMan.GetGroupOrderIDByTaskID(cmd.taskBase.id);
				if (groupOrderIDByTaskID >= 0)
				{
					UETaskDef.TaskFinishCounterEntry taskFinishCounterEntry = _finishCntMap.SearchOrCreate((uint)groupOrderIDByTaskID);
					if (taskFinishCounterEntry != null)
					{
						taskFinishCounterEntry.timeStampComplete = cmd.notifyFinishTime.timeStampComplete;
						taskFinishCounterEntry.finishCount = cmd.notifyFinishTime.finishCount;
						taskFinishCounterEntry.timeStampDeliver = cmd.notifyFinishTime.timeStampDeliver;
						taskFinishCounterEntry.updateTime = cmd.notifyFinishTime.updateTime;
						UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(cmd.taskBase.id);
						if (taskTempByID != null && taskTempByID.IsAchievement() && taskTempByID.canBeShown)
						{
							if (IsEntryInRecentFinishedAchievements(taskFinishCounterEntry))
							{
								SortRecentAchievementList();
							}
							else
							{
								HandleNewFinishedAchievement(taskFinishCounterEntry);
							}
						}
						if (taskTempByID.IsActivity())
						{
							DlgActivityInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgActivityInfo>();
							if (dialog != null)
							{
								dialog.RefreshActivity();
							}
							DlgActivityTimeLimit dialog2 = UEGlobal.GetUIMan().GetDialog<DlgActivityTimeLimit>();
							if (dialog2 != null)
							{
								dialog2.RefreshActivity();
							}
							DlgLeagueActivity dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLeagueActivity>();
							if (dialog3 != null)
							{
								dialog3.RefreshActivity();
							}
							if (taskMan.GetGroupOrderIDByTaskID(cmd.taskBase.id) == taskMan.GetGroupOrderIDByTaskID(UEGlobal.GetGame().Config.GameSet.traceTask) || UEGlobal.GetGame().Config.GameSet.traceTask == cmd.taskBase.id)
							{
								SetActivityOnTrace(UEGlobal.GetGame().Config.GameSet.traceTask);
							}
						}
					}
				}
			}
			DlgDailyTask dialog4 = UEGlobal.GetUIMan().GetDialog<DlgDailyTask>();
			if (dialog4 != null)
			{
				dialog4.RefreshData(UETaskUIMan.TASK_DATELY_TYPE.Daily);
			}
			DlgWeeklyTask dialog5 = UEGlobal.GetUIMan().GetDialog<DlgWeeklyTask>();
			if (dialog5 != null)
			{
				dialog5.RefreshData(UETaskUIMan.TASK_DATELY_TYPE.Weekly);
			}
			DlgMainMenu dialog6 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog6 != null)
			{
				dialog6.RefreshDailyTaskState();
			}
			DlgStrengthPoint dialog7 = UEGlobal.GetUIMan().GetDialog<DlgStrengthPoint>();
			if (dialog7 != null)
			{
				dialog7.RefreshDailyTaskState();
			}
			DlgMidas dialog8 = UEGlobal.GetUIMan().GetDialog<DlgMidas>();
			if (dialog8 != null)
			{
				dialog8.RefreshDailyTaskState();
			}
			DlgBountyTask dialog9 = UEGlobal.GetUIMan().GetDialog<DlgBountyTask>();
			if (dialog9 != null)
			{
				dialog9.Refresh();
			}
			DlgFeederTask dialog10 = UEGlobal.GetUIMan().GetDialog<DlgFeederTask>();
			if (dialog10 != null)
			{
				dialog10.RefreshData();
			}
			DlgDungeonRandom dialog11 = UEGlobal.GetUIMan().GetDialog<DlgDungeonRandom>();
			if (dialog11 != null)
			{
				dialog11.RefreshTask();
			}
			break;
		}
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_CLEAR_FIN_REC:
			RemoveFinishedTask(cmd.taskBase.id);
			break;
		}
		if (flag)
		{
			DlgMainTask dialog32 = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
			if (dialog32 != null)
			{
				dialog32.RefreshTaskCell(taskTID);
			}
		}
		DlgWelfareTask dialog33 = UEGlobal.GetUIMan().GetDialog<DlgWelfareTask>();
		if (dialog33 != null)
		{
			dialog33.TaskRefresh(cmd.taskBase.id);
		}
		DlgWelfareTaskSingle dialog34 = UEGlobal.GetUIMan().GetDialog<DlgWelfareTaskSingle>();
		if (dialog34 != null)
		{
			dialog34.TaskRefresh(cmd.taskBase.id);
		}
	}

	public UETaskDef.ActiveTask GetActiveTaskByID(uint taskID)
	{
		return _activeTaskList.GetActiveTaskByID(taskID);
	}

	public UETaskDef.ActiveTask GetActiveMainTask()
	{
		return _activeTaskList.GetActiveMainTask();
	}

	public List<UETaskDef.ActiveTask> GetActiveBranchTask()
	{
		return _activeTaskList.GetActiveBranchTask();
	}

	public UETaskDef.ActiveTask GetActiveRegionTask()
	{
		return _activeTaskList.GetActiveRegionTask();
	}

	public UETaskDef.ActiveTask GetActiveRegionTask(UETaskDef.ReginShowMode showMode)
	{
		return _activeTaskList.GetActiveRegionTask(showMode);
	}

	public UETaskDef.ActiveTask GetTraceTask()
	{
		return GetActiveTaskByID(UEGlobal.GetGame().Config.GameSet.traceTask);
	}

	public UETaskDef.ActiveTask GetTraceBranchTask()
	{
		return GetActiveTaskByID(UEGlobal.GetGame().Config.GameSet.traceBranchTask);
	}

	public void RemoveFinishedTask(uint taskID)
	{
		_finishedTaskList.RemoveTask(taskID);
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan != null)
		{
			int groupOrderIDByTaskID = taskMan.GetGroupOrderIDByTaskID(taskID);
			if (groupOrderIDByTaskID >= 0)
			{
				_finishCntMap.Remove((uint)groupOrderIDByTaskID);
			}
		}
	}

	public void RemoveAllFinishedTask()
	{
		_finishedTaskList.RemoveAll();
		_finishCntMap.RemoveAll();
	}

	public UETaskDef.EFinishState GetTaskCompleteState(uint taskID)
	{
		return _finishedTaskList.GetState(taskID);
	}

	public bool IsTaskComplete(uint taskID, int times = 1)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return false;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
		if (taskTempByID == null)
		{
			return false;
		}
		if (taskTempByID.recFinishCount)
		{
			int groupOrderIDByTaskID = taskMan.GetGroupOrderIDByTaskID(taskID);
			if (groupOrderIDByTaskID >= 0)
			{
				UETaskDef.TaskFinishCounterEntry taskFinishCounterEntry = _finishCntMap.Search((uint)groupOrderIDByTaskID);
				if (taskFinishCounterEntry != null)
				{
					if (times > 1)
					{
						return taskFinishCounterEntry.finishCount >= times;
					}
					return taskFinishCounterEntry.finishCount >= taskTempByID.maxFinishCount;
				}
			}
			return false;
		}
		return GetTaskCompleteState(taskID) == UETaskDef.EFinishState.FS_FINISH_SUCCESS;
	}

	public int GetTaskCompleteCount(uint taskID)
	{
		int result = 0;
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return 0;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
		if (taskTempByID == null)
		{
			return 0;
		}
		if (taskTempByID.recFinishCount)
		{
			int groupOrderIDByTaskID = taskMan.GetGroupOrderIDByTaskID(taskID);
			if (groupOrderIDByTaskID >= 0)
			{
				UETaskDef.TaskFinishCounterEntry taskFinishCounterEntry = _finishCntMap.Search((uint)groupOrderIDByTaskID);
				if (taskFinishCounterEntry != null)
				{
					return (int)taskFinishCounterEntry.finishCount;
				}
				return 0;
			}
			return result;
		}
		if (GetTaskCompleteState(taskID) == UETaskDef.EFinishState.FS_FINISH_SUCCESS)
		{
			return 1;
		}
		return 0;
	}

	public float GetTaskCompleteValue(uint taskID)
	{
		float result = 0f;
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return 0f;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
		if (taskTempByID == null)
		{
			return 0f;
		}
		if (taskTempByID.recFinishCount)
		{
			int groupOrderIDByTaskID = taskMan.GetGroupOrderIDByTaskID(taskID);
			if (groupOrderIDByTaskID >= 0)
			{
				UETaskDef.TaskFinishCounterEntry taskFinishCounterEntry = _finishCntMap.Search((uint)groupOrderIDByTaskID);
				if (taskFinishCounterEntry != null)
				{
					return (float)taskFinishCounterEntry.finishCount / (float)taskTempByID.maxFinishCount;
				}
				return 0f;
			}
			return result;
		}
		if (GetTaskCompleteState(taskID) == UETaskDef.EFinishState.FS_FINISH_SUCCESS)
		{
			return 1f;
		}
		return 0f;
	}

	public string GetTaskCompleteDes(uint taskID)
	{
		string empty = string.Empty;
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return empty;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
		if (taskTempByID == null)
		{
			return empty;
		}
		if (taskTempByID.recFinishCount)
		{
			int groupOrderIDByTaskID = taskMan.GetGroupOrderIDByTaskID(taskID);
			if (groupOrderIDByTaskID >= 0)
			{
				UETaskDef.TaskFinishCounterEntry taskFinishCounterEntry = _finishCntMap.Search((uint)groupOrderIDByTaskID);
				if (taskFinishCounterEntry != null)
				{
					if (taskFinishCounterEntry.finishCount >= taskTempByID.maxFinishCount)
					{
						return string.Format("{0}/{1}", taskTempByID.maxFinishCount, taskTempByID.maxFinishCount);
					}
					return string.Format("{0}/{1}", taskFinishCounterEntry.finishCount, taskTempByID.maxFinishCount);
				}
				return string.Format("0/{0}", taskTempByID.maxFinishCount);
			}
			return empty;
		}
		if (GetTaskCompleteState(taskID) == UETaskDef.EFinishState.FS_FINISH_SUCCESS)
		{
			return "1/1";
		}
		return "0/1";
	}

	public bool CanGetTaskAward(uint taskID)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return false;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
		if (taskTempByID == null)
		{
			return false;
		}
		if (taskTempByID.IsAchievement())
		{
			return _activeTaskList.CanGetAchievementAward(taskID);
		}
		UETaskDef.ActiveTask activeTaskByID = GetActiveTaskByID(taskID);
		if (activeTaskByID == null || activeTaskByID.taskTemp == null)
		{
			return false;
		}
		return activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_SUCCESS);
	}

	public UETaskDef.BountyFinishState GetBountyFinishState(uint taskID)
	{
		return _activeTaskList.GetBountyFinishState(taskID);
	}

	public void GetDailyTaskCompleteResult(ref string result, UETaskUIMan.TASK_DATELY_TYPE type = UETaskUIMan.TASK_DATELY_TYPE.ALL)
	{
		Dictionary<int, UIDataBase> dataDic = UEGlobal.GetUIDataMan().GetDataDic(UIDataType.DailyTask);
		List<UIDataDailyTaskConf> lstDailyTaskConf = UIDataUtil.GetLstDailyTaskConf();
		int num = 0;
		int num2 = 0;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null || dataDic == null || lstDailyTaskConf == null)
		{
			return;
		}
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
				int result2 = 0;
				if (!int.TryParse(array[j], out result2))
				{
					continue;
				}
				UIDataBase value = null;
				if (!dataDic.TryGetValue(result2, out value) || value == null)
				{
					continue;
				}
				UIDataDailyTask uIDataDailyTask2 = value as UIDataDailyTask;
				if (uIDataDailyTask2 != null)
				{
					if (hostTaskMan.GetTaskCompleteState((uint)uIDataDailyTask2.taskID) == UETaskDef.EFinishState.FS_FINISH_SUCCESS)
					{
						num++;
					}
					UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID((uint)uIDataDailyTask2.taskID);
					if (activeTaskByID != null)
					{
						uIDataDailyTask = uIDataDailyTask2;
						break;
					}
				}
			}
			if (uIDataDailyTask == null)
			{
				continue;
			}
			if (CanGetTaskAward((uint)uIDataDailyTask.taskID))
			{
				if (type == UETaskUIMan.TASK_DATELY_TYPE.ALL)
				{
					num++;
				}
				else if (uIDataDailyTask.task_type == (int)type)
				{
					num++;
				}
			}
			else if (type == UETaskUIMan.TASK_DATELY_TYPE.ALL)
			{
				num2++;
			}
			else if (uIDataDailyTask.task_type == (int)type)
			{
				num2++;
			}
		}
		result = num + "/" + (num + num2);
	}

	public bool CheckCanReceiveTaskMannually(uint taskID, bool autoNotify = false, bool clientTrig = true)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return false;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskID);
		if (taskTempByID == null)
		{
			return false;
		}
		if (clientTrig && !taskTempByID.clientTrigManually)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		bool flag = true;
		UETaskDef.TaskErrorCode errorCode = UETaskDef.TaskErrorCode.TASK_ERR_NONE;
		if (flag)
		{
			UETaskDef.ActiveTask activeTaskByID = GetActiveTaskByID(taskID);
			if (activeTaskByID != null)
			{
				flag = false;
				errorCode = UETaskDef.TaskErrorCode.TASK_ERR_SAME_TASK;
			}
		}
		if (flag)
		{
			UETaskDef.TaskFinishCounterEntry taskFinishCounterEntry = _finishCntMap.Search((uint)taskMan.GetGroupOrderIDByTaskID(taskTempByID.taskId));
			if (taskFinishCounterEntry != null)
			{
				UEGame game = UEGlobal.GetGame();
				if (game == null)
				{
					flag = false;
				}
				else if ((uint)game.GetServGMTTime() < taskFinishCounterEntry.timeStampComplete + taskTempByID.timeInterval)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				errorCode = UETaskDef.TaskErrorCode.TASK_ERR_WRONG_TIME;
			}
		}
		if (flag)
		{
			if (taskTempByID.canRedo)
			{
				if (taskTempByID.recFinishCount && taskTempByID.maxFinishCount != 0 && IsTaskComplete(taskTempByID.taskId, (int)taskTempByID.maxFinishCount))
				{
					flag = false;
					errorCode = UETaskDef.TaskErrorCode.TASK_ERR_CANT_REDO;
				}
			}
			else if (IsTaskComplete(taskTempByID.taskId))
			{
				flag = false;
				errorCode = UETaskDef.TaskErrorCode.TASK_ERR_CANT_REDO;
			}
		}
		if (flag)
		{
			for (int i = 0; i < taskTempByID.taskDeliverConds.Count; i++)
			{
				if (!flag)
				{
					break;
				}
				UETaskDef.UETask.TaskCond taskCond = taskTempByID.taskDeliverConds[i];
				switch (taskCond.deliverCondType)
				{
				case UETaskDef.ETaskCondition.enumTCLevel:
					if (taskCond.lvParam == null || hostPlayer.Level < taskCond.lvParam.premLvMin || (taskCond.lvParam.premLvMax != 0 && hostPlayer.Level > taskCond.lvParam.premLvMax))
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_LEVEL;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCFight:
					if (taskCond.fightParam == null || hostPlayer.FightPower < taskCond.fightParam.premFightMin || hostPlayer.FightPower > taskCond.fightParam.premFightMax)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_FIGHT;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCTilte:
					if (taskCond.titleParam == null)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_TITLE;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCVital:
					if (taskCond.vitalParam == null || UEGlobal.GetHostTreasure() == null || UEGlobal.GetHostTreasure().CurVital < taskCond.vitalParam.premVital)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_VITAL;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCBattleScore:
					if (taskCond.battleScoreParam == null)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_BATTLE_SCORE;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCRepu:
					if (taskCond.repuParam == null)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_REPU;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCTask:
					if (taskCond.taskParam == null)
					{
						flag = false;
					}
					else if (taskCond.taskParam.premTaskNum != 0)
					{
						int num6 = 0;
						for (int num7 = 0; num7 < taskCond.taskParam.premTaskNum; num7++)
						{
							UETaskDef.UETask.TaskProcessInfo taskProcessInfo = taskCond.taskParam.premTasks[num7];
							switch (taskProcessInfo.state)
							{
							case 0:
								if (IsTaskComplete(taskProcessInfo.taskId))
								{
									num6++;
								}
								break;
							case 1:
								if (GetTaskCompleteState(taskProcessInfo.taskId) == UETaskDef.EFinishState.FS_FINISH_FAIL)
								{
									num6++;
								}
								break;
							case 2:
								if (GetActiveTaskByID(taskProcessInfo.taskId) != null)
								{
									num6++;
								}
								break;
							}
						}
						if ((taskCond.taskParam.premTaskCond && num6 != taskCond.taskParam.premTaskNum) || (!taskCond.taskParam.premTaskCond && num6 == 0))
						{
							flag = false;
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_PREV_TASK;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCFinishTaskCount:
					if (taskCond.finishTaskParam == null)
					{
						flag = false;
					}
					else if (taskCond.finishTaskParam.premFinishTaskNum != 0)
					{
						int num4 = 0;
						for (int n = 0; n < taskCond.finishTaskParam.premFinishTaskNum; n++)
						{
							UETaskDef.UETask.FinishTaskCountInfo finishTaskCountInfo = taskCond.finishTaskParam.premFinishTasks[n];
							if (IsTaskComplete(finishTaskCountInfo.taskId, (int)finishTaskCountInfo.count))
							{
								num4++;
							}
						}
						if ((taskCond.finishTaskParam.premFinishTaskCond && num4 != taskCond.finishTaskParam.premFinishTaskNum) || (!taskCond.finishTaskParam.premFinishTaskCond && num4 == 0))
						{
							flag = false;
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_FINISH_COUNT;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCCls:
					if (taskCond.clsParam == null)
					{
						flag = false;
					}
					else if (taskCond.clsParam.premProfNum != 0)
					{
						for (int num5 = 0; num5 < taskCond.clsParam.premProfNum; num5++)
						{
							if (taskCond.clsParam.premProf[num5] == (uint)hostPlayer.Profession)
							{
								flag = true;
								break;
							}
							flag = false;
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_PROF;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCPKValue:
					if (taskCond.pkValueParam == null)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_PK_VALUE;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCSkill:
					if (taskCond.skillParam == null || UEGlobal.GetHostUserSkill() == null)
					{
						flag = false;
					}
					else if (taskCond.skillParam.premSkillNum != 0)
					{
						UEHostUserSkill hostUserSkill = UEGlobal.GetHostUserSkill();
						if (hostUserSkill != null)
						{
							int num3 = 0;
							for (int m = 0; m < taskCond.skillParam.premSkillNum; m++)
							{
								UESkill skill = hostUserSkill.GetSkill((int)taskCond.skillParam.premSkills[m].skillId);
								if (skill != null && skill.GetBaseLevel() >= (int)taskCond.skillParam.premSkills[m].skillLv)
								{
									num3++;
								}
							}
							if ((taskCond.skillParam.premSkillCond && num3 != taskCond.skillParam.premSkillNum) || (!taskCond.skillParam.premSkillCond && num3 == 0))
							{
								flag = false;
							}
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_SKILL;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCBuff:
					if (taskCond.buffParam == null)
					{
						flag = false;
					}
					else if (taskCond.buffParam.premBuffNum != 0)
					{
						int num2 = 0;
						for (int l = 0; l < taskCond.buffParam.premBuffNum; l++)
						{
							UETaskDef.UETask.PremBuffInfo premBuffInfo = taskCond.buffParam.premBuffs[l];
							BuffInfo buffInfo = hostPlayer.GetBuffInfo(premBuffInfo.buffId);
							if (premBuffInfo.premExistMeet)
							{
								if (buffInfo != null && buffInfo.level >= (int)premBuffInfo.minBuffStack)
								{
									num2++;
								}
							}
							else if (buffInfo == null)
							{
								num2++;
							}
						}
						if ((taskCond.buffParam.premBuffCond && num2 != taskCond.buffParam.premBuffNum) || (!taskCond.buffParam.premBuffCond && num2 == 0))
						{
							flag = false;
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_BUFF;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCAchievementPoint:
					if (taskCond.achievementParam == null || taskCond.achievementParam.achievementPoint > (uint)hostPlayer.Achievement)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_ACHIEVEMENT_POINT;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCItem:
					if (taskCond.itemParam == null)
					{
						flag = false;
					}
					else if (taskCond.itemParam.premItemNum != 0)
					{
						UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
						if (hostPackSet != null)
						{
							int num = 0;
							for (int j = 0; j < taskCond.itemParam.premItemNum; j++)
							{
								UETaskDef.UETask.PremItemInfo premItemInfo = taskCond.itemParam.premItems[j];
								int itemNum = hostPackSet.GetItemNum(premItemInfo.itemTemplID);
								if (itemNum >= (int)premItemInfo.itemNum)
								{
									num++;
								}
							}
							if ((taskCond.itemParam.premItemCond && num != taskCond.itemParam.premItemNum) || (!taskCond.itemParam.premItemCond && num == 0))
							{
								flag = false;
							}
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_ITEM;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCOpenTime:
					if (taskCond.openTimeParam == null)
					{
						flag = false;
					}
					else
					{
						int leftTime = -1;
						flag = taskCond.openTimeParam.IsInOpenTime(ref leftTime);
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_WRONG_TIME;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCOpenRegion:
					if (taskCond.worldParam == null || UEGlobal.GetCurWorld() == null)
					{
						flag = false;
					}
					else if (taskCond.worldParam.regionNum != 0)
					{
						UEWorld curWorld = UEGlobal.GetCurWorld();
						if (curWorld != null)
						{
							for (int k = 0; k < taskCond.worldParam.regionNum; k++)
							{
								flag = (curWorld.IsInRegion(taskCond.worldParam.regionIDS[k]) ? true : false);
								if (flag)
								{
									break;
								}
							}
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_REGION;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCOpenZone:
					if (taskCond.zoneParam == null || UEGlobal.GetCurWorld() == null)
					{
						flag = false;
					}
					else
					{
						UEWorld curWorld2 = UEGlobal.GetCurWorld();
						if (curWorld2 != null)
						{
							if (curWorld2.InstanceID == taskCond.zoneParam.zone.mapID)
							{
								if (UEMathUtil.SqrMagnitudeH(hostPlayer.GetPos() - taskCond.zoneParam.zone.pos.pos) > taskCond.zoneParam.zone.radius * taskCond.zoneParam.zone.radius)
								{
									flag = false;
								}
							}
							else
							{
								flag = false;
							}
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_ZONE;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCKeyValue:
					if (taskCond.sceneParam == null)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_GLOBAL_KEYVAL;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCCard:
					if (taskCond.cardParam == null)
					{
						flag = false;
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_CARD;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCLeagueMember:
					if (taskCond.leagueMemberParam == null)
					{
						flag = false;
						break;
					}
					if (taskCond.leagueMemberParam.isLeagueMember)
					{
						if (hostPlayer.GetLeagueID() == 0 || (int)hostPlayer.LeagueCaste < taskCond.leagueMemberParam.leagueCaste)
						{
							flag = false;
						}
						if (flag && taskCond.leagueMemberParam.checkLeagueOwnMap && !UEGlobal.DoLeagueOwnMap(hostPlayer.GetLeagueID()))
						{
							flag = false;
						}
					}
					else if (hostPlayer.GetLeagueID() != 0)
					{
						flag = false;
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_LEAGUE_MEMBER;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCMoney:
					if (taskCond.moneyParam == null)
					{
						flag = false;
					}
					else
					{
						UEHostUser hostUser2 = UEGlobal.GetHostUser();
						if (hostUser2 != null && hostUser2.HostTreasure != null)
						{
							flag = hostUser2.HostTreasure.CheckMoney(taskCond.moneyParam.money);
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_MONEY;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCCash:
					if (taskCond.cashParam == null)
					{
						flag = false;
					}
					else
					{
						UEHostUser hostUser = UEGlobal.GetHostUser();
						if (hostUser != null && hostUser.HostTreasure != null)
						{
							long unbindcost2 = 0L;
							flag = hostUser.HostTreasure.CheckCash(taskCond.cashParam.cash, ref unbindcost2);
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_CASH;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCGender:
					flag = taskCond.genderParam != null && hostPlayer.Gender == taskCond.genderParam.gender;
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_GENDER;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCBindState:
					if (taskCond.bindParam == null)
					{
						flag = false;
					}
					else
					{
						switch (taskCond.bindParam.bindState)
						{
						case 0:
							flag = ((hostPlayer.BindMode == BIND_MODE.BIND_HUG || hostPlayer.BindMode == BIND_MODE.BIND_HUGGED) ? true : false);
							break;
						case 1:
							flag = hostPlayer.BindMode == BIND_MODE.BIND_HUG;
							break;
						case 2:
							flag = hostPlayer.BindMode == BIND_MODE.BIND_HUGGED;
							break;
						}
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_BIND_STATE;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCVIPLevel:
				{
					UEHostUser hostUser3 = UEGlobal.GetHostUser();
					flag = taskCond.vipParam != null && hostUser3 != null && hostUser3.VipInfo != null && hostUser3.VipInfo.VipLevel >= taskCond.vipParam.vipLevel;
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_GENDER;
					}
					break;
				}
				case UETaskDef.ETaskCondition.enumTCMarry:
					flag = ((taskCond.marryParam != null && hostPlayer.MarriageState == (MARRIAGE_STATE)taskCond.marryParam.marryStatus) ? true : false);
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_MARRY_STATUS;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCIntimacy:
				{
					UEHostMarry hostMerry = UEGlobal.GetHostMerry();
					if (taskCond.intimacyParam != null && hostMerry != null)
					{
						int curMarryRepu = hostMerry.GetCurMarryRepu();
						flag = ((taskCond.intimacyParam.intimacyMin > 0 && taskCond.intimacyParam.intimacyMax > 0) ? (curMarryRepu >= taskCond.intimacyParam.intimacyMin && curMarryRepu <= taskCond.intimacyParam.intimacyMax) : ((taskCond.intimacyParam.intimacyMin > 0 && taskCond.intimacyParam.intimacyMax <= 0) ? (curMarryRepu >= taskCond.intimacyParam.intimacyMin) : (taskCond.intimacyParam.intimacyMin > 0 || taskCond.intimacyParam.intimacyMax <= 0 || curMarryRepu <= taskCond.intimacyParam.intimacyMax)));
					}
					else
					{
						flag = false;
					}
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_INTIMACY;
					}
					break;
				}
				case UETaskDef.ETaskCondition.enumTCFaction:
				{
					UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
					flag = ((taskCond.factionParam != null && campBattleMan != null && taskCond.factionParam.faction == (int)UECampBattleMan.GetHostPlayerCamp()) ? true : false);
					if (!flag)
					{
						errorCode = UETaskDef.TaskErrorCode.TASK_ERR_FACTION;
					}
					break;
				}
				case UETaskDef.ETaskCondition.enumTCCreateDays:
					if (taskCond.createTimeParam != null)
					{
						DateTime beginTime = default(DateTime);
						if (taskCond.createTimeParam.CreateType == UETaskDef.CreateTMType.enumOpenServer)
						{
							beginTime = UEWelfareUtil.GetServerOpenDateTime();
						}
						else if (taskCond.createTimeParam.CreateType == UETaskDef.CreateTMType.enumCreateRole)
						{
							beginTime = UEWelfareUtil.GetRoleCreateDateTime();
						}
						else if (taskCond.createTimeParam.CreateType == UETaskDef.CreateTMType.enumMergeServer)
						{
							beginTime = UEWelfareUtil.GetServerMerageDateTime();
						}
						else if (taskCond.createTimeParam.CreateType == UETaskDef.CreateTMType.enumReturn)
						{
							beginTime = UEGlobal.GetHostReturnTime();
						}
						DateTime servDateTime = UETimeUtil.GetServDateTime();
						int intervalDay = UETimeUtil.GetIntervalDay(beginTime, servDateTime, true);
						if (intervalDay < taskCond.createTimeParam.CreateDay - 1 || intervalDay >= taskCond.createTimeParam.EndDay - 1)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
					break;
				case UETaskDef.ETaskCondition.enumTCOnlyCash:
				{
					if (taskCond.cashNumParam == null)
					{
						break;
					}
					int currentCash = taskCond.cashNumParam.currentCash;
					UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
					if (hostTreasure != null)
					{
						long unbindcost = 0L;
						if (!hostTreasure.CheckCash(currentCash, ref unbindcost, false, autoNotify))
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
					break;
				}
				}
			}
		}
		if (!flag && autoNotify)
		{
			NotifyTaskError(errorCode);
		}
		return flag;
	}

	public void NotifyTaskError(UETaskDef.TaskErrorCode errorCode)
	{
		UEGlobal.ShowNotify(UEGlobal.GetString(errorCode.ToString()));
	}

	public int GetTaskCountWithSameType(UETaskDef.TaskType type)
	{
		if (_activeTaskList != null)
		{
			return _activeTaskList.GetTaskCountWithSameType(type);
		}
		return 0;
	}

	public List<UIDataDailyTask> GetDailyTaskData()
	{
		Dictionary<int, UIDataBase> dataDic = UEGlobal.GetUIDataMan().GetDataDic(UIDataType.DailyTask);
		List<UIDataDailyTaskConf> lstDailyTaskConf = UIDataUtil.GetLstDailyTaskConf();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null || dataDic == null || lstDailyTaskConf == null)
		{
			return null;
		}
		List<UIDataDailyTask> list = new List<UIDataDailyTask>();
		for (int i = 0; i < lstDailyTaskConf.Count; i++)
		{
			string[] array = lstDailyTaskConf[i].idList.Split(',');
			if (array == null)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				int result = 0;
				if (!int.TryParse(array[j], out result))
				{
					continue;
				}
				UIDataBase value = null;
				if (dataDic.TryGetValue(result, out value) && value != null)
				{
					UIDataDailyTask uIDataDailyTask = value as UIDataDailyTask;
					if (uIDataDailyTask != null)
					{
						list.Add(uIDataDailyTask);
					}
				}
			}
		}
		return list;
	}

	public List<uint> GetAwardAchievementList()
	{
		if (_activeTaskList == null)
		{
			return null;
		}
		return _activeTaskList.GetAwardAchievementList();
	}

	public TaskState GetTaskState(uint mTaskID)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return TaskState.Invalid;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(mTaskID);
		if (taskTempByID == null)
		{
			return TaskState.Invalid;
		}
		UETaskDef.ActiveTask activeTaskByID = GetActiveTaskByID(mTaskID);
		if (activeTaskByID == null && !CheckCanReceiveTaskMannually(mTaskID) && IsTaskComplete(mTaskID))
		{
			return TaskState.NotOnSelf_Unacceptable_Completed;
		}
		if (activeTaskByID == null && !CheckCanReceiveTaskMannually(mTaskID) && !IsTaskComplete(mTaskID))
		{
			return TaskState.NotOnSelf_Unacceptable_NotCompleted;
		}
		if (activeTaskByID == null && CheckCanReceiveTaskMannually(mTaskID))
		{
			return TaskState.NotSelf_Acceptable;
		}
		if (activeTaskByID != null && activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_FINISHED))
		{
			return TaskState.OnSelf_CanGetPrize;
		}
		if (activeTaskByID != null && !activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_FINISHED) && !activeTaskByID.taskTemp.canBeShown)
		{
			return TaskState.OnSelf_CannotGetPrize_NoTracing;
		}
		if (activeTaskByID != null && !activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_FINISHED) && mTaskID == GetTraceTaskID())
		{
			return TaskState.OnSelf_CannotGetPrize_Tracing;
		}
		if (activeTaskByID != null && !activeTaskByID.DoesTaskHasState(UETaskDef.ActiveTask.StateFlag.TS_FINISHED) && mTaskID != GetTraceTaskID())
		{
			return TaskState.OnSelf_CannotGetPrize_CanTracing;
		}
		return TaskState.Invalid;
	}

	public static bool TrackTask(uint taskID)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return false;
		}
		switch (hostTaskMan.GetTaskState(taskID))
		{
		case TaskState.NotSelf_Acceptable:
			if (hostTaskMan == null)
			{
				return false;
			}
			if (!hostTaskMan.CheckCanReceiveTaskMannually(taskID, true))
			{
				return false;
			}
			UEC2SCmd.UEGSC2STaskNotify(4, taskID);
			break;
		case TaskState.OnSelf_CannotGetPrize_CanTracing:
			hostTaskMan.SetTraceBountyTask(taskID);
			UETaskUtil.HandleTaskHelpOperation(taskID);
			DlgPanel.CloseAll();
			break;
		}
		return true;
	}

	public bool GetWeekTaskWipeOutInfo(uint taskId, ref WIPEOUT_WEEK_TASK_CONFIG.TASK_INFO taskInfo)
	{
		if (mWipeOutWeekTaksDic == null)
		{
			mWipeOutWeekTaksDic = new Dictionary<uint, WIPEOUT_WEEK_TASK_CONFIG.TASK_INFO>();
			WIPEOUT_WEEK_TASK_CONFIG wipeoutWeekTaskConfig = UEDataUtil.GetWipeoutWeekTaskConfig();
			if (wipeoutWeekTaskConfig != null)
			{
				for (int i = 0; i < wipeoutWeekTaskConfig.taskInfos.Length; i++)
				{
					uint task_id = wipeoutWeekTaskConfig.taskInfos[i].task_id;
					mWipeOutWeekTaksDic[task_id] = wipeoutWeekTaskConfig.taskInfos[i];
				}
			}
		}
		if (mWipeOutWeekTaksDic == null || !mWipeOutWeekTaksDic.ContainsKey(taskId))
		{
			return false;
		}
		taskInfo = mWipeOutWeekTaksDic[taskId];
		return true;
	}

	public void Tick(uint delTime)
	{
		if (mCounter == null || !mCounter.IncCounter(delTime))
		{
			return;
		}
		mCounter.Reset();
		DlgMainTask dialog = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
		if (dialog != null && dialog._taskListUI != null)
		{
			DlgMainTaskCell dlgMainTaskCell = dialog._taskListUI.GetCell(0) as DlgMainTaskCell;
			if (dlgMainTaskCell != null)
			{
				mShowMainTaskId = dlgMainTaskCell._taskID;
			}
			else
			{
				mShowMainTaskId = 0u;
			}
		}
		else
		{
			mShowMainTaskId = 0u;
		}
		UpdateTaskSign();
	}

	private void UpdateTaskSign()
	{
		int instanceId = 0;
		Vector3 pos = default(Vector3);
		if (CanShowTaskSign(ref instanceId, ref pos))
		{
			if (mTaskSign == null)
			{
				GameObject prefab = UEUITools.GetPrefab("Interface&Dialog&3DText&UETaskSign");
				if (prefab == null)
				{
					return;
				}
				mTaskSign = UEMonoTools.CreateChild(null, prefab);
				if (mTaskSign == null)
				{
					return;
				}
				UnityEngine.Object.DontDestroyOnLoad(mTaskSign);
			}
			if (mTaskSign != null)
			{
				mTaskSign.transform.position = pos;
				mTaskSign.SetActive(true);
			}
		}
		else if (mTaskSign != null)
		{
			mTaskSign.SetActive(false);
		}
	}

	private bool CanShowTaskSign(ref int instanceId, ref Vector3 pos)
	{
		instanceId = 0;
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return false;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(mShowMainTaskId);
		if (taskTempByID == null || !taskTempByID.IsKeyTask())
		{
			return false;
		}
		if (CanGetTaskAward(mShowMainTaskId))
		{
			return false;
		}
		UETaskDef.ActiveTask activeTaskByID = GetActiveTaskByID(mShowMainTaskId);
		if (activeTaskByID != null)
		{
			if (!taskTempByID.navParam.isSkipPathFind && taskTempByID.navParam.isValidMap)
			{
				instanceId = taskTempByID.navParam.mapID;
				pos = taskTempByID.navParam.pos.pos;
			}
			if (activeTaskByID.subTargetIDList.Count > 0)
			{
				uint index = activeTaskByID.subTargetIDList[0];
				UETaskDef.UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(mShowMainTaskId, (int)index);
				if (taskTargetTemp != null && !taskTargetTemp.navPos.isSkipPathFind && taskTargetTemp.navPos.isValidMap)
				{
					instanceId = taskTargetTemp.navPos.mapID;
					pos = taskTargetTemp.navPos.pos.pos;
				}
			}
		}
		if (instanceId > 0 && UEGlobal.GetCurWorld() != null && instanceId == UEGlobal.GetCurWorld().InstanceID)
		{
			return true;
		}
		return false;
	}

	public void Release()
	{
		if (mTaskSign != null)
		{
			UnityEngine.Object.Destroy(mTaskSign);
			mTaskSign = null;
		}
	}
}
