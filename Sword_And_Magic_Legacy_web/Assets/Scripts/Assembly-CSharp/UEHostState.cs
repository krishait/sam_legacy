public class UEHostState : UEObjState
{
	protected UEHostFSM mHostFSM;

	protected UEHostPlayer mHostPlayer;

	public UEHostState(UEHostFSM fsm)
		: base(fsm)
	{
		mHostFSM = fsm;
		mHostPlayer = mHostFSM.HostPlayer;
	}

	public virtual EVENT_RET OnEvent_Cancel()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Jump()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_AutoMove()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Mine()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Use()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_TouchDown()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Trace()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_ServMove()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Loot()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_Service()
	{
		return EVENT_RET.NORESPONSE;
	}

	public virtual EVENT_RET OnEvent_ResetHostPos()
	{
		return EVENT_RET.NORESPONSE;
	}

	public override EVENT_RET OnEvent_InterruptSkill()
	{
		if (mHostFSM.SkillVisual != null)
		{
			mHostFSM.SkillVisual.StopSkill(true);
		}
		return EVENT_RET.PROCESSED;
	}

	public override EVENT_RET OnEvent_Dead()
	{
		if (mHostFSM.SkillVisual != null)
		{
			mHostFSM.SkillVisual.StopSkill(true);
		}
		return base.OnEvent_Dead();
	}

	public override void OnModelLoaded()
	{
		base.OnModelLoaded();
		mHostPlayer.PlayStandAction(mHostPlayer.BornInSight);
	}

	public override bool Tick(uint deltime)
	{
		if (mHostPlayer == null)
		{
			return false;
		}
		return base.Tick(deltime);
	}
}
