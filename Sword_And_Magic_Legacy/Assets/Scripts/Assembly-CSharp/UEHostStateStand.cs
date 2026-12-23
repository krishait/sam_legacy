using UEPlayerDef;

public class UEHostStateStand : UEHostState
{
	public enum StandReason
	{
		NORMAL = 0,
		REVIVE = 1,
		HUNTDOWN = 2
	}

	public UEHostStateStand(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_STAND;
	}

	public override bool Tick(uint deltime)
	{
		if (mHostPlayer.DoHaveState(268435456uL) && mHostPlayer.DoHaveState(2147483648uL))
		{
			mHostFSM.OnEvent(EVENT_ID.EVENT_CONTROLLED);
		}
		else if (mHostFSM.AfterMoveInstr != null && UEGlobal.GetAutoMoveAgent() != null && UEGlobal.GetAutoMoveAgent().FindPathToCurGoalNode())
		{
			mHostFSM.OnEvent(EVENT_ID.EVENT_HP_AUTOMOVE);
		}
		return true;
	}

	public override EVENT_RET OnEvent_Stand()
	{
		bool revive = mObjFSM.Param.Stand.revive;
		if (mHostPlayer != null)
		{
			mHostPlayer.PlayStandAction(false, revive);
		}
		return EVENT_RET.PROCESSED;
	}

	public override EVENT_RET OnEvent_Move()
	{
		if (base.idState == STATE_ID.STATE_MOVE)
		{
			return EVENT_RET.STATEINVALID;
		}
		return ChangeCurState(STATE_ID.STATE_MOVE, EVENT_ID.EVENT_MOVE);
	}

	public override EVENT_RET OnEvent_Trace()
	{
		if (mHostFSM.AfterMoveInstr != null && mHostFSM.AfterMoveInstr.CanTouchTarget(true))
		{
			UEHostInstr afterMoveInstr = mHostFSM.AfterMoveInstr;
			mHostFSM.AfterMoveInstr = null;
			if (afterMoveInstr != null)
			{
				afterMoveInstr.Excute();
				afterMoveInstr = null;
				return EVENT_RET.PROCESSED;
			}
		}
		if (mHostFSM.AfterMoveInstr == null)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_MOVE, EVENT_ID.EVENT_HP_TRACE);
	}

	public override EVENT_RET OnEvent_AutoMove()
	{
		if (mHostFSM.AfterMoveInstr != null && mHostFSM.AfterMoveInstr.CanTouchTarget(true))
		{
			UEHostInstr afterMoveInstr = mHostFSM.AfterMoveInstr;
			mHostFSM.AfterMoveInstr = null;
			if (afterMoveInstr != null)
			{
				afterMoveInstr.Excute();
				afterMoveInstr = null;
				return EVENT_RET.PROCESSED;
			}
		}
		if (mHostFSM.AfterMoveInstr == null)
		{
			return EVENT_RET.NORESPONSE;
		}
		return ChangeCurState(STATE_ID.STATE_MOVE, EVENT_ID.EVENT_HP_AUTOMOVE);
	}

	public override void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
		mHostPlayer.MoveInfo.MoveMode = MOVE_MODE.MOVE_STAND;
		UEHostStateMove uEHostStateMove = preState as UEHostStateMove;
		if (uEHostStateMove != null && !mHostPlayer.IsFloating())
		{
			PLAYER_ACTION act = ((!mHostPlayer.PrepareFighting) ? PLAYER_ACTION.ACT_EXIT_RUN : PLAYER_ACTION.ACT_EXIT_FIGHT_RUN);
			if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
			{
				act = PLAYER_ACTION.ACT_HOME_WALK_STOP;
			}
			mHostPlayer.PlayAction(act, false, true);
		}
	}
}
