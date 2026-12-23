using UnityEngine;

public class UEQuickActionBase
{
	public const uint TICK_INTERVAL = 250u;

	public UEQuickActionMan.ActionType type;

	private UECounter mCurCounter;

	private UEQuickActionMan mQuickActionMan;

	private uint mLastTickTime;

	public UEQuickActionBase(UEQuickActionMan.ActionType type, UEQuickActionMan quickActionMan)
	{
		this.type = type;
		mQuickActionMan = quickActionMan;
		mCurCounter = new UECounter();
		mCurCounter.period = GetCounterTime();
		mCurCounter.Reset();
	}

	public virtual void SetData(object data)
	{
	}

	public virtual bool CanShow()
	{
		return true;
	}

	public virtual void DoAction()
	{
	}

	public virtual void SetContent(GameObject obj)
	{
	}

	public override bool Equals(object obj)
	{
		UEQuickActionBase uEQuickActionBase = obj as UEQuickActionBase;
		if (uEQuickActionBase == null)
		{
			return false;
		}
		if (type != uEQuickActionBase.type)
		{
			return false;
		}
		if (GetID() != uEQuickActionBase.GetID())
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return (int)type;
	}

	public virtual uint GetID()
	{
		return 0u;
	}

	public virtual bool UseCounter()
	{
		return false;
	}

	public virtual uint GetCounterTime()
	{
		return 10000u;
	}

	public void Tick(uint deltime)
	{
		if (UseCounter() && mCurCounter != null)
		{
			mCurCounter.IncCounter(deltime);
			if (mCurCounter.IsFull())
			{
				FinishAction(true);
				mCurCounter.Reset();
			}
		}
		if (UETimeUtil.GetMilliSecond() - mLastTickTime > 250)
		{
			mLastTickTime = UETimeUtil.GetMilliSecond();
			if (!CanShow())
			{
				FinishAction(false);
			}
		}
	}

	private void FinishAction(bool doAction)
	{
		if (mQuickActionMan != null)
		{
			mQuickActionMan.FinishCurAction(doAction);
		}
	}

	public void PauseCounter(bool isPause)
	{
		if (mCurCounter != null)
		{
			mCurCounter.pause = isPause;
		}
	}
}
