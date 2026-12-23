using UnityEngine;

public class UEMaidFSM : UEObjFSM
{
	public UEMaid Maid { get; set; }

	public Vector3 lastMoveDir { get; set; }

	public UEMaidFSM(UEMaid n)
		: base(n)
	{
		Maid = n;
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
	}

	public UEMaidStateStand GetCurStateAs_Stand()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_STAND)
		{
			return base.curState as UEMaidStateStand;
		}
		return null;
	}

	public UEMaidStateMove GetCurStateAs_Move()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_MOVE)
		{
			return base.curState as UEMaidStateMove;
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
				value = new UEMaidStateStand(this);
				break;
			case STATE_ID.STATE_MOVE:
				value = new UEMaidStateMove(this);
				break;
			}
			cachedStateDic.Add(state, value);
		}
		return value;
	}

	protected override EVENT_RET DispatchEvent(EVENT_ID evt)
	{
		UEMaidState uEMaidState = base.curState as UEMaidState;
		if (uEMaidState == null)
		{
			return EVENT_RET.NORESPONSE;
		}
		EVENT_RET eVENT_RET = EVENT_RET.NORESPONSE;
		switch (evt)
		{
		case EVENT_ID.EVENT_NULL:
			return uEMaidState.OnEvent_Null();
		case EVENT_ID.EVENT_STAND:
			return uEMaidState.OnEvent_Stand();
		case EVENT_ID.EVENT_DEAD:
			return uEMaidState.OnEvent_Dead();
		case EVENT_ID.EVENT_REVIVE:
			return uEMaidState.OnEvent_Revive();
		case EVENT_ID.EVENT_CONTROLLED:
			return uEMaidState.OnEvent_Controlled();
		case EVENT_ID.EVENT_HUGGED:
			return uEMaidState.OnEvent_Hugged();
		case EVENT_ID.EVENT_MOVE:
			return uEMaidState.OnEvent_Move();
		case EVENT_ID.EVENT_PERFORM:
			return uEMaidState.OnEvent_Perform();
		case EVENT_ID.EVENT_SKILLMOVE:
			return uEMaidState.OnEvent_SkillMove();
		case EVENT_ID.EVENT_STARTSESSION:
			return uEMaidState.OnEvent_StartSession();
		case EVENT_ID.EVENT_STOPSESSION:
			return uEMaidState.OnEvent_StopSession();
		case EVENT_ID.EVENT_PATHMOVE:
			return uEMaidState.OnEvent_PathMove();
		case EVENT_ID.EVENT_INTERRUPT_SKILL:
			return uEMaidState.OnEvent_InterruptSkill();
		case EVENT_ID.EVENT_WEDDINGPARADE:
			return uEMaidState.OnEvent_WeddingParade();
		case EVENT_ID.EVENT_FURNITURE_INTERACTION:
			return uEMaidState.OnEvent_FrunitureInteraction();
		default:
			return EVENT_RET.EVENTINVALID;
		}
	}
}
