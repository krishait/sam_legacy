using System.Threading;
using GNET;
using UnityEngine;

public class UEPauseInfo
{
	private const float MIN_NONE_FOUCS_REDUCE_TIME = 300f;

	private Thread mPauseTimerThread;

	private uint mBeginTime;

	private float mPauseStartRealtime;

	private PAUSE_COUNT_STATE mState;

	public UEPauseInfo()
	{
		mState = PAUSE_COUNT_STATE.PAUSE_INIT;
	}

	public void BeginPause()
	{
		mBeginTime = UETimeUtil.GetMilliSecond();
		mPauseStartRealtime = Time.realtimeSinceStartup;
		mState = PAUSE_COUNT_STATE.BEGIN_PAUSE_TIMER;
#if !UNITY_WEBGL || UNITY_EDITOR
		if (mPauseTimerThread != null && mPauseTimerThread.ThreadState == ThreadState.Running)
		{
			mPauseTimerThread.Abort();
		}
		mPauseTimerThread = new Thread(CalocPauseTimeProc);
		mPauseTimerThread.Start();
#endif
	}

	public void TickWebGL()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		if (mState == PAUSE_COUNT_STATE.BEGIN_PAUSE_TIMER || mState == PAUSE_COUNT_STATE.PAUSE_TIMING)
		{
			mState = PAUSE_COUNT_STATE.PAUSE_TIMING;
			if (Time.realtimeSinceStartup - mPauseStartRealtime >= 300f)
			{
				mState = PAUSE_COUNT_STATE.PAUSE_TIMER_OVER;
				CloseSession();
			}
		}
#endif
	}

	private void CalocPauseTimeProc()
	{
		uint milliSecond;
		do
		{
			if (mState == PAUSE_COUNT_STATE.PAUSE_INIT || mState == PAUSE_COUNT_STATE.PAUSE_FINISHED)
			{
				return;
			}
			mState = PAUSE_COUNT_STATE.PAUSE_TIMING;
			milliSecond = UETimeUtil.GetMilliSecond();
		}
		while (!((float)(milliSecond - mBeginTime) >= 300000f));
		mState = PAUSE_COUNT_STATE.PAUSE_TIMER_OVER;
		CloseSession();
	}

	public void Release()
	{
		mState = PAUSE_COUNT_STATE.PAUSE_INIT;
		if (mPauseTimerThread != null)
		{
			if (mPauseTimerThread.ThreadState == ThreadState.Running)
			{
				mPauseTimerThread.Abort();
			}
			mPauseTimerThread = null;
		}
	}

	private void CloseSession()
	{
		if (mState == PAUSE_COUNT_STATE.PAUSE_TIMER_OVER)
		{
			mState = PAUSE_COUNT_STATE.PAUSE_FINISHED;
			UESession session = UEGlobal.GetSession();
			if (session != null && session.NetManager.linkState == GLinkClient.LinkState.KEEPING)
			{
				session.Close();
			}
		}
	}
}
