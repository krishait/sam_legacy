using UEEngine;
using UEPlayerDef;

public class UEElsePlayerStateDead : UEElsePlayerState
{
	public UEElsePlayerStateDead(UEElsePlayerFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_DEAD;
	}

	public override bool Tick(uint deltime)
	{
		return base.Tick(deltime);
	}

	public override EVENT_RET OnEvent_Dead()
	{
		PlayDeadAction(mElsePlayer.DieInSight);
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
		mElsePlayer.StopLayerAction(UEACTIONLAYER.DEATH_LAYER);
	}

	public override void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
		mElsePlayer.StopActionExceptDeath();
	}

	public override void OnModelLoaded()
	{
		base.OnModelLoaded();
		PlayDeadAction(mElsePlayer.DieInSight);
	}

	private void PlayDeadAction(bool dieInSight = false)
	{
		float clipsec = ((!dieInSight) ? 0.99f : 0f);
		mElsePlayer.PlayAction(PLAYER_ACTION.ACT_DIE, false, false, clipsec);
	}
}
