public class UEMinPingHint
{
	public const int MIN_PING_COUNT = 10;

	private UELocalInfo mParent;

	private UECounter mHintCounter;

	private UECounter mCountCounter;

	private PING_HINT_STATE mState;

	private PING_COUNT_STATE mCountState;

	public bool CanHint { get; set; }

	public UEMinPingHint(UELocalInfo info)
	{
		mParent = info;
		mCountState = PING_COUNT_STATE.NO_HINTING;
		mState = PING_HINT_STATE.NONE;
		mCountCounter = new UECounter();
		mCountCounter.period = 10000u;
		mHintCounter = new UECounter();
		mHintCounter.period = 60000u;
	}

	public void Tick(uint deltime)
	{
		if (mParent.Ping <= 250f)
		{
			ReleaseCountState();
			return;
		}
		SetCountState(deltime);
		SetHintState(deltime);
	}

	private void ReleaseCountState()
	{
		mCountState = PING_COUNT_STATE.NO_HINTING;
		mCountCounter.Reset();
	}

	private void SetCountState(uint time)
	{
		if (mCountCounter.IncCounter(time))
		{
			mCountState = PING_COUNT_STATE.HINTING;
		}
		else
		{
			mCountState = PING_COUNT_STATE.COUNTING;
		}
	}

	private void SetHintState(uint time)
	{
		if (mCountState == PING_COUNT_STATE.NO_HINTING)
		{
			if (mState == PING_HINT_STATE.NONE)
			{
				mState = PING_HINT_STATE.NONE;
				HintMessage();
			}
			else if (mHintCounter.IncCounter(time))
			{
				HintMessage();
			}
		}
	}

	private void HintMessage()
	{
		mCountCounter.Reset();
		mHintCounter.Reset();
		UEGlobal.ShowNotify(UEGlobal.GetString("PING_HINT_TEXT"));
	}

	private void OnClickMessageBox(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
	}
}
