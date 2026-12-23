using System.Collections.Generic;
using GNET;
using GNET.Common;
using GNET.IO;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class UEC2SDlv
{
	private static void _SendDlvProtocol(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.SendNetData(protocol);
		}
	}

	public static void SelectRole(long cid, int idLine, byte flag = 0)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.CharacterID = cid;
			UEGame game = UEGlobal.GetGame();
			if (game != null)
			{
				game.reconnectInfo.roleId = cid;
			}
			SelectRole selectRole = new SelectRole();
			selectRole.roleid = cid;
			selectRole.line_id = idLine;
			selectRole.flag = flag;
			_SendDlvProtocol(selectRole);
		}
	}

	public static void ReLogin(bool selRole)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return;
		}
		if (!selRole)
		{
			session.Close();
			if (UELogin.Get() != null)
			{
				UELogin.Get().ClearRoleInfo();
			}
		}
		else
		{
			session.NetManager.ChangeState(session.NetManager.session, StateDef.State_SelectRoleClient);
			RoleList roleList = new RoleList();
			roleList.accountid = new Octets(session.AccountID);
			roleList.uclient_sid = 0u;
			roleList.handle = -1;
			session.SendNetData(roleList);
		}
	}

	public static void ReLogin(long roleId, int lineId)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			ReLogin reLogin = new ReLogin();
			reLogin.roleid = roleId;
			reLogin.line_id = lineId;
			session.SendNetData(reLogin);
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.SetTransporting(true);
			}
		}
	}

	public static void CreateRole(CreateRoleInfo info)
	{
		CreateRole createRole = new CreateRole();
		createRole.roleinfo = info;
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			createRole.accountid = new Octets(session.AccountID);
		}
		_SendDlvProtocol(createRole);
	}

	public static void DeleteRole(long roleid)
	{
		DeleteRole deleteRole = new DeleteRole();
		deleteRole.roleid = roleid;
		deleteRole.uclient_sid = 0u;
		_SendDlvProtocol(deleteRole);
	}

	public static void UndoDeleteRole(long roleid)
	{
		UndoDeleteRole undoDeleteRole = new UndoDeleteRole();
		undoDeleteRole.roleid = roleid;
		undoDeleteRole.uclient_sid = 0u;
		_SendDlvProtocol(undoDeleteRole);
	}

	public static void StartGame()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.NetManager.ChangeState(session.NetManager.session, StateDef.State_DataExchgClient);
			EnterWorld enterWorld = new EnterWorld();
			enterWorld.roleid = session.CharacterID;
			_SendDlvProtocol(enterWorld);
			session.DoOvertimeCheck(true, 1, 40000u);
		}
	}

	public static void LoadGameConfig()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetGameConfig getGameConfig = new GetGameConfig();
			getGameConfig.roleid = session.CharacterID;
			session.SendNetData(getGameConfig);
		}
	}

	public static void SetGameConfig(OctetsStreamLE os)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			SetGameConfig setGameConfig = new SetGameConfig();
			setGameConfig.roleid = session.CharacterID;
			setGameConfig.game_config = os;
			session.SendNetData(setGameConfig);
		}
	}

	public static void GetPlayerBaseInfo(LongVector aIDs)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null && aIDs != null && aIDs.Count != 0)
		{
			GetPlayerBaseInfo getPlayerBaseInfo = new GetPlayerBaseInfo();
			getPlayerBaseInfo.roleid = session.CharacterID;
			getPlayerBaseInfo.playerlist = aIDs;
			session.SendNetData(getPlayerBaseInfo);
		}
	}

	public static void GetPlayerBriefInfo(LongVector aIDs)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null && aIDs != null && aIDs.Count != 0)
		{
			GetPlayerBriefInfo getPlayerBriefInfo = new GetPlayerBriefInfo();
			getPlayerBriefInfo.roleid = session.CharacterID;
			getPlayerBriefInfo.playerlist = aIDs;
			session.SendNetData(getPlayerBriefInfo);
		}
	}

	public static void TeamApply(long playerID)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_APPLY_ERRO"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAOSMAZE_TEAM_FORBID"));
			return;
		}
		TeamApply teamApply = new TeamApply();
		teamApply.applyer_id = UEGlobal.GetHostPlayerID();
		teamApply.dest_role_id = playerID;
		_SendDlvProtocol(teamApply);
	}

	public static void TeamInvite(long playerID)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.Team != null && hostPlayer.Team.memberList.Count >= 5)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MAX_MEMBER"));
				return;
			}
			if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAOSMAZE_TEAM_FORBID"));
				return;
			}
			TeamInvite teamInvite = new TeamInvite();
			teamInvite.invitee_id = playerID;
			teamInvite.inviter_id = UEGlobal.GetHostPlayerID();
			_SendDlvProtocol(teamInvite);
			string playerName = UEGlobal.GetPlayerName(playerID, false);
			string hostPlayerName = UEGlobal.GetHostPlayerName();
			string text = string.Format(UEGlobal.GetString("TEAM_INVITE1"), hostPlayerName, playerName);
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_INVITE_SEND"));
		}
	}

	public static void TeamInviteRqst(int iRet, int hRpc)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			TeamInviteRqst teamInviteRqst = session.GetRPC(hRpc) as TeamInviteRqst;
			if (teamInviteRqst != null)
			{
				TeamInviteRqstRes teamInviteRqstRes = teamInviteRqst.GetResult() as TeamInviteRqstRes;
				teamInviteRqstRes.retcode = iRet;
				_SendDlvProtocol(teamInviteRqst);
				session.DeleteRPC(hRpc);
			}
		}
	}

	public static void TeamApplyRqst(int iRet, int hRpc)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			TeamApplyRqst teamApplyRqst = session.GetRPC(hRpc) as TeamApplyRqst;
			if (teamApplyRqst != null)
			{
				TeamApplyRqstRes teamApplyRqstRes = teamApplyRqst.GetResult() as TeamApplyRqstRes;
				teamApplyRqstRes.retcode = iRet;
				_SendDlvProtocol(teamApplyRqst);
			}
		}
	}

	public static void TeamInviteNotify(int iRet, int hRpc)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			TeamInviteNotify teamInviteNotify = session.GetRPC(hRpc) as TeamInviteNotify;
			if (teamInviteNotify != null)
			{
				TeamInviteNotifyRes teamInviteNotifyRes = teamInviteNotify.GetResult() as TeamInviteNotifyRes;
				teamInviteNotifyRes.retcode = iRet;
				_SendDlvProtocol(teamInviteNotify);
				session.DeleteRPC(hRpc);
			}
		}
	}

	public static void TeamLeave()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer.Team != null)
		{
			TeamLeave teamLeave = new TeamLeave();
			teamLeave.roleid = hostPlayer.CID;
			teamLeave.team_id = hostPlayer.Team.GetTeamId();
			teamLeave.reason = 0;
			teamLeave.dest_role_id = hostPlayer.CID;
			teamLeave.uclient_sid = 0u;
			_SendDlvProtocol(teamLeave);
		}
	}

	public static void TeamKickOut(long playerId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() == hostPlayer.CID)
		{
			TeamLeave teamLeave = new TeamLeave();
			teamLeave.roleid = hostPlayer.CID;
			teamLeave.dest_role_id = playerId;
			teamLeave.team_id = hostPlayer.Team.GetTeamId();
			teamLeave.reason = 1;
			teamLeave.uclient_sid = 0u;
			_SendDlvProtocol(teamLeave);
		}
	}

	public static void TeamDismiss()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() == hostPlayer.CID)
		{
			TeamLeave teamLeave = new TeamLeave();
			teamLeave.roleid = hostPlayer.CID;
			teamLeave.dest_role_id = hostPlayer.CID;
			teamLeave.team_id = hostPlayer.Team.GetTeamId();
			teamLeave.reason = 2;
			teamLeave.uclient_sid = 0u;
			_SendDlvProtocol(teamLeave);
		}
	}

	public static void TeamAbdicate(long playerId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() == hostPlayer.CID)
		{
			TeamAbdicate teamAbdicate = new TeamAbdicate();
			teamAbdicate.roleid = hostPlayer.CID;
			teamAbdicate.candidate_id = playerId;
			teamAbdicate.team_id = hostPlayer.Team.GetTeamId();
			teamAbdicate.uclient_sid = 0u;
			_SendDlvProtocol(teamAbdicate);
		}
	}

	public static void TeamPlatformRegister(uint dungeonId, UETeamPlatformBaseMan.PlatformType playformType, int randomRegiste = 0)
	{
		PlatformRegister platformRegister = new PlatformRegister();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		platformRegister.roleid = hostPlayer.CID;
		if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() == hostPlayer.CID)
		{
			platformRegister.team_id = hostPlayer.Team.GetTeamId();
		}
		else
		{
			platformRegister.team_id = 0L;
		}
		platformRegister.platform_type = (int)playformType;
		platformRegister.tid = (int)dungeonId;
		platformRegister.random_register = (sbyte)randomRegiste;
		_SendDlvProtocol(platformRegister);
	}

	public static void TeamPlatformCancel(uint dungeonId, UETeamPlatformBaseMan.PlatformType playformType)
	{
		PlatformCancel platformCancel = new PlatformCancel();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		platformCancel.roleid = hostPlayer.CID;
		platformCancel.tid = (int)dungeonId;
		platformCancel.platform_type = (int)playformType;
		_SendDlvProtocol(platformCancel);
	}

	public static void TeamPlatformEnter(bool isAgree, uint dungeonId, long teamId, UETeamPlatformBaseMan.PlatformType platType, int poolId)
	{
		PlatformTeamInvite_Re platformTeamInvite_Re = new PlatformTeamInvite_Re();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		platformTeamInvite_Re.roleid = hostPlayer.CID;
		platformTeamInvite_Re.tid = (int)dungeonId;
		platformTeamInvite_Re.wait_team_id = teamId;
		platformTeamInvite_Re.pool_id = poolId;
		if (isAgree)
		{
			platformTeamInvite_Re.retcode = 0;
		}
		else
		{
			platformTeamInvite_Re.retcode = 1;
		}
		platformTeamInvite_Re.platform_type = (int)platType;
		_SendDlvProtocol(platformTeamInvite_Re);
	}

	public static void TeamPlatformRegisterInfo()
	{
		PlatformRegisterInfo protocol = new PlatformRegisterInfo();
		_SendDlvProtocol(protocol);
	}

	public static void SendChatData(byte channel, string msg, int pack, int slot)
	{
		UESession session = UEGlobal.GetSession();
		if (string.IsNullOrEmpty(msg))
		{
			return;
		}
		PublicChat publicChat = new PublicChat();
		publicChat.channel = channel;
		publicChat.roleid = session.CharacterID;
		publicChat.emotion = UEGlobal.GetHostPlayer().GetCurEmotionSet();
		if (pack >= 0)
		{
			ChatEquipItemC2S chatEquipItemC2S = new ChatEquipItemC2S();
			chatEquipItemC2S.cmd_id = 3;
			chatEquipItemC2S.theEquip.where = (byte)pack;
			chatEquipItemC2S.theEquip.index = (short)slot;
			int skin_id = -1;
			if (UEGlobal.GetUserChatSkin() != null)
			{
				skin_id = UEGlobal.GetUserChatSkin().CurSelectedSkinID();
			}
			chatEquipItemC2S.theChatSkinID.skin_id = skin_id;
			OctetsStreamLE octetsStreamLE = new OctetsStreamLE();
			chatEquipItemC2S.Marshal(octetsStreamLE);
			publicChat.data = octetsStreamLE;
		}
		else
		{
			ChatEquipItemC2S chatEquipItemC2S2 = new ChatEquipItemC2S();
			chatEquipItemC2S2.cmd_id = 2;
			int skin_id2 = -1;
			if (UEGlobal.GetUserChatSkin() != null)
			{
				skin_id2 = UEGlobal.GetUserChatSkin().CurSelectedSkinID();
			}
			chatEquipItemC2S2.theChatSkinID.skin_id = skin_id2;
			OctetsStreamLE octetsStreamLE2 = new OctetsStreamLE();
			chatEquipItemC2S2.Marshal(octetsStreamLE2);
			publicChat.data = octetsStreamLE2;
		}
		publicChat.msg = UEDataUtil.MarshalString(msg, false);
		session.SendNetData(publicChat);
	}

	public static void SendPrivateChatData(long dst_roleid, string msg, int pack, int slot)
	{
		UESession session = UEGlobal.GetSession();
		if (string.IsNullOrEmpty(msg))
		{
			return;
		}
		PrivateChat privateChat = new PrivateChat();
		privateChat.src_roleid = session.CharacterID;
		privateChat.dst_roleid = dst_roleid;
		privateChat.emotion = UEGlobal.GetHostPlayer().GetCurEmotionSet();
		if (pack >= 0)
		{
			ChatEquipItemC2S chatEquipItemC2S = new ChatEquipItemC2S();
			chatEquipItemC2S.cmd_id = 3;
			chatEquipItemC2S.theEquip.where = (byte)pack;
			chatEquipItemC2S.theEquip.index = (short)slot;
			int skin_id = -1;
			if (UEGlobal.GetUserChatSkin() != null)
			{
				skin_id = UEGlobal.GetUserChatSkin().CurSelectedSkinID();
			}
			chatEquipItemC2S.theChatSkinID.skin_id = skin_id;
			OctetsStreamLE octetsStreamLE = new OctetsStreamLE();
			chatEquipItemC2S.Marshal(octetsStreamLE);
			privateChat.data = octetsStreamLE;
		}
		else
		{
			ChatEquipItemC2S chatEquipItemC2S2 = new ChatEquipItemC2S();
			chatEquipItemC2S2.cmd_id = 2;
			int skin_id2 = -1;
			if (UEGlobal.GetUserChatSkin() != null)
			{
				skin_id2 = UEGlobal.GetUserChatSkin().CurSelectedSkinID();
			}
			chatEquipItemC2S2.theChatSkinID.skin_id = skin_id2;
			OctetsStreamLE octetsStreamLE2 = new OctetsStreamLE();
			chatEquipItemC2S2.Marshal(octetsStreamLE2);
			privateChat.data = octetsStreamLE2;
		}
		privateChat.msg = UEDataUtil.MarshalString(msg, false);
		session.SendNetData(privateChat);
	}

	public static void GetMailAndFriendData()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null && UEGlobal.GetFriendMan() != null)
		{
			GetMailAndFriend getMailAndFriend = new GetMailAndFriend();
			getMailAndFriend.roleid = session.CharacterID;
			getMailAndFriend.uclient_sid = 0u;
			getMailAndFriend.friend_ver = UEGlobal.GetFriendMan().FriendDataVersion;
			session.SendNetData(getMailAndFriend);
		}
	}

	public static void GetKaKaoRoleInfoData(RpcDataVector<AccountClusterInfo> accounts)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null && UEGlobal.GetFriendMan() != null)
		{
			GetClusterRoleList getClusterRoleList = new GetClusterRoleList();
			getClusterRoleList.roleid = session.CharacterID;
			getClusterRoleList.uclient_sid = 0u;
			getClusterRoleList.accounts = accounts;
			session.SendNetData(getClusterRoleList);
		}
	}

	public static void GetAccountInviteInfo()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null && UEGlobal.GetFriendMan() != null)
		{
			GetAccountInviteInfo getAccountInviteInfo = new GetAccountInviteInfo();
			getAccountInviteInfo.roleid = session.CharacterID;
			getAccountInviteInfo.accountid = new Octets(session.AccountID);
			session.SendNetData(getAccountInviteInfo);
		}
	}

	public static void SendInviteKakaoFriend(string accountid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null && UEGlobal.GetFriendMan() != null)
		{
			InviteAccountFriend inviteAccountFriend = new InviteAccountFriend();
			inviteAccountFriend.roleid = session.CharacterID;
			inviteAccountFriend.src_aid = new Octets(session.AccountID);
			inviteAccountFriend.dest_aid = new Octets(accountid);
			inviteAccountFriend.uclient_sid = 0u;
			session.SendNetData(inviteAccountFriend);
		}
	}

	public static void GetLineShopOrderID(string userkey, string itemid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLineShopOrderID getLineShopOrderID = new GetLineShopOrderID();
			getLineShopOrderID.accountid = UEDataUtil.MarshalString(session.AccountID, false);
			getLineShopOrderID.roleid = session.CharacterID;
			getLineShopOrderID.game_id = int.Parse(SDKMan.GetInstance().GetGameID());
			getLineShopOrderID.channel_id = int.Parse(SDKMan.GetInstance().GetChannelID());
			getLineShopOrderID.cluster_id = session.NetManager.idZone;
			getLineShopOrderID.goods_id = UEDataUtil.MarshalString(itemid, false);
			session.SendNetData(getLineShopOrderID);
		}
	}

	public static void AddFriend(string roleName)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			AddFriend addFriend = new AddFriend();
			addFriend.src_roleid = session.CharacterID;
			addFriend.dst_roleid = -1L;
			addFriend.name = UEDataUtil.MarshalString(roleName, false);
			addFriend.uclient_sid = 0u;
			UEGrowthyMan.SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN.SEND_INVITE, string.Empty);
			session.SendNetData(addFriend);
		}
	}

	public static void AddFriend(long roleID)
	{
		if (roleID <= 0)
		{
			return;
		}
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("FIREND_ADD_IN_ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		if (UEGlobal.GetFriendMan() != null && UEGlobal.GetFriendMan().GetFriendByID(roleID) != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("FIREND_ADD_ALREADY"));
			return;
		}
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			AddFriend addFriend = new AddFriend();
			addFriend.src_roleid = session.CharacterID;
			addFriend.dst_roleid = roleID;
			addFriend.name = new Octets();
			addFriend.uclient_sid = 0u;
			UEGrowthyMan.SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN.SEND_INVITE, string.Empty);
			session.SendNetData(addFriend);
		}
	}

	public static void DeleteFriend(long dst_roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			DelFriend delFriend = new DelFriend();
			delFriend.src_roleid = session.CharacterID;
			delFriend.dst_roleid = dst_roleid;
			delFriend.uclient_sid = 0u;
			session.SendNetData(delFriend);
		}
	}

	public static void DeleteTempFriend(long dst_roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			DelTempFriend delTempFriend = new DelTempFriend();
			delTempFriend.src_roleid = session.CharacterID;
			delTempFriend.dst_roleid = dst_roleid;
			delTempFriend.uclient_sid = 0u;
			session.SendNetData(delTempFriend);
		}
	}

	public static void AddFriendResponse(long dst_roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			AddFriendResponse addFriendResponse = new AddFriendResponse();
			addFriendResponse.src_roleid = session.CharacterID;
			addFriendResponse.dst_roleid = dst_roleid;
			addFriendResponse.uclient_sid = 0u;
			session.SendNetData(addFriendResponse);
		}
	}

	public static void GetMessage(long dst_roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetMessage getMessage = new GetMessage();
			getMessage.roleid = session.CharacterID;
			getMessage.opposite_roleid = dst_roleid;
			getMessage.uclient_sid = 0u;
			session.SendNetData(getMessage);
		}
	}

	public static void GetEnemyInfo(long roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetEnemyList getEnemyList = new GetEnemyList();
			getEnemyList.roleid = roleid;
			session.SendNetData(getEnemyList);
		}
	}

	public static void GetLineList(long roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLineList getLineList = new GetLineList();
			getLineList.roleid = roleid;
			session.SendNetData(getLineList);
		}
	}

	public static void GetNewMessage(long dst_roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetNewMessage getNewMessage = new GetNewMessage();
			getNewMessage.roleid = session.CharacterID;
			getNewMessage.opposite_roleid = dst_roleid;
			getNewMessage.uclient_sid = 0u;
			session.SendNetData(getNewMessage);
		}
	}

	public static void GetBlackList()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetBlackList getBlackList = new GetBlackList();
			getBlackList.roleid = session.CharacterID;
			getBlackList.uclient_sid = 0u;
			session.SendNetData(getBlackList);
		}
	}

	public static void AddToBlackList(long dst_roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			AddToBlackList addToBlackList = new AddToBlackList();
			addToBlackList.src_roleid = session.CharacterID;
			addToBlackList.dst_roleid = dst_roleid;
			addToBlackList.uclient_sid = 0u;
			session.SendNetData(addToBlackList);
		}
	}

	public static void DelFromBlackList(long dst_roleid)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			DelFromBlackList delFromBlackList = new DelFromBlackList();
			delFromBlackList.src_roleid = session.CharacterID;
			delFromBlackList.dst_roleid = dst_roleid;
			delFromBlackList.uclient_sid = 0u;
			session.SendNetData(delFromBlackList);
		}
	}

	public static void GetTempFriendList()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetTempFriends getTempFriends = new GetTempFriends();
			getTempFriends.roleid = session.CharacterID;
			getTempFriends.uclient_sid = 0u;
			session.SendNetData(getTempFriends);
		}
	}

	public static void QueryNewNotify()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			QueryNewNotify queryNewNotify = new QueryNewNotify();
			queryNewNotify.roleid = session.CharacterID;
			queryNewNotify.uclient_sid = 0u;
			session.SendNetData(queryNewNotify);
		}
	}

	public static void GetLeague()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueGet leagueGet = new LeagueGet();
			leagueGet.roleid = session.CharacterID;
			leagueGet.uclient_sid = 0u;
			session.SendNetData(leagueGet);
		}
	}

	public static void LeagueLevelUp()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueUpgrade leagueUpgrade = new LeagueUpgrade();
			leagueUpgrade.roleid = session.CharacterID;
			leagueUpgrade.uclient_sid = 0u;
			session.SendNetData(leagueUpgrade);
		}
	}

	public static void GetLeaguesList(uint pageNum)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLeagueBasicInfoList getLeagueBasicInfoList = new GetLeagueBasicInfoList();
			getLeagueBasicInfoList.roleid = session.CharacterID;
			getLeagueBasicInfoList.page_num = pageNum;
			getLeagueBasicInfoList.uclient_sid = 0u;
			session.SendNetData(getLeagueBasicInfoList);
		}
	}

	public static void GetLeagueMemberList(uint pageNum)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLeagueMemberInfo getLeagueMemberInfo = new GetLeagueMemberInfo();
			getLeagueMemberInfo.roleid = session.CharacterID;
			getLeagueMemberInfo.page = pageNum;
			getLeagueMemberInfo.uclient_sid = 0u;
			session.SendNetData(getLeagueMemberInfo);
		}
	}

	public static void RequestLeagueAnnouce(string content)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			ModifyLeagueAnnounce modifyLeagueAnnounce = new ModifyLeagueAnnounce();
			modifyLeagueAnnounce.roleid = session.CharacterID;
			modifyLeagueAnnounce.league_announce = UEDataUtil.MarshalString(content, false);
			modifyLeagueAnnounce.uclient_sid = 0u;
			session.SendNetData(modifyLeagueAnnounce);
		}
	}

	public static void ApplyJoinLeague(long leagueID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			ApplyJoinLeague applyJoinLeague = new ApplyJoinLeague();
			applyJoinLeague.roleid = session.CharacterID;
			applyJoinLeague.league_id = leagueID;
			applyJoinLeague.uclient_sid = 0u;
			session.SendNetData(applyJoinLeague);
		}
	}

	public static void LeagueAuditApply(long apply_player_id, bool isAgree)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueAuditApply leagueAuditApply = new LeagueAuditApply();
			leagueAuditApply.roleid = session.CharacterID;
			leagueAuditApply.apply_player_id = apply_player_id;
			leagueAuditApply.bAgree = (byte)(isAgree ? 1u : 0u);
			leagueAuditApply.uclient_sid = 0u;
			session.SendNetData(leagueAuditApply);
		}
	}

	public static void GetLeagueApplyList(uint page)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLeagueApplyList getLeagueApplyList = new GetLeagueApplyList();
			getLeagueApplyList.page_num = page;
			getLeagueApplyList.roleid = session.CharacterID;
			getLeagueApplyList.uclient_sid = 0u;
			session.SendNetData(getLeagueApplyList);
		}
	}

	public static void LeagueInvite(long targetPlayerID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueInvite leagueInvite = new LeagueInvite();
			leagueInvite.roleid = session.CharacterID;
			leagueInvite.target_player_id = targetPlayerID;
			leagueInvite.uclient_sid = 0u;
			session.SendNetData(leagueInvite);
		}
	}

	public static void AgreeJoinLeague(long leagueID, long inviterID, bool isAgree)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			AgreeJoinLeague agreeJoinLeague = new AgreeJoinLeague();
			agreeJoinLeague.roleid = session.CharacterID;
			agreeJoinLeague.league_id = leagueID;
			agreeJoinLeague.inviter_id = inviterID;
			agreeJoinLeague.agree = (byte)(isAgree ? 1u : 0u);
			agreeJoinLeague.uclient_sid = 0u;
			session.SendNetData(agreeJoinLeague);
		}
	}

	public static void WithdrawLeague()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			WithdrawLeague withdrawLeague = new WithdrawLeague();
			withdrawLeague.roleid = session.CharacterID;
			withdrawLeague.uclient_sid = 0u;
			session.SendNetData(withdrawLeague);
		}
	}

	public static void ResignLeague()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueResign leagueResign = new LeagueResign();
			leagueResign.roleid = session.CharacterID;
			leagueResign.uclient_sid = 0u;
			session.SendNetData(leagueResign);
		}
	}

	public static void GetLeagueBriefInfo(long leagueID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLeagueBriefInfo getLeagueBriefInfo = new GetLeagueBriefInfo();
			getLeagueBriefInfo.roleid = session.CharacterID;
			getLeagueBriefInfo.league_id = leagueID;
			getLeagueBriefInfo.uclient_sid = 0u;
			session.SendNetData(getLeagueBriefInfo);
		}
	}

	public static void DismissLeague()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			DismissLeague dismissLeague = new DismissLeague();
			dismissLeague.roleid = session.CharacterID;
			dismissLeague.uclient_sid = 0u;
			session.SendNetData(dismissLeague);
		}
	}

	public static void RecoverLeague()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			UndoDismissLeague undoDismissLeague = new UndoDismissLeague();
			undoDismissLeague.roleid = session.CharacterID;
			undoDismissLeague.uclient_sid = 0u;
			session.SendNetData(undoDismissLeague);
		}
	}

	public static void LeagueCommission(long targetPlayerID, byte caste)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueCommission leagueCommission = new LeagueCommission();
			leagueCommission.roleid = session.CharacterID;
			leagueCommission.uclient_sid = 0u;
			leagueCommission.target_player_id = targetPlayerID;
			leagueCommission.caste = caste;
			session.SendNetData(leagueCommission);
		}
	}

	public static void LeagueResign()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueResign leagueResign = new LeagueResign();
			leagueResign.roleid = session.CharacterID;
			leagueResign.uclient_sid = 0u;
			session.SendNetData(leagueResign);
		}
	}

	public static void LeagueExpel(long targetPlayerID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueExpel leagueExpel = new LeagueExpel();
			leagueExpel.roleid = session.CharacterID;
			leagueExpel.uclient_sid = 0u;
			leagueExpel.target_player_id = targetPlayerID;
			session.SendNetData(leagueExpel);
		}
	}

	public static void LeagueDemise(long targetPlayerID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueDemise leagueDemise = new LeagueDemise();
			leagueDemise.roleid = session.CharacterID;
			leagueDemise.uclient_sid = 0u;
			leagueDemise.target_player_id = targetPlayerID;
			session.SendNetData(leagueDemise);
		}
	}

	public static void LeagueAutoJoinLevelSet(byte level, byte auto_join_switch)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			SetAutoJoinLeagueCfg setAutoJoinLeagueCfg = new SetAutoJoinLeagueCfg();
			setAutoJoinLeagueCfg.roleid = session.CharacterID;
			setAutoJoinLeagueCfg.uclient_sid = 0u;
			setAutoJoinLeagueCfg.level_min = level;
			setAutoJoinLeagueCfg.auto_join_switch = auto_join_switch;
			session.SendNetData(setAutoJoinLeagueCfg);
		}
	}

	public static void LeagueRefuseAllApply()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueRefuseAllApply leagueRefuseAllApply = new LeagueRefuseAllApply();
			leagueRefuseAllApply.roleid = session.CharacterID;
			leagueRefuseAllApply.uclient_sid = 0u;
			session.SendNetData(leagueRefuseAllApply);
		}
	}

	public static void LeaguePrivilege(RpcDataVector<LeagueRightsInfo> rights)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueModifyRights leagueModifyRights = new LeagueModifyRights();
			leagueModifyRights.roleid = session.CharacterID;
			leagueModifyRights.uclient_sid = 0u;
			leagueModifyRights.rights = rights;
			session.SendNetData(leagueModifyRights);
		}
	}

	public static void RequestCombatLog(long roldID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetPvpladderRecord getPvpladderRecord = new GetPvpladderRecord();
			getPvpladderRecord.roleid = roldID;
			session.SendNetData(getPvpladderRecord);
		}
	}

	public static void RequestRankList(long roldID, int rankTID, int pageIndex)
	{
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_GRAB_RANKLIST))
		{
			UESession session = UEGlobal.GetSession();
			if (session != null)
			{
				GetIntimeTop getIntimeTop = new GetIntimeTop();
				getIntimeTop.roleid = roldID;
				getIntimeTop.tid = rankTID;
				getIntimeTop.pageid = pageIndex;
				session.SendNetData(getIntimeTop);
			}
		}
	}

	public static void Key_Establish()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			UEGame game = UEGlobal.GetGame();
			if (game != null)
			{
				KeyReestablish keyReestablish = new KeyReestablish();
				keyReestablish.roleid = game.reconnectInfo.roleId;
				keyReestablish.flag = game.reconnectInfo.flag;
				keyReestablish.platform_type = game.reconnectInfo.platform_type;
				keyReestablish.src_cluster_id = session.NetManager.idZone;
				keyReestablish.accountid = new Octets(session.AccountID);
				keyReestablish.random = game.reconnectInfo.random;
				session.SendNetData(keyReestablish);
			}
		}
	}

	public static void GetArenaInfo()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetArenaInfo getArenaInfo = new GetArenaInfo();
			getArenaInfo.roleid = UEGlobal.GetHostPlayerID();
			session.SendNetData(getArenaInfo);
		}
	}

	public static void SendPingInfo()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			PingCounter pingCounter = new PingCounter();
			pingCounter.counter = Time.time;
			session.SendNetData(pingCounter);
		}
	}

	public static void AuctionOpenSelfShop()
	{
		AuctionOpenSelfShop auctionOpenSelfShop = new AuctionOpenSelfShop();
		auctionOpenSelfShop.roleid = UEGlobal.GetHostPlayerID();
		_SendDlvProtocol(auctionOpenSelfShop);
	}

	public static void AuctionGetListWithFilters(AuctionListWithFilters filters)
	{
		_SendDlvProtocol(filters);
	}

	public static void AuctionGetInfoById(long auctionid)
	{
		AuctionGet auctionGet = new AuctionGet();
		auctionGet.roleid = UEGlobal.GetHostPlayerID();
		auctionGet.auctionid = auctionid;
		_SendDlvProtocol(auctionGet);
	}

	public static void AucionClose(uint auctionId)
	{
		AuctionClose auctionClose = new AuctionClose();
		auctionClose.roleid = UEGlobal.GetHostPlayerID();
		auctionClose.auction_id = auctionId;
		auctionClose.reason = 0;
		_SendDlvProtocol(auctionClose);
	}

	public static void ClientLogReport(List<string> lstLog)
	{
		if (lstLog != null && lstLog.Count > 0)
		{
			ClientLogReport clientLogReport = new ClientLogReport();
			OctetsStream octetsStream = new OctetsStream();
			octetsStream.marshal(lstLog.Count);
			for (int i = 0; i < lstLog.Count; i++)
			{
				octetsStream.marshal(lstLog[i]);
			}
			clientLogReport.roleid = ((UEGlobal.GetSession() == null) ? 0 : UEGlobal.GetSession().CharacterID);
			clientLogReport.data = octetsStream;
			_SendDlvProtocol(clientLogReport);
		}
	}

	public static void GetChargeAwardInfo()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetChargeAwardInfo getChargeAwardInfo = new GetChargeAwardInfo();
			getChargeAwardInfo.roleid = UEGlobal.GetHostPlayerID();
			getChargeAwardInfo.accountid = new Octets(session.AccountID);
			getChargeAwardInfo.uclient_sid = 0u;
			_SendDlvProtocol(getChargeAwardInfo);
		}
	}

	public static void GetLeagueActivity(UELeagueActivityMan.LeagueActivityType activityType)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLeagueActivity getLeagueActivity = new GetLeagueActivity();
			getLeagueActivity.roleid = UEGlobal.GetHostPlayerID();
			getLeagueActivity.activity_type = (byte)activityType;
			getLeagueActivity.uclient_sid = 0u;
			_SendDlvProtocol(getLeagueActivity);
		}
	}

	public static void SetLeagueActivity(UELeagueActivityMan.LeagueActivityType activityType, int line, int mapID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			SetLeagueActivity setLeagueActivity = new SetLeagueActivity();
			setLeagueActivity.roleid = UEGlobal.GetHostPlayerID();
			setLeagueActivity.activity_type = (byte)activityType;
			setLeagueActivity.uclient_sid = 0u;
			setLeagueActivity.line_id = (uint)line;
			setLeagueActivity.map_id = (uint)mapID;
			_SendDlvProtocol(setLeagueActivity);
		}
	}

	public static void WorldChatReport(long destRoleID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			WorldChatReport worldChatReport = new WorldChatReport();
			worldChatReport.src_roleid = UEGlobal.GetHostPlayerID();
			worldChatReport.dst_roleid = destRoleID;
			worldChatReport.uclient_sid = 0u;
			_SendDlvProtocol(worldChatReport);
		}
	}

	public static void GetAllMapOwnerLeagueID()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetAllMapOwnerLeague getAllMapOwnerLeague = new GetAllMapOwnerLeague();
			getAllMapOwnerLeague.roleid = UEGlobal.GetSession().CharacterID;
			getAllMapOwnerLeague.uclient_sid = 0u;
			_SendDlvProtocol(getAllMapOwnerLeague);
		}
	}

	public static void GetLeagueActivityConfig(uint actType)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLeagueActivityCfg getLeagueActivityCfg = new GetLeagueActivityCfg();
			getLeagueActivityCfg.roleid = UEGlobal.GetSession().CharacterID;
			getLeagueActivityCfg.uclient_sid = 0u;
			getLeagueActivityCfg.act_type = actType;
			_SendDlvProtocol(getLeagueActivityCfg);
		}
	}

	public static void GetLeagueWarMapList()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetLeagueWarMapList getLeagueWarMapList = new GetLeagueWarMapList();
			getLeagueWarMapList.roleid = UEGlobal.GetSession().CharacterID;
			getLeagueWarMapList.uclient_sid = 0u;
			_SendDlvProtocol(getLeagueWarMapList);
		}
	}

	public static void GetSpreadInfo()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetSpreadInfo getSpreadInfo = new GetSpreadInfo();
			getSpreadInfo.roleid = UEGlobal.GetSession().CharacterID;
			_SendDlvProtocol(getSpreadInfo);
		}
	}

	public static void HelpSacrifice(long targetId, int token, bool only_query = false)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			HelpSacrifice helpSacrifice = new HelpSacrifice();
			helpSacrifice.roleid = UEGlobal.GetHostPlayerID();
			helpSacrifice.target_rid = targetId;
			helpSacrifice.token = token;
			helpSacrifice.only_query = (byte)(only_query ? 1u : 0u);
			_SendDlvProtocol(helpSacrifice);
		}
	}

	public static void EngagedRqst(int iRet, int hRpc)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetEngagedNotify getEngagedNotify = session.GetRPC(hRpc) as GetEngagedNotify;
			if (getEngagedNotify != null)
			{
				GetEngagedNotifyRes getEngagedNotifyRes = getEngagedNotify.GetResult() as GetEngagedNotifyRes;
				getEngagedNotifyRes.retcode = iRet;
				_SendDlvProtocol(getEngagedNotify);
			}
		}
	}

	public static void MarryRqset(int iRet, int hRpc)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetMarriedNotify getMarriedNotify = session.GetRPC(hRpc) as GetMarriedNotify;
			if (getMarriedNotify != null)
			{
				GetMarriedNotifyRes getMarriedNotifyRes = getMarriedNotify.GetResult() as GetMarriedNotifyRes;
				getMarriedNotifyRes.retcode = iRet;
				_SendDlvProtocol(getMarriedNotify);
			}
		}
	}

	public static void RemoveEngagedMent(int operate)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			RemoveEngagement removeEngagement = new RemoveEngagement();
			removeEngagement.roleid = UEGlobal.GetHostPlayerID();
			removeEngagement.flag = operate;
			_SendDlvProtocol(removeEngagement);
		}
	}

	public static void DivorceOper(int operate)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			Divorce divorce = new Divorce();
			divorce.roleid = UEGlobal.GetHostPlayerID();
			divorce.flag = operate;
			_SendDlvProtocol(divorce);
		}
	}

	public static void GetAllCampBoomInfo()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetAllCampInfo getAllCampInfo = new GetAllCampInfo();
			getAllCampInfo.roleid = UEGlobal.GetHostPlayerID();
			_SendDlvProtocol(getAllCampInfo);
		}
	}

	public static void JoinCamp(UECampBattleMan.CAMP_ENUM camp)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			JoinCamp joinCamp = new JoinCamp();
			joinCamp.roleid = UEGlobal.GetHostPlayerID();
			joinCamp.camp_id = (byte)camp;
			_SendDlvProtocol(joinCamp);
		}
	}

	public static void GetCampRoleRank()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetCampRoleRank getCampRoleRank = new GetCampRoleRank();
			getCampRoleRank.roleid = UEGlobal.GetHostPlayerID();
			_SendDlvProtocol(getCampRoleRank);
		}
	}

	public static void AskNormalHouseList(int worldid, long roleid)
	{
		NormalHouseListGet normalHouseListGet = new NormalHouseListGet();
		normalHouseListGet.world_id = worldid;
		normalHouseListGet.roleid = roleid;
		_SendDlvProtocol(normalHouseListGet);
	}

	public static void UpdateHomeBoard(long roleid, string content)
	{
		HomeAnnouncementUpdate homeAnnouncementUpdate = new HomeAnnouncementUpdate();
		if (homeAnnouncementUpdate != null)
		{
			homeAnnouncementUpdate.data = UEDataUtil.MarshalString(content, false);
			homeAnnouncementUpdate.roleid = roleid;
		}
		_SendDlvProtocol(homeAnnouncementUpdate);
	}

	public static void QueryOpenWorldCountDown()
	{
		HomeWorldOpenCountDown homeWorldOpenCountDown = new HomeWorldOpenCountDown();
		if (homeWorldOpenCountDown != null)
		{
			homeWorldOpenCountDown.roleid = UEGlobal.GetHostPlayerID();
		}
		_SendDlvProtocol(homeWorldOpenCountDown);
	}

	public static void QueryHomeBoard(long role_raise, long role_query)
	{
		HomeAnnouncementQuery homeAnnouncementQuery = new HomeAnnouncementQuery();
		homeAnnouncementQuery.roleid_Raise = role_raise;
		homeAnnouncementQuery.roleid_Query = role_query;
		_SendDlvProtocol(homeAnnouncementQuery);
	}

	public static void QueryHomeAccessControl()
	{
		HomeAccessQuery homeAccessQuery = new HomeAccessQuery();
		homeAccessQuery.roleid = UEGlobal.GetHostPlayerID();
		_SendDlvProtocol(homeAccessQuery);
	}

	public static void UpdateHomeAccessControl(bool isfriend, bool isteammber, bool isleague, bool isother)
	{
		HomeAccessUpdate homeAccessUpdate = new HomeAccessUpdate();
		homeAccessUpdate.roleid = UEGlobal.GetHostPlayerID();
		homeAccessUpdate.is_couple = 1;
		if (isfriend)
		{
			homeAccessUpdate.is_friend = 1;
		}
		else
		{
			homeAccessUpdate.is_friend = 0;
		}
		if (isteammber)
		{
			homeAccessUpdate.is_team = 1;
		}
		else
		{
			homeAccessUpdate.is_team = 0;
		}
		if (isleague)
		{
			homeAccessUpdate.is_league = 1;
		}
		else
		{
			homeAccessUpdate.is_league = 0;
		}
		if (isother)
		{
			homeAccessUpdate.is_strange = 1;
		}
		else
		{
			homeAccessUpdate.is_strange = 0;
		}
		_SendDlvProtocol(homeAccessUpdate);
	}

	public static void RequestMainTainInfo()
	{
		HomeMaintainQuery homeMaintainQuery = new HomeMaintainQuery();
		homeMaintainQuery.roleid = UEGlobal.GetHostPlayerID();
		_SendDlvProtocol(homeMaintainQuery);
	}

	public static void GetLeagueAccuseInfo()
	{
		LeagueImpeachApply leagueImpeachApply = new LeagueImpeachApply();
		leagueImpeachApply.roleid = UEGlobal.GetHostPlayerID();
		leagueImpeachApply.option = 0;
		_SendDlvProtocol(leagueImpeachApply);
	}

	public static void ApplyLeagueAccuse()
	{
		LeagueImpeachApply leagueImpeachApply = new LeagueImpeachApply();
		leagueImpeachApply.roleid = UEGlobal.GetHostPlayerID();
		leagueImpeachApply.option = 1;
		_SendDlvProtocol(leagueImpeachApply);
	}

	public static void GetHomeVisitorMessage(long owner_id, long visitor_id)
	{
		HomeGetVisitorMessage homeGetVisitorMessage = new HomeGetVisitorMessage();
		homeGetVisitorMessage.owner_id = owner_id;
		homeGetVisitorMessage.visitor_id = visitor_id;
		_SendDlvProtocol(homeGetVisitorMessage);
	}

	public static void SetHomeVisitorMessage(long owner_id, long visitor_id, string msg, int type)
	{
		HomeSetVisitorMessage homeSetVisitorMessage = new HomeSetVisitorMessage();
		homeSetVisitorMessage.owner_id = owner_id;
		homeSetVisitorMessage.visitor_id = visitor_id;
		homeSetVisitorMessage.content = UEDataUtil.MarshalString(msg, false);
		homeSetVisitorMessage.trigger_type = type;
		_SendDlvProtocol(homeSetVisitorMessage);
	}

	public static void GetRandomRoleName(long roleId, byte gender)
	{
		GetRandomRoleName getRandomRoleName = new GetRandomRoleName();
		getRandomRoleName.roleid = roleId;
		getRandomRoleName.gender = gender;
		_SendDlvProtocol(getRandomRoleName);
	}

	public static void QueryRedPacketBriefInfo(long RoleID, byte PacketType)
	{
		QueryRedPacketBrief queryRedPacketBrief = new QueryRedPacketBrief();
		queryRedPacketBrief.roleid = RoleID;
		queryRedPacketBrief.packet_type = PacketType;
		_SendDlvProtocol(queryRedPacketBrief);
	}

	public static void QueryRedPacketDetailInfo(long RoleID, uint PacketID)
	{
		QueryRedPacketDetail queryRedPacketDetail = new QueryRedPacketDetail();
		queryRedPacketDetail.roleid = RoleID;
		queryRedPacketDetail.packet_id = PacketID;
		_SendDlvProtocol(queryRedPacketDetail);
	}

	public static void GetRoleBindInfo(long roleId)
	{
		GetRoleBindInfo getRoleBindInfo = new GetRoleBindInfo();
		getRoleBindInfo.roleid = roleId;
		_SendDlvProtocol(getRoleBindInfo);
	}

	public static void UDPQueryPurchaseOrder(string itemid, string orderid, string token, string clientid, string clientsecret)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			UDPNotifyAndQueryOrder uDPNotifyAndQueryOrder = new UDPNotifyAndQueryOrder();
			uDPNotifyAndQueryOrder.accountid = new Octets(session.AccountID);
			uDPNotifyAndQueryOrder.roleid = session.CharacterID;
			uDPNotifyAndQueryOrder.cluster_id = session.curSever.ServerClusterId;
			uDPNotifyAndQueryOrder.goods_id = new Octets(itemid);
			uDPNotifyAndQueryOrder.token = new Octets(token);
			uDPNotifyAndQueryOrder.orderid = new Octets(orderid);
			uDPNotifyAndQueryOrder.clientid = new Octets(clientid);
			string mD5Str = UESysUtil.GetMD5Str(token + clientsecret);
			uDPNotifyAndQueryOrder.sign = new Octets(mD5Str);
			session.SendNetData(uDPNotifyAndQueryOrder);
		}
	}
}
