using GNET;
using GNET.Rpcdata;

internal class UEPrtclRedPacket
{
	private static int On_Protocol_RefreshRedPacket(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		RefreshRedPacket refreshRedPacket = (RefreshRedPacket)protocol;
		UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
		if (redPacketMan == null)
		{
			return 0;
		}
		string senderName = UEDataUtil.UnmarshalString(refreshRedPacket.packet_brief.sender_name);
		RedPacketInfo redPacketInfo = null;
		if (refreshRedPacket.channel == 1)
		{
			redPacketInfo = new RedPacketInfo(refreshRedPacket.packet_brief.id, refreshRedPacket.packet_brief.sender_id, senderName, RedPacketType.World, refreshRedPacket.packet_brief.total_amount);
		}
		else if (refreshRedPacket.channel == 4)
		{
			redPacketInfo = new RedPacketInfo(refreshRedPacket.packet_brief.id, refreshRedPacket.packet_brief.sender_id, senderName, RedPacketType.League, refreshRedPacket.packet_brief.total_amount);
		}
		if (redPacketInfo == null)
		{
			return 1;
		}
		redPacketMan.AddRedPacket(redPacketInfo);
		if (refreshRedPacket.channel == 1)
		{
			string mSenderName = redPacketInfo.mSenderName;
			uint mRedPacketID = redPacketInfo.mRedPacketID;
			int mTotalAmout = redPacketInfo.mTotalAmout;
			UERedPacketWorldLink uERedPacketWorldLink = UERedPacketWorldLink.CreateLinkItem(UEEditItemType.RedPacket_world_link, mRedPacketID);
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("RedPacket_World_BroadCast"), mSenderName, mTotalAmout, uERedPacketWorldLink.GetText()), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			DlgRedPacketWorld dialog = UEGlobal.GetUIMan().GetDialog<DlgRedPacketWorld>();
			if (dialog != null)
			{
				dialog.OnInit();
			}
		}
		else if (refreshRedPacket.channel == 4)
		{
			string mSenderName2 = redPacketInfo.mSenderName;
			uint mRedPacketID2 = redPacketInfo.mRedPacketID;
			int mTotalAmout2 = redPacketInfo.mTotalAmout;
			UERedPacketLeagueLink uERedPacketLeagueLink = UERedPacketLeagueLink.CreateLinkItem(UEEditItemType.RedPacket_league_link, mRedPacketID2);
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("RedPacket_League_BroadCast"), mSenderName2, mTotalAmout2, uERedPacketLeagueLink.GetText()), UENetDef.ChatChannel.LEAGUE, -1L, null, 0, 0, null, -1L);
			DlgRedPacketLeague dialog2 = UEGlobal.GetUIMan().GetDialog<DlgRedPacketLeague>();
			if (dialog2 != null)
			{
				dialog2.OnInit();
			}
		}
		return 0;
	}

	private static int On_Protocol_QueryRedPacketBrief_RE(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		QueryRedPacketBrief_Re queryRedPacketBrief_Re = (QueryRedPacketBrief_Re)protocol;
		UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
		if (redPacketMan == null)
		{
			return 0;
		}
		queryRedPacketBrief_Re.redpacket_list.Reverse();
		foreach (RedPacketBrief item in queryRedPacketBrief_Re.redpacket_list)
		{
			string senderName = UEDataUtil.UnmarshalString(item.sender_name);
			RedPacketInfo packet = new RedPacketInfo(item.id, item.sender_id, senderName, RedPacketType.League, item.total_amount);
			redPacketMan.AddRedPacket(packet);
		}
		return 0;
	}

	private static int On_Protocol_QueryRedPacketDetail_RE(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		QueryRedPacketDetail_Re queryRedPacketDetail_Re = (QueryRedPacketDetail_Re)protocol;
		UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
		if (redPacketMan == null)
		{
			return 0;
		}
		RedPacketInfo redPacketInfo = redPacketMan.FindRedPacketByID(queryRedPacketDetail_Re.packet_detail.id);
		if (redPacketInfo == null)
		{
			return 0;
		}
		RedPacketReceivedInfo redPacketReceivedInfo = new RedPacketReceivedInfo();
		redPacketReceivedInfo.mSenderProf = queryRedPacketDetail_Re.packet_detail.sender.prof;
		redPacketReceivedInfo.mSenderGender = queryRedPacketDetail_Re.packet_detail.sender.gender;
		redPacketReceivedInfo.mReceivedNum = queryRedPacketDetail_Re.packet_detail.received_num;
		redPacketReceivedInfo.mTotalNum = queryRedPacketDetail_Re.packet_detail.total_num;
		redPacketReceivedInfo.mLuckyDogName = UEDataUtil.UnmarshalString(queryRedPacketDetail_Re.packet_detail.luckiest_receiver.name);
		redPacketReceivedInfo.mLuckyDogAmount = queryRedPacketDetail_Re.packet_detail.luckiest_receiver.amount;
		foreach (RedPacketReceiverInfo item in queryRedPacketDetail_Re.packet_detail.receiver_list)
		{
			RedPacketSingleReceiverInfo redPacketSingleReceiverInfo = new RedPacketSingleReceiverInfo();
			redPacketSingleReceiverInfo.mReceiverName = UEDataUtil.UnmarshalString(item.name);
			redPacketSingleReceiverInfo.mReceivedAmount = item.amount;
			redPacketReceivedInfo.mReceiverList.Add(redPacketSingleReceiverInfo);
		}
		redPacketInfo.AddReceiverInfo(redPacketReceivedInfo);
		switch (redPacketMan.GetPacketTypeByID(queryRedPacketDetail_Re.packet_detail.id))
		{
		case RedPacketType.World:
		{
			DlgRedPacketWorld dialog2 = UEGlobal.GetUIMan().GetDialog<DlgRedPacketWorld>();
			if (dialog2 != null)
			{
				dialog2.ShowDetail();
			}
			break;
		}
		case RedPacketType.League:
		{
			DlgRedPacketLeague dialog = UEGlobal.GetUIMan().GetDialog<DlgRedPacketLeague>();
			if (dialog != null)
			{
				dialog.ShowDetail();
			}
			break;
		}
		}
		return 0;
	}

	public static void RegisterPrtclRedPacket(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(3011, new HandlerStub(On_Protocol_RefreshRedPacket, 2));
			handler.RegisterHandler(3008, new HandlerStub(On_Protocol_QueryRedPacketBrief_RE, 2));
			handler.RegisterHandler(3010, new HandlerStub(On_Protocol_QueryRedPacketDetail_RE, 2));
		}
	}
}
