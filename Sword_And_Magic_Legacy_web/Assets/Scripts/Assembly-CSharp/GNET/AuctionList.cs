using GNET.Common;

namespace GNET
{
	public class AuctionList : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint begin;

		public const int PROTOCOL_TYPE = 1021;

		public AuctionList()
			: base(1021)
		{
			roleid = 0L;
			uclient_sid = 0u;
			begin = 0u;
		}

		public override object Clone()
		{
			AuctionList auctionList = new AuctionList();
			auctionList.roleid = roleid;
			auctionList.uclient_sid = uclient_sid;
			auctionList.begin = begin;
			return auctionList;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(begin);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref begin);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
