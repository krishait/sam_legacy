using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionGet_Re : Protocol
	{
		public uint retcode;

		public AuctionDetail auction_detail;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1005;

		public AuctionGet_Re()
			: base(1005)
		{
			retcode = 0u;
			auction_detail = new AuctionDetail();
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			AuctionGet_Re auctionGet_Re = new AuctionGet_Re();
			auctionGet_Re.retcode = retcode;
			auctionGet_Re.auction_detail = (AuctionDetail)auction_detail.Clone();
			auctionGet_Re.roleid = roleid;
			auctionGet_Re.uclient_sid = uclient_sid;
			return auctionGet_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(auction_detail);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(auction_detail);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
