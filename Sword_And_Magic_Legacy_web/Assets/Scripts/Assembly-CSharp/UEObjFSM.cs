using System.Collections.Generic;
using UnityEngine;

public class UEObjFSM
{
	public class EventParam
	{
		public struct STAND
		{
			public bool revive;
		}

		public struct SERVMOVE
		{
			public Vector3 DestPos;

			public Vector3 DestDir;

			public uint TimeCnt;

			public float MoveSpeed;
		}

		public struct REVIVE
		{
			public UENetDef.REVIVE_TYPE type;
		}

		public struct STARTSESSION
		{
			public UENetDef.GP_SESSION_TYPE idSession;

			public int time;

			public int param;
		}

		public struct STOPSESSION
		{
			public UENetDef.GP_SESSION_TYPE type;

			public int time;

			public int param;

			public int param2;
		}

		public struct CONTROLLED
		{
			public UENetDef.CONTROLLED_TYPE type;

			public Vector3 destPos;

			public Vector3 destDir;

			public uint time;

			public float height;
		}

		public struct PATHMOVE
		{
			public uint tidConf;

			public int idxChk;
		}

		public EventParamPerform Perform = new EventParamPerform();

		public STAND Stand;

		public SERVMOVE ServMove;

		public STARTSESSION StartSession;

		public STOPSESSION StopSession;

		public CONTROLLED Controlled;

		public PATHMOVE Pathmove;
	}

	private int[] _eventCount = new int[302];

	protected Dictionary<STATE_ID, UEObjState> cachedStateDic = new Dictionary<STATE_ID, UEObjState>();

	public UEObject hostObj { get; private set; }

	public UEObjState curState { get; set; }

	public EventParam Param { get; set; }

	public UEObjFSM(UEObject obj)
	{
		Param = new EventParam();
	}

	public virtual void Tick(uint deltime)
	{
		if (curState != null)
		{
			curState.Tick(deltime);
		}
	}

	public virtual EVENT_RET ChangeCurState(STATE_ID state, EVENT_ID evt)
	{
		if (curState != null)
		{
			curState.BeforeLeaveState(state, evt);
		}
		UEObjState uEObjState = CreateState(state);
		if (uEObjState == null)
		{
			return EVENT_RET.STATEINVALID;
		}
		uEObjState.BeforeChangeFromState(curState, evt);
		curState = uEObjState;
		ResetEventCounters();
		return OnEvent(evt);
	}

	public STATE_ID GetCurStateID()
	{
		return (curState != null) ? curState.idState : STATE_ID.STATE_UNKNOWN;
	}

	public void ResetState(bool playAct = true)
	{
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}

	public virtual EVENT_RET OnEvent(EVENT_ID evt)
	{
		if (evt == EVENT_ID.EVENT_PATHMOVE)
		{
			Debug.Log("onEvent Pathmove");
		}
		IncreaseEventCount(evt);
		return DispatchEvent(evt);
	}

	protected virtual EVENT_RET DispatchEvent(EVENT_ID evt)
	{
		EVENT_RET result = EVENT_RET.NORESPONSE;
		switch (evt)
		{
		case EVENT_ID.EVENT_DEAD:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_DEAD);
			}
			result = curState.OnEvent_Dead();
			break;
		case EVENT_ID.EVENT_REVIVE:
			result = ((curState != null) ? curState.OnEvent_Revive() : ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_REVIVE));
			break;
		case EVENT_ID.EVENT_CONTROLLED:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_CONTROLLED);
			}
			result = curState.OnEvent_Controlled();
			break;
		case EVENT_ID.EVENT_HUGGED:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_HUGGED);
			}
			result = curState.OnEvent_Hugged();
			break;
		case EVENT_ID.EVENT_PERFORM:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_ENCHANT);
			}
			result = curState.OnEvent_Perform();
			break;
		case EVENT_ID.EVENT_SKILLMOVE:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_ENCHANT);
			}
			result = curState.OnEvent_SkillMove();
			break;
		case EVENT_ID.EVENT_STARTSESSION:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_SESSION);
			}
			result = curState.OnEvent_StartSession();
			break;
		case EVENT_ID.EVENT_STOPSESSION:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_SESSION);
			}
			result = curState.OnEvent_StopSession();
			break;
		case EVENT_ID.EVENT_PATHMOVE:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_PATHMOVE);
			}
			result = curState.OnEvent_PathMove();
			break;
		case EVENT_ID.EVENT_MOVE:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_MOVE);
			}
			result = curState.OnEvent_Move();
			break;
		case EVENT_ID.EVENT_WEDDINGPARADE:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_WEDDINGPARADE);
			}
			result = curState.OnEvent_Parade();
			break;
		case EVENT_ID.EVENT_FURNITURE_INTERACTION:
			if (curState == null)
			{
				curState = CreateState(STATE_ID.STATE_FURNITURE_INTERACTION);
			}
			result = curState.OnEvent_FrunitureInteraction();
			break;
		}
		return result;
	}

	protected virtual UEObjState CreateState(STATE_ID state)
	{
		UEObjState uEObjState = null;
		if (state != STATE_ID.STATE_UNKNOWN)
		{
			uEObjState = new UEObjState(this);
			uEObjState.idState = state;
		}
		return uEObjState;
	}

	public int GetEventCount(EVENT_ID evt)
	{
		if (evt < EVENT_ID.EVENT_UNKNOWN || evt >= EVENT_ID.EVENT_COUNT)
		{
			return 0;
		}
		return _eventCount[(int)evt];
	}

	protected void IncreaseEventCount(EVENT_ID evt)
	{
		if (evt > EVENT_ID.EVENT_UNKNOWN && evt < EVENT_ID.EVENT_COUNT)
		{
			_eventCount[(int)evt]++;
		}
	}

	protected void ResetEventCounters()
	{
		for (EVENT_ID eVENT_ID = EVENT_ID.EVENT_NULL; eVENT_ID < EVENT_ID.EVENT_COUNT; eVENT_ID++)
		{
			_eventCount[(int)eVENT_ID] = 0;
		}
	}

	public virtual void OnModelLoaded()
	{
		if (curState != null)
		{
			curState.OnModelLoaded();
		}
	}
}
