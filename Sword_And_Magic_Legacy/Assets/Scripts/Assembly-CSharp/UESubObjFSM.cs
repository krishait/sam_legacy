public class UESubObjFSM : UEObjFSM
{
	public UESubObj subObj { get; set; }

	public UESubObjFSM(UESubObj obj)
		: base(obj)
	{
		subObj = obj;
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}

	public UESubObjStateStand GetCurStateAs_Stand()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_STAND)
		{
			return base.curState as UESubObjStateStand;
		}
		return null;
	}

	public UESubObjStateMove GetCurStateAs_Move()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_MOVE)
		{
			return base.curState as UESubObjStateMove;
		}
		return null;
	}

	public UESubObjStateDead GetCurStateAs_Dead()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_DEAD)
		{
			return base.curState as UESubObjStateDead;
		}
		return null;
	}

	protected override UEObjState CreateState(STATE_ID state)
	{
		UEObjState value = null;
		cachedStateDic.TryGetValue(state, out value);
		if (value != null)
		{
			value.ResetState();
		}
		else
		{
			switch (state)
			{
			case STATE_ID.STATE_STAND:
				value = new UESubObjStateStand(this);
				break;
			case STATE_ID.STATE_MOVE:
				value = new UESubObjStateMove(this);
				break;
			case STATE_ID.STATE_DEAD:
				value = new UESubObjStateDead(this);
				break;
			}
			cachedStateDic.Add(state, value);
		}
		return value;
	}

	protected override EVENT_RET DispatchEvent(EVENT_ID evt)
	{
		UESubObjState uESubObjState = base.curState as UESubObjState;
		if (uESubObjState == null)
		{
			return EVENT_RET.NORESPONSE;
		}
		EVENT_RET eVENT_RET = EVENT_RET.NORESPONSE;
		switch (evt)
		{
		case EVENT_ID.EVENT_STAND:
			return uESubObjState.OnEvent_Stand();
		case EVENT_ID.EVENT_MOVE:
			return uESubObjState.OnEvent_Move();
		case EVENT_ID.EVENT_DEAD:
			return uESubObjState.OnEvent_Dead();
		default:
			return EVENT_RET.EVENTINVALID;
		}
	}
}
