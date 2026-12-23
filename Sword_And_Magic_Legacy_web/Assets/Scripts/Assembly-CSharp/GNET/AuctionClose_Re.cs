using GNET.Common;

namespace GNET
{
	public class AuctionClose_Re : Protocol
	{
		public ushort retcode;

		public long roleid;

		public uint uclient_sid;

		public uint auction_id;

		public ushort mail_id;

		public const int PROTOCOL_TYPE = 1019;

		public AuctionClose_Re()
			: base(1019)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			auction_id = 0u;
			mail_id = 0;
		}

		public override object Clone()
		{
			AuctionClose_Re auctionClose_Re = new AuctionClose_Re();
			auctionClose_Re.retcode = retcode;
			auctionClose_Re.roleid = roleid;
			auctionClose_Re.uclient_sid = uclient_sid;
			auctionClose_Re.auction_id = auction_id;
			auctionClose_Re.mail_id = mail_id;
			return auctionClose_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auction_id);
			os.marshal(mail_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref auction_id);
			os.unmarshal(ref mail_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
