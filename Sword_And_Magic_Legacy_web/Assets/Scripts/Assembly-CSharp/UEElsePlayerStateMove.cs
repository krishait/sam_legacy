using UEEngine;
using UnityEngine;

public class UEElsePlayerStateMove : UEElsePlayerState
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

	public UEElsePlayerStateMove(UEElsePlayerFSM fsm)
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
		float num = 0.001f * (float)deltime;
		Vector3 pos = mElsePlayer.GetPos();
		float num2 = UEMathUtil.MagnitudeH(mDestPos - pos);
		if (num2 >= 15f)
		{
			FinishOnDestPos();
			return true;
		}
		float speed = mElsePlayer.MoveInfo.Speed;
		Vector3 vector = mElsePlayer.MoveStep(mMoveDir, speed, num);
		float num3 = UEMathUtil.MagnitudeH(vector - pos);
		if (mStopMove)
		{
			if (num3 <= 0f || speed * num >= num2 || num3 >= num2)
			{
				FinishOnDestPos();
				return true;
			}
			mElsePlayer.SetPos(vector);
		}
		else
		{
			mElsePlayer.SetPos(vector);
		}
		if ((mElsePlayer.MoveInfo.MoveFlags & 0x80) > 0)
		{
			SPECIAL_MOVE specialMove = UENetDef.MOVE_FLAG.GetSpecialMove(mElsePlayer.MoveInfo.MoveFlags);
			if (mElsePlayer.PathMoveType == 0)
			{
				mElsePlayer.TickPathMoveGround(mMoveDir, specialMove);
			}
			else
			{
				mElsePlayer.TickPathMoveFlyPose(realTickTime, mMoveDir, specialMove);
			}
		}
		else
		{
			mElsePlayer.PlayMoveAction(mMoveDir, UEPlayerUtil.GetMoveActPlaySpeed(speed, mElsePlayer.Fighting));
		}
		return true;
	}

	public override EVENT_RET OnEvent_Move()
	{
		mStopMove = (mElsePlayer.MoveInfo.MoveFlags & 0x20) > 0;
		mDestPos = mObjFSM.Param.ServMove.DestPos;
		mDestDir = mObjFSM.Param.ServMove.DestDir;
		mMoveDir = mDestPos - mElsePlayer.GetPos();
		float num = UEMathUtil.MagnitudeH(mMoveDir);
		mMoveDir.Normalize();
		uint val = mObjFSM.Param.ServMove.TimeCnt;
		UEMathUtil.ClampFloor(ref val, 5u);
		float num2 = (float)val * 0.001f;
		float val2 = ((!(num2 < float.Epsilon)) ? (num / num2) : 100f);
		if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
		{
			val2 = 2.8f;
		}
		if (mStopMove)
		{
			UEMathUtil.ClampRoof(ref val2, mElsePlayer.MoveInfo.Speed);
		}
		else
		{
			UEMathUtil.Clamp(ref val2, 0f, mObjFSM.Param.ServMove.MoveSpeed * 1.2f);
		}
		mElsePlayer.MoveInfo.Speed = val2;
		mElsePlayer.SetDestDir(mDestDir, 150u);
		if ((mElsePlayer.MoveInfo.MoveFlags & 0x80) > 0 && mElsePlayer.PathMoveStartSeg)
		{
			mElsePlayer.PathMoveStartSeg = false;
			mElsePlayer.StartPathMovePose(mMoveDir);
		}
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		if (mStopMove)
		{
			float magnitude = (mDestPos - mElsePlayer.GetPos()).magnitude;
			if (magnitude > 0.1f)
			{
				mElsePlayer.SetPos(mDestPos);
				mElsePlayer.SetDir(mDestDir);
			}
		}
		base.BeforeLeaveState(nextState, evt);
		mElsePlayer.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
	}

	private void FinishOnDestPos()
	{
		float magnitude = (mDestPos - mElsePlayer.GetPos()).magnitude;
		if (magnitude > 0.1f)
		{
			mElsePlayer.SetDestPos(mDestPos, 20u);
		}
		ChangeToStand();
	}
}
