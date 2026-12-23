using System.Collections.Generic;
using UnityEngine;

public class DlgChatTip : DlgPanel
{
	public UILabel MsgLabel;

	public int ShowTimeMin = 2;

	public int ShowTimeMax = 10;

	public int crossTweenGroupID = 1;

	public GameObject crossTweenNode;

	private Queue<ChatMsg> mMsg = new Queue<ChatMsg>();

	private ChatMsg mCurMsg;

	private UECounter mCounter;

	public static void ShowMsg(ChatMsg msg)
	{
		if (CanShowChatTip())
		{
			DlgChatTip dlgChatTip = UEGlobal.GetUIMan().OpenDialog<DlgChatTip>();
			if (dlgChatTip != null)
			{
				dlgChatTip.AddMsg(msg);
			}
		}
		else
		{
			UEGlobal.GetUIMan().HideDialog<DlgChatTip>();
		}
	}

	private static bool CanShowChatTip()
	{
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null && dialog.IsShow())
		{
			return false;
		}
		DlgChatMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChatMain>();
		if (dialog2 != null && dialog2.IsShow())
		{
			return false;
		}
		if (UEPlayerUtil.IsHostInNewbieInstance())
		{
			return false;
		}
		return true;
	}

	public static void HideTip()
	{
		UEGlobal.GetUIMan().HideDialog<DlgChatTip>();
	}

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = (uint)(ShowTimeMax * 1000);
	}

	private void AddMsg(ChatMsg msg)
	{
		if (mMsg != null)
		{
			mMsg.Enqueue(msg);
		}
	}

	private void SetChatMsg(string msg)
	{
		if (MsgLabel != null)
		{
			MsgLabel.text = msg;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null)
		{
			return;
		}
		mCounter.IncCounter((uint)(Time.deltaTime * 1000f));
		if (mCounter.IsFull())
		{
			mCounter.Reset();
			Hide();
		}
		else
		{
			if (mMsg == null || mMsg.Count <= 0 || (mCurMsg != null && mCounter.counter <= ShowTimeMin * 1000))
			{
				return;
			}
			mCurMsg = mMsg.Dequeue();
			if (mCurMsg != null)
			{
				string chatMsg = UEChatMan.GetChannelMsgWithColor(mCurMsg.channel, UEChatMan.GetChannelName(mCurMsg.channel)) + ((!string.IsNullOrEmpty(mCurMsg.GetShowPlayerName())) ? (mCurMsg.GetShowPlayerName() + ":") : string.Empty) + UEChatMan.GetChannelMsgWithColor(mCurMsg.channel, UEChatMan.ChangeMsgToText(mCurMsg.msg));
				SetChatMsg(chatMsg);
				mCounter.Reset();
				if (mCurMsg.channel == UENetDef.ChatChannel.CROSS && crossTweenNode != null)
				{
					UEUITools.PlayTween(crossTweenNode, crossTweenGroupID);
				}
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		Clear();
	}

	private void Clear()
	{
		if (mMsg != null)
		{
			mMsg.Clear();
		}
		mCurMsg = null;
		SetChatMsg(string.Empty);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMsg = null;
	}
}
