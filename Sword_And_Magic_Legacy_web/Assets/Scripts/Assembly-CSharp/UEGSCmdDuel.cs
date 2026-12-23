public class UEGSCmdDuel
{
	public static int On_GSCmd_DUEL_RECV_REQUEST(UEGSCmd gsCmd)
	{
		UEGSS2CDuelRecvRequest uEGSS2CDuelRecvRequest = gsCmd as UEGSS2CDuelRecvRequest;
		string playerName = UEGlobal.GetPlayerName(uEGSS2CDuelRecvRequest.player_id, false);
		if (string.IsNullOrEmpty(playerName))
		{
			UEGlobal.GetSession().RequestPlayerBriefInfo(uEGSS2CDuelRecvRequest.player_id);
			return 2;
		}
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			string text = string.Format(UEGlobal.GetString("DUEL_REQUEST_MSG"), playerName);
			UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
			inviteInfo.Roleid = uEGSS2CDuelRecvRequest.player_id;
			inviteInfo.Name = playerName;
			inviteInfo.Desc = text;
			inviteInfo.time = UETimeUtil.GetTime();
			inviteInfo.InvType = UEMessageCenterMan.InviteType.DuelInvite;
			UEPlayer player = UEGlobal.GetPlayer(uEGSS2CDuelRecvRequest.player_id);
			if (player != null)
			{
				inviteInfo.Level = player.Level;
				inviteInfo.Profession = player.Profession;
			}
			messageCenter.AddMessage(text, UEMessageCenterMan.MessageType.Invite, DuelInviteCallback, inviteInfo);
		}
		return 0;
	}

	public static void DuelInviteCallback(bool b, object obj)
	{
		UEMessageCenterMan.InviteInfo inviteInfo = obj as UEMessageCenterMan.InviteInfo;
		if (inviteInfo != null)
		{
			UEC2SCmd.CmdDuelReply(inviteInfo.Roleid, b);
		}
	}

	public static int On_GSCmd_DUEL_REJECT_REQUEST(UEGSCmd gsCmd)
	{
		UEGSS2CDuelRejectRequest uEGSS2CDuelRejectRequest = gsCmd as UEGSS2CDuelRejectRequest;
		string playerName = UEGlobal.GetPlayerName(uEGSS2CDuelRejectRequest.player_id, false);
		if (string.IsNullOrEmpty(playerName))
		{
			UEGlobal.GetSession().RequestPlayerBriefInfo(uEGSS2CDuelRejectRequest.player_id);
			return 2;
		}
		UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUEL_REQUEST_REJECTED"), playerName));
		return 0;
	}

	public static int On_GSCmd_DUEL_PREPARE(UEGSCmd gsCmd)
	{
		UEGSS2CDuelPrepare uEGSS2CDuelPrepare = gsCmd as UEGSS2CDuelPrepare;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return 0;
		}
		hostPlayer.DuelInfo.DuelState = UEPlayer.DUEL_INFO.DUEL_STATE.STATE_PREPARE;
		hostPlayer.DuelInfo.DuelTarget = uEGSS2CDuelPrepare.player_id;
		hostPlayer.DuelInfo.DuelTimeCnt = uEGSS2CDuelPrepare.delay * 1000;
		UEGlobal.GetUIMan().OpenDialog<DlgDuelPrepare>();
		return 0;
	}

	public static int On_GSCmd_DUEL_CANCEL(UEGSCmd gsCmd)
	{
		UEGSS2CDuelCancel uEGSS2CDuelCancel = gsCmd as UEGSS2CDuelCancel;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CDuelCancel.player_id);
		if (player == null)
		{
			return 0;
		}
		player.DuelInfo.Reset();
		UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_CANNCELED"));
		return 0;
	}

	public static int On_GSCmd_DUEL_START(UEGSCmd gsCmd)
	{
		UEGSS2CDuelStart uEGSS2CDuelStart = gsCmd as UEGSS2CDuelStart;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return 0;
		}
		hostPlayer.DuelInfo.DuelState = UEPlayer.DUEL_INFO.DUEL_STATE.STATE_IN_DUEL;
		hostPlayer.DuelInfo.DuelTarget = uEGSS2CDuelStart.player_id;
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			hostPlayer.DuelInfo.DuelTimeCnt = specialIDConfig.player_duel_max_time * 1000;
		}
		return 0;
	}

	public static int On_GSCmd_ELSE_DUEL_START(UEGSCmd gsCmd)
	{
		UEGSS2CElseDuelStart uEGSS2CElseDuelStart = gsCmd as UEGSS2CElseDuelStart;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CElseDuelStart.player_id);
		if (player == null)
		{
			return 0;
		}
		player.DuelInfo.DuelState = UEPlayer.DUEL_INFO.DUEL_STATE.STATE_IN_DUEL;
		return 0;
	}

	public static int On_GSCmd_DUEL_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CDuelResult uEGSS2CDuelResult = gsCmd as UEGSS2CDuelResult;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CDuelResult.player_id_1);
		if (player != null)
		{
			player.DuelInfo.Reset();
			if (uEGSS2CDuelResult.result == 1)
			{
				string playerName = UEGlobal.GetPlayerName(uEGSS2CDuelResult.player_id_2, false);
				if (string.IsNullOrEmpty(playerName))
				{
					UEGlobal.GetSession().RequestPlayerBriefInfo(uEGSS2CDuelResult.player_id_2);
					return 2;
				}
				player.PopDuelSpeakInfo(UEPlayer.DUEL_SPEAK_TYPE.DUEL_WIN, playerName);
			}
			else
			{
				player.PopDuelSpeakInfo(UEPlayer.DUEL_SPEAK_TYPE.DUEL_DRAW, string.Empty);
			}
		}
		UEPlayer player2 = UEGlobal.GetPlayer(uEGSS2CDuelResult.player_id_2);
		if (player2 != null)
		{
			player2.DuelInfo.Reset();
			if (uEGSS2CDuelResult.result == 1)
			{
				player2.PopDuelSpeakInfo(UEPlayer.DUEL_SPEAK_TYPE.DUEL_LOSE, string.Empty);
			}
			else
			{
				player2.PopDuelSpeakInfo(UEPlayer.DUEL_SPEAK_TYPE.DUEL_DRAW, string.Empty);
			}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return 0;
		}
		if (hostPlayer.CID == uEGSS2CDuelResult.player_id_1 || hostPlayer.CID == uEGSS2CDuelResult.player_id_2)
		{
			DlgDuelResult dlgDuelResult = UEGlobal.GetUIMan().OpenDialog<DlgDuelResult>();
			if (dlgDuelResult != null)
			{
				if (uEGSS2CDuelResult.result == 1)
				{
					if (hostPlayer.CID == uEGSS2CDuelResult.player_id_1)
					{
						dlgDuelResult.SetResult(DlgDuelResult.DUEL_RESULT.DUEL_WIN);
					}
					else
					{
						dlgDuelResult.SetResult(DlgDuelResult.DUEL_RESULT.DUEL_LOSE);
					}
				}
				else
				{
					dlgDuelResult.SetResult(DlgDuelResult.DUEL_RESULT.DUEL_DRAW);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_DUEL_BROADCAST_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CDuelBroadcastInfo uEGSS2CDuelBroadcastInfo = gsCmd as UEGSS2CDuelBroadcastInfo;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CDuelBroadcastInfo.player_id_1);
		string playerName = UEGlobal.GetPlayerName(uEGSS2CDuelBroadcastInfo.player_id_2, false);
		if (string.IsNullOrEmpty(playerName))
		{
			UEGlobal.GetSession().RequestPlayerBriefInfo(uEGSS2CDuelBroadcastInfo.player_id_2);
			return 2;
		}
		switch ((UEGSS2CDuelBroadcastInfo.STATE)uEGSS2CDuelBroadcastInfo.type)
		{
		case UEGSS2CDuelBroadcastInfo.STATE.REQUEST:
			if (player != null)
			{
				player.PopDuelSpeakInfo(UEPlayer.DUEL_SPEAK_TYPE.DUEL_REQUEST, playerName);
			}
			break;
		case UEGSS2CDuelBroadcastInfo.STATE.REPLY_RECV:
			if (player != null)
			{
				player.PopDuelSpeakInfo(UEPlayer.DUEL_SPEAK_TYPE.DUEL_ACCEPT, playerName);
			}
			break;
		}
		return 0;
	}

	public static void RegistGSCmdDuel(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(191, On_GSCmd_DUEL_RECV_REQUEST);
			handler.RegisterCmdHandler(192, On_GSCmd_DUEL_REJECT_REQUEST);
			handler.RegisterCmdHandler(193, On_GSCmd_DUEL_PREPARE);
			handler.RegisterCmdHandler(194, On_GSCmd_DUEL_CANCEL);
			handler.RegisterCmdHandler(195, On_GSCmd_DUEL_START);
			handler.RegisterCmdHandler(196, On_GSCmd_ELSE_DUEL_START);
			handler.RegisterCmdHandler(197, On_GSCmd_DUEL_RESULT);
			handler.RegisterCmdHandler(198, On_GSCmd_DUEL_BROADCAST_INFO);
		}
	}
}
