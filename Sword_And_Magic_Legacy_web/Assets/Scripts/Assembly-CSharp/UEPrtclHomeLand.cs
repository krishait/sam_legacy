using GNET;

public class UEPrtclHomeLand
{
	private static int On_Protocol_Normal_House_List_Get_Re(Protocol protocol)
	{
		NormalHouseListGet_Re normalHouseListGet_Re = protocol as NormalHouseListGet_Re;
		if (normalHouseListGet_Re != null)
		{
			DlgHomeVisitmain dialog = UIManager.Instance.GetDialog<DlgHomeVisitmain>();
			if (dialog != null)
			{
				dialog.UpdateData(normalHouseListGet_Re);
			}
		}
		return 0;
	}

	private static int On_Protocol_HomeAnnouncementUpdate_Re(Protocol protocol)
	{
		HomeAnnouncementUpdate_Re cmd = protocol as HomeAnnouncementUpdate_Re;
		DlgHomeInfo dialog = UIManager.Instance.GetDialog<DlgHomeInfo>();
		if (dialog != null)
		{
			dialog.OnUpdateMsgReceive(cmd);
		}
		return 0;
	}

	private static int On_Protocol_HomeAnnouncementQuery_Re(Protocol protocol)
	{
		HomeAnnouncementQuery_Re homeAnnouncementQuery_Re = protocol as HomeAnnouncementQuery_Re;
		DlgHomeInfo dialog = UIManager.Instance.GetDialog<DlgHomeInfo>();
		if (dialog != null && homeAnnouncementQuery_Re != null)
		{
			dialog.OnQueryMsgReceive(homeAnnouncementQuery_Re);
		}
		DlgHomeNew dialog2 = UIManager.Instance.GetDialog<DlgHomeNew>();
		if (dialog2 != null && homeAnnouncementQuery_Re != null)
		{
			dialog2.OnQueryMsgReceive(homeAnnouncementQuery_Re);
		}
		return 0;
	}

	private static int On_Protocol_HomeAccessUpdate_Re(Protocol protocol)
	{
		HomeAccessUpdate_Re homeAccessUpdate_Re = protocol as HomeAccessUpdate_Re;
		DlgHomeInfo dialog = UIManager.Instance.GetDialog<DlgHomeInfo>();
		if (dialog != null && homeAccessUpdate_Re != null)
		{
			dialog.OnVisitSettingMsgReceive(homeAccessUpdate_Re);
		}
		return 0;
	}

	private static int On_Protocol_HomeMainTainInfo_Re(Protocol protocol)
	{
		HomeMaintainQuery_Re homeMaintainQuery_Re = protocol as HomeMaintainQuery_Re;
		DlgHomeInfo dialog = UIManager.Instance.GetDialog<DlgHomeInfo>();
		if (dialog != null && homeMaintainQuery_Re != null)
		{
			dialog.OnMainTainInfoUpdate(homeMaintainQuery_Re);
		}
		return 0;
	}

	private static int On_Protocol_HomeWorldOpenCountDown_Re(Protocol protocol)
	{
		HomeWorldOpenCountDown_Re homeWorldOpenCountDown_Re = protocol as HomeWorldOpenCountDown_Re;
		if (homeWorldOpenCountDown_Re != null)
		{
			DlgHomeAuctionFilter dialog = UIManager.Instance.GetDialog<DlgHomeAuctionFilter>();
			if (dialog != null)
			{
				dialog.ReFreshWorldOpenCountDown(homeWorldOpenCountDown_Re);
			}
		}
		return 0;
	}

	private static int On_Protocol_HomeOpenWorldList_Re(Protocol protocol)
	{
		HomeOpenWorldListGet_Re cmd = protocol as HomeOpenWorldListGet_Re;
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			homelandMan.RefreshHomeOpenWorld(cmd);
		}
		DlgHomeAuctionFilter dialog = UIManager.Instance.GetDialog<DlgHomeAuctionFilter>();
		if (dialog != null)
		{
			dialog.ReFreshPage();
		}
		return 0;
	}

	private static int On_Protocol_HomeGetVisitorMessage_Re(Protocol protocol)
	{
		HomeGetVisitorMessage_Re re = protocol as HomeGetVisitorMessage_Re;
		DlgHomeBoard dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeBoard>();
		if (dialog != null)
		{
			dialog.Refresh(re);
		}
		return 0;
	}

	public static void RegisterPrtclHomeLand(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(1532, new HandlerStub(On_Protocol_Normal_House_List_Get_Re, 2));
			handler.RegisterHandler(1534, new HandlerStub(On_Protocol_HomeAnnouncementUpdate_Re, 2));
			handler.RegisterHandler(1536, new HandlerStub(On_Protocol_HomeAnnouncementQuery_Re, 2));
			handler.RegisterHandler(1540, new HandlerStub(On_Protocol_HomeAccessUpdate_Re, 2));
			handler.RegisterHandler(1538, new HandlerStub(On_Protocol_HomeMainTainInfo_Re, 2));
			handler.RegisterHandler(1544, new HandlerStub(On_Protocol_HomeOpenWorldList_Re, 2));
			handler.RegisterHandler(1556, new HandlerStub(On_Protocol_HomeWorldOpenCountDown_Re, 2));
			handler.RegisterHandler(1560, new HandlerStub(On_Protocol_HomeGetVisitorMessage_Re, 2));
		}
	}
}
