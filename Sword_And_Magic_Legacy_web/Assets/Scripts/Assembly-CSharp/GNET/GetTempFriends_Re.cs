using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetTempFriends_Re : Protocol
	{
		public int retcode;

		public RpcDataVector<TempFriendInfo> value;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 809;

		public GetTempFriends_Re()
			: base(809)
		{
			retcode = 0;
			value = new RpcDataVector<TempFriendInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetTempFriends_Re getTempFriends_Re = new GetTempFriends_Re();
			getTempFriends_Re.retcode = retcode;
			getTempFriends_Re.value = (RpcDataVector<TempFriendInfo>)value.Clone();
			getTempFriends_Re.uclient_sid = uclient_sid;
			return getTempFriends_Re;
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
