using GNET.Common;

namespace GNET
{
	public class AuctionGet : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long auctionid;

		public const int PROTOCOL_TYPE = 1004;

		public AuctionGet()
			: base(1004)
		{
			roleid = 0L;
			uclient_sid = 0u;
			auctionid = 0L;
		}

		public override object Clone()
		{
			AuctionGet auctionGet = new AuctionGet();
			auctionGet.roleid = roleid;
			auctionGet.uclient_sid = uclient_sid;
			auctionGet.auctionid = auctionid;
			return auctionGet;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auctionid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref auctionid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
