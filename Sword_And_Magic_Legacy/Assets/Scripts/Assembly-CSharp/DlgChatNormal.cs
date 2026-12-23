public class DlgChatNormal : DlgPanel
{
	public bool IsFriendChat;

	public UEFriendMan.ROLE_BASE Friend;

	public void Init(UEFriendMan.ROLE_BASE friend)
	{
		Friend = friend;
		IsFriendChat = friend != null;
		if (IsFriendChat)
		{
			UEChatMan chatMan = UEGlobal.GetChatMan();
			if (chatMan != null)
			{
				chatMan.SetCurChannelSet(USER_CHANNEL_TYPE.FRIEND);
			}
		}
		DlgFriendOperation dialog = GetDialog<DlgFriendOperation>();
		if (!(dialog != null))
		{
			return;
		}
		if (friend != null && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())
		{
			if (friend is UEFriendMan.FRIEND)
			{
				SetFriendOperation(DlgFriendOperation.OperType.Friend, friend.id, friend.GetName());
			}
			else
			{
				SetFriendOperation(DlgFriendOperation.OperType.TempFriend, friend.id, friend.GetName());
			}
		}
		else
		{
			dialog.Hide();
		}
	}

	public void SetFriendOperation(DlgFriendOperation.OperType type, long playerID, string playerName)
	{
		DlgFriendOperation dialog = GetDialog<DlgFriendOperation>();
		if (dialog != null)
		{
			dialog.Show(type != DlgFriendOperation.OperType.None);
			dialog.Init(type, playerID, playerName);
		}
	}

	public void FocusInput(bool isFocus)
	{
		DlgChatInput dialog = GetDialog<DlgChatInput>();
		if (dialog != null)
		{
			dialog.FocusInput(isFocus);
		}
	}

	public void ShowInput(bool isShow)
	{
		DlgChatInput dialog = GetDialog<DlgChatInput>();
		if (dialog != null)
		{
			dialog.Show(isShow);
		}
	}

	public void SelectPlayer(long playerID)
	{
		DlgChatOutput dialog = GetDialog<DlgChatOutput>();
		if (dialog != null)
		{
			dialog.SelectPlayer(playerID);
		}
	}

	public override void Close()
	{
		base.Close();
		if (YunvaMan._instance != null)
		{
			YunvaMan._instance.StopPlayVoice();
		}
	}
}
