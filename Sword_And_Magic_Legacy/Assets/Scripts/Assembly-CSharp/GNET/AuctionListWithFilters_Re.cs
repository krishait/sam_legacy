using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionListWithFilters_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public uint begin;

		public uint total;

		public RpcDataVector<AuctionDetail> auction_details;

		public const int PROTOCOL_TYPE = 1014;

		public AuctionListWithFilters_Re()
			: base(1014)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			begin = 0u;
			total = 0u;
			auction_details = new RpcDataVector<AuctionDetail>();
		}

		public override object Clone()
		{
			AuctionListWithFilters_Re auctionListWithFilters_Re = new AuctionListWithFilters_Re();
			auctionListWithFilters_Re.retcode = retcode;
			auctionListWithFilters_Re.roleid = roleid;
			auctionListWithFilters_Re.uclient_sid = uclient_sid;
			auctionListWithFilters_Re.begin = begin;
			auctionListWithFilters_Re.total = total;
			auctionListWithFilters_Re.auction_details = (RpcDataVector<AuctionDetail>)auction_details.Clone();
			return auctionListWithFilters_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(begin);
			os.marshal(total);
			os.marshal(auction_details);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref begin);
			os.unmarshal(ref total);
			os.unmarshal(auction_details);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
