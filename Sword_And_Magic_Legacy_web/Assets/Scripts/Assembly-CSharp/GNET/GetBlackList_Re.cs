using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetBlackList_Re : Protocol
	{
		public int retcode;

		public RpcDataVector<BlackInfo> value;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 829;

		public GetBlackList_Re()
			: base(829)
		{
			retcode = 0;
			value = new RpcDataVector<BlackInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetBlackList_Re getBlackList_Re = new GetBlackList_Re();
			getBlackList_Re.retcode = retcode;
			getBlackList_Re.value = (RpcDataVector<BlackInfo>)value.Clone();
			getBlackList_Re.uclient_sid = uclient_sid;
			return getBlackList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(value);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(value);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 16384;
		}
	}
}
