using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetSpreadInfo_Re : Protocol
	{
		public int retcode;

		public Spread info;

		public uint uclient_sid;

		public LongVector online_members;

		public const int PROTOCOL_TYPE = 2007;

		public GetSpreadInfo_Re()
			: base(2007)
		{
			retcode = 0;
			info = new Spread();
			uclient_sid = 0u;
			online_members = new LongVector();
		}

		public override object Clone()
		{
			GetSpreadInfo_Re getSpreadInfo_Re = new GetSpreadInfo_Re();
			getSpreadInfo_Re.retcode = retcode;
			getSpreadInfo_Re.info = (Spread)info.Clone();
			getSpreadInfo_Re.uclient_sid = uclient_sid;
			getSpreadInfo_Re.online_members = (LongVector)online_members.Clone();
			return getSpreadInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(info);
			os.marshal(uclient_sid);
			os.marshal(online_members);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(info);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(online_members);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
