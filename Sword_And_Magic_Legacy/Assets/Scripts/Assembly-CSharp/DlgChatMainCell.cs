using UnityEngine;

public class DlgChatMainCell : DlgTabCell
{
	public GameObject NewMsgObj;

	public UILabel NewMsgCount;

	public GameObject MailAttachObj;

	private UECounter mSlowTickCounter;

	private const int SLOW_TICK_FRAME_INTERNAL = 800;

	public override void OnInit()
	{
		base.OnInit();
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = 800u;
		CheckNewMsg();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mSlowTickCounter != null)
		{
			mSlowTickCounter.IncCounter((uint)(Time.deltaTime * 1000f));
			if (mSlowTickCounter.IsFull())
			{
				mSlowTickCounter.Reset();
				CheckNewMsg();
			}
		}
	}

	public void CheckNewMsg()
	{
		if (base.Index == 6)
		{
			if (UEGlobal.GetMailMan() != null)
			{
				int newMailNum = UEGlobal.GetMailMan().GetNewMailNum();
				ShowNewMsg(newMailNum > 0);
				SetNewMsgCount(newMailNum);
				ShowMailAttach(UEGlobal.GetMailMan().ContainsAttachUngetedMail());
			}
		}
		else if (base.Index == 0)
		{
			if (UEGlobal.GetChatMan() != null)
			{
				int num = UEGlobal.GetChatMan().GetSavedFriendNewMsgNum() + UEGlobal.GetChatMan().GetTempNewMsgNum();
				ShowNewMsg(num > 0);
				SetNewMsgCount(num);
			}
		}
		else if (base.Index != 4 && UEGlobal.GetChatMan() != null)
		{
			if (base.Selected)
			{
				ShowNewMsg(false);
				return;
			}
			int newMsgNum = UEGlobal.GetChatMan().GetNewMsgNum((USER_CHANNEL_TYPE)base.Index);
			ShowNewMsg(newMsgNum > 0);
			SetNewMsgCount(newMsgNum);
		}
	}

	public void SetNewMsgCount(int msgCount)
	{
		if (NewMsgCount != null)
		{
			NewMsgCount.text = msgCount.ToString();
		}
	}

	public void ShowNewMsg(bool isShow)
	{
		if (NewMsgObj != null)
		{
			NewMsgObj.SetActive(isShow);
		}
	}

	public void ShowMailAttach(bool isShow)
	{
		if (MailAttachObj != null)
		{
			MailAttachObj.SetActive(isShow);
		}
	}
}
