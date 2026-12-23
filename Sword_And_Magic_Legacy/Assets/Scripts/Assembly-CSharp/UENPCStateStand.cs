using UENPCDef;
using UnityEngine;

public class UENPCStateStand : UENPCState
{
	protected int mIdleStartCnt;

	protected UECounter mCntIdlePlay;

	public UENPCStateStand(UENPCFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_STAND;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		mIdleStartCnt = Random.Range(0, 10000);
		if (mCntIdlePlay == null)
		{
			mCntIdlePlay = new UECounter();
		}
		mCntIdlePlay.period = 20000u;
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
		mNPC.PlayStandAction();
		return EVENT_RET.PROCESSED;
	}

	public void OnFighingStateChanged()
	{
		if (!mNPC.Fighting)
		{
			mNPC.PlayAction(NPC_ACTION.ACT_RETURN_STAND);
		}
		mNPC.PlayStandAction();
	}

	private void PlayIdleAction()
	{
		NPC_ACTION nPC_ACTION = NPC_ACTION.ACT_IDLE1;
		nPC_ACTION = (mNPC.Fighting ? NPC_ACTION.ACT_FIGHT_STAND : ((Random.Range(0, 100) < 50) ? NPC_ACTION.ACT_IDLE1 : NPC_ACTION.ACT_IDLE2));
		mNPC.PlayAction(nPC_ACTION);
	}

	public override void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
		if (preState != null)
		{
			if (!mNPC.Fighting)
			{
				mNPC.PlayAction(NPC_ACTION.ACT_RETURN_STAND, false, true);
			}
			else
			{
				mNPC.LockFaceTo(mNPC.GetSelTarget(), 3000u);
			}
		}
	}
}
