using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetFriends_Re : Protocol
	{
		public int retcode;

		public RpcDataVector<FriendInfo> value;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 808;

		public GetFriends_Re()
			: base(808)
		{
			retcode = 0;
			value = new RpcDataVector<FriendInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetFriends_Re getFriends_Re = new GetFriends_Re();
			getFriends_Re.retcode = retcode;
			getFriends_Re.value = (RpcDataVector<FriendInfo>)value.Clone();
			getFriends_Re.uclient_sid = uclient_sid;
			return getFriends_Re;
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
