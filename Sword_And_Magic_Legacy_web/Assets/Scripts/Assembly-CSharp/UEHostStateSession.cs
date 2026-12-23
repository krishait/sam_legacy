public class UEHostStateSession : UEHostState
{
	public int SessionID { get; private set; }

	public UEHostStateSession(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_SESSION;
	}

	public override bool Tick(uint deltime)
	{
		return base.Tick(deltime);
	}

	public override EVENT_RET OnEvent_Trace()
	{
		return base.OnEvent_Trace();
	}
}
