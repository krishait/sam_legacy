using System.Collections.Generic;

public class DlgChatTempFriend : DlgPanel
{
	public DlgScrollView ChatTempFriendView;

	private List<UEFriendMan.TEMP_FRIEND> mTempFriends;

	public override void OnInit()
	{
		base.OnInit();
		if (ChatTempFriendView != null)
		{
			ChatTempFriendView.Init(0, null);
			ChatTempFriendView.UpdateView();
		}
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
			mTempFriends = friendMan.GetTempFriendSortList();
			ChatTempFriendView.Init(mTempFriends.Count, OnCreateCell, OnSelectCell);
			ChatTempFriendView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatTempFriendCell dlgChatTempFriendCell = cell as DlgChatTempFriendCell;
		if (dlgChatTempFriendCell != null)
		{
			dlgChatTempFriendCell.Init(mTempFriends[index]);
		}
	}

	private void OnSelectCell(DlgGridCell cell, int index)
	{
		DlgChatTempFriendCell dlgChatTempFriendCell = cell as DlgChatTempFriendCell;
		if (dlgChatTempFriendCell != null)
		{
			Close();
			DlgChatNormal dlgChatNormal = UEGlobal.GetUIMan().OpenDialog<DlgChatNormal>();
			if (dlgChatNormal != null)
			{
				dlgChatNormal.Init(dlgChatTempFriendCell.RoleBase);
			}
			if (UEGlobal.GetChatMan() != null)
			{
				UEGlobal.GetChatMan().RebuildFriendChatContent(dlgChatTempFriendCell.RoleBase.id);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mTempFriends = null;
	}
}
