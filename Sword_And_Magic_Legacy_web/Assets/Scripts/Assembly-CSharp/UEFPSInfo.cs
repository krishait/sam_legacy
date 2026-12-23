using UEEngine;

public class UEFPSInfo
{
	public const int MIN_FPS = 14;

	private const int HINT_MIN_FPS_COUNT = 10;

	private UECounter mCountCounter;

	private UECounter mLoopCounter;

	private FPS_HINT_STATE mState;

	private int mHintMinCount;

	public UEFPSInfo()
	{
		mState = FPS_HINT_STATE.HINT_ONCE;
		mCountCounter = new UECounter();
		mCountCounter.period = 20000u;
		mLoopCounter = new UECounter();
		mLoopCounter.period = 180000u;
	}

	public void Tick(uint deltime)
	{
		if (UEEngineRoot.RealTime == null)
		{
			return;
		}
		if (UEEngineRoot.RealTime.FPS > 14f)
		{
			mCountCounter.Reset();
			mHintMinCount = 0;
			return;
		}
		mHintMinCount++;
		if (mHintMinCount >= 10)
		{
			uint num = (uint)(UEEngineRoot.RealTime.DeltaTime * 1000f);
			SetHintState(num);
			SetCountState(num);
		}
	}

	private void SetHintState(uint deltime)
	{
		if (mState != FPS_HINT_STATE.HINT_LOOP_FINISHED)
		{
			mLoopCounter.Reset();
		}
		else if (mLoopCounter.IncCounter(deltime))
		{
			mState = FPS_HINT_STATE.HINT_LOOP;
			mLoopCounter.Reset();
		}
	}

	private void SetCountState(uint deltime)
	{
		if (mState != FPS_HINT_STATE.HINT_ONCE_FINISHED && mState != FPS_HINT_STATE.HINT_LOOP_FINISHED && mCountCounter.IncCounter(deltime))
		{
			if (mState == FPS_HINT_STATE.HINT_ONCE)
			{
				mState = FPS_HINT_STATE.HINT_ONCE_FINISHED;
			}
			if (mState == FPS_HINT_STATE.HINT_LOOP)
			{
				mState = FPS_HINT_STATE.HINT_LOOP_FINISHED;
			}
			mCountCounter.Reset();
			UEGlobal.ShowNotify(UEGlobal.GetString("FPS_HINT_TEXT"));
			mHintMinCount = 0;
			SetMinSettingLv();
		}
	}

	private void OnClickMessageBox(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			SetMinSettingLv();
		}
	}

	private void SetMinSettingLv()
	{
		UEGlobal.GetConfig().SetGeneralSettingLvl(0);
		UEGlobal.GetConfig().SaveSystemSetting();
	}
}
