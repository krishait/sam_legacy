using GNET.Common;

namespace GNET
{
	public class PlatformTeamInviteRejectNotify : Protocol
	{
		public long roleid;

		public long rejector_id;

		public int platform_type;

		public int tid;

		public int pool_id;

		public long wait_team_id;

		public uint gate_sid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 712;

		public PlatformTeamInviteRejectNotify()
			: base(712)
		{
			roleid = 0L;
			rejector_id = 0L;
			platform_type = 0;
			tid = 0;
			pool_id = 0;
			wait_team_id = 0L;
			gate_sid = 0u;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformTeamInviteRejectNotify platformTeamInviteRejectNotify = new PlatformTeamInviteRejectNotify();
			platformTeamInviteRejectNotify.roleid = roleid;
			platformTeamInviteRejectNotify.rejector_id = rejector_id;
			platformTeamInviteRejectNotify.platform_type = platform_type;
			platformTeamInviteRejectNotify.tid = tid;
			platformTeamInviteRejectNotify.pool_id = pool_id;
			platformTeamInviteRejectNotify.wait_team_id = wait_team_id;
			platformTeamInviteRejectNotify.gate_sid = gate_sid;
			platformTeamInviteRejectNotify.uclient_sid = uclient_sid;
			return platformTeamInviteRejectNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(rejector_id);
			os.marshal(platform_type);
			os.marshal(tid);
			os.marshal(pool_id);
			os.marshal(wait_team_id);
			os.marshal(gate_sid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref rejector_id);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref tid);
			os.unmarshal(ref pool_id);
			os.unmarshal(ref wait_team_id);
			os.unmarshal(ref gate_sid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
