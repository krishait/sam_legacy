using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionReOpen_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public AuctionDetail auction_detail;

		public const int PROTOCOL_TYPE = 1038;

		public AuctionReOpen_Re()
			: base(1038)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
			auction_detail = new AuctionDetail();
		}

		public override object Clone()
		{
			AuctionReOpen_Re auctionReOpen_Re = new AuctionReOpen_Re();
			auctionReOpen_Re.retcode = retcode;
			auctionReOpen_Re.roleid = roleid;
			auctionReOpen_Re.uclient_sid = uclient_sid;
			auctionReOpen_Re.mail_id = mail_id;
			auctionReOpen_Re.auction_detail = (AuctionDetail)auction_detail.Clone();
			return auctionReOpen_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			os.marshal(auction_detail);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref mail_id);
			os.unmarshal(auction_detail);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
