using GNET;
using GNET.IO;
using GNET.Rpcdata;
using UEEngine;
using UEPlayerDef;

public class UEPrtclMarry
{
	private enum COUPLE_HANDLE
	{
		MARRY_HANDLE_ENGAGE = 1,
		MARRY_HANDLE_REMOVE_ENGAGEMENT = 2,
		MARRY_HANDLE_RECOVER_ENGAGEMENT = 3,
		MARRY_HANDLE_CONFIRM_REMOVE_ENGAGEMENT = 4,
		MARRY_HANDLE_SELECT_WEDDING = 5,
		MARRY_HANDLE_LOGIN_ON = 6,
		MARRY_HANDLE_MARRY = 7,
		MARRY_HANDLE_LEVEL_CHG = 8,
		MARRY_HANDLE_NAME_CHG = 9,
		MARRY_HANDLE_DIVORCE = 10,
		MARRY_HANDLE_RECOVER_MARRY = 11,
		MARRY_HANDLE_CONFIRM_DIVORCE = 12,
		MARRY_HANDLE_MAIL = 13,
		MARRY_HANDLE_PROF_CHANGE = 15
	}

	private static int On_Protocol_CoupleInfo(Protocol protocol)
	{
		SyncCoupleInfoToClient syncCoupleInfoToClient = protocol as SyncCoupleInfoToClient;
		COUPLE_HANDLE handle = (COUPLE_HANDLE)syncCoupleInfoToClient.handle;
		UELogMan.LogError("#####SYNCCOUPLEINFOTOCLIENT 同步婚姻信息 reason=" + syncCoupleInfoToClient.handle + "     marryState=" + syncCoupleInfoToClient.member.marry_status);
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		long num = 0L;
		string empty = string.Empty;
		if (hostPlayerID == syncCoupleInfoToClient.member.husband)
		{
			num = syncCoupleInfoToClient.member.wife;
			empty = syncCoupleInfoToClient.member.wife_name.getString("UNICODE");
			UELogMan.LogError("#####SYNCCOUPLEINFOTOCLIENT wifeName=" + empty);
		}
		else if (hostPlayerID == syncCoupleInfoToClient.member.wife)
		{
			num = syncCoupleInfoToClient.member.husband;
			empty = syncCoupleInfoToClient.member.husband_name.getString("UNICODE");
			UELogMan.LogError("#####SYNCCOUPLEINFOTOCLIENT husbandName=" + empty);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.SpouseId = num;
			hostPlayer.MarriageState = (MARRIAGE_STATE)syncCoupleInfoToClient.member.marry_status;
		}
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(num);
		if (elsePlayer != null)
		{
			elsePlayer.SpouseId = hostPlayerID;
			elsePlayer.MarriageState = (MARRIAGE_STATE)syncCoupleInfoToClient.member.marry_status;
		}
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry != null)
		{
			hostMerry.CoupleInfo = syncCoupleInfoToClient.member;
		}
		switch (handle)
		{
		case COUPLE_HANDLE.MARRY_HANDLE_ENGAGE:
		{
			DlgMarryEngaged dlgMarryEngaged = UEGlobal.GetUIMan().OpenDialog<DlgMarryEngaged>();
			if (dlgMarryEngaged != null)
			{
				dlgMarryEngaged.EngageSuccess(num);
			}
			break;
		}
		case COUPLE_HANDLE.MARRY_HANDLE_REMOVE_ENGAGEMENT:
		{
			DlgMarriageInfoEngagedWedding dialog4 = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedWedding>();
			if (dialog4 != null)
			{
				dialog4.Refresh();
			}
			if (hostMerry.CoupleInfo.remove_eng_sponser == UEGlobal.GetHostPlayerID())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_REMOVE_ENGAGE_SENDER"));
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_REMOVE_ENGAGE_REC"));
			}
			break;
		}
		case COUPLE_HANDLE.MARRY_HANDLE_RECOVER_ENGAGEMENT:
		{
			DlgMarriageInfoEngagedWedding dialog5 = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedWedding>();
			if (dialog5 != null)
			{
				dialog5.Refresh();
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_REMOVE_RECOVER"));
			break;
		}
		case COUPLE_HANDLE.MARRY_HANDLE_CONFIRM_REMOVE_ENGAGEMENT:
			UEGlobal.GetUIMan().CloseDialog<DlgMarriageInfoEngagedMain>();
			UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_REMOVE_CONFIRM"));
			break;
		case COUPLE_HANDLE.MARRY_HANDLE_SELECT_WEDDING:
		{
			DlgMarriageInfoEngagedWedding dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedWedding>();
			if (dialog3 != null)
			{
				dialog3.Refresh();
			}
			break;
		}
		case COUPLE_HANDLE.MARRY_HANDLE_MARRY:
			UEGlobal.GetUIMan().CloseDialog<DlgMarriageInfoEngagedMain>();
			UEGlobal.GetUIMan().CloseDialog<DlgMarriageOpenReady>();
			UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_OK"));
			break;
		case COUPLE_HANDLE.MARRY_HANDLE_DIVORCE:
		{
			DlgMarriageInfo dlgMarriageInfo = UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfo>();
			if (dlgMarriageInfo != null)
			{
				dlgMarriageInfo.RefreshMarryState();
			}
			if (hostMerry.CoupleInfo.divorce_sponser == UEGlobal.GetHostPlayerID())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("DIVORCE_SENDER"));
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("DIVORCE_REC"));
			}
			break;
		}
		case COUPLE_HANDLE.MARRY_HANDLE_RECOVER_MARRY:
		{
			DlgMarriageInfo dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfo>();
			if (dialog2 != null)
			{
				dialog2.RefreshMarryState();
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("DIVORCE_RECOVER"));
			break;
		}
		case COUPLE_HANDLE.MARRY_HANDLE_CONFIRM_DIVORCE:
			UEGlobal.GetUIMan().CloseDialog<DlgMarriageInfo>();
			UEGlobal.ShowNotify(UEGlobal.GetString("DIVORCE_CONFIRM"));
			break;
		case COUPLE_HANDLE.MARRY_HANDLE_MAIL:
		{
			DlgMarriageInfoEngagedSendInvite dialog = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedSendInvite>();
			if (dialog != null)
			{
				dialog.RefreshFirstState();
			}
			break;
		}
		}
		return 3;
	}

	private static int On_Protocol_Engaged(Protocol protocol)
	{
		GetEngagedNotify getEngagedNotify = protocol as GetEngagedNotify;
		int hRpc = UEGlobal.GetSession().AddRPC(getEngagedNotify);
		GetEngagedNotifyReq getEngagedNotifyReq = getEngagedNotify.GetArgument() as GetEngagedNotifyReq;
		if (getEngagedNotifyReq != null && !UEGlobal.IsInBlackList(getEngagedNotifyReq.requestor))
		{
			DlgMarryEngaged dlgMarryEngaged = UEGlobal.GetUIMan().OpenDialog<DlgMarryEngaged>();
			if ((bool)dlgMarryEngaged)
			{
				dlgMarryEngaged.SetInfo(false, getEngagedNotifyReq.requestor, hRpc);
			}
		}
		return 3;
	}

	private static int On_Protocol_EngadedResponse(Protocol protocol)
	{
		GetEngagedResponse getEngagedResponse = protocol as GetEngagedResponse;
		if (getEngagedResponse.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)getEngagedResponse.retcode));
			UEGlobal.GetUIMan().CloseDialog<DlgMarryEngaged>();
		}
		else
		{
			DlgMarryEngaged dialog = UEGlobal.GetUIMan().GetDialog<DlgMarryEngaged>();
			if (dialog != null)
			{
				dialog.SendSuccess();
			}
		}
		return 0;
	}

	private static int On_Protocol_GetMarriedResponse(Protocol protocol)
	{
		GetMarriedResponse getMarriedResponse = protocol as GetMarriedResponse;
		if (getMarriedResponse.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)getMarriedResponse.retcode));
			UEGlobal.GetUIMan().CloseDialog<DlgMarriageOpenReady>();
		}
		else
		{
			DlgMarriageOpenReady dlgMarriageOpenReady = UEGlobal.GetUIMan().OpenDialog<DlgMarriageOpenReady>();
			if (dlgMarriageOpenReady != null)
			{
				dlgMarriageOpenReady.SetInfo(true);
			}
		}
		return 0;
	}

	private static int On_Protocol_GetMarriedNotify(Protocol protocol)
	{
		GetMarriedNotify getMarriedNotify = protocol as GetMarriedNotify;
		int hRpc = UEGlobal.GetSession().AddRPC(getMarriedNotify);
		DlgMarriageOpenReady dlgMarriageOpenReady = UEGlobal.GetUIMan().OpenDialog<DlgMarriageOpenReady>();
		if (dlgMarriageOpenReady != null)
		{
			GetMarriedNotifyReq getMarriedNotifyReq = getMarriedNotify.GetArgument() as GetMarriedNotifyReq;
			dlgMarriageOpenReady.SetInfo(false, hRpc);
		}
		return 3;
	}

	private static int On_Protocol_Divorce_Re(Protocol protocol)
	{
		Divorce_Re divorce_Re = protocol as Divorce_Re;
		if (divorce_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)divorce_Re.retcode));
		}
		return 3;
	}

	public static void RegisterPrtclMarry(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(872, new HandlerStub(On_Protocol_Engaged, 2));
			handler.RegisterHandler(882, new HandlerStub(On_Protocol_CoupleInfo, 2));
			handler.RegisterHandler(873, new HandlerStub(On_Protocol_EngadedResponse, 2));
			handler.RegisterHandler(887, new HandlerStub(On_Protocol_GetMarriedResponse, 2));
			handler.RegisterHandler(884, new HandlerStub(On_Protocol_GetMarriedNotify, 2));
			handler.RegisterHandler(889, new HandlerStub(On_Protocol_Divorce_Re, 2));
		}
	}
}
