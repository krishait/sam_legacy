using UEEngine;
using UEPlayerDef;

public class UEHostStateDead : UEHostState
{
	public UEHostStateDead(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_DEAD;
	}

	public override bool Tick(uint deltime)
	{
		if (!base.Tick(deltime))
		{
			return false;
		}
		return true;
	}

	public override EVENT_RET OnEvent_Dead()
	{
		PlayDeadAction(mHostPlayer.DieInSight);
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
		mHostPlayer.StopLayerAction(UEACTIONLAYER.DEATH_LAYER);
	}

	public override void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
		mHostPlayer.StopActionExceptDeath();
	}

	public override void OnModelLoaded()
	{
		base.OnModelLoaded();
		PlayDeadAction(mHostPlayer.DieInSight);
	}

	private void PlayDeadAction(bool dieInSight = false)
	{
		float clipsec = ((!dieInSight) ? 0.99f : 0f);
		mHostPlayer.PlayAction(PLAYER_ACTION.ACT_DIE, false, false, clipsec);
	}
}
