using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetClusterRoleList_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public RpcDataVector<AccountClusterInfo> accounts;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 834;

		public GetClusterRoleList_Re()
			: base(834)
		{
			retcode = 0;
			roleid = 0L;
			accounts = new RpcDataVector<AccountClusterInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetClusterRoleList_Re getClusterRoleList_Re = new GetClusterRoleList_Re();
			getClusterRoleList_Re.retcode = retcode;
			getClusterRoleList_Re.roleid = roleid;
			getClusterRoleList_Re.accounts = (RpcDataVector<AccountClusterInfo>)accounts.Clone();
			getClusterRoleList_Re.uclient_sid = uclient_sid;
			return getClusterRoleList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(accounts);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(accounts);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1048576;
		}
	}
}
