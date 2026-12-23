using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionOpen_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public AuctionDetail auction_detail;

		public const int PROTOCOL_TYPE = 1001;

		public AuctionOpen_Re()
			: base(1001)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			auction_detail = new AuctionDetail();
		}

		public override object Clone()
		{
			AuctionOpen_Re auctionOpen_Re = new AuctionOpen_Re();
			auctionOpen_Re.retcode = retcode;
			auctionOpen_Re.roleid = roleid;
			auctionOpen_Re.uclient_sid = uclient_sid;
			auctionOpen_Re.auction_detail = (AuctionDetail)auction_detail.Clone();
			return auctionOpen_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auction_detail);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(auction_detail);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
