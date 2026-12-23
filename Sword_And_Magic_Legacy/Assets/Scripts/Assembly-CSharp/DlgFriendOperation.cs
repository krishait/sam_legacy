using UnityEngine;

public class DlgFriendOperation : DlgChild
{
	public enum OperType
	{
		None = -1,
		Friend = 0,
		TempFriend = 1,
		Normal = 2
	}

	public UILabel[] FriendName;

	public DlgButton[] AddBlackBtn;

	public DlgButton[] DeleteFriendBtn;

	public DlgButton[] ViewFriendBtn;

	public DlgButton[] InviteTeamBtn;

	public DlgButton[] AddFriendBtn;

	public DlgButton[] InviteLeagueBtn;

	public DlgButton[] PrivateChatBtn;

	public DlgButton[] BackBtn;

	public DlgButton[] SendMailBtn;

	public DlgButton[] MoreBtn;

	public DlgButton[] BackToMainBtn;

	public DlgButton[] ReportBtn;

	public GameObject[] MainObj;

	public GameObject[] MoreObj;

	public DlgContainer[] OperTypeRoots;

	public int MainBtnTweenGroupID = 1;

	public int MoreBtnTweenGroupID = 2;

	private long mRoleID;

	private string mPlayerName;

	private OperType mOperType;

	public override void OnInit()
	{
		base.OnInit();
		UEUITools.SetBtnsOnClickCallback(AddBlackBtn, AddBlackBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(DeleteFriendBtn, DeleteFriendBtnBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(ViewFriendBtn, ViewFriendBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(InviteTeamBtn, InviteTeamBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(AddFriendBtn, AddFriendBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(BackBtn, BackBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(InviteLeagueBtn, InviteLeagueBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(SendMailBtn, SendMailBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(MoreBtn, MoreBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(BackToMainBtn, BackToMainBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(ReportBtn, ReportBtnOnClick);
		UEUITools.SetBtnsOnClickCallback(PrivateChatBtn, PrivateChatBtnOnClick);
		SetOperType(OperType.None);
	}

	private void ReportBtnOnClick()
	{
		if (mRoleID > 0)
		{
			UEC2SDlv.WorldChatReport(mRoleID);
		}
	}

	private void PrivateChatBtnOnClick()
	{
		if (mRoleID <= 0)
		{
			return;
		}
		if (UEGlobal.GetFriendMan() != null && UEGlobal.GetFriendMan().GetFriendByID(mRoleID) != null)
		{
			DlgChatMain.ChatWithFriend(mRoleID);
			return;
		}
		UEC2SDlv.AddFriend(mRoleID);
		if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().WaitToPrivateChatRoleID = mRoleID;
		}
	}

	private void BackToMainBtnOnClick()
	{
		ShowMoreBtns(false);
	}

	private void MoreBtnOnClick()
	{
		ShowMoreBtns(true);
	}

	public long GetRoleID()
	{
		return mRoleID;
	}

	public OperType GetOperType()
	{
		return mOperType;
	}

	private void SetOperType(OperType type)
	{
		mOperType = type;
		if (OperTypeRoots != null)
		{
			for (int i = 0; i < OperTypeRoots.Length; i++)
			{
				if (OperTypeRoots[i] != null)
				{
					OperTypeRoots[i].Show(false);
				}
			}
			if (type >= OperType.Friend && (int)type < OperTypeRoots.Length && OperTypeRoots[(int)type] != null)
			{
				OperTypeRoots[(int)type].Show(true);
			}
		}
		ShowMoreBtns(false);
	}

	private void ShowMoreBtns(bool isShow)
	{
		if (MainObj != null)
		{
			for (int i = 0; i < MainObj.Length; i++)
			{
				if (MainObj[i] != null)
				{
					MainObj[i].SetActive(!isShow);
				}
			}
		}
		if (MoreObj != null)
		{
			for (int j = 0; j < MoreObj.Length; j++)
			{
				if (MoreObj[j] != null)
				{
					MoreObj[j].SetActive(isShow);
				}
			}
		}
		UEUITools.PlayTween(base.gameObject, MainBtnTweenGroupID);
		UEUITools.PlayTween(base.gameObject, MoreBtnTweenGroupID);
	}

	private void SetContent(string name)
	{
		if (FriendName == null)
		{
			return;
		}
		for (int i = 0; i < FriendName.Length; i++)
		{
			if (FriendName[i] != null)
			{
				FriendName[i].text = name;
			}
		}
	}

	private void AddBlackBtnOnClick()
	{
		if (mRoleID > 0)
		{
			UEC2SDlv.AddToBlackList(mRoleID);
			UEGlobal.GetUIMan().CloseDialog<DlgChatNormal>();
			UEGlobal.GetUIMan().OpenDialog<DlgChatFriend>();
		}
	}

	private void DeleteFriendBtnBtnOnClick()
	{
		if (mRoleID > 0)
		{
			if (mOperType == OperType.TempFriend)
			{
				UEC2SDlv.DeleteTempFriend(mRoleID);
			}
			else
			{
				UEC2SDlv.DeleteFriend(mRoleID);
			}
			UEGlobal.GetUIMan().CloseDialog<DlgChatNormal>();
			UEGlobal.GetUIMan().OpenDialog<DlgChatFriend>();
		}
	}

	private void AddFriendBtnOnClick()
	{
		if (mRoleID > 0)
		{
			UEC2SDlv.AddFriend(mRoleID);
		}
	}

	private void ViewFriendBtnOnClick()
	{
		if (mRoleID > 0)
		{
			UEObserveMan.Get().Name = mPlayerName;
			UEObserveMan.Get().ObservePlayerId = mRoleID;
			UEC2SCmd.CmdPlayerEquipDetail(mRoleID);
		}
	}

	private void InviteTeamBtnOnClick()
	{
		if (mRoleID > 0)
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
				UEC2SDlv.TeamInvite(mRoleID);
			}
		}
	}

	private void BackBtnOnClick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgChatNormal>();
		UEGlobal.GetUIMan().OpenDialog<DlgChatFriend>();
	}

	private void InviteLeagueBtnOnClick()
	{
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueInvite(mRoleID);
		}
	}

	private void SendMailBtnOnClick()
	{
		DlgMailEdit dlgMailEdit = UEGlobal.GetUIMan().OpenDialog<DlgMailEdit>();
		if (dlgMailEdit != null)
		{
			dlgMailEdit.SetReceiver(mRoleID, mPlayerName);
		}
	}

	public void Init(OperType type, long playerID, string playerName)
	{
		SetOperType(type);
		mRoleID = playerID;
		mPlayerName = playerName;
		SetContent(playerName);
		if (mRoleID != playerID && type == OperType.Normal)
		{
			if (type >= OperType.Friend && (int)type < OperTypeRoots.Length && OperTypeRoots[(int)type] != null)
			{
				UEUITools.PlayTween(OperTypeRoots[(int)type].gameObject, 1);
			}
		}
	}
}
