using UnityEngine;

public class UENPCFSM : UEObjFSM
{
	public UESkillVisual skillVisual;

	public UENPC npc { get; set; }

	public Vector3 lastMoveDir { get; set; }

	public UENPCFSM(UENPC n)
		: base(n)
	{
		npc = n;
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
		skillVisual = new UESkillVisual(npc);
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		if (skillVisual != null)
		{
			skillVisual.Tick(deltime);
		}
		npc.PlaySpinningAct();
	}

	public override void OnModelLoaded()
	{
		base.OnModelLoaded();
		npc.PlayStandAction(npc.BornInSight && !npc.SkipBornAct);
	}

	public UENPCStateStand GetCurStateAs_Stand()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_STAND)
		{
			return base.curState as UENPCStateStand;
		}
		return null;
	}

	public UENPCStateMove GetCurStateAs_Move()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_MOVE)
		{
			return base.curState as UENPCStateMove;
		}
		return null;
	}

	public UENPCStateEnchant GetCurStateAs_Enchant()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_ENCHANT)
		{
			return base.curState as UENPCStateEnchant;
		}
		return null;
	}

	public UENPCStateDead GetCurStateAs_Dead()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_DEAD)
		{
			return base.curState as UENPCStateDead;
		}
		return null;
	}

	public UENPCStateControlled GetCurStateAs_Controlled()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_CONTROLLED)
		{
			return base.curState as UENPCStateControlled;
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
				value = new UENPCStateStand(this);
				break;
			case STATE_ID.STATE_MOVE:
				value = new UENPCStateMove(this);
				break;
			case STATE_ID.STATE_DEAD:
				value = new UENPCStateDead(this);
				break;
			case STATE_ID.STATE_ENCHANT:
				value = new UENPCStateEnchant(this);
				break;
			case STATE_ID.STATE_CONTROLLED:
				value = new UENPCStateControlled(this);
				break;
			}
			cachedStateDic.Add(state, value);
		}
		return value;
	}

	protected override EVENT_RET DispatchEvent(EVENT_ID evt)
	{
		UENPCState uENPCState = base.curState as UENPCState;
		if (uENPCState == null)
		{
			return EVENT_RET.NORESPONSE;
		}
		EVENT_RET eVENT_RET = EVENT_RET.NORESPONSE;
		switch (evt)
		{
		case EVENT_ID.EVENT_NULL:
			return uENPCState.OnEvent_Null();
		case EVENT_ID.EVENT_STAND:
			return uENPCState.OnEvent_Stand();
		case EVENT_ID.EVENT_DEAD:
			return uENPCState.OnEvent_Dead();
		case EVENT_ID.EVENT_REVIVE:
			return uENPCState.OnEvent_Revive();
		case EVENT_ID.EVENT_CONTROLLED:
			return uENPCState.OnEvent_Controlled();
		case EVENT_ID.EVENT_HUGGED:
			return uENPCState.OnEvent_Hugged();
		case EVENT_ID.EVENT_MOVE:
			return uENPCState.OnEvent_Move();
		case EVENT_ID.EVENT_PERFORM:
			return uENPCState.OnEvent_Perform();
		case EVENT_ID.EVENT_SKILLMOVE:
			return uENPCState.OnEvent_SkillMove();
		case EVENT_ID.EVENT_STARTSESSION:
			return uENPCState.OnEvent_StartSession();
		case EVENT_ID.EVENT_STOPSESSION:
			return uENPCState.OnEvent_StopSession();
		case EVENT_ID.EVENT_PATHMOVE:
			return uENPCState.OnEvent_PathMove();
		case EVENT_ID.EVENT_NPC_FOLLOW:
			return uENPCState.OnEvent_Follow();
		case EVENT_ID.EVENT_INTERRUPT_SKILL:
			return uENPCState.OnEvent_InterruptSkill();
		default:
			return EVENT_RET.EVENTINVALID;
		}
	}
}
