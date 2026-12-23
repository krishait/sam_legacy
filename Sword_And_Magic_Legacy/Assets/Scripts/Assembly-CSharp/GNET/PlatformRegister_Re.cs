using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class PlatformRegister_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public int platform_type;

		public int tid;

		public int pool_id;

		public long team_id;

		public long err_role;

		public int cluster_id;

		public sbyte random_register;

		public uint uclient_sid;

		public RpcDataVector<PlatformMemberInfo> member_list;

		public const int PROTOCOL_TYPE = 702;

		public PlatformRegister_Re()
			: base(702)
		{
			retcode = 0;
			roleid = 0L;
			platform_type = 0;
			tid = 0;
			pool_id = 0;
			team_id = 0L;
			err_role = 0L;
			cluster_id = 0;
			random_register = 0;
			uclient_sid = 0u;
			member_list = new RpcDataVector<PlatformMemberInfo>();
		}

		public override object Clone()
		{
			PlatformRegister_Re platformRegister_Re = new PlatformRegister_Re();
			platformRegister_Re.retcode = retcode;
			platformRegister_Re.roleid = roleid;
			platformRegister_Re.platform_type = platform_type;
			platformRegister_Re.tid = tid;
			platformRegister_Re.pool_id = pool_id;
			platformRegister_Re.team_id = team_id;
			platformRegister_Re.err_role = err_role;
			platformRegister_Re.cluster_id = cluster_id;
			platformRegister_Re.random_register = random_register;
			platformRegister_Re.uclient_sid = uclient_sid;
			platformRegister_Re.member_list = (RpcDataVector<PlatformMemberInfo>)member_list.Clone();
			return platformRegister_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(tid);
			os.marshal(pool_id);
			os.marshal(team_id);
			os.marshal(err_role);
			os.marshal(cluster_id);
			os.marshal(random_register);
			os.marshal(uclient_sid);
			os.marshal(member_list);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref tid);
			os.unmarshal(ref pool_id);
			os.unmarshal(ref team_id);
			os.unmarshal(ref err_role);
			os.unmarshal(ref cluster_id);
			os.unmarshal(ref random_register);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(member_list);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 40960;
		}
	}
}
