using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionGetItem_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<AuctionDetail> auction_details;

		public const int PROTOCOL_TYPE = 1003;

		public AuctionGetItem_Re()
			: base(1003)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			auction_details = new RpcDataVector<AuctionDetail>();
		}

		public override object Clone()
		{
			AuctionGetItem_Re auctionGetItem_Re = new AuctionGetItem_Re();
			auctionGetItem_Re.retcode = retcode;
			auctionGetItem_Re.roleid = roleid;
			auctionGetItem_Re.uclient_sid = uclient_sid;
			auctionGetItem_Re.auction_details = (RpcDataVector<AuctionDetail>)auction_details.Clone();
			return auctionGetItem_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auction_details);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(auction_details);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
