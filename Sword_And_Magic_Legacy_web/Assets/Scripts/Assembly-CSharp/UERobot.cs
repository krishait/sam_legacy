using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UERobot
{
	public struct RobotConfig
	{
		public bool bAutoPickUp;

		public bool bAutoRevive;

		public bool bAutoAcceptTeam;

		public bool bOnlyFriendTeam;

		public bool bAutoPKProtect;

		public bool bAutoAtkSkill;

		public bool bAutoControlSkill;

		public bool bAutoAOESkill;

		public bool bAutoXPSkill;

		public bool bFixFightPos;

		public float fFightRange;

		public float fInstanceFightRange;

		public int nPickUpMask;
	}

	public class SkillBtn
	{
		public const int BTN_NORMAL = 0;

		public const int BTN_AOE = 1;

		public const int BTN_CONTROL = 2;

		public const int BTN_DEFENSE = 3;

		public const int BTN_BURST = 4;

		public const int BTN_COUNT = 5;
	}

	public enum WorkState
	{
		WORK_STATE_NORMAL = 0,
		WORK_STATE_GATHER = 1,
		WORK_STATE_WAYBACK = 2
	}

	public enum RobotSourceType
	{
		SOURCE_NONE = -1,
		SOURCE_MANNUAL = 0,
		SOURCE_TASK = 1
	}

	private UECounter _workCnt;

	private WorkState _curWorkState;

	private RobotConfig _robotConfig;

	private Vector3 _workPos;

	private int _workInstanceId;

	private RobotSourceType _sourceType;

	private bool _isRunning;

	private const uint specialDungeonID = 4825u;

	private bool isStuck;

	private const float NEAR_WORK_POS = 1f;

	private uint mTaskID;

	public UECounter _skillCnt;

	public UECounter _backCnt;

	public const uint NO_SKILL_TIME = 15000u;

	public const uint NO_SKILL_TIME_DUNGEON = 60000u;

	public const uint BACK_TO_WORKPOS_TIME = 30000u;

	public UERobot()
	{
		_isRunning = false;
		_workCnt = new UECounter();
		_workCnt.period = 500u;
		_workCnt.Reset();
		_skillCnt = new UECounter();
		_skillCnt.period = 15000u;
		_skillCnt.Reset();
		_backCnt = new UECounter();
		_backCnt.period = 30000u;
		_backCnt.Reset();
		_curWorkState = WorkState.WORK_STATE_NORMAL;
		_workInstanceId = 0;
		_workPos = UEGlobal.INVALID_POS;
		_sourceType = RobotSourceType.SOURCE_NONE;
		LoadDefaultConfig();
	}

	public RobotConfig GetConfig()
	{
		return _robotConfig;
	}

	public Vector3 GetWorkPos()
	{
		return _workPos;
	}

	public WorkState GetWorkState()
	{
		return _curWorkState;
	}

	public float GetCurFightRange()
	{
		return (!UEPlayerUtil.IsHostInInstance()) ? _robotConfig.fFightRange : _robotConfig.fInstanceFightRange;
	}

	private void LoadDefaultConfig()
	{
		_robotConfig = default(RobotConfig);
		_robotConfig.fFightRange = 30f;
		_robotConfig.fInstanceFightRange = 100f;
		_robotConfig.bAutoPickUp = true;
		_robotConfig.bAutoAcceptTeam = true;
		_robotConfig.bOnlyFriendTeam = false;
		_robotConfig.bAutoRevive = false;
		_robotConfig.bAutoPKProtect = true;
		_robotConfig.bAutoAtkSkill = true;
		_robotConfig.bAutoControlSkill = true;
		_robotConfig.bAutoAOESkill = true;
		_robotConfig.bAutoXPSkill = false;
		_robotConfig.bFixFightPos = false;
	}

	public void ResetCnt()
	{
		_skillCnt.Reset();
		_backCnt.Reset();
		isStuck = false;
	}

	public void SetRun(bool isRunning, RobotSourceType source = RobotSourceType.SOURCE_MANNUAL)
	{
		mTaskID = 0u;
		SetRobotState(isRunning, source);
	}

	public void RunForTask(uint taskId, bool isRunning, RobotSourceType source = RobotSourceType.SOURCE_MANNUAL)
	{
		mTaskID = taskId;
		SetRobotState(isRunning, source);
	}

	public void EndForTask(uint taskId)
	{
		if (mTaskID != 0 && taskId == mTaskID)
		{
			if (IsRunning())
			{
				SetRobotState(false);
			}
			mTaskID = 0u;
		}
	}

	private void SetRobotState(bool isRunning, RobotSourceType source = RobotSourceType.SOURCE_MANNUAL)
	{
		_curWorkState = WorkState.WORK_STATE_NORMAL;
		ResetCnt();
		if (isRunning)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOST_ROBOT_START"), DlgTipMan.MessageType.SUCCES);
			if (UEPlayerUtil.IsHostInInstance())
			{
				_robotConfig.bFixFightPos = false;
			}
			else
			{
				_robotConfig.bFixFightPos = true;
			}
			_workInstanceId = ((UEGlobal.GetCurWorld() != null) ? UEGlobal.GetCurWorld().InstanceID : 0);
			if (UEPlayerUtil.IsHostInInstance())
			{
				_skillCnt = new UECounter();
				_skillCnt.period = 60000u;
				_skillCnt.Reset();
			}
			if (!_isRunning)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null)
				{
					long selTarget = hostPlayer.GetSelTarget();
					UEObject uEObject = UEGlobal.GetObject(selTarget);
					if (uEObject != null)
					{
						_workPos = uEObject.GetPos();
					}
					else
					{
						_workPos = hostPlayer.GetPos();
					}
				}
				else
				{
					_workPos = UEGlobal.INVALID_POS;
				}
			}
			else
			{
				_workPos = ((UEGlobal.GetHostPlayer() == null) ? UEGlobal.INVALID_POS : UEGlobal.GetHostPlayer().GetPos());
			}
			_sourceType = source;
		}
		else
		{
			_workInstanceId = 0;
			_workPos = UEGlobal.INVALID_POS;
			_sourceType = RobotSourceType.SOURCE_NONE;
		}
		_isRunning = isRunning;
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null)
		{
			dialog.UpdateRobotSprite();
		}
	}

	public bool IsSourceFromTask()
	{
		return _sourceType == RobotSourceType.SOURCE_TASK;
	}

	public bool IsSourceFromMannual()
	{
		return _sourceType == RobotSourceType.SOURCE_MANNUAL;
	}

	public bool IsRunning()
	{
		return _isRunning;
	}

	public void Tick(uint deltaTime)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.IsDead())
		{
			if (_isRunning)
			{
				TickDeadWork(deltaTime);
			}
			return;
		}
		if (_isRunning)
		{
			AlwaysTick(deltaTime);
		}
		if ((!hostPlayer.IsAutoMoving() || UEPlayerUtil.IsHostInInstance()) && _isRunning)
		{
			TickRunningWork(deltaTime);
		}
	}

	private void AlwaysTick(uint deltaTime)
	{
		_skillCnt.pause = true;
		_backCnt.pause = true;
		switch (_curWorkState)
		{
		case WorkState.WORK_STATE_NORMAL:
			_skillCnt.pause = false;
			if (_skillCnt.IncCounter(deltaTime))
			{
				isStuck = true;
				_curWorkState = WorkState.WORK_STATE_WAYBACK;
				_skillCnt.Reset();
			}
			break;
		case WorkState.WORK_STATE_WAYBACK:
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer == null)
			{
				break;
			}
			float num = UEMathUtil.MagnitudeH(_workPos - hostPlayer.GetPos());
			if (num > 1f)
			{
				_backCnt.pause = false;
				if (_backCnt.IncCounter(deltaTime))
				{
					if (UEGlobal.GetQuickGoto() != null && UEGlobal.GetQuickGoto().CheckCanQuickGotoHangRobot())
					{
						UEGlobal.GetQuickGoto().QuickGoto(true);
						isStuck = false;
					}
					_backCnt.Reset();
				}
			}
			else
			{
				isStuck = false;
			}
			break;
		}
		}
	}

	private void TickRunningWork(uint deltaTime)
	{
		if (_isRunning && _workCnt.IncCounter(deltaTime))
		{
			_workCnt.Reset();
			switch (_curWorkState)
			{
			case WorkState.WORK_STATE_NORMAL:
				UpdateNormalWork();
				break;
			case WorkState.WORK_STATE_GATHER:
				UpdateGatherMines();
				break;
			case WorkState.WORK_STATE_WAYBACK:
				UpdateWayBackWork();
				break;
			}
		}
	}

	private void UpdateGatherMines()
	{
		if (_sourceType != RobotSourceType.SOURCE_TASK)
		{
			_curWorkState = WorkState.WORK_STATE_NORMAL;
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && !hostPlayer.IsTracingMine() && !hostPlayer.GatherParam.isGathering)
		{
			float num = UEMathUtil.MagnitudeH(_workPos - hostPlayer.GetPos());
			if (_robotConfig.bFixFightPos && num > GetCurFightRange())
			{
				CheckDoWayBack();
			}
			else
			{
				_curWorkState = WorkState.WORK_STATE_NORMAL;
			}
		}
	}

	private void UpdateWayBackWork()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && !hostPlayer.IsAutoMoving())
		{
			float num = UEMathUtil.MagnitudeH(_workPos - hostPlayer.GetPos());
			if ((_robotConfig.bFixFightPos && num > GetCurFightRange()) || isStuck)
			{
				CheckDoWayBack();
			}
			else
			{
				_curWorkState = WorkState.WORK_STATE_NORMAL;
			}
		}
	}

	private void UpdateNormalWork()
	{
		if (_curWorkState != WorkState.WORK_STATE_NORMAL)
		{
			return;
		}
		if (CheckGatherMines())
		{
			_curWorkState = WorkState.WORK_STATE_GATHER;
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.InQTEState)
		{
			return;
		}
		long num = hostPlayer.GetSelTarget();
		UEObject uEObject = UEGlobal.GetObject(num);
		if (CheckDoWayBack() && uEObject == null)
		{
			_curWorkState = WorkState.WORK_STATE_WAYBACK;
			return;
		}
		if (uEObject == null && hostPlayer.skillHandeler != null)
		{
			num = hostPlayer.skillHandeler.AutoSelectTarget();
			uEObject = UEGlobal.GetObject(num);
			if (_robotConfig.bFixFightPos && uEObject != null && _workPos != UEGlobal.INVALID_POS && UEMathUtil.MagnitudeH(uEObject.GetPos() - _workPos) > GetCurFightRange())
			{
				return;
			}
			if (uEObject != null)
			{
				hostPlayer.UCSelectTarget(num);
			}
		}
		if (uEObject == null)
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon == null || !UEPlayerUtil.IsHostInInstance() || dungeon.CurTemplID != 4825)
			{
				return;
			}
		}
		if (_robotConfig.bFixFightPos && uEObject != null && _workPos != UEGlobal.INVALID_POS && UEMathUtil.MagnitudeH(uEObject.GetPos() - _workPos) > GetCurFightRange())
		{
			hostPlayer.UNSelectTarget();
			return;
		}
		UEShortcutSet uEShortcutSet = null;
		uEShortcutSet = ((!hostPlayer.IsUsingShapedSkill()) ? UEShortcutMan.Get().GetNormalSCSet() : UEShortcutMan.Get().GetChangedSCSet());
		if (uEShortcutSet == null || UEGlobal.GetConfig() == null)
		{
			return;
		}
		UEShortcut uEShortcut = null;
		if (UEGlobal.GetConfig().GameSet.useServantSkill && UEShortcutMan.Get() != null)
		{
			UEShortcutSkill servantShortCut = UEShortcutMan.Get().GetServantShortCut();
			if (servantShortCut != null)
			{
				UESkill skill = servantShortCut.GetSkill();
				if (skill != null && skill.ReadyToCast())
				{
					uEShortcut = servantShortCut;
				}
			}
		}
		if (uEShortcut == null)
		{
			uEShortcut = GetShortCutSkill(uEShortcutSet, uEObject, true);
		}
		if (uEShortcut == null)
		{
			uEShortcut = GetShortCutSkill(uEShortcutSet, uEObject, false);
		}
		if (uEShortcut == null)
		{
			uEShortcut = uEShortcutSet.GetShortcut(0);
		}
		if (uEShortcut == null || hostPlayer.skillHandeler == null)
		{
			return;
		}
		UEShortcutSkill uEShortcutSkill = uEShortcut as UEShortcutSkill;
		if (uEShortcutSkill == null)
		{
			return;
		}
		UESkill skill2 = uEShortcutSkill.GetSkill();
		if (skill2 == null)
		{
			return;
		}
		if (uEObject != null && !hostPlayer.skillHandeler.CanSkillTouchTarget(skill2, uEObject, true))
		{
			if (hostPlayer.FSM.AfterMoveInstr == null || (!hostPlayer.IsAutoTracing() && !hostPlayer.IsAutoMoving()) || hostPlayer.FSM.AfterMoveInstr.idTarget != num)
			{
				hostPlayer.skillHandeler.DoSkillTraceCast(skill2, num);
			}
		}
		else
		{
			uEShortcutSkill.Execute(false, false);
		}
	}

	private bool CheckGatherMines()
	{
		if (_sourceType != RobotSourceType.SOURCE_TASK)
		{
			return false;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			UETaskDef.ActiveTask activeTask = null;
			activeTask = ((!UEPlayerUtil.IsHostInInstance()) ? hostTaskMan.GetActiveMainTask() : hostTaskMan.GetActiveRegionTask());
			if (activeTask != null && activeTask.IsNeedGatherMine())
			{
				int num = -1;
				float num2 = float.MaxValue;
				UEObject uEObject = null;
				for (int i = 0; i < activeTask.subTargetIDList.Count; i++)
				{
					UETaskDef.UETask.TaskTarget taskTarget = activeTask.taskTemp.taskTargets[(int)activeTask.subTargetIDList[i]];
					if (taskTarget == null || taskTarget.navConfigTID != 0)
					{
						continue;
					}
					UETaskDef.EFinishMethod finishMethod = taskTarget.finishMethod;
					if (finishMethod != UETaskDef.EFinishMethod.enumTMMine)
					{
						continue;
					}
					UEMatterMan matterMan = UEGlobal.GetMatterMan();
					if (matterMan != null && taskTarget.targetMineParam != null)
					{
						UEMatterMine uEMatterMine = matterMan.FindNearestMine(taskTarget.targetMineParam.targetMineTID, true);
						if (uEMatterMine != null && uEMatterMine.DistToHost < num2)
						{
							num = i;
							uEObject = uEMatterMine;
						}
					}
				}
				if (num >= 0)
				{
					UETaskDef.UETask.TaskTarget taskTarget2 = activeTask.taskTemp.taskTargets[(int)activeTask.subTargetIDList[num]];
					if (taskTarget2 != null)
					{
						UETaskDef.EFinishMethod finishMethod2 = taskTarget2.finishMethod;
						if (finishMethod2 == UETaskDef.EFinishMethod.enumTMMine)
						{
							UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
							if (hostPlayer == null)
							{
								return false;
							}
							if (uEObject != null)
							{
								UEMatterMine uEMatterMine2 = uEObject as UEMatterMine;
								if (uEMatterMine2 != null)
								{
									UEHostInstr uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_MINE);
									uEHostInstr.SetMineParam(uEMatterMine2.MID);
									hostPlayer.FSM.AfterMoveInstr = uEHostInstr;
									hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_HP_TRACE);
									return true;
								}
							}
						}
					}
				}
			}
		}
		return false;
	}

	private UEShortcut GetShortCutSkill(UEShortcutSet curSkillSet, UEObject target, bool checkCanTouchObj)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return null;
		}
		UEShortcut uEShortcut = null;
		if (uEShortcut == null)
		{
			for (int num = 4; num > 0; num--)
			{
				if ((UEGlobal.GetConfig().GameSet.useBurstSkill || num != 4) && (UEGlobal.GetConfig().GameSet.useDefenseSkill || num != 3) && (UEGlobal.GetConfig().GameSet.useBreakSkill || num != 2) && (UEGlobal.GetConfig().GameSet.useAOESkill || num != 1))
				{
					UEShortcutSkill uEShortcutSkill = curSkillSet.GetShortcut(num) as UEShortcutSkill;
					if (uEShortcutSkill != null)
					{
						UESkill skill = uEShortcutSkill.GetSkill();
						if (skill != null && skill.ReadyToCast())
						{
							if (checkCanTouchObj)
							{
								if (target != null && hostPlayer.skillHandeler.CanSkillTouchTarget(skill, target, true))
								{
									return curSkillSet.GetShortcut(num);
								}
							}
							else if (!uEShortcutSkill.IsCurrentSkillDefault())
							{
								return curSkillSet.GetShortcut(num);
							}
						}
					}
				}
			}
		}
		if (uEShortcut == null)
		{
			for (int i = 1; i < 5; i++)
			{
				if ((!UEGlobal.GetConfig().GameSet.useAOESkill && i == 1) || (!UEGlobal.GetConfig().GameSet.useBreakSkill && i == 2) || (!UEGlobal.GetConfig().GameSet.useDefenseSkill && i == 3) || (!UEGlobal.GetConfig().GameSet.useBurstSkill && i == 4))
				{
					continue;
				}
				UEShortcutSkill uEShortcutSkill2 = curSkillSet.GetShortcut(i) as UEShortcutSkill;
				if (uEShortcutSkill2 == null)
				{
					continue;
				}
				UESkill skill2 = uEShortcutSkill2.GetSkill();
				if (skill2 != null && skill2.ReadyToCast())
				{
					if (!checkCanTouchObj)
					{
						return curSkillSet.GetShortcut(i);
					}
					if (target != null && hostPlayer.skillHandeler.CanSkillTouchTarget(skill2, target, true))
					{
						return curSkillSet.GetShortcut(i);
					}
				}
			}
		}
		return uEShortcut;
	}

	private bool CheckDoWayBack()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (!isStuck)
		{
			if (!_robotConfig.bFixFightPos)
			{
				return false;
			}
			float num = UEMathUtil.MagnitudeH(_workPos - hostPlayer.GetPos());
			if (num <= GetCurFightRange())
			{
				return false;
			}
			if (hostPlayer.IsAutoTracing())
			{
				return false;
			}
			if (!hostPlayer.CanDo(UEHostPlayer.CANDO_WORK.AUTOMOVE))
			{
				return false;
			}
			if (hostPlayer.IsAutoMoving())
			{
				return true;
			}
		}
		UENPCMan nPCMan = UEGlobal.GetNPCMan();
		if ((nPCMan == null || !nPCMan.HaveEnemyNPCAround(GetCurFightRange()) || isStuck) && UEGlobal.GetAutoMoveAgent() != null && UEGlobal.GetAutoMoveAgent().FindPathToPos(UEGlobal.GetCurWorld().InstanceID, UEGlobal.GetHostPlayer().GetPos(), _workInstanceId, _workPos))
		{
			UEHostInstr uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_UNKNOWN);
			uEHostInstr.destInstanceID = _workInstanceId;
			uEHostInstr.targetPos = _workPos;
			hostPlayer.FSM.AfterMoveInstr = uEHostInstr;
			hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_HP_AUTOMOVE);
			return true;
		}
		return false;
	}

	private void TickDeadWork(uint deltaTime)
	{
	}

	public bool CanOpenRobot(bool showNotify)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().InstanceID == 4)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_HERE"));
			}
			return false;
		}
		if (hostPlayer.GetWeaponID(true) == 0)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_NO_WEAPON"));
			}
			return false;
		}
		if (hostPlayer.BindMode != BIND_MODE.BIND_NONE)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ROBOT_ERROR_BIND"));
			}
			return false;
		}
		if (hostPlayer.isRidingMultiMountWithOther())
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ROBOT_ERROR_MULTI_MOUNT"));
			}
			return false;
		}
		if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_IN_HOME"));
			}
			return false;
		}
		if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsCurrentInHomeMap())
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_IN_HOME_LAND"));
			}
			return false;
		}
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null && UEGlobal.IsLimited(clientSpecialConf.RobotLimitID))
		{
			return false;
		}
		return true;
	}
}
