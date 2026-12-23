using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class CreateRole : Protocol
	{
		public Octets accountid;

		public uint uclient_sid;

		public CreateRoleInfo roleinfo;

		public const int PROTOCOL_TYPE = 25;

		public CreateRole()
			: base(25)
		{
			accountid = new Octets();
			uclient_sid = 0u;
			roleinfo = new CreateRoleInfo();
		}

		public override object Clone()
		{
			CreateRole createRole = new CreateRole();
			createRole.accountid = (Octets)accountid.Clone();
			createRole.uclient_sid = uclient_sid;
			createRole.roleinfo = (CreateRoleInfo)roleinfo.Clone();
			return createRole;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(uclient_sid);
			os.marshal(roleinfo);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(roleinfo);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 8192;
		}
	}
}
