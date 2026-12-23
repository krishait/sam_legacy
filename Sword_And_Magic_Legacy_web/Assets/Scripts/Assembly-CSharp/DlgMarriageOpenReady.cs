using UnityEngine;

public class DlgMarriageOpenReady : DlgPanel
{
	public GameObject ReadyRoot;

	public GameObject UnReadyRoot;

	public DlgButton CancelBtn;

	public DlgButton ComfirmBtn;

	public UILabel TimeLabel;

	private bool mIsSender;

	private int mHRpc;

	private int mTimeOut;

	private int mBeginTime;

	private int mCurTime;

	private UECounter mCounter;

	private bool mIsBegin;

	public override void OnInit()
	{
		base.OnInit();
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(OnCancelClick);
		}
		if (ComfirmBtn != null)
		{
			ComfirmBtn.SetOnClickCallback(OnComfirmClick);
		}
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig != null)
		{
			mTimeOut = marryConfig.marry_timeout;
		}
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mIsBegin = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mIsBegin)
		{
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			mCurTime = mTimeOut - (mCurTime - mBeginTime);
			if (mCurTime < 0)
			{
				mCurTime = 0;
			}
		}
	}

	public void SetInfo(bool isSender, int hRpc = 0)
	{
		mIsBegin = true;
		mIsSender = isSender;
		mHRpc = hRpc;
		mCurTime = mTimeOut;
		mBeginTime = UEGlobal.GetGame().GetServGMTTime();
		Refresh();
	}

	public void Refresh()
	{
		if (ReadyRoot != null)
		{
			ReadyRoot.SetActive(mIsSender);
		}
		if (UnReadyRoot != null)
		{
			UnReadyRoot.SetActive(!mIsSender);
		}
		if (TimeLabel != null)
		{
			TimeLabel.text = mCurTime.ToString();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter != null && mCounter.IncCounter(cnt))
		{
			mCounter.Reset();
			mCurTime--;
			if (TimeLabel != null)
			{
				TimeLabel.text = mCurTime.ToString();
			}
			if (mCurTime <= 0)
			{
				mIsBegin = false;
				Close();
				UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_TIME_OUT"));
			}
		}
	}

	private void OnCancelClick()
	{
		UEC2SDlv.MarryRqset(1, mHRpc);
		Close();
	}

	private void OnComfirmClick()
	{
		UEC2SDlv.MarryRqset(0, mHRpc);
		Close();
	}
}
