using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetEnemyList_Re : Protocol
	{
		public int retcode;

		public RpcDataVector<EnemyInfo> value;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 831;

		public GetEnemyList_Re()
			: base(831)
		{
			retcode = 0;
			value = new RpcDataVector<EnemyInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetEnemyList_Re getEnemyList_Re = new GetEnemyList_Re();
			getEnemyList_Re.retcode = retcode;
			getEnemyList_Re.value = (RpcDataVector<EnemyInfo>)value.Clone();
			getEnemyList_Re.uclient_sid = uclient_sid;
			return getEnemyList_Re;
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
