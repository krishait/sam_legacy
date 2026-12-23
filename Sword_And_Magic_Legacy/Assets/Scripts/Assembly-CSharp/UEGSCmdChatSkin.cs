using GNET;

public class UEGSCmdChatSkin
{
	public static int On_GSCmd_ChatSkin_RE(UEGSCmd gsCmd)
	{
		UEGSS2CChatSkin_RE uEGSS2CChatSkin_RE = gsCmd as UEGSS2CChatSkin_RE;
		UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
		if (uEGSS2CChatSkin_RE != null && userChatSkin != null)
		{
			userChatSkin.SetChatSkinData(uEGSS2CChatSkin_RE);
		}
		DlgChatSkin dialog = UEGlobal.GetUIMan().GetDialog<DlgChatSkin>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		return 0;
	}

	public static int On_GSCmd_UseChatSkin_RE(UEGSCmd gsCmd)
	{
		UEGSS2CUseChatSkin_RE uEGSS2CUseChatSkin_RE = gsCmd as UEGSS2CUseChatSkin_RE;
		if (uEGSS2CUseChatSkin_RE != null)
		{
			NET_ERROR retcode = (NET_ERROR)uEGSS2CUseChatSkin_RE.retcode;
			if (retcode != NET_ERROR.ERR_SUCCESS)
			{
				UEGlobal.NotifyNetError(retcode);
				return 0;
			}
			DlgChatSkin dialog = UEGlobal.GetUIMan().GetDialog<DlgChatSkin>();
			UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
			if (dialog != null && userChatSkin != null && dialog.IsShow())
			{
				userChatSkin.SetCurSelectedSkinID(uEGSS2CUseChatSkin_RE.skin_id);
				dialog.chatSkinView.SelectCell(userChatSkin.GetCellIndexBySkinID(uEGSS2CUseChatSkin_RE.skin_id));
			}
			return 0;
		}
		return 0;
	}

	public static void RegisterCmdChatSkin(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(336, On_GSCmd_ChatSkin_RE);
			handler.RegisterCmdHandler(340, On_GSCmd_UseChatSkin_RE);
		}
	}
}
