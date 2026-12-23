using GNET.Common;

namespace GNET
{
	public class AuctionList_Re : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public int begin;

		public int total;

		public UIntVector ids;

		public const int PROTOCOL_TYPE = 1022;

		public AuctionList_Re()
			: base(1022)
		{
			roleid = 0L;
			uclient_sid = 0u;
			begin = 0;
			total = 0;
			ids = new UIntVector();
		}

		public override object Clone()
		{
			AuctionList_Re auctionList_Re = new AuctionList_Re();
			auctionList_Re.roleid = roleid;
			auctionList_Re.uclient_sid = uclient_sid;
			auctionList_Re.begin = begin;
			auctionList_Re.total = total;
			auctionList_Re.ids = (UIntVector)ids.Clone();
			return auctionList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(begin);
			os.marshal(total);
			os.marshal(ids);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref begin);
			os.unmarshal(ref total);
			os.unmarshal(ids);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
