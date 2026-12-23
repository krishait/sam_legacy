using GNET.Common;

namespace GNET
{
	public class AuctionGetItem : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public LongVector ids;

		public const int PROTOCOL_TYPE = 1002;

		public AuctionGetItem()
			: base(1002)
		{
			roleid = 0L;
			uclient_sid = 0u;
			ids = new LongVector();
		}

		public override object Clone()
		{
			AuctionGetItem auctionGetItem = new AuctionGetItem();
			auctionGetItem.roleid = roleid;
			auctionGetItem.uclient_sid = uclient_sid;
			auctionGetItem.ids = (LongVector)ids.Clone();
			return auctionGetItem;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(ids);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ids);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
