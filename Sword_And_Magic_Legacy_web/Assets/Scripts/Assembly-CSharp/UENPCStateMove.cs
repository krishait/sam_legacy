using UEEngine;
using UnityEngine;

public class UENPCStateMove : UENPCState
{
	private Vector3 mDestPos;

	private Vector3 mDestDir;

	private Vector3 mMoveDir;

	private float mSpeed;

	private bool mStopMove;

	private bool mNPCReturn;

	public float Speed
	{
		get
		{
			return mSpeed;
		}
	}

	public UENPCStateMove(UENPCFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_MOVE;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		mStopMove = false;
		mNPCReturn = false;
	}

	public override bool Tick(uint deltime)
	{
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		if (!base.Tick(realTickTime))
		{
			return false;
		}
		float num = 0.001f * (float)deltime;
		Vector3 pos = mNPC.GetPos();
		float num2 = UEMathUtil.MagnitudeH(mDestPos - pos);
		if (mNPCReturn || num2 > 15f)
		{
			FinishOnDestPos();
			return true;
		}
		bool tracegnd = (mNPC.MoveFlags & 0x200) == 0;
		Vector3 vector = mNPC.MoveStep(mMoveDir, mSpeed, num, tracegnd);
		float num3 = UEMathUtil.MagnitudeH(vector - pos);
		if (mSpeed * num > num2 || num3 >= num2)
		{
			if (mStopMove)
			{
				FinishOnDestPos();
			}
		}
		else
		{
			mNPC.SetPos(vector);
		}
		return true;
	}

	public override EVENT_RET OnEvent_Move()
	{
		if (!mNPC.IsPlayerShadow())
		{
			mNPC.LockFaceTo(0L, 0u);
		}
		mNPCReturn = (mNPC.MoveFlags & 0x100) > 0;
		mDestPos = mObjFSM.Param.ServMove.DestPos;
		mDestDir = mObjFSM.Param.ServMove.DestPos - mNPC.GetPos();
		mDestDir.y = 0f;
		mNPC.SetDestDir(mDestDir, 200u);
		if (mNPCReturn)
		{
			mNPC.LockFaceTo(0L, 0u);
			return EVENT_RET.PROCESSED;
		}
		mMoveDir = mDestPos - mNPC.GetPos();
		float num = UEMathUtil.MagnitudeH(mMoveDir);
		mMoveDir.Normalize();
		uint val = mObjFSM.Param.ServMove.TimeCnt;
		UEMathUtil.ClampFloor(ref val, 5u);
		float num2 = (float)val * 0.001f;
		bool flag = (mNPC.MoveFlags & 0x10) > 0;
		mStopMove = (mNPC.MoveFlags & 0x20) > 0;
		mSpeed = ((!mStopMove && !flag) ? (num / num2) : mObjFSM.Param.ServMove.MoveSpeed);
		float moveActPlaySpeed = UENPCUtil.GetMoveActPlaySpeed(mNPC.MonDataConf, mSpeed, mNPC.Fighting);
		mNPC.PlayMoveAction(mMoveDir, moveActPlaySpeed);
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
		base.BeforeChangeFromState(preState, evt);
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
		mNPC.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
	}

	private void FinishOnDestPos()
	{
		float magnitude = (mDestPos - mNPC.GetPos()).magnitude;
		if (magnitude > 0.1f)
		{
			mNPC.SetDestPos(mDestPos, 20u);
		}
		ChangeToStand();
	}

	public override void OnModelLoaded()
	{
		base.OnModelLoaded();
		float moveActPlaySpeed = UENPCUtil.GetMoveActPlaySpeed(mNPC.MonDataConf, mSpeed, mNPC.Fighting);
		mNPC.PlayMoveAction(mMoveDir, moveActPlaySpeed);
	}
}
