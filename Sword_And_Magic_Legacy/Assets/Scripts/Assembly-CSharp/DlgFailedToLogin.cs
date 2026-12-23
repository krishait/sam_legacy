using UEEngine;
using UnityEngine;

internal class DlgFailedToLogin : DlgPanel
{
	public enum RECONNET_STATE
	{
		RECONNET = 0,
		BACK_TO_LOGIN = 1,
		RECONNETING = 2
	}

	public GameObject LogOutObj;

	public UILabel DisConnnectReasonLabel;

	public GameObject CanReconnectObj;

	public UILabel ReConnectTimeLabel;

	public DlgButton ReConnnetBtn;

	public DlgButton BackTologinBtn;

	public GameObject ForloginWaitingObj;

	public UILabel LabLoginWaitTip;

	public uint reconnetDelay = 2000u;

	public uint starReconnectDelay = 5000u;

	private RECONNET_STATE mReconnectState;

	private UECounter mCntDeleyOpenSession = new UECounter();

	private UECounter mAutoStarReconnct = new UECounter();

	public void SetErrorReason(string error)
	{
		if (DisConnnectReasonLabel != null)
		{
			DisConnnectReasonLabel.text = error;
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		if (ReConnnetBtn != null)
		{
			ReConnnetBtn.SetOnClickCallback(ReConnnetBtnOnclick);
		}
		if (BackTologinBtn != null)
		{
			BackTologinBtn.SetOnClickCallback(BackTologinBtnOnclick);
		}
		if (mAutoStarReconnct != null)
		{
			mAutoStarReconnct.period = starReconnectDelay;
			mAutoStarReconnct.Reset();
		}
		SetWaitState(RECONNET_STATE.RECONNET);
	}

	public void ReConnnetBtnOnclick()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.ReconnectTimes = 0u;
			session.DoReconnect();
		}
		if (mAutoStarReconnct != null)
		{
			mAutoStarReconnct.Reset();
		}
	}

	public void BackTologinBtnOnclick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgWaitingForLogin>();
		Close();
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.DoBackToLogin();
		}
		if (mAutoStarReconnct != null)
		{
			mAutoStarReconnct.Reset();
		}
	}

	public void SetWaitState(RECONNET_STATE state)
	{
		if (LogOutObj != null && ForloginWaitingObj != null && ReConnnetBtn != null && BackTologinBtn != null && CanReconnectObj != null)
		{
			if (state == RECONNET_STATE.RECONNETING)
			{
				ForloginWaitingObj.SetActive(true);
				LogOutObj.SetActive(false);
			}
			else
			{
				ForloginWaitingObj.SetActive(false);
				LogOutObj.SetActive(true);
				switch (state)
				{
				case RECONNET_STATE.RECONNET:
					ReConnnetBtn.Show(true);
					BackTologinBtn.Show(false);
					CanReconnectObj.SetActive(true);
					break;
				case RECONNET_STATE.BACK_TO_LOGIN:
					UEGlobal.GetUIMan().CloseDialog<DlgWaitingForLogin>();
					ReConnnetBtn.Show(false);
					BackTologinBtn.Show(true);
					CanReconnectObj.SetActive(false);
					break;
				}
			}
		}
		mReconnectState = state;
	}

	public void Reconnect()
	{
		UEMathUtil.ClampFloor(ref reconnetDelay, 1u);
		mCntDeleyOpenSession.period = reconnetDelay;
		mCntDeleyOpenSession.Reset();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mReconnectState == RECONNET_STATE.RECONNETING)
		{
			UESession session = UEGlobal.GetSession();
			if (session != null)
			{
				if (LabLoginWaitTip != null)
				{
					LabLoginWaitTip.text = UEGlobal.GetString("TRY_RECONNECT_SERVER");
				}
				if (mCntDeleyOpenSession != null && !mCntDeleyOpenSession.IsFull())
				{
					mCntDeleyOpenSession.IncCounter(UEGlobal.GetRealTickTime());
					if (mCntDeleyOpenSession.IsFull())
					{
						session.Open();
					}
				}
			}
		}
		if (mReconnectState == RECONNET_STATE.RECONNET && mAutoStarReconnct != null && !mAutoStarReconnct.IsFull())
		{
			if (ReConnectTimeLabel != null)
			{
				ReConnectTimeLabel.text = ((uint)((double)(mAutoStarReconnct.period - mAutoStarReconnct.counter) * 0.001)/*cast due to constrained. prefix*/).ToString();
			}
			mAutoStarReconnct.IncCounter(UEGlobal.GetRealTickTime());
			if (mAutoStarReconnct.IsFull())
			{
				ReConnnetBtnOnclick();
			}
		}
	}
}
