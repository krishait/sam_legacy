using GNET.Common;

namespace GNET
{
	public class AuctionClose : Protocol
	{
		public long roleid;

		public uint auction_id;

		public byte reason;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1018;

		public AuctionClose()
			: base(1018)
		{
			roleid = 0L;
			auction_id = 0u;
			reason = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			AuctionClose auctionClose = new AuctionClose();
			auctionClose.roleid = roleid;
			auctionClose.auction_id = auction_id;
			auctionClose.reason = reason;
			auctionClose.uclient_sid = uclient_sid;
			return auctionClose;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(auction_id);
			os.marshal(reason);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref auction_id);
			os.unmarshal(ref reason);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
