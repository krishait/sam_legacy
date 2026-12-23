using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AuctionBid_Re : Protocol
	{
		public ushort retcode;

		public long roleid;

		public uint uclient_sid;

		public AuctionInfo info;

		public const int PROTOCOL_TYPE = 1007;

		public AuctionBid_Re()
			: base(1007)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			info = new AuctionInfo();
		}

		public override object Clone()
		{
			AuctionBid_Re auctionBid_Re = new AuctionBid_Re();
			auctionBid_Re.retcode = retcode;
			auctionBid_Re.roleid = roleid;
			auctionBid_Re.uclient_sid = uclient_sid;
			auctionBid_Re.info = (AuctionInfo)info.Clone();
			return auctionBid_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
