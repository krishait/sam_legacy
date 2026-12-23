using UEEngine;
using UnityEngine;

public class UEMaidStateMove : UEMaidState
{
	private Vector3 mDestPos;

	private Vector3 mDestDir;

	private Vector3 mMoveDir;

	private bool mStopMove;

	private bool mFinished;

	public Vector3 PushDir
	{
		get
		{
			Vector3 result = mMoveDir;
			result.y = 0f;
			result.Normalize();
			return result;
		}
	}

	public UEMaidStateMove(UEMaidFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_MOVE;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		mStopMove = false;
		mFinished = false;
	}

	public override bool Tick(uint deltime)
	{
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		if (!base.Tick(realTickTime))
		{
			return false;
		}
		return true;
	}

	public override EVENT_RET OnEvent_Move()
	{
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
		mMaid.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
	}

	private void FinishOnDestPos()
	{
		float magnitude = (mDestPos - mMaid.GetPos()).magnitude;
		if (magnitude > 0.1f)
		{
			mMaid.SetDestPos(mDestPos, 20u);
		}
		ChangeToStand();
	}
}
