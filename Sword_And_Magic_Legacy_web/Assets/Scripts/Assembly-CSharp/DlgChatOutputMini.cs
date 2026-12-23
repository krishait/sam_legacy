using System.Collections.Generic;

public class DlgChatOutputMini : DlgChild
{
	public int MaxMsgCount = 5;

	public DlgButton OpenChatBtn;

	public DlgFitContentScrollView ChatScrollView;

	private List<ChatMsg> mOriMsgs = new List<ChatMsg>();

	private List<ChatMsg> mShowMsgs = new List<ChatMsg>();

	public override void OnInit()
	{
		base.OnInit();
		if (ChatScrollView != null)
		{
			ChatScrollView.Init(0, OnCreateCell);
			ChatScrollView.UpdateView();
			ChatScrollView.SetOnUpdateViewCallback(OnUpdateViewCallback);
		}
		if (OpenChatBtn != null)
		{
			OpenChatBtn.SetOnClickCallback(OpenChatBtnOnClick);
		}
	}

	private void OnUpdateViewCallback()
	{
		if (ChatScrollView != null)
		{
			ChatScrollView.ScrollToBottom();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatOutputMiniCell dlgChatOutputMiniCell = cell as DlgChatOutputMiniCell;
		if (dlgChatOutputMiniCell != null)
		{
			dlgChatOutputMiniCell.Init(mShowMsgs[index]);
		}
	}

	public void UpdateMsgs(List<ChatMsg> msgs)
	{
		if (msgs != null)
		{
			mOriMsgs = msgs;
			Refresh(false);
		}
	}

	public void ClearMsgContent()
	{
		mOriMsgs.Clear();
		Refresh(false);
	}

	public void AppendNewMsg(ChatMsg msg)
	{
		if (msg != null)
		{
			if (mOriMsgs.Count >= MaxMsgCount)
			{
				mOriMsgs.RemoveAt(0);
			}
			mOriMsgs.Add(msg);
			Refresh(true);
		}
	}

	private void OpenChatBtnOnClick()
	{
		if (UEGlobal.GetChatMan() == null)
		{
			return;
		}
		if (UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)
		{
			DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
			if (dlgChatMain != null)
			{
				dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.COMPLEX);
			}
		}
		else
		{
			UEGlobal.GetChatMan().OpenLastSelectChannel();
		}
	}

	private void Refresh(bool isAppendOne)
	{
		mShowMsgs = GetShowMsgs();
		if (ChatScrollView != null && mShowMsgs != null)
		{
			ChatScrollView.Init(mShowMsgs.Count, OnCreateCell);
			if (isAppendOne && ChatScrollView != null && ChatScrollView.GetCellCount() >= MaxMsgCount)
			{
				ChatScrollView.MoveFirstCellToEnd();
			}
			ChatScrollView.UpdateView();
		}
	}

	private List<ChatMsg> GetShowMsgs()
	{
		if (mOriMsgs != null)
		{
			int num = ((mOriMsgs.Count <= MaxMsgCount) ? mOriMsgs.Count : MaxMsgCount);
			return mOriMsgs.GetRange(mOriMsgs.Count - num, num);
		}
		return null;
	}

	public override void OnClose()
	{
		base.OnClose();
		mOriMsgs.Clear();
		mShowMsgs.Clear();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mOriMsgs = null;
		mShowMsgs = null;
	}
}
