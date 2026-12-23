using UEEngine;
using UnityEngine;

public class UESubObjStateMove : UESubObjState
{
	private Vector3 mDestPos;

	private Vector3 mDestDir;

	private Vector3 mMoveDir;

	private float mSpeed;

	private bool mStopMove;

	public UESubObjStateMove(UESubObjFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_MOVE;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		mStopMove = false;
	}

	public override bool Tick(uint deltime)
	{
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		if (!base.Tick(realTickTime))
		{
			return false;
		}
		float num = 0.001f * (float)deltime;
		Vector3 pos = mSubObj.GetPos();
		if (mStopMove && mSubObj.DataConfig.behavier_when_stop == 1)
		{
			UEObject ownerObj = mSubObj.GetOwnerObj();
			if (ownerObj != null)
			{
				mDestPos = ownerObj.GetPos();
				mMoveDir = mDestPos - pos;
				mMoveDir.y = 0f;
				mMoveDir.Normalize();
			}
		}
		float num2 = UEMathUtil.MagnitudeH(mDestPos - pos);
		Vector3 vector = mSubObj.MoveStep(mMoveDir, mSpeed, num);
		float num3 = UEMathUtil.MagnitudeH(vector - pos);
		vector.y += mSubObj.GetOffsetY();
		if (mSpeed * num > num2 || num3 >= num2)
		{
			if (mStopMove)
			{
				FinishOnDestPos();
			}
		}
		else
		{
			mSubObj.SetPos(vector);
		}
		return true;
	}

	private void FinishOnDestPos()
	{
		if (mSubObj.DataConfig.behavier_when_stop == 1)
		{
			mDestPos.y += mSubObj.GetOffsetY();
		}
		Vector3 vector = mDestPos - mSubObj.GetPos();
		vector.y = 0f;
		float magnitude = vector.magnitude;
		if (magnitude > 0.1f)
		{
			mSubObj.SetDestPos(mDestPos, 20u);
		}
		ChangeToStand();
	}

	public override EVENT_RET OnEvent_Move()
	{
		mStopMove = (mSubObj.MoveFlags & 0x20) > 0;
		mDestPos = mObjFSM.Param.ServMove.DestPos;
		mDestDir = mObjFSM.Param.ServMove.DestDir;
		mMoveDir = mDestPos - mSubObj.GetPos();
		float num = UEMathUtil.Magnitude(mMoveDir);
		mMoveDir.Normalize();
		uint val = mObjFSM.Param.ServMove.TimeCnt;
		UEMathUtil.ClampFloor(ref val, 5u);
		float num2 = (float)mObjFSM.Param.ServMove.TimeCnt * 0.001f;
		bool flag = (mSubObj.MoveFlags & 0x10) > 0;
		mSpeed = ((!flag) ? (num / num2) : mObjFSM.Param.ServMove.MoveSpeed);
		if (mSpeed > mObjFSM.Param.ServMove.MoveSpeed)
		{
			mSpeed = (mSpeed + mObjFSM.Param.ServMove.MoveSpeed) * 0.5f;
		}
		mSubObj.SetDestDir(mDestDir);
		return EVENT_RET.PROCESSED;
	}
}
