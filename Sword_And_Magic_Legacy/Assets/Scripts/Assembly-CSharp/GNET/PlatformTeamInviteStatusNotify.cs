using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class PlatformTeamInviteStatusNotify : Protocol
	{
		public long roleid;

		public int platform_type;

		public int tid;

		public int pool_id;

		public long wait_team_id;

		public RpcDataVector<PlatformMemberInfo> accept_list;

		public RpcDataVector<PlatformMemberInfo> wait_list;

		public uint gate_sid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 711;

		public PlatformTeamInviteStatusNotify()
			: base(711)
		{
			roleid = 0L;
			platform_type = 0;
			tid = 0;
			pool_id = 0;
			wait_team_id = 0L;
			accept_list = new RpcDataVector<PlatformMemberInfo>();
			wait_list = new RpcDataVector<PlatformMemberInfo>();
			gate_sid = 0u;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformTeamInviteStatusNotify platformTeamInviteStatusNotify = new PlatformTeamInviteStatusNotify();
			platformTeamInviteStatusNotify.roleid = roleid;
			platformTeamInviteStatusNotify.platform_type = platform_type;
			platformTeamInviteStatusNotify.tid = tid;
			platformTeamInviteStatusNotify.pool_id = pool_id;
			platformTeamInviteStatusNotify.wait_team_id = wait_team_id;
			platformTeamInviteStatusNotify.accept_list = (RpcDataVector<PlatformMemberInfo>)accept_list.Clone();
			platformTeamInviteStatusNotify.wait_list = (RpcDataVector<PlatformMemberInfo>)wait_list.Clone();
			platformTeamInviteStatusNotify.gate_sid = gate_sid;
			platformTeamInviteStatusNotify.uclient_sid = uclient_sid;
			return platformTeamInviteStatusNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(tid);
			os.marshal(pool_id);
			os.marshal(wait_team_id);
			os.marshal(accept_list);
			os.marshal(wait_list);
			os.marshal(gate_sid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref tid);
			os.unmarshal(ref pool_id);
			os.unmarshal(ref wait_team_id);
			os.unmarshal(accept_list);
			os.unmarshal(wait_list);
			os.unmarshal(ref gate_sid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 40960;
		}
	}
}
