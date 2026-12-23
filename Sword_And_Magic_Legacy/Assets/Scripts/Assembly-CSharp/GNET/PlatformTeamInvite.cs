using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class PlatformTeamInvite : Protocol
	{
		public long roleid;

		public int platform_type;

		public int tid;

		public int pool_id;

		public long wait_team_id;

		public int timeout;

		public RpcDataVector<PlatformMemberInfo> member_list;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 709;

		public PlatformTeamInvite()
			: base(709)
		{
			roleid = 0L;
			platform_type = 0;
			tid = 0;
			pool_id = 0;
			wait_team_id = 0L;
			timeout = 0;
			member_list = new RpcDataVector<PlatformMemberInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformTeamInvite platformTeamInvite = new PlatformTeamInvite();
			platformTeamInvite.roleid = roleid;
			platformTeamInvite.platform_type = platform_type;
			platformTeamInvite.tid = tid;
			platformTeamInvite.pool_id = pool_id;
			platformTeamInvite.wait_team_id = wait_team_id;
			platformTeamInvite.timeout = timeout;
			platformTeamInvite.member_list = (RpcDataVector<PlatformMemberInfo>)member_list.Clone();
			platformTeamInvite.uclient_sid = uclient_sid;
			return platformTeamInvite;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(tid);
			os.marshal(pool_id);
			os.marshal(wait_team_id);
			os.marshal(timeout);
			os.marshal(member_list);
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
			os.unmarshal(ref timeout);
			os.unmarshal(member_list);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
