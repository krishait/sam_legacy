using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;

public class UEPrtclAuction
{
	public enum MAIL_SENDER_TYPE
	{
		MAILBOX_NORMAL = 1,
		MAILBOX_SYSTEM = 2,
		MAILBOX_SYSTEM_AUCTION_CLOSE = 3,
		MAILBOX_SYSTEM_AUCTION_TIMEOUT = 4,
		MAILBOX_AUCTION_SELLER = 5,
		MAILBOX_AUCTION_BUYER = 5405
	}

	private static int On_Protocol_OpenSelfShop_Re(Protocol protocol)
	{
		AuctionOpenSelfShop_Re auctionOpenSelfShop_Re = protocol as AuctionOpenSelfShop_Re;
		if (auctionOpenSelfShop_Re == null)
		{
			return 0;
		}
		if (UEGlobal.GetAuctionMan() != null)
		{
			UEGlobal.GetAuctionMan().HostBarlock = auctionOpenSelfShop_Re.auction_bar_unlocked + 16;
		}
		DlgAuctionSell dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
		if (dialog != null)
		{
			List<UEAuctionMan.AuctionInfo> list = new List<UEAuctionMan.AuctionInfo>();
			for (int i = 0; i < auctionOpenSelfShop_Re.auction_details.Count; i++)
			{
				AuctionDetail detail = auctionOpenSelfShop_Re.auction_details[i] as AuctionDetail;
				if (UEGlobal.GetAuctionMan() != null)
				{
					UEAuctionMan.AuctionInfo auctionInfo = UEGlobal.GetAuctionMan().GetAuctionInfo(detail, UEAuctionMan.AUCTIONCELL_STATE.SELL);
					list.Add(auctionInfo);
				}
			}
			List<Mail> list2 = new List<Mail>();
			for (int j = 0; j < auctionOpenSelfShop_Re.auction_mails.Count; j++)
			{
				Mail mail = auctionOpenSelfShop_Re.auction_mails[j] as Mail;
				if (UEGlobal.GetAuctionMan() != null)
				{
					if (mail.header.sender == 5)
					{
						UEAuctionMan.AuctionInfo auctionInfo2 = UEGlobal.GetAuctionMan().GetAuctionInfo(mail, UEAuctionMan.AUCTIONCELL_STATE.SOLD);
						list.Add(auctionInfo2);
					}
					else
					{
						UEAuctionMan.AuctionInfo auctionInfo3 = UEGlobal.GetAuctionMan().GetAuctionInfo(mail, UEAuctionMan.AUCTIONCELL_STATE.OFF);
						list.Add(auctionInfo3);
					}
				}
			}
			dialog.SetAuctionInfo(list);
		}
		return 0;
	}

	private static int On_Protocol_AuctionOpen_Re(Protocol protocol)
	{
		AuctionOpen_Re auctionOpen_Re = protocol as AuctionOpen_Re;
		UEGlobal.GetUIMan().CloseDialog<DlgAuctionSellSetting>();
		if (auctionOpen_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)auctionOpen_Re.retcode));
			return 0;
		}
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			UEAuctionMan.AuctionInfo auctionInfo = auctionMan.GetAuctionInfo(auctionOpen_Re.auction_detail, UEAuctionMan.AUCTIONCELL_STATE.SELL);
			auctionMan.AuctionList.Add(auctionInfo);
			UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_SET_OK"));
			DlgAuctionSell dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
			if (dialog != null)
			{
				dialog.AuctionOpen(auctionInfo);
			}
			UEGrowthyMan.SendGrowthyAuctionEvent(GROWTHY_AUCTION_TAG.SELL, 0, string.Empty);
		}
		return 0;
	}

	private static int On_Protocol_AuctionReOpen_Re(Protocol protocol)
	{
		AuctionReOpen_Re auctionReOpen_Re = protocol as AuctionReOpen_Re;
		UEGlobal.GetUIMan().CloseDialog<DlgAuctionSellSetting>();
		if (auctionReOpen_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)auctionReOpen_Re.retcode));
			return 0;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_SET_OK"));
		DlgAuctionSell dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
		if (dialog != null && UEGlobal.GetAuctionMan() != null)
		{
			UEAuctionMan.AuctionInfo auctionInfo = UEGlobal.GetAuctionMan().GetAuctionInfo(auctionReOpen_Re.auction_detail, UEAuctionMan.AUCTIONCELL_STATE.SELL);
			auctionInfo.MailId = auctionReOpen_Re.mail_id;
			dialog.AuctionReOpen(auctionInfo);
		}
		UEGrowthyMan.SendGrowthyAuctionEvent(GROWTHY_AUCTION_TAG.SELL, (int)auctionReOpen_Re.auction_detail.info.item_id, UEDataUtil.GetItemName(auctionReOpen_Re.auction_detail.info.item_id), (int)auctionReOpen_Re.auction_detail.info.price);
		return 0;
	}

	private static int On_Protocol_AuctionGet_Re(Protocol protocol)
	{
		AuctionGet_Re auctionGet_Re = protocol as AuctionGet_Re;
		if (auctionGet_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)auctionGet_Re.retcode));
			return 0;
		}
		return 0;
	}

	private static int On_Protocol_AuctionListWithFilters_RE(Protocol protocol)
	{
		AuctionListWithFilters_Re auctionListWithFilters_Re = protocol as AuctionListWithFilters_Re;
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			auctionMan.CurPage = auctionListWithFilters_Re.begin;
			auctionMan.TotalPage = auctionListWithFilters_Re.total;
			if (auctionMan.CurPage >= auctionMan.TotalPage && auctionMan.CurPage != 0)
			{
				auctionMan.CurPage = auctionMan.TotalPage - 1;
				auctionMan.AuctionSearch();
				return 0;
			}
		}
		if (auctionListWithFilters_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)auctionListWithFilters_Re.retcode));
			return 0;
		}
		DlgAuctionFilter dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionFilter>();
		if (dialog != null)
		{
			List<AuctionDetail> list = new List<AuctionDetail>();
			for (int i = 0; i < auctionListWithFilters_Re.auction_details.Count; i++)
			{
				AuctionDetail item = auctionListWithFilters_Re.auction_details[i] as AuctionDetail;
				list.Add(item);
			}
			dialog.SetAuctionInfo(list);
		}
		return 0;
	}

	private static int On_Protocol_AuctionBid_Re(Protocol protocol)
	{
		AuctionBid_Re auctionBid_Re = protocol as AuctionBid_Re;
		DlgAuctionFilter dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionFilter>();
		if (dialog != null && UEGlobal.GetAuctionMan() != null)
		{
			UEGlobal.GetAuctionMan().AuctionSearch();
		}
		if (auctionBid_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)auctionBid_Re.retcode));
			return 0;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_BID"));
		if (dialog != null)
		{
			dialog.BuyOk();
		}
		UEGrowthyMan.SendGrowthyAuctionEvent(GROWTHY_AUCTION_TAG.BUY, (int)auctionBid_Re.info.item_id, UEDataUtil.GetItemName(auctionBid_Re.info.item_id), (int)auctionBid_Re.info.price);
		return 0;
	}

	private static int On_Protocol_AuctionClose_Re(Protocol protocol)
	{
		AuctionClose_Re auctionClose_Re = protocol as AuctionClose_Re;
		if (auctionClose_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)auctionClose_Re.retcode));
			return 0;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_CLOSE_OK"));
		DlgAuctionSell dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
		if (dialog != null)
		{
			dialog.AuctionClose(auctionClose_Re.auction_id, auctionClose_Re.mail_id);
		}
		UEGrowthyMan.SendGrowthyAuctionEvent(GROWTHY_AUCTION_TAG.CANCEL, 0, string.Empty);
		return 0;
	}

	private static int On_Protocol_GetAuctionMailAttach_Re(Protocol protocol)
	{
		GetAuctionMailAttach_Re getAuctionMailAttach_Re = protocol as GetAuctionMailAttach_Re;
		if (getAuctionMailAttach_Re.retcode != 0 && getAuctionMailAttach_Re.retcode != 301)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)getAuctionMailAttach_Re.retcode));
			return 0;
		}
		if (getAuctionMailAttach_Re.have_cash == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_PUTBAG"));
		}
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			int num = -1;
			for (int i = 0; i < auctionMan.AuctionList.Count; i++)
			{
				if ((auctionMan.AuctionList[i].state == UEAuctionMan.AUCTIONCELL_STATE.OFF || auctionMan.AuctionList[i].state == UEAuctionMan.AUCTIONCELL_STATE.SOLD) && auctionMan.AuctionList[i].MailId == getAuctionMailAttach_Re.mail_id)
				{
					num = i;
				}
			}
			if (num >= 0 && num < auctionMan.AuctionList.Count)
			{
				auctionMan.AuctionList.RemoveAt(num);
			}
		}
		auctionMan.CheckHaveSoldAuciton();
		UEGlobal.GetUIMan().CloseDialog<DlgAuctionSellSetting>();
		DlgAuctionSell dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
		if (dialog != null)
		{
			dialog.AuctionPutBag(getAuctionMailAttach_Re.mail_id);
		}
		return 0;
	}

	private static int On_Protocol_AuctionNotify(Protocol protocol)
	{
		AuctionNotify auctionNotify = protocol as AuctionNotify;
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			auctionMan.HaveSoldAuction = true;
		}
		DlgAuctionSell dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
		if (dialog != null)
		{
			UEC2SDlv.AuctionOpenSelfShop();
		}
		return 0;
	}

	private static int On_Protocol_UnlockAuctionBar_Re(Protocol protocol)
	{
		UnlockAuctionBar_Re unlockAuctionBar_Re = protocol as UnlockAuctionBar_Re;
		UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_UNLOCK_OK"));
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			auctionMan.HostBarlock = unlockAuctionBar_Re.auction_bar_unlocked + 16;
		}
		DlgAuctionSell dialog = UEGlobal.GetUIMan().GetDialog<DlgAuctionSell>();
		if (dialog != null)
		{
			UEC2SDlv.AuctionOpenSelfShop();
		}
		return 0;
	}

	public static void RegisterPrtclPlatform(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(1026, new HandlerStub(On_Protocol_OpenSelfShop_Re, 2));
			handler.RegisterHandler(1001, new HandlerStub(On_Protocol_AuctionOpen_Re, 2));
			handler.RegisterHandler(1005, new HandlerStub(On_Protocol_AuctionGet_Re, 2));
			handler.RegisterHandler(1014, new HandlerStub(On_Protocol_AuctionListWithFilters_RE, 2));
			handler.RegisterHandler(1007, new HandlerStub(On_Protocol_AuctionBid_Re, 2));
			handler.RegisterHandler(1019, new HandlerStub(On_Protocol_AuctionClose_Re, 2));
			handler.RegisterHandler(1038, new HandlerStub(On_Protocol_AuctionReOpen_Re, 2));
			handler.RegisterHandler(1035, new HandlerStub(On_Protocol_GetAuctionMailAttach_Re, 2));
			handler.RegisterHandler(1039, new HandlerStub(On_Protocol_AuctionNotify, 2));
			handler.RegisterHandler(1046, new HandlerStub(On_Protocol_UnlockAuctionBar_Re, 2));
		}
	}
}
