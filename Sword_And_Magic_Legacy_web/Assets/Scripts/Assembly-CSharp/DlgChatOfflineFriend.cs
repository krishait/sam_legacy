using System.Collections.Generic;

public class DlgChatOfflineFriend : DlgPanel
{
	public DlgScrollView ChatFriendView;

	private List<UEFriendMan.FRIEND> mFriends;

	public override void OnInit()
	{
		base.OnInit();
		if (ChatFriendView != null)
		{
			ChatFriendView.Init(0, null);
			ChatFriendView.UpdateView();
		}
		UpdateView();
	}

	protected override void BackButtonOnClick()
	{
		base.BackButtonOnClick();
		UEGlobal.GetUIMan().OpenDialog<DlgChatFriend>();
	}

	public void UpdateView()
	{
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			List<UEFriendMan.FRIEND> importantFriends = null;
			List<UEFriendMan.FRIEND> kakaoFriends = null;
			friendMan.GetFriendSortList(out importantFriends, out mFriends, out kakaoFriends);
			ChatFriendView.Init(mFriends.Count, OnCreateCell, OnSelectCell);
			ChatFriendView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatOfflineFriendCell dlgChatOfflineFriendCell = cell as DlgChatOfflineFriendCell;
		if (dlgChatOfflineFriendCell != null)
		{
			dlgChatOfflineFriendCell.Init(mFriends[index]);
		}
	}

	private void OnSelectCell(DlgGridCell cell, int index)
	{
		DlgChatOfflineFriendCell dlgChatOfflineFriendCell = cell as DlgChatOfflineFriendCell;
		if (!(dlgChatOfflineFriendCell != null))
		{
			return;
		}
		Close();
		UEFriendMan.FRIEND fRIEND = dlgChatOfflineFriendCell.RoleBase as UEFriendMan.FRIEND;
		if (fRIEND == null)
		{
			return;
		}
		DlgChatNormal dlgChatNormal = UEGlobal.GetUIMan().OpenDialog<DlgChatNormal>();
		if (dlgChatNormal != null)
		{
			dlgChatNormal.Init(dlgChatOfflineFriendCell.RoleBase);
		}
		if (!string.IsNullOrEmpty(fRIEND.newMsg) && UEGlobal.GetFriendMan() != null)
		{
			UEGlobal.GetFriendMan().AddRecentlyChatFriend(fRIEND.id);
		}
		if (fRIEND.isTwoWay)
		{
			UEChatMan chatMan = UEGlobal.GetChatMan();
			if (chatMan != null)
			{
				DlgChatOutput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatOutput>();
				if (dialog != null)
				{
					dialog.UpdateMsgs(null);
				}
				chatMan.RequestFriendMsg(dlgChatOfflineFriendCell.RoleBase.id);
			}
		}
		else if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().RebuildFriendChatContent(dlgChatOfflineFriendCell.RoleBase.id);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mFriends = null;
	}
}
