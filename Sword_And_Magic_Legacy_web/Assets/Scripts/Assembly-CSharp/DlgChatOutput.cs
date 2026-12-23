using System.Collections.Generic;
using UnityEngine;

public class DlgChatOutput : DlgChild
{
	public const float SHOW_TOP_BUTTON_PROGRESS = 0.95f;

	public DlgButton TopButton;

	public DlgFitContentScrollView ChatScrollView;

	public bool IsNewMsgOnTop = true;

	private List<ChatMsg> mMsgs = new List<ChatMsg>();

	private UECounter mSlowTickCounter;

	public uint SLOW_TICK_FRAME_INTERNAL = 2000u;

	public override void OnInit()
	{
		base.OnInit();
		ChatScrollView.Init(0, OnCreateCell);
		if (TopButton != null)
		{
			TopButton.SetOnClickCallback(TopButtonOnClick);
			TopButton.Hide();
		}
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = SLOW_TICK_FRAME_INTERNAL;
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
				TickTopButton();
			}
		}
	}

	private void TickTopButton()
	{
		if (TopButton != null)
		{
			TopButton.Show(!ChatScrollView.IsFitContent() && ChatScrollView.GetProgress() < 0.95f && ChatScrollView.GetCellCount() > 0);
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatOutputCell dlgChatOutputCell = cell as DlgChatOutputCell;
		if (dlgChatOutputCell != null)
		{
			int msgIndex = GetMsgIndex(index);
			if (msgIndex >= 0 && msgIndex < mMsgs.Count)
			{
				dlgChatOutputCell.Init(mMsgs[msgIndex]);
			}
		}
	}

	public void UpdateMsgs(List<ChatMsg> msgs)
	{
		if (msgs == null)
		{
			if (ChatScrollView != null)
			{
				ChatScrollView.Clear();
			}
		}
		else
		{
			mMsgs = msgs;
			UpdateMsgs(false);
			ScrollToNewMsg();
		}
	}

	private void UpdateMsgs(bool isAppendOne, bool isUpdateOnly = false)
	{
		if (mMsgs != null && !(ChatScrollView == null))
		{
			ChatScrollView.Init(GetMsgCount(), OnCreateCell);
			if (isAppendOne && ChatScrollView != null && ChatScrollView.GetCellCount() >= GetMaxShowCount())
			{
				ChatScrollView.MoveFirstCellToEnd();
			}
			if (isUpdateOnly)
			{
				float progress = ChatScrollView.GetProgress();
				ChatScrollView.UpdateViewOnly();
				ChatScrollView.Reposition();
				ChatScrollView.SetProgress(progress);
			}
			else
			{
				ChatScrollView.UpdateView();
			}
		}
	}

	public void ClearMsgContent()
	{
		if (mMsgs != null)
		{
			mMsgs.Clear();
		}
	}

	public void AppendNewMsg(ChatMsg msg)
	{
		if (msg != null)
		{
			if (mMsgs.Count >= 200)
			{
				mMsgs.RemoveAt(0);
			}
			mMsgs.Add(msg);
			if (msg.playerID == UEGlobal.GetHostPlayerID())
			{
				UpdateMsgs(true);
				ScrollToNewMsg();
			}
			else if (!TopButton.IsShow())
			{
				UpdateMsgs(true);
				ScrollToNewMsg();
			}
			else
			{
				UpdateMsgs(true, true);
			}
		}
	}

	private void ScrollToNewMsg()
	{
		if (!IsNewMsgOnTop && !ChatScrollView.IsFitContent() && ChatScrollView != null)
		{
			ChatScrollView.ScrollToBottom();
		}
		TickTopButton();
	}

	private void TopButtonOnClick()
	{
		if (ChatScrollView != null)
		{
			ChatScrollView.ScrollToBottom();
			TickTopButton();
		}
	}

	protected int GetMsgCount()
	{
		if (mMsgs != null)
		{
			return Mathf.Min(mMsgs.Count, GetMaxShowCount());
		}
		return 0;
	}

	protected int GetMaxShowCount()
	{
		DlgChatMain dialog = UEGlobal.GetUIMan().GetDialog<DlgChatMain>();
		if (dialog != null && UEGlobal.GetChatMan() != null)
		{
			return UEGlobal.GetChatMan().GetMaxShowCount(UEGlobal.GetChatMan().GetCurUserChannel());
		}
		return 0;
	}

	public void SelectPlayer(long playerID)
	{
		for (int num = GetMsgCount() - 1; num >= 0; num--)
		{
			if (mMsgs[num] != null && mMsgs[num].playerID == playerID && ChatScrollView != null)
			{
				ChatScrollView.SelectAndScrollToCell(GetMsgIndex(num));
				break;
			}
		}
	}

	protected int GetMsgIndex(int index)
	{
		if (IsNewMsgOnTop)
		{
			return mMsgs.Count - index - 1;
		}
		return index + mMsgs.Count - GetMsgCount();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMsgs = null;
	}
}
