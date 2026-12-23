using GNET;

public class UEPrtclFriend
{
	private static int On_Protocol_GetMailAndFriend_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetMailAndFriend_Re getMailAndFriend_Re = (GetMailAndFriend_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getMailAndFriend_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.OnReceiveFriendsData(getMailAndFriend_Re);
		}
		return 0;
	}

	private static int On_Protocol_GetAccountInviteInfo_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetAccountInviteInfo_Re netData = (GetAccountInviteInfo_Re)protocol;
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.OnGetAccountInvitedInfo(netData);
		}
		return 0;
	}

	private static int On_Protocol_InviteAccountFriend_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		InviteAccountFriend_Re inviteAccountFriend_Re = (InviteAccountFriend_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)inviteAccountFriend_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.OnReceiveInviteKakaoFriend(inviteAccountFriend_Re);
		}
		return 0;
	}

	private static int On_Protocol_GetClusterRoleList_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetClusterRoleList_Re getClusterRoleList_Re = (GetClusterRoleList_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getClusterRoleList_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.OnReceiveKaKaoRoleListData(getClusterRoleList_Re);
		}
		return 0;
	}

	private static int On_Protocol_AddFriend_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		AddFriend_Re addFriend_Re = (AddFriend_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)addFriend_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.AddFriend(addFriend_Re.friendinfo);
			DlgChatFriend dialog = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("FIREND_ADD_SUCCESS"), UEDataUtil.UnmarshalString(addFriend_Re.friendinfo.name)));
			DlgGeneralize dialog2 = UEGlobal.GetUIMan().GetDialog<DlgGeneralize>();
			if (dialog2 != null)
			{
				dialog2.UpdateUI();
			}
			DlgGeneralizeBind dialog3 = UEGlobal.GetUIMan().GetDialog<DlgGeneralizeBind>();
			if (dialog3 != null)
			{
				dialog3.UpdateUI();
			}
			if (UEGlobal.GetChatMan() != null && UEGlobal.GetChatMan().WaitToPrivateChatRoleID > 0 && UEGlobal.GetChatMan().WaitToPrivateChatRoleID == addFriend_Re.friendinfo.roleid)
			{
				UEGlobal.GetChatMan().WaitToPrivateChatRoleID = -1L;
				DlgChatMain.ChatWithFriend(addFriend_Re.friendinfo.roleid);
			}
		}
		DlgChatBlack dialog4 = UEGlobal.GetUIMan().GetDialog<DlgChatBlack>();
		if (dialog4 != null)
		{
			UEC2SDlv.GetBlackList();
		}
		return 0;
	}

	private static int On_Protocol_DelFriend_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		DelFriend_Re delFriend_Re = (DelFriend_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)delFriend_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.RemoveFriend(delFriend_Re.dst_roleid);
			DlgChatFriend dialog = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("FIREND_DEL_SUCCESS")));
		}
		return 0;
	}

	private static int On_Protocol_Friend_Status(Protocol protocol)
	{
		FriendStatus friendStatus = (FriendStatus)protocol;
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		if (UEGlobal.IsInBlackList(friendStatus.roleid))
		{
			return 0;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			string arg = UEDataUtil.UnmarshalString(friendStatus.name);
			switch ((UENetDef.FRIEND_STATUS)friendStatus.status)
			{
			case UENetDef.FRIEND_STATUS.FRIEND_ST_ISADDREQUESTOR:
			{
				string msg = string.Format(UEGlobal.GetString("FIREND_IS_ADD_REQUESTOR"), arg);
				UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
				inviteInfo.Desc = msg;
				inviteInfo.Roleid = friendStatus.roleid;
				inviteInfo.Name = friendStatus.name.getString("UNICODE");
				inviteInfo.Profession = friendStatus.prof;
				inviteInfo.Level = friendStatus.level;
				inviteInfo.InvType = UEMessageCenterMan.InviteType.FriendInvite;
				inviteInfo.time = UETimeUtil.GetTime();
				UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
				if (messageCenter != null && !messageCenter.HaveRepeatInvite(msg, inviteInfo.Roleid))
				{
					messageCenter.AddMessage(msg, UEMessageCenterMan.MessageType.Invite, AddRequestorCallback, inviteInfo);
				}
				UEGrowthyMan.SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN.ACCEPT_INVITE, string.Empty);
				break;
			}
			case UENetDef.FRIEND_STATUS.FRIEND_ST_ADDEDBYRESPONDER:
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("FIREND_ADD_RESPONSE_SUCCESS"), arg));
				break;
			case UENetDef.FRIEND_STATUS.FRIEND_ST_ADDEDTOBLACK:
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("FIREND_ADDED_TO_BLACK"), arg));
				break;
			case UENetDef.FRIEND_STATUS.FRIEND_ST_ONLINENOTICE:
			{
				string msg = string.Format(UEGlobal.GetString("FIREND_ONLINE_NOTICE"), arg);
				UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.SYSTEM, -1L, null, 0, 0, null, -1L);
				break;
			}
			}
		}
		return 0;
	}

	private static void AddRequestorCallback(bool b, object obj)
	{
		if (b)
		{
			UEMessageCenterMan.InviteInfo inviteInfo = obj as UEMessageCenterMan.InviteInfo;
			if (inviteInfo != null)
			{
				long roleid = inviteInfo.Roleid;
				UEC2SDlv.AddFriendResponse(roleid);
			}
		}
	}

	private static int On_Protocol_GetBlackList_Re(Protocol protocol)
	{
		GetBlackList_Re p = (GetBlackList_Re)protocol;
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.ResetBlackList(p);
		}
		return 0;
	}

	private static int On_Protocol_AddToBlackList_Re(Protocol protocol)
	{
		AddToBlackList_Re addToBlackList_Re = (AddToBlackList_Re)protocol;
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.AddToBlackList(addToBlackList_Re.blackinfo);
			UEFriendMan.FRIEND friendByID = friendMan.GetFriendByID(addToBlackList_Re.blackinfo.roleid);
			if (friendByID != null)
			{
				friendMan.RemoveFriend(addToBlackList_Re.blackinfo.roleid);
			}
			DlgChatFriend dialog = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
		}
		return 0;
	}

	private static int On_Protocol_DelFromBlackList_Re(Protocol protocol)
	{
		DelFromBlackList_Re delFromBlackList_Re = (DelFromBlackList_Re)protocol;
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		DlgChatBlack dialog = UEGlobal.GetUIMan().GetDialog<DlgChatBlack>();
		if (dialog != null)
		{
			UEC2SDlv.GetBlackList();
		}
		return 0;
	}

	private static int On_Protocol_GetTempFriends_Re(Protocol protocol)
	{
		GetTempFriends_Re p = (GetTempFriends_Re)protocol;
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			friendMan.ResetTempFriendList(p);
		}
		return 0;
	}

	public static void RegisterPrtclFriend(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(434, new HandlerStub(On_Protocol_GetMailAndFriend_Re, 2));
			handler.RegisterHandler(1707, new HandlerStub(On_Protocol_GetAccountInviteInfo_Re, 2));
			handler.RegisterHandler(1705, new HandlerStub(On_Protocol_InviteAccountFriend_Re, 2));
			handler.RegisterHandler(834, new HandlerStub(On_Protocol_GetClusterRoleList_Re, 2));
			handler.RegisterHandler(802, new HandlerStub(On_Protocol_AddFriend_Re, 2));
			handler.RegisterHandler(813, new HandlerStub(On_Protocol_Friend_Status, 2));
			handler.RegisterHandler(806, new HandlerStub(On_Protocol_DelFriend_Re, 2));
			handler.RegisterHandler(829, new HandlerStub(On_Protocol_GetBlackList_Re, 2));
			handler.RegisterHandler(815, new HandlerStub(On_Protocol_AddToBlackList_Re, 2));
			handler.RegisterHandler(818, new HandlerStub(On_Protocol_DelFromBlackList_Re, 2));
			handler.RegisterHandler(809, new HandlerStub(On_Protocol_GetTempFriends_Re, 2));
		}
	}
}
