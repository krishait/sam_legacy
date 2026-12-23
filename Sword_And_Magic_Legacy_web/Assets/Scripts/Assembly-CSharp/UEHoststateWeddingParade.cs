using UnityEngine;

public class UEHoststateWeddingParade : UEHostState
{
	private Vector3 mBeginPos;

	private Vector3 mEndPos;

	private float mEndTime;

	private float mCurTime;

	private bool mMoveEnd;

	public UEHoststateWeddingParade(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_WEDDINGPARADE;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		mMoveEnd = false;
	}

	public override EVENT_RET OnEvent_Parade()
	{
		if (mHostPlayer.PrepareFighting)
		{
			mHostPlayer.LeavePrepareFighting();
		}
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
		ResetState();
	}

	public override bool Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mMoveEnd && mHostPlayer != null)
		{
			mCurTime += deltime;
			if (mCurTime < mEndTime)
			{
				float num = mCurTime / mEndTime;
				Vector3 pos = (mEndPos - mBeginPos) * num + mBeginPos;
				mHostPlayer.SetPos(pos);
			}
			else
			{
				mMoveEnd = false;
				mHostPlayer.SetPos(mEndPos);
				ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
			}
		}
		return true;
	}

	public void MoveToEndParade(Vector3 pos, float time)
	{
		mCurTime = 0f;
		mEndTime = time;
		mEndPos = pos;
		mMoveEnd = true;
		if (mHostPlayer != null)
		{
			mBeginPos = mHostPlayer.GetPos();
		}
	}

	public void EndParade()
	{
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}
}
