public class UETimeEvent
{
	private const uint TICK_DELTA_TIME = 10000u;

	private int mLastPassTime;

	private UECounter mCheckCounter = new UECounter();

	public UETimeEvent()
	{
		mCheckCounter.period = 10000u;
	}

	public bool Init()
	{
		return true;
	}

	public void Tick(uint deltime)
	{
		if (mCheckCounter != null)
		{
			mCheckCounter.IncCounter(deltime);
			if (mCheckCounter.IsFull())
			{
				mCheckCounter.Reset();
				CheckTimeEvent();
			}
		}
	}

	private void CheckTimeEvent()
	{
		int todayPassSeconds = UETimeUtil.GetTodayPassSeconds(true);
		if (todayPassSeconds < mLastPassTime)
		{
			OnDayBegin();
			if (UETimeUtil.GetServWeekDay(true) == 1)
			{
				OnWeekBegin();
			}
		}
		mLastPassTime = todayPassSeconds;
	}

	private void OnDayBegin()
	{
		UEC2SDlv.GetLeagueActivityConfig(1u);
		UEC2SDlv.GetLeagueActivityConfig(2u);
	}

	private void OnWeekBegin()
	{
		UEChatMan.RequestRankFlowerTopData();
	}
}
