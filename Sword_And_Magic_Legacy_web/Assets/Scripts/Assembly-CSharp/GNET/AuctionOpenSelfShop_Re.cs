using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionOpenSelfShop_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<AuctionDetail> auction_details;

		public RpcDataVector<Mail> auction_mails;

		public byte auction_bar_unlocked;

		public const int PROTOCOL_TYPE = 1026;

		public AuctionOpenSelfShop_Re()
			: base(1026)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			auction_details = new RpcDataVector<AuctionDetail>();
			auction_mails = new RpcDataVector<Mail>();
			auction_bar_unlocked = 0;
		}

		public override object Clone()
		{
			AuctionOpenSelfShop_Re auctionOpenSelfShop_Re = new AuctionOpenSelfShop_Re();
			auctionOpenSelfShop_Re.retcode = retcode;
			auctionOpenSelfShop_Re.roleid = roleid;
			auctionOpenSelfShop_Re.uclient_sid = uclient_sid;
			auctionOpenSelfShop_Re.auction_details = (RpcDataVector<AuctionDetail>)auction_details.Clone();
			auctionOpenSelfShop_Re.auction_mails = (RpcDataVector<Mail>)auction_mails.Clone();
			auctionOpenSelfShop_Re.auction_bar_unlocked = auction_bar_unlocked;
			return auctionOpenSelfShop_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auction_details);
			os.marshal(auction_mails);
			os.marshal(auction_bar_unlocked);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(auction_details);
			os.unmarshal(auction_mails);
			os.unmarshal(ref auction_bar_unlocked);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
