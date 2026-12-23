using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHostInstr
{
	public enum INSTR_TYPE
	{
		INSTR_UNKNOWN = 0,
		INSTR_LOOT = 1,
		INSTR_PICK = 2,
		INSTR_MINE = 3,
		INSTR_TALK = 4,
		INSTR_CASTSKILL = 5,
		INSTR_TASK = 6,
		INSTR_CHANGE_LINE = 7,
		INSTR_HOME_TRACE = 8,
		INSTR_TASK_KILL_MONSTER = 9
	}

	public enum WAIT_TYPE
	{
		WAIT_TIME = 0,
		WAIT_TICK = 1
	}

	public const float END_NAV_RADIUS = 0.2f;

	public INSTR_TYPE instrType { get; set; }

	public WAIT_TYPE waitType { get; set; }

	public int waitCnt { get; set; }

	public long idTarget { get; set; }

	public uint tidTarget { get; set; }

	public int destInstanceID { get; set; }

	public UESkill skillToCast { get; set; }

	public Vector3 targetPos { get; set; }

	public uint taskTID { get; set; }

	public int lineID { get; set; }

	public bool isClickMap { get; set; }

	public UEHostInstr(INSTR_TYPE type, WAIT_TYPE wait = WAIT_TYPE.WAIT_TIME, int cnt = 0)
	{
		instrType = type;
		waitType = wait;
		waitCnt = cnt;
	}

	public void Tick(uint deltime)
	{
		if (waitType == WAIT_TYPE.WAIT_TIME)
		{
			waitCnt -= (int)deltime;
		}
		else
		{
			waitCnt--;
		}
	}

	public bool IsReady()
	{
		return waitCnt <= 0;
	}

	public void SetLootParam(long mid)
	{
		idTarget = mid;
	}

	public void SetPickParam(long mid)
	{
		idTarget = mid;
	}

	public void SetMineParam(long mid)
	{
		idTarget = mid;
	}

	public void SetTalkParam(long nid)
	{
		idTarget = nid;
	}

	public void SetTaskParam(uint taskTID)
	{
		this.taskTID = taskTID;
	}

	public void SetSkillCastParam(UESkill skill, long target)
	{
		skillToCast = skill;
		idTarget = target;
	}

	public void SetLineParam(int line)
	{
		lineID = line;
	}

	public bool CanTouchTarget(bool tracing = false)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		bool result = false;
		switch (instrType)
		{
		case INSTR_TYPE.INSTR_LOOT:
		case INSTR_TYPE.INSTR_PICK:
		case INSTR_TYPE.INSTR_MINE:
		case INSTR_TYPE.INSTR_TALK:
		case INSTR_TYPE.INSTR_CASTSKILL:
		case INSTR_TYPE.INSTR_TASK_KILL_MONSTER:
		{
			UEObject uEObject = UEGlobal.GetObject(idTarget);
			if (uEObject == null)
			{
				return false;
			}
			if (instrType == INSTR_TYPE.INSTR_CASTSKILL || instrType == INSTR_TYPE.INSTR_TASK_KILL_MONSTER)
			{
				result = hostPlayer.skillHandeler.CanSkillTouchTarget(skillToCast, uEObject, tracing);
			}
			else if (instrType == INSTR_TYPE.INSTR_MINE)
			{
				UEMatterMine uEMatterMine = uEObject as UEMatterMine;
				if (uEMatterMine == null || uEMatterMine.MineConf == null)
				{
					return false;
				}
				if (uEMatterMine.CanTouch())
				{
					hostPlayer.GatherParam.cntStart.Reset(true);
					return true;
				}
			}
			else
			{
				float num2 = UEMathUtil.Magnitude(hostPlayer.GetPos() - uEObject.GetServerPos());
				result = num2 <= hostPlayer.TouchRadius + uEObject.TouchRadius;
			}
			break;
		}
		case INSTR_TYPE.INSTR_TASK:
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (hostTaskMan == null || taskMan == null)
			{
				break;
			}
			UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(taskTID);
			UEWorld curWorld = UEGlobal.GetCurWorld();
			if (activeTaskByID == null || activeTaskByID.taskTemp == null || curWorld == null)
			{
				return false;
			}
			int num3 = -1;
			Vector3 vector = UEGlobal.INVALID_POS;
			float num4 = 0f;
			if (activeTaskByID.taskTemp.navParam.isSkipPathFind)
			{
				num3 = UEGlobal.GetCurWorld().InstanceID;
				vector = UEGlobal.GetHostPlayer().GetPos();
				num4 = activeTaskByID.taskTemp.navRadius;
			}
			else if (activeTaskByID.taskTemp.navParam.isValidMap)
			{
				num3 = activeTaskByID.taskTemp.navParam.mapID;
				vector = activeTaskByID.taskTemp.navParam.pos.pos;
				num4 = activeTaskByID.taskTemp.navRadius;
			}
			else
			{
				if (activeTaskByID.subTargetIDList.Count <= 0)
				{
					result = false;
					break;
				}
				uint index = activeTaskByID.subTargetIDList[0];
				UETaskDef.UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, (int)index);
				if (taskTargetTemp != null && taskTargetTemp.navPos.isSkipPathFind)
				{
					num3 = UEGlobal.GetCurWorld().InstanceID;
					vector = UEGlobal.GetHostPlayer().GetPos();
					num4 = taskTargetTemp.navRadius;
				}
				else if (taskTargetTemp != null && taskTargetTemp.navPos.isValidMap)
				{
					num3 = taskTargetTemp.navPos.mapID;
					vector = taskTargetTemp.navPos.pos.pos;
					num4 = taskTargetTemp.navRadius;
				}
			}
			if (num3 == curWorld.InstanceID)
			{
				float num5 = UEMathUtil.MagnitudeH(hostPlayer.GetPos() - vector);
				result = num5 <= num4;
			}
			else
			{
				result = false;
			}
			break;
		}
		case INSTR_TYPE.INSTR_UNKNOWN:
		case INSTR_TYPE.INSTR_CHANGE_LINE:
		case INSTR_TYPE.INSTR_HOME_TRACE:
			if (hostPlayer != null)
			{
				float num = UEMathUtil.MagnitudeH(hostPlayer.GetPos() - targetPos);
				result = num <= 0.2f;
			}
			break;
		}
		return result;
	}

	public bool Excute()
	{
		bool result = false;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		switch (instrType)
		{
		case INSTR_TYPE.INSTR_CASTSKILL:
			if (hostPlayer.MountID != 0)
			{
				UEHostUser hostUser2 = UEGlobal.GetHostUser();
				if (hostUser2 != null)
				{
					hostUser2.HostMount.RequestMount(0, (int)hostPlayer.MountID);
					hostPlayer.skillToCast = skillToCast.GetSkillID();
					UELogMan.LogError("Mount Off-------Cast Skill");
				}
				else
				{
					hostPlayer.skillHandeler.CastSkill(skillToCast.GetSkillID(), false, 0, true);
				}
			}
			else
			{
				hostPlayer.skillHandeler.CastSkill(skillToCast.GetSkillID(), false, 0, true);
			}
			break;
		case INSTR_TYPE.INSTR_TASK:
		{
			UERobot robot2 = UEGlobal.GetRobot();
			if (robot2 == null || !robot2.IsRunning())
			{
				result = ExecuteTask();
			}
			else
			{
				robot2.SetRun(true, UERobot.RobotSourceType.SOURCE_TASK);
			}
			break;
		}
		case INSTR_TYPE.INSTR_CHANGE_LINE:
			if (UEGlobal.GetHostPlayer() != null)
			{
				UEGlobal.GetHostPlayer().ChangeLine(lineID);
			}
			break;
		case INSTR_TYPE.INSTR_HOME_TRACE:
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj((int)idTarget);
			if (furnitureObj != null)
			{
				UEInteractFurnitureActionOperate uEInteractFurnitureActionOperate = furnitureObj.InteractOperate as UEInteractFurnitureActionOperate;
				if (uEInteractFurnitureActionOperate != null)
				{
					uEInteractFurnitureActionOperate.RequestInteration();
				}
			}
			break;
		}
		case INSTR_TYPE.INSTR_TASK_KILL_MONSTER:
		{
			UERobot robot = UEGlobal.GetRobot();
			if (robot != null && robot.CanOpenRobot(false))
			{
				if (!robot.IsRunning())
				{
					robot.RunForTask(taskTID, true, UERobot.RobotSourceType.SOURCE_TASK);
				}
			}
			else if (hostPlayer.MountID != 0)
			{
				UEHostUser hostUser = UEGlobal.GetHostUser();
				if (hostUser != null)
				{
					hostUser.HostMount.RequestMount(0, (int)hostPlayer.MountID);
					hostPlayer.skillToCast = skillToCast.GetSkillID();
					UELogMan.LogError("Mount Off-------Cast Skill");
				}
				else
				{
					hostPlayer.skillHandeler.CastSkill(skillToCast.GetSkillID(), false, 0, true);
				}
			}
			else
			{
				hostPlayer.skillHandeler.CastSkill(skillToCast.GetSkillID(), false, 0, true);
			}
			break;
		}
		}
		return result;
	}

	private bool ExecuteTask()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan == null)
		{
			return false;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(taskTID);
			if (activeTaskByID != null)
			{
				int num = -1;
				float num2 = float.MaxValue;
				UEObject uEObject = null;
				for (int i = 0; i < activeTaskByID.subTargetIDList.Count; i++)
				{
					UETaskDef.UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, (int)activeTaskByID.subTargetIDList[i]);
					if (taskTargetTemp == null)
					{
						continue;
					}
					if (taskTargetTemp.navConfigTID != 0)
					{
						DATA_TYPE dt;
						DATA_BASE data = UEGlobal.GetDataMan().GetData(taskTargetTemp.navConfigTID, ID_SPACE.ID_SPACE_CONFIG, out dt);
						if (data == null || dt != DATA_TYPE.DT_NPC_CONFIG)
						{
							continue;
						}
						UENPCMan nPCMan = UEGlobal.GetNPCMan();
						if (nPCMan != null && taskTargetTemp.targetMonParam != null)
						{
							List<uint> list = new List<uint>();
							list.Add(taskTargetTemp.navConfigTID);
							UENPCServer uENPCServer = nPCMan.FindNearestNPC(list, false, false, true) as UENPCServer;
							if (uENPCServer != null && uENPCServer.DistToHost < num2)
							{
								num = i;
								uEObject = uENPCServer;
								num2 = uENPCServer.DistToHost;
							}
						}
						continue;
					}
					switch (taskTargetTemp.finishMethod)
					{
					case UETaskDef.EFinishMethod.enumTMMonster:
					{
						UENPCMan nPCMan2 = UEGlobal.GetNPCMan();
						if (nPCMan2 != null && taskTargetTemp.targetMonParam != null)
						{
							List<uint> idList = new List<uint>(taskTargetTemp.targetMonParam.targetMonTIDs);
							UENPCMonster uENPCMonster = nPCMan2.FindNearestNPC(idList, true, true, false, true) as UENPCMonster;
							if (uENPCMonster != null && uENPCMonster.DistToHost < num2)
							{
								num = i;
								uEObject = uENPCMonster;
								num2 = uENPCMonster.DistToHost;
							}
						}
						break;
					}
					case UETaskDef.EFinishMethod.enumTMMine:
					{
						UEMatterMan matterMan = UEGlobal.GetMatterMan();
						if (matterMan != null && taskTargetTemp.targetMineParam != null)
						{
							UEMatterMine uEMatterMine = matterMan.FindNearestMine(taskTargetTemp.targetMineParam.targetMineTID, true);
							if (uEMatterMine != null && uEMatterMine.DistToHost < num2)
							{
								num = i;
								uEObject = uEMatterMine;
								num2 = uEMatterMine.DistToHost;
							}
						}
						break;
					}
					}
				}
				if (num >= 0 && uEObject != null)
				{
					UETaskDef.UETask.TaskTarget taskTargetTemp2 = taskMan.GetTaskTargetTemp(taskTID, (int)activeTaskByID.subTargetIDList[num]);
					if (taskTargetTemp2 != null)
					{
						if (taskTargetTemp2.navConfigTID != 0)
						{
							DATA_TYPE dt2;
							DATA_BASE data2 = UEGlobal.GetDataMan().GetData(taskTargetTemp2.navConfigTID, ID_SPACE.ID_SPACE_CONFIG, out dt2);
							if (data2 == null)
							{
								return false;
							}
							if (dt2 == DATA_TYPE.DT_NPC_CONFIG)
							{
								ExecuteTaskNPC(uEObject);
							}
						}
						else
						{
							switch (taskTargetTemp2.finishMethod)
							{
							case UETaskDef.EFinishMethod.enumTMMonster:
								ExecuteTaskSkillMonster(uEObject);
								break;
							case UETaskDef.EFinishMethod.enumTMMine:
								ExecuteTaskMine(uEObject);
								break;
							}
						}
					}
				}
			}
		}
		return true;
	}

	private void ExecuteTaskNPC(UEObject target)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && target != null)
		{
			UENPCServer uENPCServer = target as UENPCServer;
			if (uENPCServer != null)
			{
				UEHostInstr uEHostInstr = new UEHostInstr(INSTR_TYPE.INSTR_TALK);
				uEHostInstr.SetTalkParam(uENPCServer.NID);
				hostPlayer.FSM.AfterMoveInstr = uEHostInstr;
				hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_HP_TRACE);
			}
		}
	}

	private void ExecuteTaskSkillMonster(UEObject target)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || target == null)
		{
			return;
		}
		UENPCMonster uENPCMonster = target as UENPCMonster;
		if (uENPCMonster != null)
		{
			if (uENPCMonster.NID != hostPlayer.GetSelTarget())
			{
				hostPlayer.UCSelectTarget(uENPCMonster.NID);
			}
			UESkill activeSkillID = UEGlobal.GetActiveSkillID(0);
			UEHostInstr uEHostInstr = new UEHostInstr(INSTR_TYPE.INSTR_TASK_KILL_MONSTER);
			uEHostInstr.SetSkillCastParam(activeSkillID, uENPCMonster.NID);
			uEHostInstr.taskTID = taskTID;
			hostPlayer.FSM.AfterMoveInstr = uEHostInstr;
			hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_HP_TRACE);
		}
	}

	private void ExecuteTaskMine(UEObject target)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && target != null)
		{
			UEMatterMine uEMatterMine = target as UEMatterMine;
			if (uEMatterMine != null)
			{
				UEHostInstr uEHostInstr = new UEHostInstr(INSTR_TYPE.INSTR_MINE);
				uEHostInstr.SetMineParam(uEMatterMine.MID);
				hostPlayer.FSM.AfterMoveInstr = uEHostInstr;
				hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_HP_TRACE);
			}
		}
	}
}
