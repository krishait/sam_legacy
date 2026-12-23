public class UENPCState : UEObjState
{
	protected UENPCFSM mNPCFSM;

	protected UENPC mNPC;

	public UENPCState(UENPCFSM fsm)
		: base(fsm)
	{
		mNPCFSM = fsm;
		mNPC = fsm.npc;
	}

	public override EVENT_RET OnEvent_Move()
	{
		if (base.idState == STATE_ID.STATE_DEAD || base.idState == STATE_ID.STATE_MOVE || base.idState == STATE_ID.STATE_PATHMOVE)
		{
			return EVENT_RET.STATEINVALID;
		}
		return ChangeCurState(STATE_ID.STATE_MOVE, EVENT_ID.EVENT_MOVE);
	}

	public virtual EVENT_RET OnEvent_Follow()
	{
		return EVENT_RET.NORESPONSE;
	}

	public override EVENT_RET OnEvent_InterruptSkill()
	{
		if (mNPCFSM.skillVisual != null)
		{
			mNPCFSM.skillVisual.StopSkill(true);
		}
		return EVENT_RET.PROCESSED;
	}

	public override EVENT_RET OnEvent_Dead()
	{
		if (mNPCFSM.skillVisual != null)
		{
			mNPCFSM.skillVisual.StopSkillVisualForDead();
		}
		return base.OnEvent_Dead();
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
	}
}
