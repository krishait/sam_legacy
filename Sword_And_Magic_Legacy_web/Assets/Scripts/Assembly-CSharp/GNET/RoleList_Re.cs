using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class RoleList_Re : Protocol
	{
		public int result;

		public int handle;

		public Octets accountid;

		public uint uclient_sid;

		public NetRoleInfo roleinfo;

		public int is_returncs;

		public int createrolebegin;

		public int createroleend;

		public const int PROTOCOL_TYPE = 7;

		public RoleList_Re()
			: base(7)
		{
			result = 0;
			handle = 0;
			accountid = new Octets();
			uclient_sid = 0u;
			roleinfo = new NetRoleInfo();
			is_returncs = 0;
			createrolebegin = 0;
			createroleend = 0;
		}

		public override object Clone()
		{
			RoleList_Re roleList_Re = new RoleList_Re();
			roleList_Re.result = result;
			roleList_Re.handle = handle;
			roleList_Re.accountid = (Octets)accountid.Clone();
			roleList_Re.uclient_sid = uclient_sid;
			roleList_Re.roleinfo = (NetRoleInfo)roleinfo.Clone();
			roleList_Re.is_returncs = is_returncs;
			roleList_Re.createrolebegin = createrolebegin;
			roleList_Re.createroleend = createroleend;
			return roleList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(handle);
			os.marshal(accountid);
			os.marshal(uclient_sid);
			os.marshal(roleinfo);
			os.marshal(is_returncs);
			os.marshal(createrolebegin);
			os.marshal(createroleend);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref handle);
			os.unmarshal(accountid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(roleinfo);
			os.unmarshal(ref is_returncs);
			os.unmarshal(ref createrolebegin);
			os.unmarshal(ref createroleend);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1048576;
		}
	}
}
