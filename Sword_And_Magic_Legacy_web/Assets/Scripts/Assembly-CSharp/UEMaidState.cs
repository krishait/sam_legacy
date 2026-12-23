public class UEMaidState : UEObjState
{
	protected UEMaidFSM mMaidFSM;

	protected UEMaid mMaid;

	public UEMaidState(UEMaidFSM fsm)
		: base(fsm)
	{
		mMaidFSM = fsm;
		mMaid = fsm.Maid;
	}

	public override EVENT_RET OnEvent_Move()
	{
		if (base.idState == STATE_ID.STATE_MOVE || base.idState == STATE_ID.STATE_PATHMOVE)
		{
			return EVENT_RET.STATEINVALID;
		}
		return ChangeCurState(STATE_ID.STATE_MOVE, EVENT_ID.EVENT_MOVE);
	}

	public override EVENT_RET OnEvent_Dead()
	{
		return base.OnEvent_Dead();
	}

	public override void OnModelLoaded()
	{
		base.OnModelLoaded();
		mMaid.PlayStandAction();
	}
}
