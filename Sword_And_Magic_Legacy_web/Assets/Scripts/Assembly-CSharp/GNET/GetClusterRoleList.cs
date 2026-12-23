using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetClusterRoleList : Protocol
	{
		public long roleid;

		public RpcDataVector<AccountClusterInfo> accounts;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 833;

		public GetClusterRoleList()
			: base(833)
		{
			roleid = 0L;
			accounts = new RpcDataVector<AccountClusterInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetClusterRoleList getClusterRoleList = new GetClusterRoleList();
			getClusterRoleList.roleid = roleid;
			getClusterRoleList.accounts = (RpcDataVector<AccountClusterInfo>)accounts.Clone();
			getClusterRoleList.uclient_sid = uclient_sid;
			return getClusterRoleList;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(accounts);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(accounts);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
