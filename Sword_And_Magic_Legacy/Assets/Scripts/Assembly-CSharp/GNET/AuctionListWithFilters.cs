using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionListWithFilters : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint begin;

		public uint filter_mask;

		public Octets filter_namesubstr;

		public AuctionFilterInfo filter_info;

		public AuctionSortType sort_type;

		public byte sort_priority;

		public const int PROTOCOL_TYPE = 1013;

		public AuctionListWithFilters()
			: base(1013)
		{
			roleid = 0L;
			uclient_sid = 0u;
			begin = 0u;
			filter_mask = 0u;
			filter_namesubstr = new Octets();
			filter_info = new AuctionFilterInfo();
			sort_type = new AuctionSortType();
			sort_priority = 0;
		}

		public override object Clone()
		{
			AuctionListWithFilters auctionListWithFilters = new AuctionListWithFilters();
			auctionListWithFilters.roleid = roleid;
			auctionListWithFilters.uclient_sid = uclient_sid;
			auctionListWithFilters.begin = begin;
			auctionListWithFilters.filter_mask = filter_mask;
			auctionListWithFilters.filter_namesubstr = (Octets)filter_namesubstr.Clone();
			auctionListWithFilters.filter_info = (AuctionFilterInfo)filter_info.Clone();
			auctionListWithFilters.sort_type = (AuctionSortType)sort_type.Clone();
			auctionListWithFilters.sort_priority = sort_priority;
			return auctionListWithFilters;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(begin);
			os.marshal(filter_mask);
			os.marshal(filter_namesubstr);
			os.marshal(filter_info);
			os.marshal(sort_type);
			os.marshal(sort_priority);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref begin);
			os.unmarshal(ref filter_mask);
			os.unmarshal(filter_namesubstr);
			os.unmarshal(filter_info);
			os.unmarshal(sort_type);
			os.unmarshal(ref sort_priority);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
