public class DlgChatMain : DlgPanel
{
	public enum ChatMainTab
	{
		Friend = 0,
		ChatWorld = 1,
		ChatLeague = 2,
		ChatTeam = 3,
		ChatSystem = 4,
		ChatCross = 5,
		Mail = 6
	}

	public DlgButton OtherCloseBtn;

	public DlgSimpleTabView MainTabView;

	public UILabel WorldChatLabel;

	public ChatMainTab mCurSelectTab;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (MainTabView != null)
		{
			MainTabView.Init(OnSelectTab);
			MainTabView.NotSelectIfIndexSame = true;
			MainTabView.UpdateView();
		}
		if (WorldChatLabel != null)
		{
			UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
			if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
			{
				campBattleMan.IsInCampBattleMap();
				WorldChatLabel.text = UEGlobal.GetString("BATTLE_FACTION_CHAT");
				return;
			}
			if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null)
			{
				switch (UEGlobal.GetDungeon().GetDungeonType())
				{
				case UEDungeon.DUNGEON_TYPE.BATTLE:
					WorldChatLabel.text = UEGlobal.GetString("BATTLE_FACTION_CHAT");
					break;
				case UEDungeon.DUNGEON_TYPE.CHAOS_WAR:
					WorldChatLabel.text = UEGlobal.GetString("CHAOS_WAR_CHAT");
					break;
				default:
					WorldChatLabel.text = UEGlobal.GetString("WORLD_CHAT");
					break;
				}
				return;
			}
			WorldChatLabel.text = UEGlobal.GetString("WORLD_CHAT");
		}
		DlgMainSendVoice dialog = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
		if (dialog != null)
		{
			dialog.StopRecording();
		}
		if (OtherCloseBtn != null)
		{
			OtherCloseBtn.SetOnClickCallback(Close);
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		DlgChatMainCell dlgChatMainCell = item as DlgChatMainCell;
		if (dlgChatMainCell != null)
		{
			dlgChatMainCell.CheckNewMsg();
		}
		if (UEGlobal.IsServerCentral() && (index == 6 || index == 0 || index == 2))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			if (MainTabView != null)
			{
				MainTabView.SelectCell((int)mCurSelectTab, false);
			}
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap() && (index == 6 || index == 0 || index == 2))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			if (MainTabView != null)
			{
				MainTabView.SelectCell((int)mCurSelectTab, false);
			}
			return;
		}
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan != null)
		{
			chatMan.SetCurChannelSet((USER_CHANNEL_TYPE)index);
		}
		mCurSelectTab = (ChatMainTab)index;
		switch (index)
		{
		case 0:
			if (UEGlobal.GetChatMan() != null && !UEGlobal.GetChatMan().CanOperateFriend())
			{
				return;
			}
			UEGlobal.GetUIMan().CloseDialog<DlgChatMail>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatNormal>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatBlack>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatFoe>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatTempFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatOfflineFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriendInvite>();
			UEGlobal.GetUIMan().OpenDialog<DlgChatFriend>();
			break;
		case 6:
			UEGlobal.GetUIMan().CloseDialog<DlgChatFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatBlack>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatFoe>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatTempFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatOfflineFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriendInvite>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgSystemMail>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatNormal>();
			UEGlobal.GetUIMan().OpenDialog<DlgChatMail>();
			break;
		default:
		{
			if (UEGlobal.GetChatMan() != null)
			{
				UEGlobal.GetChatMan().SetLastChannel((USER_CHANNEL_TYPE)MainTabView.CurSelectlIndex);
				UEGlobal.GetChatMan().ClearNewMsgNum((USER_CHANNEL_TYPE)MainTabView.CurSelectlIndex);
			}
			UEGlobal.GetUIMan().CloseDialog<DlgChatFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatBlack>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatFoe>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatMail>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatTempFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriend>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriendInvite>();
			UEGlobal.GetUIMan().CloseDialog<DlgSystemMail>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatOfflineFriend>();
			DlgChatNormal dlgChatNormal = UEGlobal.GetUIMan().OpenDialog<DlgChatNormal>();
			if (dlgChatNormal != null)
			{
				dlgChatNormal.Init(null);
			}
			if (chatMan != null)
			{
				chatMan.RebuildChatContent();
			}
			if (index == 5)
			{
				UEGlobal.GetChatMan().ShowRunMsg(null);
			}
			break;
		}
		}
		DlgChatNormal dialog = UEGlobal.GetUIMan().GetDialog<DlgChatNormal>();
		if (dialog != null)
		{
			dialog.ShowInput(index != 4);
		}
		DlgChatInput dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
		if (dialog2 != null)
		{
			dialog2.StopRecording();
		}
	}

	public void SelectUserChannel(USER_CHANNEL_TYPE userChannel)
	{
		if (MainTabView != null)
		{
			MainTabView.SelectCell((int)userChannel);
		}
	}

	public void SelectFriendTab(bool openFriendList = true)
	{
		if (MainTabView != null)
		{
			MainTabView.SelectCell(0, openFriendList);
			UEChatMan chatMan = UEGlobal.GetChatMan();
			if (chatMan != null)
			{
				chatMan.SetCurChannelSet(USER_CHANNEL_TYPE.FRIEND);
			}
		}
	}

	public void SelectMailTab(bool openMailList = true)
	{
		if (MainTabView != null)
		{
			MainTabView.SelectCell(6, openMailList);
		}
	}

	public void ShowMailList()
	{
		if (MainTabView != null)
		{
			MainTabView.SelectCell(6);
		}
	}

	public void SelectChatTab()
	{
		if (MainTabView != null)
		{
			MainTabView.SelectCell(1);
		}
	}

	public override void Close()
	{
		base.Close();
		if (YunvaMan._instance != null)
		{
			YunvaMan._instance.StopPlayVoice();
		}
		UEGlobal.GetUIMan().CloseDialog<DlgChatFriend>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatNormal>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatBlack>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatFoe>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatTempFriend>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatMail>();
		UEGlobal.GetUIMan().CloseDialog<DlgSystemMail>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatOfflineFriend>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriend>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatKakaoFriendInvite>();
	}

	public static void ChatWithFriend(long friendRoleID)
	{
		if (UEGlobal.GetFriendMan() == null)
		{
			return;
		}
		UEFriendMan.FRIEND friendByID = UEGlobal.GetFriendMan().GetFriendByID(friendRoleID);
		if (friendByID != null)
		{
			DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
			if (dlgChatMain != null)
			{
				dlgChatMain.SelectFriendTab(false);
			}
			UEGlobal.GetUIMan().CloseDialog<DlgChatMail>();
			UEGlobal.GetUIMan().CloseDialog<DlgChatFriend>();
			DlgChatNormal dlgChatNormal = UEGlobal.GetUIMan().OpenDialog<DlgChatNormal>();
			if (dlgChatNormal != null)
			{
				dlgChatNormal.Init(friendByID);
			}
			UEChatMan chatMan = UEGlobal.GetChatMan();
			if (chatMan != null)
			{
				chatMan.RequestFriendMsg(friendByID.id);
			}
			UEChatMan chatMan2 = UEGlobal.GetChatMan();
			if (chatMan2 != null)
			{
				chatMan2.SetCurChannelSet(USER_CHANNEL_TYPE.FRIEND);
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		DlgChatTip.HideTip();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && MainTabView != null)
		{
			MainTabView.SelectCell(result);
		}
	}
}
