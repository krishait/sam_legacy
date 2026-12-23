using UEEngine;

public class UEElsePlayerState : UEObjState
{
	protected UEElsePlayerFSM mElseFSM;

	protected UEElsePlayer mElsePlayer;

	public UEElsePlayerState(UEElsePlayerFSM fsm)
		: base(fsm)
	{
		mElseFSM = fsm;
		mElsePlayer = fsm.ElsePlayer;
	}

	public override EVENT_RET OnEvent_Move()
	{
		if (base.idState == STATE_ID.STATE_MOVE || base.idState == STATE_ID.STATE_PATHMOVE)
		{
			return EVENT_RET.STATEINVALID;
		}
		return ChangeCurState(STATE_ID.STATE_MOVE, EVENT_ID.EVENT_MOVE);
	}

	public override EVENT_RET OnEvent_InterruptSkill()
	{
		if (mElseFSM.skillVisual != null)
		{
			UELogMan.LogError("interrupt else skill!");
			mElseFSM.skillVisual.StopSkill(true);
		}
		return EVENT_RET.PROCESSED;
	}

	public override EVENT_RET OnEvent_Dead()
	{
		if (mElseFSM.skillVisual != null)
		{
			mElseFSM.skillVisual.StopSkillVisualForDead();
		}
		return base.OnEvent_Dead();
	}

	public override void OnModelLoaded()
	{
		base.OnModelLoaded();
		mElsePlayer.PlayStandAction(mElsePlayer.BornInSight);
	}
}
