using System;
using System.Collections.Generic;
using System.IO;
using UEEngine;
using UnityEngine;

public class UETaskMan
{
	private Dictionary<uint, UETaskDef.UETask> _taskData = new Dictionary<uint, UETaskDef.UETask>();

	private Dictionary<int, UETaskDef.UETask.TaskTarget> _bountyTargetDic = new Dictionary<int, UETaskDef.UETask.TaskTarget>();

	private Dictionary<int, UETaskDef.UETask.TaskTarget> _treasureTargetDic = new Dictionary<int, UETaskDef.UETask.TaskTarget>();

	private Dictionary<uint, int> _taskIDGroupOrderIDMap = new Dictionary<uint, int>();

	private Dictionary<int, List<uint>> _groupOrderIDTaskIDMap = new Dictionary<int, List<uint>>();

	private IDStringMap _taskDesText = new IDStringMap();

	private IDStringMap _taskNameText = new IDStringMap();

	private const string finishedCount = "$finishedCount";

	private Dictionary<uint, List<uint>> _regionRequestTaskData = new Dictionary<uint, List<uint>>();

	public Dictionary<UETaskDef.UETask.MapZone, uint> _zoneRequestTaskData = new Dictionary<UETaskDef.UETask.MapZone, uint>();

	public uint version { get; set; }

	public uint dataVersion { get; set; }

	public bool LoadData(string folder)
	{
		if (!LoadTextData(folder))
		{
			return false;
		}
		try
		{
			string assetname = folder + "&tasks";
			TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(assetname) as TextAsset;
			if (textAsset == null)
			{
				return false;
			}
			using (MemoryStream memoryStream = new MemoryStream(textAsset.bytes))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					version = binaryReader.ReadUInt32();
					if (version != 101)
					{
						return false;
					}
					dataVersion = binaryReader.ReadUInt32();
					_taskData.Clear();
					_regionRequestTaskData.Clear();
					_zoneRequestTaskData.Clear();
					_bountyTargetDic.Clear();
					_treasureTargetDic.Clear();
					_taskIDGroupOrderIDMap.Clear();
					_groupOrderIDTaskIDMap.Clear();
					int num = binaryReader.ReadInt32();
					int num2 = binaryReader.ReadInt32();
					int num3 = binaryReader.ReadInt32();
					int num4 = binaryReader.ReadInt32();
					for (int i = 0; i < num; i++)
					{
						UETaskDef.UETask uETask = new UETaskDef.UETask();
						uETask.ReadData(binaryReader);
						if (!_taskData.ContainsKey(uETask.taskId))
						{
							_taskData.Add(uETask.taskId, uETask);
							if (!uETask.clientTrigManually)
							{
								continue;
							}
							for (int j = 0; j < uETask.taskDeliverConds.Count; j++)
							{
								UETaskDef.UETask.TaskCond taskCond = uETask.taskDeliverConds[j];
								if (taskCond.deliverCondType == UETaskDef.ETaskCondition.enumTCOpenRegion && taskCond.worldParam != null)
								{
									for (int k = 0; k < taskCond.worldParam.regionNum; k++)
									{
										uint key = taskCond.worldParam.regionIDS[k];
										if (_regionRequestTaskData.ContainsKey(key))
										{
											_regionRequestTaskData[key].Add(uETask.taskId);
											continue;
										}
										List<uint> list = new List<uint>();
										list.Add(uETask.taskId);
										_regionRequestTaskData[key] = list;
									}
								}
								else if (taskCond.deliverCondType == UETaskDef.ETaskCondition.enumTCOpenZone && taskCond.zoneParam != null)
								{
									_zoneRequestTaskData.Add(taskCond.zoneParam.zone, uETask.taskId);
								}
							}
						}
						else
						{
							UELogMan.LogError("task temp has 2 tasks with the same id! id = " + uETask.taskId);
						}
					}
					for (int l = 0; l < num2; l++)
					{
						UETaskDef.UETask.TaskTarget taskTarget = new UETaskDef.UETask.TaskTarget();
						taskTarget.ReadData(binaryReader);
						_bountyTargetDic.Add(l, taskTarget);
					}
					for (int m = 0; m < num3; m++)
					{
						UETaskDef.UETask.TaskTarget taskTarget2 = new UETaskDef.UETask.TaskTarget();
						taskTarget2.ReadData(binaryReader);
						_treasureTargetDic.Add(m, taskTarget2);
					}
					for (int n = 0; n < num4; n++)
					{
						uint num5 = binaryReader.ReadUInt32();
						int num6 = binaryReader.ReadInt32();
						if (!_taskIDGroupOrderIDMap.ContainsKey(num5))
						{
							_taskIDGroupOrderIDMap.Add(num5, num6);
						}
						else
						{
							UELogMan.LogError("task pos order id has 2 tasks with the same id! id = " + num5);
						}
						if (!_groupOrderIDTaskIDMap.ContainsKey(num6))
						{
							List<uint> list2 = new List<uint>();
							list2.Add(num5);
							_groupOrderIDTaskIDMap.Add(num6, list2);
						}
						else
						{
							_groupOrderIDTaskIDMap[num6].Add(num5);
						}
					}
					if (memoryStream.Position != memoryStream.Length)
					{
						UELogMan.LogError("UETask data load error!, more data needed to be read!");
						return false;
					}
					memoryStream.Close();
					binaryReader.Close();
				}
			}
			UEEngineRoot.ResMgr.ReleaseAsset(assetname, true);
		}
		catch (Exception ex)
		{
			UELogMan.LogError(string.Format("UETask data load error!, data read error ({0})", ex.GetType()));
			return false;
		}
		return true;
	}

	public bool LoadTextData(string folder)
	{
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&task_text");
		if (!_taskDesText.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&task_name");
		if (!_taskNameText.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		return true;
	}

	public UETaskDef.UETask GetTaskTempByID(uint taskTID)
	{
		UETaskDef.UETask value = null;
		_taskData.TryGetValue(taskTID, out value);
		return value;
	}

	public string GetTaskName(uint taskTID)
	{
		UETaskDef.UETask taskTempByID = GetTaskTempByID(taskTID);
		if (taskTempByID != null)
		{
			return GetTaskNameStringByID(taskTempByID.taskName, taskTempByID.taskId);
		}
		return null;
	}

	public UETaskDef.UETask.TaskTarget GetTaskTargetTemp(uint taskTID, int index)
	{
		UETaskDef.UETask taskTempByID = GetTaskTempByID(taskTID);
		if (taskTempByID != null)
		{
			if (taskTempByID.IsBounty())
			{
				return GetBountyTarget(index);
			}
			if (taskTempByID.IsTreature())
			{
				return GetTreasureTarget(index);
			}
			return (taskTempByID.taskTargets.Count <= index) ? null : taskTempByID.taskTargets[index];
		}
		return null;
	}

	public string GetTaskDesc(uint taskId)
	{
		string text = string.Empty;
		UETaskDef.UETask taskTempByID = GetTaskTempByID(taskId);
		if (taskTempByID == null)
		{
			return text;
		}
		if (taskTempByID.taskDesc != 0)
		{
			text = GetTaskDesStringByID(taskTempByID.taskDesc, taskId);
		}
		else
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(taskId);
				if (activeTaskByID != null)
				{
					int num = -1;
					if (activeTaskByID.subTargetIDList.Count > 0)
					{
						num = (int)activeTaskByID.subTargetIDList[0];
					}
					else if (activeTaskByID.finishedSubTargetList.Count > 0)
					{
						num = activeTaskByID.finishedSubTargetList.Count - 1;
					}
					if (num >= 0)
					{
						UETaskDef.UETask.TaskTarget taskTargetTemp = GetTaskTargetTemp(activeTaskByID.taskTID, num);
						if (taskTargetTemp != null)
						{
							text = GetTaskDesStringByID(taskTargetTemp.descriptID);
						}
					}
				}
			}
		}
		if (string.IsNullOrEmpty(text) && taskTempByID.taskTargets.Count > 0)
		{
			int index = taskTempByID.taskTargets.Count - 1;
			text = GetTaskDesStringByID(taskTempByID.taskTargets[index].descriptID);
		}
		return text;
	}

	public string GetTaskDesStringByID(uint textID, uint taskTid = 0u)
	{
		if (taskTid != 0)
		{
			return ParseTaskText(_taskDesText.GetStringByID(textID), taskTid);
		}
		return _taskDesText.GetStringByID(textID);
	}

	public string GetTaskNameStringByID(uint textID, uint taskTid)
	{
		if (taskTid != 0)
		{
			return ParseTaskText(_taskNameText.GetStringByID(textID), taskTid);
		}
		return _taskNameText.GetStringByID(textID);
	}

	private string ParseTaskText(string oldString, uint taskTid)
	{
		if (taskTid != 0)
		{
			if (!string.IsNullOrEmpty(oldString) && oldString.Contains("$finishedCount"))
			{
				UETaskDef.UETask taskTempByID = GetTaskTempByID(taskTid);
				UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
				if (hostTaskMan != null && taskTempByID != null)
				{
					int taskCompleteCount = hostTaskMan.GetTaskCompleteCount(taskTid);
					if (hostTaskMan.GetTaskCompleteCount(taskTid) + 1 > taskTempByID.maxFinishCount)
					{
						string newValue = taskTempByID.maxFinishCount.ToString().ToString() + "/" + taskTempByID.maxFinishCount;
						return oldString.Replace("$finishedCount", newValue);
					}
					string newValue2 = hostTaskMan.GetTaskCompleteCount(taskTid) + 1 + "/" + taskTempByID.maxFinishCount;
					return oldString.Replace("$finishedCount", newValue2);
				}
			}
			return oldString;
		}
		return oldString;
	}

	public int GetGroupOrderIDByTaskID(uint taskID)
	{
		int value = -1;
		if (_taskIDGroupOrderIDMap.TryGetValue(taskID, out value))
		{
			return value;
		}
		return -1;
	}

	public List<uint> GetTaskIDListByGroupOrderID(int groupOrderID)
	{
		List<uint> value = null;
		_groupOrderIDTaskIDMap.TryGetValue(groupOrderID, out value);
		return value;
	}

	public UETaskDef.UETask.TaskTarget GetBountyTarget(int index)
	{
		if (_bountyTargetDic.ContainsKey(index))
		{
			return _bountyTargetDic[index];
		}
		return null;
	}

	public UETaskDef.UETask.TaskTarget GetTreasureTarget(int index)
	{
		if (_treasureTargetDic.ContainsKey(index))
		{
			return _treasureTargetDic[index];
		}
		return null;
	}

	public bool IsGroupIDPointToAchievementTask(int groupID, ref uint achievementID)
	{
		List<uint> taskIDListByGroupOrderID = GetTaskIDListByGroupOrderID(groupID);
		if (taskIDListByGroupOrderID == null)
		{
			return false;
		}
		if (taskIDListByGroupOrderID.Count != 1)
		{
			return false;
		}
		UETaskDef.UETask taskTempByID = GetTaskTempByID(taskIDListByGroupOrderID[0]);
		if (taskTempByID == null)
		{
			return false;
		}
		if (taskTempByID.IsAchievement())
		{
			achievementID = taskIDListByGroupOrderID[0];
			return true;
		}
		return false;
	}

	public List<uint> GetRegionRequestTask(uint regionId)
	{
		if (_regionRequestTaskData != null && _regionRequestTaskData.ContainsKey(regionId))
		{
			return _regionRequestTaskData[regionId];
		}
		return null;
	}
}
