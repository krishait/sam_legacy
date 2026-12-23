using GNET.Common;

namespace GNET
{
	public class PlatformTeamInvite_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public int platform_type;

		public int tid;

		public int pool_id;

		public long wait_team_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 710;

		public PlatformTeamInvite_Re()
			: base(710)
		{
			retcode = 0;
			roleid = 0L;
			platform_type = 0;
			tid = 0;
			pool_id = 0;
			wait_team_id = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformTeamInvite_Re platformTeamInvite_Re = new PlatformTeamInvite_Re();
			platformTeamInvite_Re.retcode = retcode;
			platformTeamInvite_Re.roleid = roleid;
			platformTeamInvite_Re.platform_type = platform_type;
			platformTeamInvite_Re.tid = tid;
			platformTeamInvite_Re.pool_id = pool_id;
			platformTeamInvite_Re.wait_team_id = wait_team_id;
			platformTeamInvite_Re.uclient_sid = uclient_sid;
			return platformTeamInvite_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(tid);
			os.marshal(pool_id);
			os.marshal(wait_team_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref tid);
			os.unmarshal(ref pool_id);
			os.unmarshal(ref wait_team_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
