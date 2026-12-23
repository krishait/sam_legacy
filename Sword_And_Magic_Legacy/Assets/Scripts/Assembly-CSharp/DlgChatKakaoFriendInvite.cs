using System.Collections.Generic;
using UEEngine;

public class DlgChatKakaoFriendInvite : DlgPanel
{
	public DlgGridView ChatFriendView;

	public int MaxNumPerPage = 8;

	public DlgButton PreBtn;

	public DlgButton NextBtn;

	public UILabel PageLabel;

	private int mCurPage;

	private int mMaxPage;

	private int mLastPageNum;

	private List<UEFriendMan.FRIEND> mFriends;

	public override void OnInit()
	{
		base.OnInit();
		if (ChatFriendView != null)
		{
			ChatFriendView.Init(0, null);
			ChatFriendView.UpdateView();
		}
		InitFriends();
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(PreBtnOnClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(NextBtnOnClick);
		}
		if (UEGlobal.GetFriendMan() != null)
		{
			UEGlobal.GetFriendMan().SetUpdateIncitedCallBack(UpdateInvitedCell);
		}
		UpdatePage(1);
	}

	private void PreBtnOnClick()
	{
		UpdatePage(mCurPage - 1);
	}

	private void NextBtnOnClick()
	{
		UpdatePage(mCurPage + 1);
	}

	protected override void BackButtonOnClick()
	{
		base.BackButtonOnClick();
		UEGlobal.GetUIMan().OpenDialog<DlgChatFriend>();
	}

	public void InitFriends()
	{
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			mFriends = friendMan.GetKakaoInvitedFriends();
			mMaxPage = mFriends.Count / MaxNumPerPage + ((mFriends.Count % MaxNumPerPage > 0) ? 1 : 0);
			if (mFriends.Count > 0)
			{
				mLastPageNum = ((mFriends.Count % MaxNumPerPage <= 0) ? MaxNumPerPage : (mFriends.Count % MaxNumPerPage));
			}
			else
			{
				mLastPageNum = 0;
			}
		}
	}

	public void UpdateInvitedCell(int index)
	{
		if (index == -1)
		{
			UELogMan.LogError("UpdateInvitedCell : index is -1, It's invalid .");
		}
		index %= MaxNumPerPage;
		DlgChatKakaoFriendInviteCell dlgChatKakaoFriendInviteCell = ChatFriendView.GetCell(index) as DlgChatKakaoFriendInviteCell;
		if (dlgChatKakaoFriendInviteCell != null)
		{
			dlgChatKakaoFriendInviteCell.ShowInvitedState(true);
		}
		else
		{
			UELogMan.LogError("UpdateInvitedCell : the invited cell is lost & not found .");
		}
	}

	private void UpdatePage(int page)
	{
		if (page <= mMaxPage && page > 0)
		{
			if (PreBtn != null)
			{
				PreBtn.SetEnable(page > 1);
			}
			if (NextBtn != null)
			{
				NextBtn.SetEnable(page < mMaxPage);
			}
			if (mFriends != null)
			{
				mCurPage = page;
				int cellCount = ((page >= mMaxPage) ? mLastPageNum : MaxNumPerPage);
				ChatFriendView.Init(cellCount, OnCreateCell);
				ChatFriendView.UpdateView();
				PageLabel.text = mCurPage + "/" + mMaxPage;
			}
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatKakaoFriendInviteCell dlgChatKakaoFriendInviteCell = cell as DlgChatKakaoFriendInviteCell;
		if (dlgChatKakaoFriendInviteCell != null)
		{
			int num = (mCurPage - 1) * MaxNumPerPage + index;
			if (num >= 0 && num < mFriends.Count)
			{
				UEFriendMan.FRIEND roleBase = mFriends[num];
				dlgChatKakaoFriendInviteCell.Init(roleBase);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mFriends = null;
	}
}
