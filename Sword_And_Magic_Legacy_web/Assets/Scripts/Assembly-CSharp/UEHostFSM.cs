using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEHostFSM : UEObjFSM
{
	public class EventParamHP : EventParam
	{
		public byte cancel;

		public uint tid;

		public bool corpse;

		public bool stopSkill;

		public uint interruptSkill;
	}

	public class MovePushInfo
	{
		public bool ValidPush;

		public bool JoystickPush;

		public Vector3 PushDir;

		public float Speed;

		public MovePushInfo()
		{
			Reset();
		}

		public void Reset()
		{
			ValidPush = false;
			JoystickPush = false;
			PushDir = Vector3.zero;
			Speed = 0f;
		}
	}

	public class AutoMoveInfo
	{
		public bool Moving;

		public bool Reached;

		public int Path;

		public Vector3 DstPos;

		public float DistToDstH;

		public UECounter aniCnt;

		public UECounter timeCnt;

		public AutoMoveInfo()
		{
			timeCnt = new UECounter();
			aniCnt = new UECounter();
			Reset();
		}

		public void Reset()
		{
			ResetCnt();
			Moving = false;
			Reached = false;
			Path = 0;
			DstPos = Vector3.zero;
			DistToDstH = 0f;
		}

		public void ResetCnt()
		{
			timeCnt.pause = true;
			timeCnt.period = 2000u;
			timeCnt.Reset();
			aniCnt.pause = true;
			aniCnt.period = 2000u;
			aniCnt.Reset();
		}
	}

	public class TraceMoveInfo
	{
		public bool Tracing;

		public bool Reached;

		public TraceMoveInfo()
		{
			Reset();
		}

		public void Reset()
		{
			Tracing = false;
			Reached = false;
		}
	}

	public UEHostPlayer HostPlayer { get; private set; }

	public MovePushInfo PushInfo { get; private set; }

	public AutoMoveInfo AutoMove { get; private set; }

	public TraceMoveInfo TraceMove { get; private set; }

	public UEHostInstr AfterMoveInstr { get; set; }

	public UESkillVisual SkillVisual { get; set; }

	public uint CurCastSkill { get; set; }

	public UEHostFSM(UEHostPlayer hp)
		: base(hp)
	{
		base.Param = new EventParamHP();
		HostPlayer = hp;
		SkillVisual = new UESkillVisual(HostPlayer);
		PushInfo = new MovePushInfo();
		AutoMove = new AutoMoveInfo();
		TraceMove = new TraceMoveInfo();
	}

	private void EstimateMoveEnv()
	{
		if (GetCurStateAs_Dead() != null)
		{
			return;
		}
		UEHostPlayer.UEMoveInfo moveInfo = HostPlayer.MoveInfo;
		HostMoveCD moveCD = HostPlayer.MoveCD;
		moveInfo.MoveMode = MOVE_MODE.MOVE_STAND;
		if (moveInfo.PosLock)
		{
			if (!PushInfo.ValidPush)
			{
				return;
			}
			moveInfo.PosLock = false;
		}
		bool flag = false;
		if (!moveCD.OnSurface)
		{
			if (moveInfo.MoveMode != MOVE_MODE.MOVE_FALL)
			{
				moveInfo.MoveMode = MOVE_MODE.MOVE_FALL;
				flag = true;
			}
		}
		else
		{
			if (moveInfo.JumpCnt > 0)
			{
			}
			if (!moveCD.CanStay)
			{
				if (moveInfo.MoveMode != MOVE_MODE.MOVE_SLIDE)
				{
					moveInfo.MoveMode = MOVE_MODE.MOVE_SLIDE;
					flag = true;
				}
			}
			else if (PushInfo.ValidPush)
			{
				moveInfo.MoveMode = MOVE_MODE.MOVE_MOVE;
				flag = true;
			}
		}
		if (moveInfo.TrigJump)
		{
			OnEvent(EVENT_ID.EVENT_HP_JUMP);
		}
		else if (flag && GetCurStateAs_Move() == null)
		{
			OnEvent(EVENT_ID.EVENT_MOVE);
		}
	}

	public override void Tick(uint deltime)
	{
		TranslateMovePush(deltime);
		EstimateMoveEnv();
		base.Tick(deltime);
		if (SkillVisual != null)
		{
			SkillVisual.Tick(deltime);
		}
		if (GetCurStateAs_Move() == null)
		{
			HostPlayer.PlayMeetWallEffect(false, Vector3.zero, Vector3.up);
		}
	}

	public override EVENT_RET OnEvent(EVENT_ID evt)
	{
		return base.OnEvent(evt);
	}

	public void OnPosReset(bool poslock = true)
	{
		HostPlayer.MoveInfo.PosLock = poslock;
	}

	public UEHostStateDead GetCurStateAs_Dead()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_DEAD)
		{
			return base.curState as UEHostStateDead;
		}
		return null;
	}

	public UEHostStateStand GetCurStateAs_Stand()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_STAND)
		{
			return base.curState as UEHostStateStand;
		}
		return null;
	}

	public UEHostStateMove GetCurStateAs_Move()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_MOVE)
		{
			return base.curState as UEHostStateMove;
		}
		return null;
	}

	public UEHostStateEnchant GetCurStateAs_Enchant()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_ENCHANT)
		{
			return base.curState as UEHostStateEnchant;
		}
		return null;
	}

	public UEHostStateSession GetCurStateAs_Session()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_SESSION)
		{
			return base.curState as UEHostStateSession;
		}
		return null;
	}

	public UEHostStateControlled GetCurStateAs_Controlled()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_CONTROLLED)
		{
			return base.curState as UEHostStateControlled;
		}
		return null;
	}

	public UEHostStatePathMove GetCurStateAs_PathMove()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_PATHMOVE)
		{
			return base.curState as UEHostStatePathMove;
		}
		return null;
	}

	public UEHoststateWeddingParade GetCurStateAs_WeddingParade()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_WEDDINGPARADE)
		{
			return base.curState as UEHoststateWeddingParade;
		}
		return null;
	}

	public UEHostStateFunritureInteraction GetCurStateAs_FunritureInteraction()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_FURNITURE_INTERACTION)
		{
			return base.curState as UEHostStateFunritureInteraction;
		}
		return null;
	}

	protected override UEObjState CreateState(STATE_ID state)
	{
		UEObjState value = null;
		cachedStateDic.TryGetValue(state, out value);
		if (value != null)
		{
			value.ResetState();
		}
		else
		{
			switch (state)
			{
			case STATE_ID.STATE_STAND:
				value = new UEHostStateStand(this);
				break;
			case STATE_ID.STATE_MOVE:
				value = new UEHostStateMove(this);
				break;
			case STATE_ID.STATE_ENCHANT:
				value = new UEHostStateEnchant(this);
				break;
			case STATE_ID.STATE_CONTROLLED:
				value = new UEHostStateControlled(this);
				break;
			case STATE_ID.STATE_DEAD:
				value = new UEHostStateDead(this);
				break;
			case STATE_ID.STATE_PATHMOVE:
				value = new UEHostStatePathMove(this);
				break;
			case STATE_ID.STATE_HUGGED:
				value = new UEHostStateHugged(this);
				break;
			case STATE_ID.STATE_WEDDINGPARADE:
				value = new UEHoststateWeddingParade(this);
				break;
			case STATE_ID.STATE_FURNITURE_INTERACTION:
				value = new UEHostStateFunritureInteraction(this);
				break;
			}
			cachedStateDic.Add(state, value);
		}
		return value;
	}

	protected override EVENT_RET DispatchEvent(EVENT_ID evt)
	{
		UEHostState uEHostState = base.curState as UEHostState;
		if (uEHostState == null)
		{
			return EVENT_RET.NORESPONSE;
		}
		EVENT_RET result = EVENT_RET.NORESPONSE;
		switch (evt)
		{
		case EVENT_ID.EVENT_STAND:
			result = uEHostState.OnEvent_Stand();
			break;
		case EVENT_ID.EVENT_DEAD:
			result = uEHostState.OnEvent_Dead();
			break;
		case EVENT_ID.EVENT_REVIVE:
			result = uEHostState.OnEvent_Revive();
			break;
		case EVENT_ID.EVENT_CONTROLLED:
			result = uEHostState.OnEvent_Controlled();
			break;
		case EVENT_ID.EVENT_HUGGED:
			result = uEHostState.OnEvent_Hugged();
			break;
		case EVENT_ID.EVENT_MOVE:
			result = uEHostState.OnEvent_Move();
			break;
		case EVENT_ID.EVENT_PERFORM:
			result = uEHostState.OnEvent_Perform();
			break;
		case EVENT_ID.EVENT_SKILLMOVE:
			result = uEHostState.OnEvent_SkillMove();
			break;
		case EVENT_ID.EVENT_STARTSESSION:
			result = uEHostState.OnEvent_StartSession();
			break;
		case EVENT_ID.EVENT_STOPSESSION:
			result = uEHostState.OnEvent_StopSession();
			break;
		case EVENT_ID.EVENT_PATHMOVE:
			result = uEHostState.OnEvent_PathMove();
			break;
		case EVENT_ID.EVENT_HP_CANCEL:
			result = uEHostState.OnEvent_Cancel();
			break;
		case EVENT_ID.EVENT_HP_JUMP:
			result = uEHostState.OnEvent_Jump();
			break;
		case EVENT_ID.EVENT_HP_TOUCHDOWN:
			result = uEHostState.OnEvent_TouchDown();
			break;
		case EVENT_ID.EVENT_HP_TRACE:
			result = uEHostState.OnEvent_Trace();
			break;
		case EVENT_ID.EVENT_HP_SERVMOVE:
			result = uEHostState.OnEvent_ServMove();
			break;
		case EVENT_ID.EVENT_HP_LOOT:
			result = uEHostState.OnEvent_Loot();
			break;
		case EVENT_ID.EVENT_HP_MINE:
			result = uEHostState.OnEvent_Mine();
			break;
		case EVENT_ID.EVENT_HP_USE:
			result = uEHostState.OnEvent_Use();
			break;
		case EVENT_ID.EVENT_HP_SERVICE:
			result = uEHostState.OnEvent_ServMove();
			break;
		case EVENT_ID.EVENT_HP_RESETPOS:
			result = uEHostState.OnEvent_ResetHostPos();
			break;
		case EVENT_ID.EVENT_HP_AUTOMOVE:
			result = uEHostState.OnEvent_AutoMove();
			break;
		case EVENT_ID.EVENT_INTERRUPT_SKILL:
			result = uEHostState.OnEvent_InterruptSkill();
			break;
		case EVENT_ID.EVENT_WEDDINGPARADE:
			result = uEHostState.OnEvent_Parade();
			break;
		case EVENT_ID.EVENT_FURNITURE_INTERACTION:
			result = uEHostState.OnEvent_FrunitureInteraction();
			break;
		}
		return result;
	}

	public void StopAutoMove(bool cancelled)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.AutoMountTraceTask = false;
		}
		UEHostInstr afterMoveInstr = AfterMoveInstr;
		if (!cancelled && afterMoveInstr != null && afterMoveInstr.CanTouchTarget())
		{
			afterMoveInstr.Excute();
			afterMoveInstr = null;
		}
		AutoMove.Reset();
		UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
		if (autoMoveAgent != null)
		{
			autoMoveAgent.Reset();
		}
		UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
		if (progerssMan != null)
		{
			progerssMan.Hide(UEProgressMan.DlgProgressType.Transport);
		}
	}

	public void StopTraceMove(bool cancelled)
	{
		if (!cancelled && AfterMoveInstr != null && AfterMoveInstr.CanTouchTarget())
		{
			UEHostInstr afterMoveInstr = AfterMoveInstr;
			if (afterMoveInstr.CanTouchTarget())
			{
				afterMoveInstr.Excute();
				afterMoveInstr = null;
			}
		}
		if (AfterMoveInstr != null && AfterMoveInstr.instrType == UEHostInstr.INSTR_TYPE.INSTR_HOME_TRACE)
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj((int)AfterMoveInstr.idTarget);
			if (furnitureObj != null)
			{
				UEInteractFurnitureActionOperate uEInteractFurnitureActionOperate = furnitureObj.InteractOperate as UEInteractFurnitureActionOperate;
				if (uEInteractFurnitureActionOperate != null)
				{
					uEInteractFurnitureActionOperate.isEventActive = false;
				}
			}
		}
		TraceMove.Reset();
	}

	private void TranslateMovePush(uint deltime)
	{
		PushInfo.Reset();
		UEHostPlayer.UEMoveInfo moveInfo = HostPlayer.MoveInfo;
		UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
		if (moveInfo.JoystickDir != Vector2.zero)
		{
			UEGameCamCtrl curCtrlAsGame = UEGlobal.GetGameRun().CamCtrlMan.GetCurCtrlAsGame();
			Transform transform = UEEngineRoot.UECamera.CameraMain.transform;
			if (curCtrlAsGame != null && transform != null)
			{
				PushInfo.PushDir = transform.right * moveInfo.JoystickDir.x + transform.forward * moveInfo.JoystickDir.y;
				PushInfo.Speed = HostPlayer.GetMoveSpeed();
				PushInfo.PushDir.y = 0f;
				PushInfo.PushDir.Normalize();
				PushInfo.ValidPush = true;
				PushInfo.JoystickPush = true;
			}
		}
		if (PushInfo.ValidPush)
		{
			return;
		}
		if (TraceMove.Tracing)
		{
			switch (AfterMoveInstr.instrType)
			{
			case UEHostInstr.INSTR_TYPE.INSTR_LOOT:
			case UEHostInstr.INSTR_TYPE.INSTR_PICK:
			case UEHostInstr.INSTR_TYPE.INSTR_MINE:
			case UEHostInstr.INSTR_TYPE.INSTR_TALK:
			case UEHostInstr.INSTR_TYPE.INSTR_CASTSKILL:
			case UEHostInstr.INSTR_TYPE.INSTR_TASK_KILL_MONSTER:
			{
				long num = ((AfterMoveInstr == null) ? 0 : AfterMoveInstr.idTarget);
				UEObject uEObject = UEGlobal.GetObject(num);
				if (uEObject == null || uEObject.IsDead())
				{
					StopTraceMove(true);
					break;
				}
				Vector3 objPosAsSkillTarget = UEObjectUtil.GetObjPosAsSkillTarget(num);
				if (objPosAsSkillTarget == UEGlobal.INVALID_POS)
				{
					StopTraceMove(true);
					break;
				}
				PushInfo.ValidPush = true;
				PushInfo.JoystickPush = false;
				PushInfo.PushDir = objPosAsSkillTarget - HostPlayer.GetPos();
				PushInfo.PushDir.y = 0f;
				PushInfo.PushDir.Normalize();
				PushInfo.Speed = HostPlayer.GetMoveSpeed();
				break;
			}
			case UEHostInstr.INSTR_TYPE.INSTR_HOME_TRACE:
				if (AfterMoveInstr != null)
				{
					Vector3 targetPos = AfterMoveInstr.targetPos;
					PushInfo.ValidPush = true;
					PushInfo.JoystickPush = false;
					PushInfo.PushDir = targetPos - HostPlayer.GetPos();
					PushInfo.PushDir.y = 0f;
					PushInfo.PushDir.Normalize();
					PushInfo.Speed = HostPlayer.GetMoveSpeed();
				}
				break;
			case UEHostInstr.INSTR_TYPE.INSTR_TASK:
			case UEHostInstr.INSTR_TYPE.INSTR_CHANGE_LINE:
				break;
			}
		}
		else
		{
			if (!AutoMove.Moving)
			{
				return;
			}
			UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
			if (autoMoveAgent == null)
			{
				StopAutoMove(true);
			}
			if (autoMoveAgent.GetNextPosInCurrentMap(ref AutoMove.Path, ref AutoMove.DstPos))
			{
				if (autoMoveAgent.isCrossInstance)
				{
					if (HostPlayer.Fighting)
					{
						AutoMove.aniCnt.pause = true;
						AutoMove.aniCnt.Reset();
						AutoMove.timeCnt.Reset();
						if (progerssMan != null)
						{
							progerssMan.Hide(UEProgressMan.DlgProgressType.Transport);
						}
					}
					if (AutoMove.aniCnt.pause)
					{
						if (AutoMove.timeCnt.IncCounter(deltime))
						{
							AutoMove.aniCnt.pause = false;
							if (progerssMan != null)
							{
								progerssMan.Show(UEProgressMan.DlgProgressType.Transport, 0f, (float)AutoMove.aniCnt.period * 0.001f);
							}
						}
						float radius = 0f;
						if (autoMoveAgent.GetCurTransRadius(ref radius))
						{
							float num2 = UEMathUtil.MagnitudeH(HostPlayer.GetPos() - AutoMove.DstPos);
							if (num2 <= radius)
							{
								if (progerssMan != null)
								{
									progerssMan.Hide(UEProgressMan.DlgProgressType.Transport);
								}
								AutoMove.aniCnt.pause = false;
								AutoMove.aniCnt.counter = AutoMove.aniCnt.period - 1;
							}
						}
					}
					else if (!AutoMove.aniCnt.IsFull() && AutoMove.aniCnt.IncCounter(deltime))
					{
						int instanceID = -1;
						int transPointID = -1;
						if (autoMoveAgent.GetTransDestInfo(ref instanceID, ref transPointID))
						{
							UEC2SCmd.UEGSC2STransport(instanceID, transPointID);
						}
					}
				}
				PushInfo.ValidPush = true;
				PushInfo.JoystickPush = false;
				PushInfo.PushDir = AutoMove.DstPos - HostPlayer.GetPos();
				PushInfo.PushDir.y = 0f;
				PushInfo.PushDir.Normalize();
				PushInfo.Speed = HostPlayer.GetMoveSpeed();
				AutoMove.DistToDstH = UEMathUtil.MagnitudeH(HostPlayer.GetPos() - AutoMove.DstPos);
			}
			else
			{
				StopAutoMove(true);
			}
		}
	}

	public bool IsMoveState()
	{
		return IsAllMoveBaseState((int)GetCurStateID());
	}

	public bool IsAllMoveBaseState(int stateId)
	{
		return stateId == 3;
	}

	public EventParamHP GetEventParam()
	{
		return (EventParamHP)base.Param;
	}

	public bool IsReachAutoMoveDest()
	{
		if (AutoMove.Moving && AutoMove.aniCnt.IsFull())
		{
			return true;
		}
		return false;
	}

	public void OnFighingStateChanged()
	{
		if (HostPlayer != null)
		{
			if (HostPlayer.PrepareFighting)
			{
				HostPlayer.PlayAction(PLAYER_ACTION.ACT_BEGIN_FIGHT);
			}
			else
			{
				HostPlayer.PlayAction(PLAYER_ACTION.ACT_FINISH_FIGHT);
			}
			UEHostStateStand curStateAs_Stand = GetCurStateAs_Stand();
			if (curStateAs_Stand != null)
			{
				HostPlayer.PlayStandAction();
			}
		}
	}

	public void OnDyingStateChanged()
	{
		UEHostStateStand curStateAs_Stand = GetCurStateAs_Stand();
		if (curStateAs_Stand != null && HostPlayer != null)
		{
			HostPlayer.PlayStandAction();
		}
	}

	public void OnFloatingStateChanged()
	{
		if (HostPlayer != null)
		{
			if (!HostPlayer.IsFloating())
			{
				HostPlayer.PlayAction(PLAYER_ACTION.ACT_FLOAT_OVER);
			}
			UEHostStateStand curStateAs_Stand = GetCurStateAs_Stand();
			if (curStateAs_Stand != null)
			{
				HostPlayer.PlayStandAction();
			}
		}
	}
}
