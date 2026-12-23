using UnityEngine;

public class DlgChatOutputMiniCell : DlgChatOutputCell
{
	public float AlphaChangeTime = 1f;

	public bool DelayDisapper;

	public float StayTime = 20f;

	public override void Init(ChatMsg msg)
	{
		base.Init(msg);
		if (mMsg != null)
		{
			if (msg.isFromSelf)
			{
				if (mMsg.voiceItem != null)
				{
					BgLabelSelf.Show();
				}
			}
			else if (mMsg.voiceItem != null)
			{
				BgLabelOther.Show();
			}
		}
		if (DelayDisapper && msg.isNewMsg)
		{
			StartToChange();
		}
	}

	public void StartToChange()
	{
		UIChangeAlpha orAddComponent = UEMonoTools.GetOrAddComponent<UIChangeAlpha>(base.gameObject);
		orAddComponent.Reset();
		orAddComponent.target = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "Common");
		orAddComponent.target = base.transform;
		orAddComponent.totalTime = AlphaChangeTime;
		orAddComponent.delay = StayTime;
		orAddComponent.changeDirection = UIChangeBase.ChangeDirection.Reverse;
		orAddComponent.eventReceiver = base.gameObject;
		orAddComponent.callWhenFinished = "OnChangeStoped";
		orAddComponent.StartToChange();
	}

	private void OnChangeStoped()
	{
		if (mMsg != null)
		{
			mMsg.isNewMsg = false;
		}
	}

	protected override string GetSelfName()
	{
		if (mMsg != null)
		{
			return mMsg.GetShowPlayerName();
		}
		return null;
	}

	protected override void OnClickNoLinkArea()
	{
		if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().OpenLastSelectChannel();
		}
	}

	protected override void SetSelfContent()
	{
		if (mMsg != null && BgLabelSelf != null)
		{
			if (mMsg.voiceItem != null)
			{
				BgLabelSelf.SetText(UEChatMan.GetChannelMsgWithColor(mMsg.channel, mChannelName) + GetSelfName() + ((!string.IsNullOrEmpty(GetSelfName())) ? ":" : string.Empty));
			}
			else
			{
				BgLabelSelf.SetText(UEChatMan.GetChannelMsgWithColor(mMsg.channel, mChannelName) + GetSelfName() + ((!string.IsNullOrEmpty(GetSelfName())) ? ":" : string.Empty) + UEChatMan.GetChannelMsgWithColor(mMsg.channel, mMsg.msg));
			}
		}
	}

	protected override void SetOtherContent()
	{
		if (mMsg != null && BgLabelOther != null)
		{
			if (mMsg.voiceItem != null)
			{
				BgLabelOther.SetText(UEChatMan.GetChannelMsgWithColor(mMsg.channel, mChannelName) + GetLinkPlayerName() + ((!string.IsNullOrEmpty(mMsg.playerName)) ? ":" : string.Empty));
			}
			else
			{
				BgLabelOther.SetText(UEChatMan.GetChannelMsgWithColor(mMsg.channel, mChannelName) + GetLinkPlayerName() + ((!string.IsNullOrEmpty(mMsg.playerName)) ? ":" : string.Empty) + UEChatMan.GetChannelMsgWithColor(mMsg.channel, mMsg.msg));
			}
		}
	}

	private string GetLinkPlayerName()
	{
		if (mMsg == null || string.IsNullOrEmpty(mMsg.playerName))
		{
			return string.Empty;
		}
		UELinkPlayerName uELinkPlayerName = UEEditItemBase.CreateItem(UEEditItemType.PlayerName) as UELinkPlayerName;
		uELinkPlayerName.SetPlayerInfo(mMsg.playerID, mMsg.channel, mMsg.GetShowPlayerName());
		uELinkPlayerName.CreateContent();
		return uELinkPlayerName.GetText();
	}

	protected override void OnClickPlayerNameLink()
	{
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.SelectUserChannel(UEChatMan.GetUserChannel(mMsg.channel));
		}
		DlgChatNormal dialog = UEGlobal.GetUIMan().GetDialog<DlgChatNormal>();
		if (dialog != null && mMsg != null)
		{
			dialog.SelectPlayer(mMsg.playerID);
		}
	}
}
