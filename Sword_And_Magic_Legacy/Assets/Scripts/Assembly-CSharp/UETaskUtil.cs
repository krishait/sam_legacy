using UnityEngine;

public class UETaskUtil
{
	public const uint FREE_VITAL_TASKID1 = 185u;

	public const uint FREE_VITAL_TASKID2 = 186u;

	public static bool IsTaskTargetHelpOperation(UETaskDef.UETask.TaskTarget targetTemp)
	{
		if (targetTemp == null)
		{
			return false;
		}
		if (targetTemp.navConfigTID != 0)
		{
			return true;
		}
		if (targetTemp.operationID != 0)
		{
			return true;
		}
		if (targetTemp.navPos.isSkipPathFind)
		{
			return true;
		}
		if (targetTemp.navPos.isValidMap)
		{
			return true;
		}
		return false;
	}

	public static bool IsTaskHaveHelpOperation(uint taskTID)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null && taskMan == null)
		{
			return false;
		}
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(taskTID);
		if (activeTaskByID != null && activeTaskByID.taskTemp != null && activeTaskByID.subTargetIDList.Count > 0)
		{
			if (activeTaskByID.taskTemp.navParam.isSkipPathFind)
			{
				return true;
			}
			if (activeTaskByID.taskTemp.navParam.isValidMap)
			{
				return true;
			}
			uint index = activeTaskByID.subTargetIDList[0];
			UETaskDef.UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, (int)index);
			if (taskTargetTemp == null)
			{
				return false;
			}
			if (taskTargetTemp.navConfigTID != 0)
			{
				return true;
			}
			if (taskTargetTemp.operationID != 0)
			{
				return true;
			}
			if (taskTargetTemp.navPos.isSkipPathFind)
			{
				return true;
			}
			if (taskTargetTemp.navPos.isValidMap)
			{
				return true;
			}
		}
		return false;
	}

	public static void HandleTaskHelpOperation(uint taskTID, bool CloseAllIfNavToPos = false)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		hostPlayer.LockFaceTo(0L, 0u);
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null || UEGlobal.GetCurWorld() == null)
		{
			return;
		}
		UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(taskTID);
		if (activeTaskByID == null || activeTaskByID.taskTemp == null)
		{
			return;
		}
		bool flag = UEGlobal.IsFakeBountyTask(taskTID);
		if (hostTaskMan.CanGetTaskAward(taskTID))
		{
			if (flag || activeTaskByID.taskTemp.IsBounty())
			{
				UEGlobal.GetUIMan().OpenDialog<DlgBountyTask>();
			}
			else if (activeTaskByID.taskTemp.IsBranch())
			{
				DlgTaskMain dlgTaskMain = UEGlobal.GetUIMan().OpenDialog<DlgTaskMain>();
				if (taskMan != null)
				{
					dlgTaskMain.ClickTab(DlgTaskMain.TaskTab.FeederTask);
				}
			}
		}
		else
		{
			if (activeTaskByID.subTargetIDList.Count <= 0)
			{
				return;
			}
			int num = -1;
			Vector3 destPos = Vector3.zero;
			if (activeTaskByID.taskTemp.navParam.isSkipPathFind)
			{
				num = UEGlobal.GetCurWorld().InstanceID;
				destPos = UEGlobal.GetHostPlayer().GetPos();
			}
			else if (activeTaskByID.taskTemp.navParam.isValidMap)
			{
				num = activeTaskByID.taskTemp.navParam.mapID;
				destPos = activeTaskByID.taskTemp.navParam.pos.pos;
			}
			else
			{
				uint index = activeTaskByID.subTargetIDList[0];
				UETaskDef.UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, (int)index);
				if (taskTargetTemp == null)
				{
					return;
				}
				if (taskTargetTemp.navConfigTID != 0)
				{
					DATA_TYPE dt;
					DATA_BASE data = UEGlobal.GetDataMan().GetData(taskTargetTemp.navConfigTID, ID_SPACE.ID_SPACE_CONFIG, out dt);
					if (data != null && dt == DATA_TYPE.DT_DYNAMIC_INSTANCE_CONFIG)
					{
						DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = data as DYNAMIC_INSTANCE_CONFIG;
						if (dYNAMIC_INSTANCE_CONFIG != null)
						{
							if (dYNAMIC_INSTANCE_CONFIG.type == 3)
							{
								string text = string.Format(UEGlobal.GetString("DUNGEON_MSG_BOX_CONTENT"), dYNAMIC_INSTANCE_CONFIG.name);
								UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, UEGlobal.GetString("DUNGEON_MSG_BOX_TITLE"), DelegateTaskDungeonCallBack, taskTargetTemp.navConfigTID);
							}
							else if (!UEPlayerUtil.IsHostInInstance() && !UEPlayerUtil.IsHostInChaosMazeMap())
							{
								DlgDungeon dlgDungeon = UEGlobal.GetUIMan().OpenDialog<DlgDungeon>();
								dlgDungeon.SelectDungeonCell(taskTargetTemp.navConfigTID);
							}
							return;
						}
					}
				}
				if (taskTargetTemp.operationID != 0)
				{
					if (UEGlobal.GetLinkOperateMan() != null)
					{
						UEGlobal.GetLinkOperateMan().LinkOperate((int)taskTargetTemp.operationID, string.Empty);
					}
					return;
				}
				if (taskTargetTemp.navPos.isSkipPathFind)
				{
					num = UEGlobal.GetCurWorld().InstanceID;
					destPos = UEGlobal.GetHostPlayer().GetPos();
				}
				else if (taskTargetTemp.navPos.isValidMap)
				{
					num = taskTargetTemp.navPos.mapID;
					destPos = taskTargetTemp.navPos.pos.pos;
				}
			}
			if (num >= 0)
			{
				UEHostInstr uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_TASK);
				uEHostInstr.SetTaskParam(taskTID);
				if (!hostPlayer.NavToPos(destPos, num, uEHostInstr))
				{
					hostPlayer.FSM.AfterMoveInstr = null;
				}
				else
				{
					hostPlayer.AutoMountTraceTask = true;
				}
				if (CloseAllIfNavToPos)
				{
					UEGlobal.GetUIMan().CloseAllDialogBut(UIDataUtil.GetDlgsSavedOnBtnClose());
				}
			}
		}
	}

	private static void DelegateTaskDungeonCallBack(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.CmdCreateInstance((uint)info1, 0L, 0L);
		}
	}

	public static void HandleTaskTargetHelpOperation(UETaskDef.UETask.TaskTarget targetTemp)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		hostPlayer.LockFaceTo(0L, 0u);
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		if (targetTemp == null)
		{
			return;
		}
		int num = -1;
		Vector3 destPos = Vector3.zero;
		if (targetTemp.navConfigTID != 0)
		{
			DATA_TYPE dt;
			DATA_BASE data = UEGlobal.GetDataMan().GetData(targetTemp.navConfigTID, ID_SPACE.ID_SPACE_CONFIG, out dt);
			if (data != null && dt == DATA_TYPE.DT_DYNAMIC_INSTANCE_CONFIG)
			{
				DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = data as DYNAMIC_INSTANCE_CONFIG;
				if (dYNAMIC_INSTANCE_CONFIG != null)
				{
					if (dYNAMIC_INSTANCE_CONFIG.type == 3)
					{
						string text = string.Format(UEGlobal.GetString("DUNGEON_MSG_BOX_CONTENT"), dYNAMIC_INSTANCE_CONFIG.name);
						UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, UEGlobal.GetString("DUNGEON_MSG_BOX_TITLE"), DelegateTaskDungeonCallBack, targetTemp.navConfigTID);
					}
					else if (!UEPlayerUtil.IsHostInInstance() && !UEPlayerUtil.IsHostInChaosMazeMap())
					{
						DlgDungeon dlgDungeon = UEGlobal.GetUIMan().OpenDialog<DlgDungeon>();
						if (dlgDungeon != null)
						{
							dlgDungeon.SelectDungeonCell(targetTemp.navConfigTID);
						}
					}
					else
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_INSTANCE"));
					}
					return;
				}
			}
		}
		if (targetTemp.operationID != 0)
		{
			if (UEGlobal.GetLinkOperateMan() != null)
			{
				uint taskID = 0u;
				if (targetTemp.finishMethod == UETaskDef.EFinishMethod.enumTMFinishedTask && targetTemp.finishedTaskParam != null)
				{
					taskID = targetTemp.finishedTaskParam.finishedTaskID;
				}
				UEGlobal.GetLinkOperateMan().LinkOperate((int)targetTemp.operationID, string.Empty);
				DlgAdventureAchieve dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureAchieve>();
				if (dialog != null)
				{
					dialog.FocusOnTask(taskID);
				}
			}
			return;
		}
		if (targetTemp.navPos.isSkipPathFind)
		{
			num = UEGlobal.GetCurWorld().InstanceID;
			destPos = UEGlobal.GetHostPlayer().GetPos();
		}
		else if (targetTemp.navPos.isValidMap)
		{
			num = targetTemp.navPos.mapID;
			destPos = targetTemp.navPos.pos.pos;
		}
		if (num >= 0)
		{
			UEHostInstr instr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_UNKNOWN);
			if (!hostPlayer.NavToPos(destPos, num, instr))
			{
				hostPlayer.FSM.AfterMoveInstr = null;
			}
		}
	}
}
