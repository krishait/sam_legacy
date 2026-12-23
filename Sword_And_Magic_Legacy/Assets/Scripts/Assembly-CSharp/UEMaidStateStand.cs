using UEPlayerDef;
using UnityEngine;

public class UEMaidStateStand : UEMaidState
{
	protected int mIdleStartCnt;

	protected UECounter mCntIdlePlay;

	public UEMaidStateStand(UEMaidFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_STAND;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		mIdleStartCnt = Random.Range(0, 5000);
		if (mCntIdlePlay == null)
		{
			mCntIdlePlay = new UECounter();
		}
		mCntIdlePlay.period = 120000u;
		mCntIdlePlay.Reset();
		mCntIdlePlay.IncCounter((uint)mIdleStartCnt);
	}

	public override bool Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mCntIdlePlay.IncCounter(deltime))
		{
			PlayIdleAction();
			mCntIdlePlay.Reset();
		}
		return true;
	}

	public override EVENT_RET OnEvent_Stand()
	{
		mMaid.PlayStandAction();
		return EVENT_RET.PROCESSED;
	}

	private void Welcom(bool forMan)
	{
		UEHomeMaidMan homeMaidMan = UEGlobal.GetHomeMaidMan();
		if (homeMaidMan != null)
		{
			PLAYER_ACTION randomAction = homeMaidMan.GetRandomAction(mMaid.Tid, mMaid.CurrentOutwardIndex, Action_Type.Welcom, forMan);
			mMaid.PlayAction(randomAction);
		}
	}

	private void IdleAction(bool forMan)
	{
		UEHomeMaidMan homeMaidMan = UEGlobal.GetHomeMaidMan();
		if (homeMaidMan != null)
		{
			PLAYER_ACTION randomAction = homeMaidMan.GetRandomAction(mMaid.Tid, mMaid.CurrentOutwardIndex, Action_Type.Rest, forMan);
			mMaid.PlayAction(randomAction, true);
		}
	}

	public void PlayWelComAction()
	{
		if (UEGlobal.GetHomelandMan() != null)
		{
			bool forMan = UEGlobal.GetHomelandMan().CurrentHouseOwnerGender == 1;
			Welcom(forMan);
		}
	}

	private void PlayIdleAction()
	{
		if (UEGlobal.GetHomelandMan() != null)
		{
			bool forMan = UEGlobal.GetHomelandMan().CurrentHouseOwnerGender == 1;
			IdleAction(forMan);
		}
	}

	public override void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
	}
}
