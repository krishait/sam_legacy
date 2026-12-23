using UEPlayerDef;
using UnityEngine;

public class UEElsePlayerStateStand : UEElsePlayerState
{
	protected int _idleCnt;

	public UEElsePlayerStateStand(UEElsePlayerFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_STAND;
		_idleCnt = Random.Range(200, 2000);
	}

	public override bool Tick(uint deltime)
	{
		return base.Tick(deltime);
	}

	public override EVENT_RET OnEvent_Stand()
	{
		bool revive = mObjFSM.Param.Stand.revive;
		mElsePlayer.PlayStandAction(false, revive);
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeChangeFromState(UEObjState preState, EVENT_ID evt)
	{
		UEElsePlayerStateMove uEElsePlayerStateMove = preState as UEElsePlayerStateMove;
		if (uEElsePlayerStateMove != null)
		{
			PLAYER_ACTION act = ((!mElsePlayer.Fighting) ? PLAYER_ACTION.ACT_EXIT_RUN : PLAYER_ACTION.ACT_EXIT_FIGHT_RUN);
			if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
			{
				act = PLAYER_ACTION.ACT_HOME_WALK_STOP;
			}
			mElsePlayer.PlayAction(act, false, true);
		}
	}
}
