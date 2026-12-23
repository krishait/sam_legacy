using System.Collections.Generic;

public class DlgChatFriend : DlgPanel
{
	public UIInput NameInput;

	public DlgButton AddFriendBtn;

	public DlgScrollView ChatFriendView;

	public UILabel FriendNumLabel;

	private List<DlgChatFriendCell.ChatCellDataBase> mFriendCellDataList = new List<DlgChatFriendCell.ChatCellDataBase>();

	private DlgChatFriendCell.ChatCellTempFriendData mTempFriendNodeCellData = new DlgChatFriendCell.ChatCellTempFriendData();

	private DlgChatFriendCell.ChatCellBlackData mBlackNodeCellData = new DlgChatFriendCell.ChatCellBlackData();

	private DlgChatFriendCell.ChatCellFoeData mFoeNodeCellData = new DlgChatFriendCell.ChatCellFoeData();

	private List<DlgChatFriendCell.ChatCellFriendData> mImportantFriendCellDatas = new List<DlgChatFriendCell.ChatCellFriendData>();

	private DlgChatFriendCell.ChatOfflineFriendCellData mOfflineFriendNodeCellData = new DlgChatFriendCell.ChatOfflineFriendCellData();

	private DlgChatFriendCell.ChatKakaoFriendCellData mKakaoFriendNodeCellData = new DlgChatFriendCell.ChatKakaoFriendCellData();

	private DlgChatFriendCell.ChatKakaoFriendInviteCellData mKakaoFriendInviteNodeCellData = new DlgChatFriendCell.ChatKakaoFriendInviteCellData();

	public override void OnInit()
	{
		base.OnInit();
		if (AddFriendBtn != null)
		{
			AddFriendBtn.SetOnClickCallback(AddFriendBtnOnClick);
		}
		if (ChatFriendView != null)
		{
			ChatFriendView.Init(0, OnCreateFriendCell, OnSelectFriendCell);
			ChatFriendView.UpdateView();
		}
		UEC2SDlv.GetMailAndFriendData();
	}

	public void UpdateView()
	{
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (friendMan != null && chatMan != null)
		{
			mImportantFriendCellDatas.Clear();
			List<UEFriendMan.FRIEND> kakaoFriends = null;
			List<UEFriendMan.FRIEND> importantFriends;
			List<UEFriendMan.FRIEND> offlineFriends;
			friendMan.GetFriendSortList(out importantFriends, out offlineFriends, out kakaoFriends);
			List<UEFriendMan.FRIEND> kakaoInvitedFriends = friendMan.GetKakaoInvitedFriends();
			for (int i = 0; i < importantFriends.Count; i++)
			{
				DlgChatFriendCell.ChatCellFriendData chatCellFriendData = new DlgChatFriendCell.ChatCellFriendData();
				chatCellFriendData.friend = importantFriends[i];
				mImportantFriendCellDatas.Add(chatCellFriendData);
			}
			if (offlineFriends != null)
			{
				mOfflineFriendNodeCellData.friendCount = offlineFriends.Count;
			}
			if (kakaoFriends != null)
			{
				mKakaoFriendNodeCellData.friendCount = kakaoFriends.Count;
			}
			if (kakaoInvitedFriends != null)
			{
				mKakaoFriendInviteNodeCellData.friendCount = kakaoInvitedFriends.Count;
			}
			if (UEGlobal.GetFriendMan() != null && FriendNumLabel != null)
			{
				FriendNumLabel.text = UIUtility.GetProgressText(UEGlobal.GetFriendMan().GetFriendCount(), UEGlobal.GetFriendMan().GetFriendsMaxNum());
			}
			mTempFriendNodeCellData.tempFriendCount = friendMan.TempFriendCount;
			mTempFriendNodeCellData.newMsgCount = chatMan.GetTempNewMsgNum();
			mBlackNodeCellData.blackCount = friendMan.BlackCount;
			mFoeNodeCellData.FoeCount = friendMan.GetEnemiesCount();
			SortCell();
			ChatFriendView.Init(mFriendCellDataList.Count, OnCreateFriendCell, OnSelectFriendCell);
			ChatFriendView.UpdateView();
		}
	}

	private void SortCell()
	{
		mFriendCellDataList.Clear();
		for (int i = 0; i < mImportantFriendCellDatas.Count; i++)
		{
			mFriendCellDataList.Add(mImportantFriendCellDatas[i]);
		}
		if (mOfflineFriendNodeCellData != null && mOfflineFriendNodeCellData.friendCount > 0)
		{
			mFriendCellDataList.Add(mOfflineFriendNodeCellData);
		}
		if (mKakaoFriendNodeCellData != null && (mKakaoFriendNodeCellData.friendCount > 0 || UEDistrictConf.CanBindThirdPartyAccount()))
		{
			mFriendCellDataList.Add(mKakaoFriendNodeCellData);
		}
		if (mKakaoFriendInviteNodeCellData != null && mKakaoFriendInviteNodeCellData.friendCount > 0)
		{
			mFriendCellDataList.Add(mKakaoFriendInviteNodeCellData);
		}
		if (mTempFriendNodeCellData.tempFriendCount > 0)
		{
			if (mTempFriendNodeCellData.newMsgCount > 0)
			{
				mFriendCellDataList.Insert(0, mTempFriendNodeCellData);
			}
			else
			{
				mFriendCellDataList.Add(mTempFriendNodeCellData);
			}
		}
		if (mBlackNodeCellData.blackCount > 0)
		{
			mFriendCellDataList.Add(mBlackNodeCellData);
		}
		if (mFoeNodeCellData.FoeCount > 0)
		{
			mFriendCellDataList.Add(mFoeNodeCellData);
		}
	}

	private void OnCreateFriendCell(DlgGridCell cell, int index)
	{
		DlgChatFriendCell dlgChatFriendCell = cell as DlgChatFriendCell;
		if (!(dlgChatFriendCell != null))
		{
			return;
		}
		dlgChatFriendCell.Init(mFriendCellDataList[index]);
		UEFriendMan.FRIEND fRIEND = dlgChatFriendCell.RoleBase as UEFriendMan.FRIEND;
		if (fRIEND != null)
		{
			if (fRIEND.IsKakaoFriend())
			{
				dlgChatFriendCell.ShowKakaoInfo(true);
				dlgChatFriendCell.SetKakaoInfo(fRIEND.GetKakaoIconURL(), fRIEND.GetKakaoName());
			}
			else
			{
				dlgChatFriendCell.ShowKakaoInfo(false);
			}
		}
	}

	private void OnSelectFriendCell(DlgGridCell cell, int index)
	{
		DlgChatFriendCell dlgChatFriendCell = cell as DlgChatFriendCell;
		if (dlgChatFriendCell.FriendDataType == DlgChatFriendCell.CellType.NormalFriend)
		{
			Close();
			UEFriendMan.FRIEND fRIEND = dlgChatFriendCell.RoleBase as UEFriendMan.FRIEND;
			if (fRIEND == null)
			{
				return;
			}
			DlgChatNormal dlgChatNormal = UEGlobal.GetUIMan().OpenDialog<DlgChatNormal>();
			if (dlgChatNormal != null)
			{
				dlgChatNormal.Init(dlgChatFriendCell.RoleBase);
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
					chatMan.RequestFriendMsg(dlgChatFriendCell.RoleBase.id);
				}
			}
			else if (UEGlobal.GetChatMan() != null)
			{
				UEGlobal.GetChatMan().RebuildFriendChatContent(dlgChatFriendCell.RoleBase.id);
			}
		}
		else if (dlgChatFriendCell.FriendDataType == DlgChatFriendCell.CellType.TempFriend)
		{
			Close();
			UEGlobal.GetUIMan().OpenDialog<DlgChatTempFriend>();
			UEC2SDlv.GetTempFriendList();
		}
		else if (dlgChatFriendCell.FriendDataType == DlgChatFriendCell.CellType.OfflineFriend)
		{
			Close();
			UEGlobal.GetUIMan().OpenDialog<DlgChatOfflineFriend>();
		}
		else if (dlgChatFriendCell.FriendDataType == DlgChatFriendCell.CellType.KakaoFriend)
		{
			if (UEDistrictConf.CanBindThirdPartyAccount())
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (UEGlobal.IsServerCentral())
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_BIND_LINE_CROSS_SERVER"));
					return;
				}
				if (UEPlayerUtil.IsHostInChaosMazeMap())
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
					return;
				}
				if (hostPlayer != null && hostPlayer.Fighting)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_BIND_LINE_IN_FIGHTING"));
					return;
				}
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("BIND_LINE_POPUP_MESSAGE"), string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
				{
					if (witchbth == DlgMsgBox.MB_BUTTON.OK)
					{
						UEGlobal.GetConfig().SaveGameConfigs(true);
						UEC2SCmd.CmdLogout(0);
					}
				});
			}
			else
			{
				Close();
				UEGlobal.GetUIMan().OpenDialog<DlgChatKakaoFriend>();
			}
		}
		else if (dlgChatFriendCell.FriendDataType == DlgChatFriendCell.CellType.KakaoFriendInvite)
		{
			Close();
			UEGlobal.GetUIMan().OpenDialog<DlgChatKakaoFriendInvite>();
		}
		else if (dlgChatFriendCell.FriendDataType == DlgChatFriendCell.CellType.Black)
		{
			Close();
			UEGlobal.GetUIMan().OpenDialog<DlgChatBlack>();
			UEC2SDlv.GetBlackList();
		}
		else if (dlgChatFriendCell.FriendDataType == DlgChatFriendCell.CellType.Foe)
		{
			Close();
			UEGlobal.GetUIMan().OpenDialog<DlgChatFoe>();
			UEHostPlayer hostPlayer2 = UEGlobal.GetHostPlayer();
			if (hostPlayer2 != null)
			{
				UEC2SDlv.GetEnemyInfo(hostPlayer2.CID);
			}
		}
	}

	private void AddFriendBtnOnClick()
	{
		if (NameInput != null && !string.IsNullOrEmpty(NameInput.value))
		{
			if (UEGlobal.IsServerCentral())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			}
			else if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			}
			else if (NameInput.value == UEGlobal.GetHostPlayerName())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_FRIEND_SEARCH_SELF"));
			}
			else if (UEGlobal.GetFriendMan() != null && UEGlobal.GetFriendMan().GetFriendByName(NameInput.value) != null)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("FIREND_ADD_ALREADY"));
			}
			else
			{
				UEC2SDlv.AddFriend(NameInput.value);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mFriendCellDataList = null;
		mTempFriendNodeCellData = null;
		mBlackNodeCellData = null;
		mFoeNodeCellData = null;
		mImportantFriendCellDatas = null;
		mOfflineFriendNodeCellData = null;
		mKakaoFriendNodeCellData = null;
	}
}
