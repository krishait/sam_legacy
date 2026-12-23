using GNET.Common;

namespace GNET.Rpcdata
{
	public class AuctionSortType : MarshalData
	{
		public byte price_sort;

		public byte quality_sort;

		public byte level_sort;

		public AuctionSortType()
		{
			price_sort = 0;
			quality_sort = 0;
			level_sort = 0;
		}

		public override object Clone()
		{
			AuctionSortType auctionSortType = new AuctionSortType();
			auctionSortType.price_sort = price_sort;
			auctionSortType.quality_sort = quality_sort;
			auctionSortType.level_sort = level_sort;
			return auctionSortType;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(price_sort);
			os.marshal(quality_sort);
			os.marshal(level_sort);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref price_sort);
			os.unmarshal(ref quality_sort);
			os.unmarshal(ref level_sort);
			return os;
		}
	}
}
