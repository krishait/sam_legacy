using UnityEngine;

public class UEElsePlayerStateWeddingParade : UEElsePlayerState
{
	private Vector3 mBeginPos;

	private Vector3 mEndPos;

	private float mEndTime;

	private float mCurTime;

	private bool mMoveEnd;

	public UEElsePlayerStateWeddingParade(UEElsePlayerFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_WEDDINGPARADE;
	}

	public override bool Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mMoveEnd && mElsePlayer != null)
		{
			mCurTime += deltime;
			if (mCurTime < mEndTime)
			{
				float num = mCurTime / mEndTime;
				Vector3 pos = (mEndPos - mBeginPos) * num + mBeginPos;
				mElsePlayer.SetPos(pos);
			}
			else
			{
				mMoveEnd = false;
				mElsePlayer.SetPos(mEndPos);
				ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
			}
		}
		return true;
	}

	public override EVENT_RET OnEvent_WeddingParade()
	{
		return EVENT_RET.PROCESSED;
	}

	public void MoveToEndParade(Vector3 pos, float time)
	{
		mCurTime = 0f;
		mEndTime = time;
		mEndPos = pos;
		mMoveEnd = true;
		if (mElsePlayer != null)
		{
			mBeginPos = mElsePlayer.GetPos();
		}
	}

	public void EndParade()
	{
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}
}
