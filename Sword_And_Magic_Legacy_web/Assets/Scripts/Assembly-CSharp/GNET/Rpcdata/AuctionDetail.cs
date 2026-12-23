using GNET.Common;

namespace GNET.Rpcdata
{
	public class AuctionDetail : MarshalData
	{
		public AuctionInfo info;

		public RoleItem item;

		public AuctionDetail()
		{
			info = new AuctionInfo();
			item = new RoleItem();
		}

		public override object Clone()
		{
			AuctionDetail auctionDetail = new AuctionDetail();
			auctionDetail.info = (AuctionInfo)info.Clone();
			auctionDetail.item = (RoleItem)item.Clone();
			return auctionDetail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(info);
			os.marshal(item);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(info);
			os.unmarshal(item);
			return os;
		}
	}
}
