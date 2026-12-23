using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetRandomRoleName_Re : Protocol
	{
		public RpcDataVector<RandomRoleName> names;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1569;

		public GetRandomRoleName_Re()
			: base(1569)
		{
			names = new RpcDataVector<RandomRoleName>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetRandomRoleName_Re getRandomRoleName_Re = new GetRandomRoleName_Re();
			getRandomRoleName_Re.names = (RpcDataVector<RandomRoleName>)names.Clone();
			getRandomRoleName_Re.uclient_sid = uclient_sid;
			return getRandomRoleName_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(names);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(names);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
