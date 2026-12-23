using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionOpen : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public AuctionInfo info;

		public const int PROTOCOL_TYPE = 1000;

		public AuctionOpen()
			: base(1000)
		{
			roleid = 0L;
			uclient_sid = 0u;
			info = new AuctionInfo();
		}

		public override object Clone()
		{
			AuctionOpen auctionOpen = new AuctionOpen();
			auctionOpen.roleid = roleid;
			auctionOpen.uclient_sid = uclient_sid;
			auctionOpen.info = (AuctionInfo)info.Clone();
			return auctionOpen;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
