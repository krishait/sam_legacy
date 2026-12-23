public class UEObjState
{
	protected UEObjFSM mObjFSM;

	public STATE_ID idState { get; set; }

	public UEObjState(UEObjFSM fsm)
	{
		idState = STATE_ID.STATE_UNKNOWN;
		mObjFSM = fsm;
	}

	public virtual void ResetState()
	{
	}

	public virtual bool Tick(uint deltime)
	{
		return true;
	}

	public virtual EVENT_RET OnEvent_Null()
	{
		return OnEvent_Stand();
	}

	public virtual EVENT_RET OnEvent_Stand()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Dead()
	{
		return ChangeCurState(STATE_ID.STATE_DEAD, EVENT_ID.EVENT_DEAD);
	}

	public virtual EVENT_RET OnEvent_Revive()
	{
		if (idState == STATE_ID.STATE_STAND)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_REVIVE);
	}

	public virtual EVENT_RET OnEvent_Controlled()
	{
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_CONTROLLED, EVENT_ID.EVENT_CONTROLLED);
	}

	public virtual EVENT_RET OnEvent_Hugged()
	{
		return ChangeCurState(STATE_ID.STATE_HUGGED, EVENT_ID.EVENT_HUGGED);
	}

	public virtual EVENT_RET OnEvent_Move()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Perform()
	{
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		EventParamPerform perform = mObjFSM.Param.Perform;
		if (perform == null)
		{
			return EVENT_RET.EVENTINVALID;
		}
		SkillExpTypes.SKILL_ESSENCE essence = perform.skill.GetEssence();
		if (essence == null)
		{
			return EVENT_RET.EVENTINVALID;
		}
		if (essence.move_type != 0 && idState != STATE_ID.STATE_ENCHANT)
		{
			return ChangeCurState(STATE_ID.STATE_ENCHANT, EVENT_ID.EVENT_PERFORM);
		}
		return EVENT_RET.PROCESSED;
	}

	public virtual EVENT_RET OnEvent_WeddingParade()
	{
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_WEDDINGPARADE, EVENT_ID.EVENT_WEDDINGPARADE);
	}

	public virtual EVENT_RET OnEvent_FrunitureInteraction()
	{
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_FURNITURE_INTERACTION, EVENT_ID.EVENT_FURNITURE_INTERACTION);
	}

	public virtual EVENT_RET OnEvent_SkillMove()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_StartSession()
	{
		if (idState == STATE_ID.STATE_SESSION)
		{
			return EVENT_RET.STATEINVALID;
		}
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_SESSION, EVENT_ID.EVENT_STARTSESSION);
	}

	public virtual EVENT_RET OnEvent_StopSession()
	{
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}

	public virtual EVENT_RET OnEvent_PathMove()
	{
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_PATHMOVE, EVENT_ID.EVENT_PATHMOVE);
	}

	public virtual EVENT_RET OnEvent_Parade()
	{
		if (idState == STATE_ID.STATE_DEAD)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_WEDDINGPARADE, EVENT_ID.EVENT_WEDDINGPARADE);
	}

	protected EVENT_RET ChangeCurState(STATE_ID state, EVENT_ID evt)
	{
		return mObjFSM.ChangeCurState(state, evt);
	}

	public virtual void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
	}

	public virtual void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
	}

	public virtual EVENT_RET ChangeToStand(EVENT_ID iEvent = EVENT_ID.EVENT_STAND)
	{
		return ChangeCurState(STATE_ID.STATE_STAND, iEvent);
	}

	public virtual EVENT_RET OnEvent_InterruptSkill()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual void OnModelLoaded()
	{
	}
}
