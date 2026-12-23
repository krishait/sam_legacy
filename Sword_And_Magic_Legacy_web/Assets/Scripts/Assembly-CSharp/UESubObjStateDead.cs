public class UESubObjStateDead : UESubObjState
{
	public UESubObjStateDead(UESubObjFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_DEAD;
	}

	public override EVENT_RET OnEvent_Dead()
	{
		return base.OnEvent_Dead();
	}
}
