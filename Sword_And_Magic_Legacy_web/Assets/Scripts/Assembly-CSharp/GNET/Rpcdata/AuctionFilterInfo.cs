using GNET.Common;

namespace GNET.Rpcdata
{
	public class AuctionFilterInfo : MarshalData
	{
		public byte item_level_l;

		public byte item_level_u;

		public byte item_quality_l;

		public byte item_quality_u;

		public byte item_class0;

		public byte item_class1;

		public byte item_class2;

		public AuctionFilterInfo()
		{
			item_level_l = 0;
			item_level_u = 0;
			item_quality_l = 0;
			item_quality_u = 0;
			item_class0 = 0;
			item_class1 = 0;
			item_class2 = 0;
		}

		public override object Clone()
		{
			AuctionFilterInfo auctionFilterInfo = new AuctionFilterInfo();
			auctionFilterInfo.item_level_l = item_level_l;
			auctionFilterInfo.item_level_u = item_level_u;
			auctionFilterInfo.item_quality_l = item_quality_l;
			auctionFilterInfo.item_quality_u = item_quality_u;
			auctionFilterInfo.item_class0 = item_class0;
			auctionFilterInfo.item_class1 = item_class1;
			auctionFilterInfo.item_class2 = item_class2;
			return auctionFilterInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(item_level_l);
			os.marshal(item_level_u);
			os.marshal(item_quality_l);
			os.marshal(item_quality_u);
			os.marshal(item_class0);
			os.marshal(item_class1);
			os.marshal(item_class2);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref item_level_l);
			os.unmarshal(ref item_level_u);
			os.unmarshal(ref item_quality_l);
			os.unmarshal(ref item_quality_u);
			os.unmarshal(ref item_class0);
			os.unmarshal(ref item_class1);
			os.unmarshal(ref item_class2);
			return os;
		}
	}
}
