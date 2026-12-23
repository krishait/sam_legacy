public class UEElsePlayerStateControlled : UEElsePlayerState
{
	public UEElsePlayerStateControlled(UEElsePlayerFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_CONTROLLED;
	}

	public override bool Tick(uint deltime)
	{
		if (!mElsePlayer.DoHaveState(268435456uL) && !mElsePlayer.DoHaveState(2147483648uL))
		{
			ChangeToStand();
		}
		return true;
	}

	public override EVENT_RET OnEvent_Controlled()
	{
		return EVENT_RET.PROCESSED;
	}
}
