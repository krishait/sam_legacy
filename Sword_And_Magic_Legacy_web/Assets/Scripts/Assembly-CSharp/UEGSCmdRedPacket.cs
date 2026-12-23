using GNET;

public class UEGSCmdRedPacket
{
	public static int On_GSCmd_SendRedPacekt_RE(UEGSCmd gsCmd)
	{
		UEGSS2CSendRedPacket_Re uEGSS2CSendRedPacket_Re = gsCmd as UEGSS2CSendRedPacket_Re;
		if (uEGSS2CSendRedPacket_Re != null)
		{
			GS_ERROR retcode = (GS_ERROR)uEGSS2CSendRedPacket_Re.retcode;
			if (retcode != GS_ERROR.ERR_SUCCESS)
			{
				UEGlobal.NotifyGSError(retcode);
				return 0;
			}
			UIManager uIMan = UEGlobal.GetUIMan();
			if (uIMan != null)
			{
				DlgRedPacketSendSuccess dlgRedPacketSendSuccess = uIMan.OpenDialog<DlgRedPacketSendSuccess>();
				dlgRedPacketSendSuccess.SetSendAmout(uEGSS2CSendRedPacket_Re.send_amout, uEGSS2CSendRedPacket_Re.type);
			}
			return 0;
		}
		return 0;
	}

	public static int On_GSCmd_ReiceiveRedPacekt_RE(UEGSCmd gsCmd)
	{
		UEGSS2CReceiveRedPacket_Re uEGSS2CReceiveRedPacket_Re = gsCmd as UEGSS2CReceiveRedPacket_Re;
		if (uEGSS2CReceiveRedPacket_Re != null)
		{
			GS_ERROR retcode = (GS_ERROR)uEGSS2CReceiveRedPacket_Re.retcode;
			if (retcode != GS_ERROR.ERR_SUCCESS)
			{
				switch (retcode)
				{
				case GS_ERROR.ERR_REDPACKET_EXPIRE:
				{
					UERedPacketMan redPacketMan2 = UEGlobal.GetRedPacketMan();
					redPacketMan2.DeleteRedPacket(uEGSS2CReceiveRedPacket_Re.packet_id);
					DlgRedPacketWorld dialog3 = UEGlobal.GetUIMan().GetDialog<DlgRedPacketWorld>();
					if (dialog3 != null)
					{
						dialog3.OnInit();
					}
					DlgRedPacketLeague dialog4 = UEGlobal.GetUIMan().GetDialog<DlgRedPacketLeague>();
					if (dialog4 != null)
					{
						dialog4.OnInit();
					}
					break;
				}
				case GS_ERROR.ERR_REDPACKET_LEAGUE_DIFF:
				{
					UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
					redPacketMan.DeleteRedPacket(uEGSS2CReceiveRedPacket_Re.packet_id);
					DlgRedPacketWorld dialog = UEGlobal.GetUIMan().GetDialog<DlgRedPacketWorld>();
					if (dialog != null)
					{
						dialog.OnInit();
					}
					DlgRedPacketLeague dialog2 = UEGlobal.GetUIMan().GetDialog<DlgRedPacketLeague>();
					if (dialog2 != null)
					{
						dialog2.OnInit();
					}
					break;
				}
				}
				UEGlobal.NotifyGSError(retcode);
				return 0;
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer == null)
			{
				return 0;
			}
			if (UEGlobal.GetRedPacketMan() != null)
			{
				RedPacketInfo redPacketInfo = UEGlobal.GetRedPacketMan().FindRedPacketByID(uEGSS2CReceiveRedPacket_Re.packet_id);
				redPacketInfo.mHasReceived = true;
				redPacketInfo.mReceivedAmount = uEGSS2CReceiveRedPacket_Re.received_amout;
				if (uEGSS2CReceiveRedPacket_Re.received_amout <= 0)
				{
					DlgRedPacketNothing dlgRedPacketNothing = UEGlobal.GetUIMan().OpenDialog<DlgRedPacketNothing>();
				}
				else
				{
					DlgRedPacketGrab dlgRedPacketGrab = UEGlobal.GetUIMan().OpenDialog<DlgRedPacketGrab>();
					if (dlgRedPacketGrab != null)
					{
						dlgRedPacketGrab.SetSendAmout(uEGSS2CReceiveRedPacket_Re.received_amout);
					}
				}
			}
			DlgRedPacketWorld dialog5 = UEGlobal.GetUIMan().GetDialog<DlgRedPacketWorld>();
			if (dialog5 != null)
			{
				dialog5.UpdateView();
			}
			DlgRedPacketLeague dialog6 = UEGlobal.GetUIMan().GetDialog<DlgRedPacketLeague>();
			if (dialog6 != null)
			{
				dialog6.UpdateView();
			}
			return 0;
		}
		return 0;
	}

	public static void RegistGSCmdRedPacket(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(337, On_GSCmd_SendRedPacekt_RE);
			handler.RegisterCmdHandler(338, On_GSCmd_ReiceiveRedPacekt_RE);
		}
	}
}
