using GNET.Common;

namespace GNET
{
	public class AuctionBid : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint auction_id;

		public const int PROTOCOL_TYPE = 1006;

		public AuctionBid()
			: base(1006)
		{
			roleid = 0L;
			uclient_sid = 0u;
			auction_id = 0u;
		}

		public override object Clone()
		{
			AuctionBid auctionBid = new AuctionBid();
			auctionBid.roleid = roleid;
			auctionBid.uclient_sid = uclient_sid;
			auctionBid.auction_id = auction_id;
			return auctionBid;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auction_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref auction_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
