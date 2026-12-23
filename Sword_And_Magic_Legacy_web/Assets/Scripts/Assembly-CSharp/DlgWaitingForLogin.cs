using UEEngine;
using UnityEngine;

public class DlgWaitingForLogin : DlgPanel
{
	public enum WAIT_STATE
	{
		LOGIN_WAIT = 0,
		QUEUE = 1
	}

	public string LOGIN_TEXTURE_PATH = "Interface&Atlas&Textures&Texture_Loading&Theme1";

	public GameObject QueueNode;

	public GameObject LoginWaitNode;

	public GameObject QueueBackGround;

	public UILabel LabPosition;

	public UILabel LabWaitTime;

	public UILabel LabCommonTip;

	public UILabel LabVIPTip;

	public UILabel LabLoginWaitTip;

	public DlgButton BtnCancelQueue;

	public UITexture LoginLogo;

	private int mPosition = -1;

	private float mLeftSec = -1f;

	private uint mStartCnt;

	private int mStartPosition;

	private UECounter mCalcCnt = new UECounter();

	private WAIT_STATE mWaitState;

	private bool mIsReconnect;

	private UECounter mCntDeleyOpenSession = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		if (BtnCancelQueue != null)
		{
			BtnCancelQueue.SetOnClickCallback(OnCancelQueue);
		}
		if (null != LoginLogo && null == LoginLogo.mainTexture)
		{
			UEGlobal.GetUIAsset(LOGIN_TEXTURE_PATH, OnTextureLoaded);
		}
		SetWaitState(WAIT_STATE.LOGIN_WAIT);
		SetVIPWait(false);
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && null != LoginLogo)
		{
			LoginLogo.mainTexture = obj as Texture;
		}
	}

	public void Reset(bool vip, int position)
	{
		mPosition = -1;
		mLeftSec = -1f;
		mCalcCnt.period = 1000u;
		mCalcCnt.Reset();
		mStartCnt = UETimeUtil.GetMilliSecond();
		mStartPosition = position;
		SetVIPWait(vip);
		SetCurPosition(position);
		if (LabWaitTime != null)
		{
			LabWaitTime.text = string.Empty;
		}
	}

	public WAIT_STATE GetWaitState()
	{
		if (QueueNode != null && QueueNode.gameObject.activeSelf)
		{
			return WAIT_STATE.QUEUE;
		}
		return WAIT_STATE.LOGIN_WAIT;
	}

	public void SetWaitState(WAIT_STATE state)
	{
		if (QueueNode != null)
		{
			QueueNode.SetActive(state == WAIT_STATE.QUEUE);
		}
		if (LoginWaitNode != null)
		{
			LoginWaitNode.SetActive(state == WAIT_STATE.LOGIN_WAIT);
		}
		if (LabPosition != null)
		{
			LabPosition.text = string.Empty;
		}
		if (LabWaitTime != null)
		{
			LabWaitTime.text = string.Empty;
		}
		mWaitState = state;
	}

	public void SetReconnect(bool val)
	{
		mIsReconnect = val;
	}

	public void Reconnect(uint deleycnt)
	{
		UEMathUtil.ClampFloor(ref deleycnt, 1u);
		mCntDeleyOpenSession.period = deleycnt;
		mCntDeleyOpenSession.Reset();
	}

	public void SetVIPWait(bool vipwait)
	{
		if (LabCommonTip != null)
		{
			LabCommonTip.gameObject.SetActive(!vipwait);
		}
		if (LabVIPTip != null)
		{
			LabVIPTip.gameObject.SetActive(vipwait);
		}
	}

	public void SetCurPosition(int position)
	{
		mPosition = position;
		if (LabPosition != null)
		{
			LabPosition.text = mPosition.ToString();
		}
	}

	public void SetLoginWaitTip(string tip)
	{
		if (LabLoginWaitTip != null)
		{
			LabLoginWaitTip.text = tip;
		}
	}

	private void CalcLeftTime()
	{
		if (mPosition == 0)
		{
			mLeftSec = 0f;
			return;
		}
		float num = mStartPosition - mPosition;
		if (!(num <= 0f))
		{
			uint milliSecond = UETimeUtil.GetMilliSecond();
			if (milliSecond >= mStartCnt + 1000)
			{
				float num2 = num * 1000f / (float)(milliSecond - mStartCnt);
				mLeftSec = (float)mPosition / num2;
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mWaitState == WAIT_STATE.QUEUE)
		{
			mCalcCnt.IncCounter(UEGlobal.GetRealTickTime());
			if (mCalcCnt.IsFull())
			{
				mCalcCnt.Reset();
				CalcLeftTime();
				if (mLeftSec >= 0f && LabWaitTime != null)
				{
					LabWaitTime.text = UIUtility.FormatCounterTime((int)mLeftSec, 0);
				}
			}
			bool flag = UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.RECONNECT;
			if (QueueBackGround != null && QueueBackGround.gameObject.activeSelf != flag)
			{
				QueueBackGround.gameObject.SetActive(flag);
			}
		}
		else if (mIsReconnect)
		{
			UESession session = UEGlobal.GetSession();
			if (session == null)
			{
				return;
			}
			if (LabLoginWaitTip != null)
			{
				LabLoginWaitTip.text = UEGlobal.GetString("TRY_RECONNECT_SERVER");
			}
			if (!mCntDeleyOpenSession.IsFull())
			{
				mCntDeleyOpenSession.IncCounter(UEGlobal.GetRealTickTime());
				if (mCntDeleyOpenSession.IsFull())
				{
					session.Open();
				}
			}
		}
		else if (LabLoginWaitTip != null)
		{
			LabLoginWaitTip.text = UEGlobal.GetString("TRY_CONNECT_SERVER");
		}
	}

	private void OnCancelQueue()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.Close();
		}
		Close();
		UEMainFrame.Get().LogoutGame(UEMainFrame.LOGOUT_TYPE.BACKLOGIN);
	}

	public override void OnClose()
	{
		base.OnClose();
		if (null != LoginLogo)
		{
			LoginLogo.mainTexture = null;
			UEUITools.ReleaseAsset(LOGIN_TEXTURE_PATH, OnTextureLoaded);
		}
	}
}
