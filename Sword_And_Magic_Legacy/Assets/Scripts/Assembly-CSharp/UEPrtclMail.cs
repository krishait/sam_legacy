using GNET;

public class UEPrtclMail
{
	private static int On_Protocol_GetMailList_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetMailList_Re getMailList_Re = (GetMailList_Re)protocol;
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan != null)
		{
			mailMan.AddMailList(getMailList_Re.mail_list);
		}
		DlgAuctionFilter dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionFilter>();
		if (dialog != null)
		{
			dialog.CheckAuctionMail();
		}
		return 0;
	}

	private static int On_Protocol_GetMail_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetMail_Re getMail_Re = (GetMail_Re)protocol;
		if (UEGlobal.GetMailMan() != null)
		{
			UEGlobal.GetMailMan().AddMailDetail(getMail_Re.mail);
		}
		return 0;
	}

	private static int On_Protocol_GetMailAttach_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetMailAttach_Re getMailAttach_Re = (GetMailAttach_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getMailAttach_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 1;
		}
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan != null)
		{
			DlgChatMail dlgChatMail = UEGlobal.GetUIMan().OpenDialog<DlgChatMail>();
			if (dlgChatMail != null)
			{
				dlgChatMail.UpdateView();
			}
			DlgSystemMail dialog = UEGlobal.GetUIMan().GetDialog<DlgSystemMail>();
			if (dialog != null)
			{
				dialog.Close();
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_GET_ATTACH_SUCCESS"));
			UEGrowthyMan.SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN.RECEIVE_PRESENT, string.Empty);
		}
		return 0;
	}

	private static int On_Protocol_GetAllMailAttach_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetAllMailAttach_Re getAllMailAttach_Re = (GetAllMailAttach_Re)protocol;
		if (getAllMailAttach_Re.retcode == 0 || (getAllMailAttach_Re.retcode >= 307 && getAllMailAttach_Re.retcode <= 309))
		{
			UEMailMan mailMan = UEGlobal.GetMailMan();
			if (mailMan != null && getAllMailAttach_Re.mail_ids.Count > 0)
			{
				for (int i = 0; i < getAllMailAttach_Re.mail_ids.Count; i++)
				{
					ushort id = (ushort)getAllMailAttach_Re.mail_ids[i];
					mailMan.DeleteMail(id);
				}
				DlgChatMail dialog = UEGlobal.GetUIMan().GetDialog<DlgChatMail>();
				if (dialog != null)
				{
					dialog.UpdateView();
				}
			}
			if (getAllMailAttach_Re.retcode == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_GET_ALL_ATTACH_SUCCESS"));
			}
			else
			{
				UEGlobal.NotifyNetError((NET_ERROR)getAllMailAttach_Re.retcode);
			}
			return 0;
		}
		return 1;
	}

	private static int On_Protocol_AnnounceNewMail(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		AnnounceNewMail announceNewMail = (AnnounceNewMail)protocol;
		if (UEGlobal.GetMailMan() != null && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.GetMailMan().RequestMailList();
		}
		for (int i = 0; i < announceNewMail.mail_ids.Count; i++)
		{
			uint tid = (ushort)announceNewMail.mail_ids[i];
			DATA_TYPE dt;
			SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SYSTEM_MAIL_CONFIG;
			if (sYSTEM_MAIL_CONFIG != null && dt == DATA_TYPE.DT_SYSTEM_MAIL_CONFIG)
			{
				string textByID = UEGlobal.GetDataMan().GetTextByID(sYSTEM_MAIL_CONFIG.hint_text_id);
				if (!string.IsNullOrEmpty(textByID))
				{
					UEGlobal.ShowNotify(textByID);
				}
			}
		}
		return 0;
	}

	public static void ShowCenterMsgMail()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			messageCenter.AddMessage(string.Empty, UEMessageCenterMan.MessageType.Mail, NewMailCallback);
		}
	}

	private static void NewMailCallback(bool b, object obj)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.SelectMailTab(false);
		}
		UEGlobal.GetUIMan().CloseDialog<DlgChatNormal>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatFriend>();
		UEGlobal.GetUIMan().OpenDialog<DlgChatMail>();
	}

	private static int On_Protocol_DeleteMail_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		DeleteMail_Re deleteMail_Re = (DeleteMail_Re)protocol;
		if (UEGlobal.GetMailMan() != null)
		{
			UEGlobal.GetMailMan().DeleteMail(deleteMail_Re.mail_id);
			DlgChatMail dialog = UEGlobal.GetUIMan().GetDialog<DlgChatMail>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
		}
		return 0;
	}

	private static int On_Protocol_PlayerSendMail_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		PlayerSendMail_Re playerSendMail_Re = (PlayerSendMail_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)playerSendMail_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 1;
		}
		if (UEGlobal.GetMailMan() != null)
		{
			DlgMailEdit dialog = UEGlobal.GetUIMan().GetDialog<DlgMailEdit>();
			if (dialog != null)
			{
				dialog.Close();
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_SEND_SUCCESS"));
			if (playerSendMail_Re.attach_obj_pos != -1 && playerSendMail_Re.attach_obj_num != 0)
			{
				UEGrowthyMan.SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN.SEND_PRESENT, playerSendMail_Re.receiver.ToString());
			}
		}
		return 0;
	}

	private static int On_Protocol_BlockPlayerMail_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		BlockPlayerMail_Re blockPlayerMail_Re = (BlockPlayerMail_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)blockPlayerMail_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 1;
		}
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan != null && blockPlayerMail_Re.mail_ids.Count > 0)
		{
			for (int i = 0; i < blockPlayerMail_Re.mail_ids.Count; i++)
			{
				ushort id = (ushort)blockPlayerMail_Re.mail_ids[i];
				mailMan.DeleteMail(id);
			}
			DlgChatMail dialog = UEGlobal.GetUIMan().GetDialog<DlgChatMail>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_BLACK_SUCCESS"));
		return 0;
	}

	public static void RegisterPrtclMail(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(403, new HandlerStub(On_Protocol_GetMailList_Re, 2));
			handler.RegisterHandler(405, new HandlerStub(On_Protocol_GetMail_Re, 2));
			handler.RegisterHandler(407, new HandlerStub(On_Protocol_GetMailAttach_Re, 2));
			handler.RegisterHandler(401, new HandlerStub(On_Protocol_AnnounceNewMail, 2));
			handler.RegisterHandler(409, new HandlerStub(On_Protocol_DeleteMail_Re, 2));
			handler.RegisterHandler(425, new HandlerStub(On_Protocol_GetAllMailAttach_Re, 2));
			handler.RegisterHandler(413, new HandlerStub(On_Protocol_PlayerSendMail_Re, 2));
			handler.RegisterHandler(430, new HandlerStub(On_Protocol_BlockPlayerMail_Re, 2));
		}
	}
}
