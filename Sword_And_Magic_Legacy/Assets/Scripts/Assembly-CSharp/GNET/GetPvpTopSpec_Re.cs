using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetPvpTopSpec_Re : Protocol
	{
		public long roleid;

		public int tid;

		public int selfrank;

		public int maxsize;

		public IntVector poslist;

		public RpcDataVector<TopItem> items;

		public uint uclient_sid;

		public int high_rank;

		public const int PROTOCOL_TYPE = 859;

		public GetPvpTopSpec_Re()
			: base(859)
		{
			roleid = 0L;
			tid = 0;
			selfrank = 0;
			maxsize = 0;
			poslist = new IntVector();
			items = new RpcDataVector<TopItem>();
			uclient_sid = 0u;
			high_rank = 0;
		}

		public override object Clone()
		{
			GetPvpTopSpec_Re getPvpTopSpec_Re = new GetPvpTopSpec_Re();
			getPvpTopSpec_Re.roleid = roleid;
			getPvpTopSpec_Re.tid = tid;
			getPvpTopSpec_Re.selfrank = selfrank;
			getPvpTopSpec_Re.maxsize = maxsize;
			getPvpTopSpec_Re.poslist = (IntVector)poslist.Clone();
			getPvpTopSpec_Re.items = (RpcDataVector<TopItem>)items.Clone();
			getPvpTopSpec_Re.uclient_sid = uclient_sid;
			getPvpTopSpec_Re.high_rank = high_rank;
			return getPvpTopSpec_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(tid);
			os.marshal(selfrank);
			os.marshal(maxsize);
			os.marshal(poslist);
			os.marshal(items);
			os.marshal(uclient_sid);
			os.marshal(high_rank);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref tid);
			os.unmarshal(ref selfrank);
			os.unmarshal(ref maxsize);
			os.unmarshal(poslist);
			os.unmarshal(items);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref high_rank);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 20480;
		}
	}
}
