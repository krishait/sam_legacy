using GNET.Common;

namespace GNET.Rpcdata
{
	public class AccountClusterInfo : MarshalData
	{
		public Octets accountid;

		public RpcDataVector<RoleClusterInfo> rolelist;

		public AccountClusterInfo()
		{
			accountid = new Octets();
			rolelist = new RpcDataVector<RoleClusterInfo>();
		}

		public override object Clone()
		{
			AccountClusterInfo accountClusterInfo = new AccountClusterInfo();
			accountClusterInfo.accountid = (Octets)accountid.Clone();
			accountClusterInfo.rolelist = (RpcDataVector<RoleClusterInfo>)rolelist.Clone();
			return accountClusterInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(rolelist);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(rolelist);
			return os;
		}
	}
}
