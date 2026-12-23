using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetIntimeTop_Re : Protocol
	{
		public RpcDataVector<TopItem> items;

		public int tid;

		public int selfrank;

		public uint uclient_sid;

		public int maxsize;

		public int pageid;

		public const int PROTOCOL_TYPE = 853;

		public GetIntimeTop_Re()
			: base(853)
		{
			items = new RpcDataVector<TopItem>();
			tid = 0;
			selfrank = 0;
			uclient_sid = 0u;
			maxsize = 0;
			pageid = 0;
		}

		public override object Clone()
		{
			GetIntimeTop_Re getIntimeTop_Re = new GetIntimeTop_Re();
			getIntimeTop_Re.items = (RpcDataVector<TopItem>)items.Clone();
			getIntimeTop_Re.tid = tid;
			getIntimeTop_Re.selfrank = selfrank;
			getIntimeTop_Re.uclient_sid = uclient_sid;
			getIntimeTop_Re.maxsize = maxsize;
			getIntimeTop_Re.pageid = pageid;
			return getIntimeTop_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(items);
			os.marshal(tid);
			os.marshal(selfrank);
			os.marshal(uclient_sid);
			os.marshal(maxsize);
			os.marshal(pageid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(items);
			os.unmarshal(ref tid);
			os.unmarshal(ref selfrank);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref maxsize);
			os.unmarshal(ref pageid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 40960;
		}
	}
}
