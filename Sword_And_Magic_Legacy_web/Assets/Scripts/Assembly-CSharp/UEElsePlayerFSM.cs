using UEPlayerDef;
using UnityEngine;

public class UEElsePlayerFSM : UEObjFSM
{
	public UESkillVisual skillVisual;

	public UEElsePlayer ElsePlayer { get; set; }

	public Vector3 lastMoveDir { get; set; }

	public UEElsePlayerFSM(UEElsePlayer n)
		: base(n)
	{
		ElsePlayer = n;
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
		skillVisual = new UESkillVisual(ElsePlayer);
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		if (skillVisual != null)
		{
			skillVisual.Tick(deltime);
		}
	}

	public UEElsePlayerStateStand GetCurStateAs_Stand()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_STAND)
		{
			return base.curState as UEElsePlayerStateStand;
		}
		return null;
	}

	public UEElsePlayerStateMove GetCurStateAs_Move()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_MOVE)
		{
			return base.curState as UEElsePlayerStateMove;
		}
		return null;
	}

	public UEElsePlayerStateControlled GetCurStateAs_Controlled()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_MOVE)
		{
			return base.curState as UEElsePlayerStateControlled;
		}
		return null;
	}

	public UEElsePlayerStateWeddingParade GetCurStateAs_WeddingParade()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_WEDDINGPARADE)
		{
			return base.curState as UEElsePlayerStateWeddingParade;
		}
		return null;
	}

	public UEElsePlayerStateFunritureInteraction GetCurStateAs_FunritureInteraction()
	{
		if (base.curState != null && base.curState.idState == STATE_ID.STATE_FURNITURE_INTERACTION)
		{
			return base.curState as UEElsePlayerStateFunritureInteraction;
		}
		return null;
	}

	public void OnFighingStateChanged()
	{
		if (ElsePlayer != null)
		{
			if (!ElsePlayer.Fighting)
			{
				ElsePlayer.PlayAction(PLAYER_ACTION.ACT_FINISH_FIGHT);
			}
			UEElsePlayerStateStand curStateAs_Stand = GetCurStateAs_Stand();
			if (curStateAs_Stand != null)
			{
				ElsePlayer.PlayStandAction();
			}
		}
	}

	public void OnDyingStateChanged()
	{
		UEElsePlayerStateStand curStateAs_Stand = GetCurStateAs_Stand();
		if (curStateAs_Stand != null && ElsePlayer != null)
		{
			ElsePlayer.PlayStandAction();
		}
	}

	public void OnFloatingStateChanged()
	{
		if (ElsePlayer != null)
		{
			if (!ElsePlayer.IsFloating())
			{
				ElsePlayer.PlayAction(PLAYER_ACTION.ACT_FLOAT_OVER);
			}
			UEElsePlayerStateStand curStateAs_Stand = GetCurStateAs_Stand();
			if (curStateAs_Stand != null)
			{
				ElsePlayer.PlayStandAction();
			}
		}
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
				value = new UEElsePlayerStateStand(this);
				break;
			case STATE_ID.STATE_MOVE:
				value = new UEElsePlayerStateMove(this);
				break;
			case STATE_ID.STATE_DEAD:
				value = new UEElsePlayerStateDead(this);
				break;
			case STATE_ID.STATE_ENCHANT:
				value = new UEElsePlayerStateEnchant(this);
				break;
			case STATE_ID.STATE_CONTROLLED:
				value = new UEElsePlayerStateControlled(this);
				break;
			case STATE_ID.STATE_WEDDINGPARADE:
				value = new UEElsePlayerStateWeddingParade(this);
				break;
			case STATE_ID.STATE_FURNITURE_INTERACTION:
				value = new UEElsePlayerStateFunritureInteraction(this);
				break;
			}
			cachedStateDic.Add(state, value);
		}
		return value;
	}

	protected override EVENT_RET DispatchEvent(EVENT_ID evt)
	{
		UEElsePlayerState uEElsePlayerState = base.curState as UEElsePlayerState;
		if (uEElsePlayerState == null)
		{
			return EVENT_RET.NORESPONSE;
		}
		EVENT_RET eVENT_RET = EVENT_RET.NORESPONSE;
		switch (evt)
		{
		case EVENT_ID.EVENT_NULL:
			return uEElsePlayerState.OnEvent_Null();
		case EVENT_ID.EVENT_STAND:
			return uEElsePlayerState.OnEvent_Stand();
		case EVENT_ID.EVENT_DEAD:
			return uEElsePlayerState.OnEvent_Dead();
		case EVENT_ID.EVENT_REVIVE:
			return uEElsePlayerState.OnEvent_Revive();
		case EVENT_ID.EVENT_CONTROLLED:
			return uEElsePlayerState.OnEvent_Controlled();
		case EVENT_ID.EVENT_HUGGED:
			return uEElsePlayerState.OnEvent_Hugged();
		case EVENT_ID.EVENT_MOVE:
			return uEElsePlayerState.OnEvent_Move();
		case EVENT_ID.EVENT_PERFORM:
			return uEElsePlayerState.OnEvent_Perform();
		case EVENT_ID.EVENT_SKILLMOVE:
			return uEElsePlayerState.OnEvent_SkillMove();
		case EVENT_ID.EVENT_STARTSESSION:
			return uEElsePlayerState.OnEvent_StartSession();
		case EVENT_ID.EVENT_STOPSESSION:
			return uEElsePlayerState.OnEvent_StopSession();
		case EVENT_ID.EVENT_PATHMOVE:
			return uEElsePlayerState.OnEvent_PathMove();
		case EVENT_ID.EVENT_INTERRUPT_SKILL:
			return uEElsePlayerState.OnEvent_InterruptSkill();
		case EVENT_ID.EVENT_WEDDINGPARADE:
			return uEElsePlayerState.OnEvent_WeddingParade();
		case EVENT_ID.EVENT_FURNITURE_INTERACTION:
			return uEElsePlayerState.OnEvent_FrunitureInteraction();
		default:
			return EVENT_RET.EVENTINVALID;
		}
	}
}
