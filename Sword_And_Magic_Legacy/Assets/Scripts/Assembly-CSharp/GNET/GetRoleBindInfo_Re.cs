using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetRoleBindInfo_Re : Protocol
	{
		public long roleid;

		public RpcDataVector<RoleBindDetail> bind_list;

		public RpcDataVector<RoleBindDetail> bound_list;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 3068;

		public GetRoleBindInfo_Re()
			: base(3068)
		{
			roleid = 0L;
			bind_list = new RpcDataVector<RoleBindDetail>();
			bound_list = new RpcDataVector<RoleBindDetail>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetRoleBindInfo_Re getRoleBindInfo_Re = new GetRoleBindInfo_Re();
			getRoleBindInfo_Re.roleid = roleid;
			getRoleBindInfo_Re.bind_list = (RpcDataVector<RoleBindDetail>)bind_list.Clone();
			getRoleBindInfo_Re.bound_list = (RpcDataVector<RoleBindDetail>)bound_list.Clone();
			getRoleBindInfo_Re.uclient_sid = uclient_sid;
			return getRoleBindInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(bind_list);
			os.marshal(bound_list);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(bind_list);
			os.unmarshal(bound_list);
			os.unmarshal(ref uclient_sid);
			return os;
		}
	}
}
