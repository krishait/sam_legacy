using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEHostStateMove : UEHostState
{
	private bool mStandJump;

	private int mBeforeTransCnt;

	private int mAfterTransCnt;

	private bool mMeetSlope;

	private MOVE_MODE mLastMoveMode;

	private bool mToStop;

	private bool mRequestMount;

	private UECounter mCounter;

	private UECounter stack_Counter;

	private const int STACKkPERIOD = 5000;

	private const float STACKDISTANCE = 0.5f;

	private Vector3 tempPos;

	public UEHostStateMove(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_MOVE;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		mStandJump = false;
		mMeetSlope = false;
		mToStop = false;
		mRequestMount = false;
		mHostPlayer.MoveCtrl.LastSevPos = mHostPlayer.GetPos();
		mLastMoveMode = MOVE_MODE.MOVE_STAND;
		mCounter = new UECounter();
		mCounter.period = 500u;
		mCounter.Reset();
		stack_Counter = new UECounter();
		stack_Counter.period = 5000u;
		stack_Counter.Reset();
	}

	public void PrepareTransmit()
	{
		mBeforeTransCnt = 2000;
	}

	public void AfterTransmit(int cnt)
	{
		mBeforeTransCnt = 0;
		mAfterTransCnt = cnt;
	}

	public override EVENT_RET OnEvent_Stand()
	{
		bool revive = mObjFSM.Param.Stand.revive;
		if (mHostPlayer != null)
		{
			mHostPlayer.PlayStandAction(false, revive);
		}
		return EVENT_RET.PROCESSED;
	}

	public override EVENT_RET OnEvent_Trace()
	{
		if (mHostFSM.AfterMoveInstr == null)
		{
			ChangeToStand();
			return EVENT_RET.PROCESSED;
		}
		ResetStack(mHostPlayer.GetPos());
		mHostFSM.StopAutoMove(true);
		mHostFSM.TraceMove.Reset();
		mHostFSM.TraceMove.Tracing = true;
		return EVENT_RET.PROCESSED;
	}

	public override EVENT_RET OnEvent_AutoMove()
	{
		if (mHostFSM.AfterMoveInstr != null && mHostFSM.AfterMoveInstr.CanTouchTarget(true))
		{
			UEHostInstr afterMoveInstr = mHostFSM.AfterMoveInstr;
			mHostFSM.AfterMoveInstr = null;
			if (afterMoveInstr != null)
			{
				afterMoveInstr.Excute();
				afterMoveInstr = null;
			}
		}
		if (mHostFSM.AfterMoveInstr == null)
		{
			ChangeToStand();
			return EVENT_RET.PROCESSED;
		}
		mHostFSM.StopTraceMove(true);
		mHostFSM.AutoMove.Reset();
		mHostFSM.AutoMove.Moving = true;
		UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
		if (autoMoveAgent == null)
		{
			mHostFSM.StopAutoMove(true);
		}
		else if (autoMoveAgent.isCrossInstance)
		{
			mHostFSM.AutoMove.timeCnt.pause = false;
		}
		return EVENT_RET.PROCESSED;
	}

	private void FinishMove(bool lockpos)
	{
		mLastMoveMode = MOVE_MODE.MOVE_STAND;
	}

	private bool OnTickMove(MOVE_MODE mode)
	{
		if (mode == mLastMoveMode)
		{
			return false;
		}
		HostMoveCD moveCD = mHostPlayer.MoveCD;
		switch (mode)
		{
		case MOVE_MODE.MOVE_FALL:
			moveCD.ResetCDInfo();
			break;
		}
		mLastMoveMode = mode;
		return true;
	}

	public override bool Tick(uint deltime)
	{
		if (!base.Tick(deltime))
		{
			return false;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null)
		{
			return false;
		}
		if (mHostFSM.SkillVisual.IsMoving())
		{
			return true;
		}
		if (mHostFSM.PushInfo.JoystickPush)
		{
			mHostFSM.StopAutoMove(true);
			mHostFSM.StopTraceMove(true);
		}
		if (!mCounter.IsFull())
		{
			mCounter.IncCounter(UEGlobal.GetTickTime());
		}
		else if (mHostPlayer.MountID == 0 && !mRequestMount && !mHostPlayer.Fighting && !mHostPlayer.PrepareFighting && mHostPlayer.AutoMountTraceTask && curWorld.InstInfo != null && !curWorld.InstInfo.ForbidRide)
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount != null && hostMount.ActiveMount != 0 && (hostMount.CanCurMountBeCalled((int)hostMount.ActiveMount) || hostMount.BeInTimeLimitActiveState((int)hostMount.ActiveMount)))
			{
				hostMount.RequestMount(1, (int)hostMount.ActiveMount);
				mRequestMount = true;
			}
		}
		UEHostPlayer.UEMoveInfo moveInfo = mHostPlayer.MoveInfo;
		bool flag = OnTickMove(moveInfo.MoveMode);
		if (moveInfo.MoveMode == MOVE_MODE.MOVE_STAND || (!flag && mToStop))
		{
			mHostPlayer.MoveCtrl.UpdateMoveStamp(mHostPlayer.GetPos(), mHostPlayer.GetDir(), false, true);
			HostMoveCD moveCD = mHostPlayer.MoveCD;
			moveCD.ClipVel = Vector3.zero;
			ChangeToStand();
			return true;
		}
		if (moveInfo.MoveMode == MOVE_MODE.MOVE_FALL)
		{
			Tick_Fall(deltime);
		}
		else if (moveInfo.MoveMode == MOVE_MODE.MOVE_SLIDE)
		{
			Tick_Slide(deltime);
		}
		else if (moveInfo.MoveMode == MOVE_MODE.MOVE_MOVE)
		{
			Tick_Walk(deltime);
		}
		return true;
	}

	private void TickAutoMove(uint deltime)
	{
	}

	private void TickTraceMove(uint delTime)
	{
	}

	private void Tick_Walk(uint deltime)
	{
		UEHostPlayer.UEMoveInfo moveInfo = mHostPlayer.MoveInfo;
		UEHostMove moveCtrl = mHostPlayer.MoveCtrl;
		float moveSpeed = mHostPlayer.GetMoveSpeed();
		if (moveInfo.TrigJump)
		{
			mStandJump = !mHostFSM.PushInfo.ValidPush;
		}
		UEHostFSM.MovePushInfo pushInfo = mHostFSM.PushInfo;
		if (!pushInfo.ValidPush)
		{
			mToStop = true;
			return;
		}
		if (mHostFSM.IsReachAutoMoveDest())
		{
			mHostPlayer.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
			return;
		}
		Vector3 pos = mHostPlayer.GetPos();
		Vector3 vector = moveCtrl.GroundMove(pushInfo.PushDir, pushInfo.Speed, deltime);
		mHostPlayer.SetPos(vector);
		if (!mHostPlayer.LockingFace)
		{
			mHostPlayer.SetDestDir(pushInfo.PushDir);
		}
		moveCtrl.UpdateMoveStamp(vector, pushInfo.PushDir, pushInfo.JoystickPush, false);
		mHostPlayer.PlayMoveAction(pushInfo.PushDir, UEPlayerUtil.GetMoveActPlaySpeed(pushInfo.Speed, mHostPlayer.PrepareFighting));
		if (moveCtrl.MoveBlocked)
		{
			if (mHostFSM.AutoMove.Moving)
			{
				mToStop = true;
			}
			else
			{
				if (!mHostFSM.TraceMove.Tracing)
				{
					return;
				}
				UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
				if (autoMoveAgent != null && mHostFSM.AfterMoveInstr != null)
				{
					UEObject uEObject = UEGlobal.GetObject(mHostFSM.AfterMoveInstr.idTarget);
					if (uEObject != null && autoMoveAgent.FindPathToPos(UEGlobal.GetCurWorld().InstanceID, UEGlobal.GetHostPlayer().GetPos(), UEGlobal.GetCurWorld().InstanceID, uEObject.GetPos()) && autoMoveAgent.GetCurrentMapRoute() != null && autoMoveAgent.GetCurrentMapRoute().Count > 0)
					{
						mHostFSM.OnEvent(EVENT_ID.EVENT_HP_AUTOMOVE);
						return;
					}
				}
				mToStop = true;
			}
		}
		else if (mHostFSM.AutoMove.Moving)
		{
			if (mHostFSM.AfterMoveInstr != null && mHostFSM.AfterMoveInstr.CanTouchTarget(true))
			{
				mToStop = true;
				return;
			}
			UEAutoMoveAgent autoMoveAgent2 = UEGlobal.GetAutoMoveAgent();
			if (autoMoveAgent2 == null)
			{
				mHostFSM.StopAutoMove(true);
			}
			float num = UEMathUtil.MagnitudeH(vector - pos);
			if (autoMoveAgent2.IsMoveIndexIsLastOfTheMove(mHostFSM.AutoMove.Path))
			{
				if (num >= mHostFSM.AutoMove.DistToDstH)
				{
					Debug.LogError("moveDist >= mHostFSM.AutoMove.DistToDstH ----- ");
					mToStop = true;
				}
			}
			else if (num >= mHostFSM.AutoMove.DistToDstH && !autoMoveAgent2.IsMoveIndexIsLastInCurMap(mHostFSM.AutoMove.Path))
			{
				mHostFSM.AutoMove.Path++;
			}
		}
		else
		{
			if (!mHostFSM.TraceMove.Tracing)
			{
				return;
			}
			if (mHostPlayer.PrepareFighting && !mHostPlayer.Fighting)
			{
				mHostPlayer.CntPrepareFighting.Reset();
				mHostPlayer.CntOutOfFighting.Reset();
			}
			if (mHostFSM.AfterMoveInstr == null || mHostFSM.AfterMoveInstr.CanTouchTarget(true))
			{
				mToStop = true;
			}
			else
			{
				if (!stack_Counter.IncCounter(deltime))
				{
					return;
				}
				Vector3 pos2 = mHostPlayer.GetPos();
				float num2 = UEMathUtil.Magnitude(pos2 - tempPos);
				if (num2 < 0.5f)
				{
					UEAutoMoveAgent autoMoveAgent3 = UEGlobal.GetAutoMoveAgent();
					if (autoMoveAgent3 != null && mHostFSM.AfterMoveInstr != null)
					{
						UEObject uEObject2 = UEGlobal.GetObject(mHostFSM.AfterMoveInstr.idTarget);
						if (uEObject2 != null && autoMoveAgent3.FindPathToPos(UEGlobal.GetCurWorld().InstanceID, UEGlobal.GetHostPlayer().GetPos(), UEGlobal.GetCurWorld().InstanceID, uEObject2.GetPos()) && autoMoveAgent3.GetCurrentMapRoute() != null && autoMoveAgent3.GetCurrentMapRoute().Count > 0)
						{
							mHostFSM.OnEvent(EVENT_ID.EVENT_HP_AUTOMOVE);
							ResetStack(pos2);
						}
					}
				}
				else
				{
					ResetStack(pos2);
				}
			}
		}
	}

	private void Tick_Fall(uint deltime)
	{
		UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
		if (autoMoveAgent != null)
		{
			autoMoveAgent.ClearCurrentInstancePath();
		}
		Vector3 pos = mHostPlayer.GetPos();
		HostMoveCD moveCD = mHostPlayer.MoveCD;
		UEHostPlayer.UEMoveInfo moveInfo = mHostPlayer.MoveInfo;
		if (moveCD.OnSurface)
		{
			moveCD.ActualVel = Vector3.zero;
			moveCD.ClipVel.x = 0f;
			moveCD.ClipVel.z = 0f;
			mToStop = true;
			return;
		}
		Vector3 vec = moveCD.ActualVel;
		float num = UEMathUtil.Normalize(ref vec);
		if (num < 0.0001f)
		{
			vec = Vector3.zero;
			num = 0f;
		}
		UEHostMove moveCtrl = mHostPlayer.MoveCtrl;
		Vector3 pos2 = moveCtrl.GroundMove(vec, num, deltime);
		mHostPlayer.SetPos(pos2);
		if (moveCtrl.MoveBlocked)
		{
			moveCD.ActualVel = Vector3.zero;
			moveCD.ClipVel.x = 0f;
			moveCD.ClipVel.z = 0f;
			mToStop = true;
		}
		moveCtrl.UpdateMoveStamp(pos2, Vector3.zero, false, false);
	}

	private void Tick_Slide(uint deltime)
	{
		UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
		if (autoMoveAgent != null)
		{
			autoMoveAgent.ClearCurrentInstancePath();
		}
		UEHostPlayer.UEMoveInfo moveInfo = mHostPlayer.MoveInfo;
		UEHostMove moveCtrl = mHostPlayer.MoveCtrl;
		HostMoveCD moveCD = mHostPlayer.MoveCD;
		UEHostFSM.MovePushInfo pushInfo = mHostFSM.PushInfo;
		float speedH = mHostPlayer.GetMoveSpeed();
		Vector3 vector = pushInfo.PushDir;
		if (vector.sqrMagnitude < 0.0001f)
		{
			vector = Vector3.zero;
			speedH = 0f;
		}
		float maxSpeedV = 0f;
		mMeetSlope = moveCtrl.MeetSlope(vector, ref maxSpeedV);
		UEMathUtil.ClampFloor(ref moveCD.ClipVel.y, 0f - maxSpeedV);
		Vector3 pos = mHostPlayer.GetPos();
		Vector3 pos2 = moveCtrl.GroundMove(vector, speedH, deltime);
		if (moveCtrl.MoveBlocked)
		{
			mToStop = true;
			moveInfo.PosLock = true;
		}
		else
		{
			mHostPlayer.SetPos(pos2);
			moveCtrl.UpdateMoveStamp(pos2, vector, false, false);
		}
	}

	private void ChangeToStand()
	{
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		mHostPlayer.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
		if (mHostFSM.TraceMove.Tracing)
		{
			mHostFSM.StopTraceMove(false);
		}
		else
		{
			if (!mHostFSM.AutoMove.Moving)
			{
				return;
			}
			UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
			if (autoMoveAgent != null)
			{
				autoMoveAgent.RemoveGoalNode();
				if (autoMoveAgent.GetGoalNodeNum() == 0)
				{
					mHostFSM.StopAutoMove(false);
				}
				else
				{
					mHostFSM.AutoMove.Moving = false;
				}
			}
		}
	}

	private void ResetStack(Vector3 pos)
	{
		stack_Counter.Reset();
		tempPos = pos;
	}
}
