public class UEHostStateHugged : UEHostState
{
	public UEHostStateHugged(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_HUGGED;
	}

	public override bool Tick(uint deltime)
	{
		if (!base.Tick(deltime))
		{
			return false;
		}
		return true;
	}

	public override EVENT_RET OnEvent_Hugged()
	{
		return EVENT_RET.PROCESSED;
	}

	public override EVENT_RET OnEvent_Stand()
	{
		return ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}
}
