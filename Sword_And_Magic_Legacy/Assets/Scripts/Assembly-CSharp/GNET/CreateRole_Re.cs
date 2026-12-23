using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class CreateRole_Re : Protocol
	{
		public int result;

		public long roleid;

		public uint uclient_sid;

		public NetRoleInfo roleinfo;

		public const int PROTOCOL_TYPE = 26;

		public CreateRole_Re()
			: base(26)
		{
			result = 0;
			roleid = 0L;
			uclient_sid = 0u;
			roleinfo = new NetRoleInfo();
		}

		public override object Clone()
		{
			CreateRole_Re createRole_Re = new CreateRole_Re();
			createRole_Re.result = result;
			createRole_Re.roleid = roleid;
			createRole_Re.uclient_sid = uclient_sid;
			createRole_Re.roleinfo = (NetRoleInfo)roleinfo.Clone();
			return createRole_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(roleinfo);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(roleinfo);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1048576;
		}
	}
}
