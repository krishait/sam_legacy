public class UESubObjState : UEObjState
{
	protected UESubObjFSM mSubObjFSM;

	protected UESubObj mSubObj;

	public UESubObjState(UESubObjFSM fsm)
		: base(fsm)
	{
		mSubObjFSM = fsm;
		mSubObj = fsm.subObj;
	}

	public override EVENT_RET OnEvent_Move()
	{
		if (base.idState == STATE_ID.STATE_MOVE)
		{
			return EVENT_RET.STATEINVALID;
		}
		return ChangeCurState(STATE_ID.STATE_MOVE, EVENT_ID.EVENT_MOVE);
	}
}
