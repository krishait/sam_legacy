using System.Collections.Generic;

public class DlgChatFoe : DlgPanel
{
	public DlgScrollView ChatFoeView;

	private List<UEFriendMan.ENEMY> mFoe;

	public override void OnInit()
	{
		base.OnInit();
		if (ChatFoeView != null)
		{
			ChatFoeView.Init(0, null);
			ChatFoeView.UpdateView();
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
			mFoe = friendMan.GetEnemies();
			ChatFoeView.Init(mFoe.Count, OnCreateCell);
			ChatFoeView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatFoeCell dlgChatFoeCell = cell as DlgChatFoeCell;
		if (dlgChatFoeCell != null)
		{
			dlgChatFoeCell.Init(mFoe[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mFoe = null;
	}
}
