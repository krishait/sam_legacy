using System.Collections.Generic;

public class DlgChatBlack : DlgPanel
{
	public DlgButton DeleteBtn;

	public DlgButton AddFriendBtn;

	public DlgScrollView ChatBlackView;

	private List<UEFriendMan.BLACK> mBlacks;

	public override void OnInit()
	{
		base.OnInit();
		if (DeleteBtn != null)
		{
			DeleteBtn.SetOnClickCallback(DeleteBtnOnClick);
		}
		if (AddFriendBtn != null)
		{
			AddFriendBtn.SetOnClickCallback(AddFriendBtnOnClick);
		}
		if (ChatBlackView != null)
		{
			ChatBlackView.Init(0, null);
			ChatBlackView.UpdateView();
		}
	}

	private void AddFriendBtnOnClick()
	{
		if (!(ChatBlackView != null))
		{
			return;
		}
		DlgChatBlackCell dlgChatBlackCell = ChatBlackView.GetSelectedCell() as DlgChatBlackCell;
		if (dlgChatBlackCell != null && dlgChatBlackCell.RoleBase != null)
		{
			if (UEGlobal.IsServerCentral())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			}
			else if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			}
			else
			{
				UEC2SDlv.AddFriend(dlgChatBlackCell.RoleBase.id);
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("FIREND_CHOOSE_ONE_FIRST"));
		}
	}

	private void DeleteBtnOnClick()
	{
		if (ChatBlackView != null)
		{
			DlgChatBlackCell dlgChatBlackCell = ChatBlackView.GetSelectedCell() as DlgChatBlackCell;
			if (dlgChatBlackCell != null && dlgChatBlackCell.RoleBase != null)
			{
				UEC2SDlv.DelFromBlackList(dlgChatBlackCell.RoleBase.id);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("FIREND_CHOOSE_ONE_FIRST"));
			}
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
			mBlacks = friendMan.GetBlackList();
			ChatBlackView.Init(mBlacks.Count, OnCreateCell);
			ChatBlackView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatBlackCell dlgChatBlackCell = cell as DlgChatBlackCell;
		if (dlgChatBlackCell != null)
		{
			dlgChatBlackCell.Init(mBlacks[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mBlacks = null;
	}
}
