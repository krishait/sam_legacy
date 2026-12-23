using System.Collections.Generic;

public class DlgChatKakaoFriend : DlgPanel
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
			List<UEFriendMan.FRIEND> offlineFriends = null;
			friendMan.GetFriendSortList(out importantFriends, out offlineFriends, out mFriends);
			ChatFriendView.Init(mFriends.Count, OnCreateCell, OnSelectCell);
			ChatFriendView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatKakaoFriendCell dlgChatKakaoFriendCell = cell as DlgChatKakaoFriendCell;
		if (dlgChatKakaoFriendCell != null)
		{
			dlgChatKakaoFriendCell.Init(mFriends[index]);
			if (mFriends[index].IsKakaoFriend())
			{
				dlgChatKakaoFriendCell.ShowKakaoInfo(true);
				dlgChatKakaoFriendCell.SetKakaoInfo(mFriends[index].GetKakaoIconURL(), mFriends[index].GetKakaoName(), mFriends[index].IsKakaoHasRole());
			}
			else
			{
				dlgChatKakaoFriendCell.ShowKakaoInfo(false);
			}
		}
	}

	private void OnSelectCell(DlgGridCell cell, int index)
	{
		DlgChatKakaoFriendCell dlgChatKakaoFriendCell = cell as DlgChatKakaoFriendCell;
		if (!(dlgChatKakaoFriendCell != null))
		{
			return;
		}
		UEFriendMan.FRIEND fRIEND = dlgChatKakaoFriendCell.RoleBase as UEFriendMan.FRIEND;
		if (fRIEND == null || !fRIEND.IsGameFriend())
		{
			return;
		}
		Close();
		DlgChatNormal dlgChatNormal = UEGlobal.GetUIMan().OpenDialog<DlgChatNormal>();
		if (dlgChatNormal != null)
		{
			dlgChatNormal.Init(dlgChatKakaoFriendCell.RoleBase);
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
				chatMan.RequestFriendMsg(dlgChatKakaoFriendCell.RoleBase.id);
			}
		}
		else if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().RebuildFriendChatContent(dlgChatKakaoFriendCell.RoleBase.id);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mFriends = null;
	}
}
