using GNET.Common;

namespace GNET
{
	public class TeamLeave_Re : Protocol
	{
		public int retcode;

		public long team_id;

		public long leaver_id;

		public long new_leader_id;

		public int reason;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 612;

		public TeamLeave_Re()
			: base(612)
		{
			retcode = 0;
			team_id = 0L;
			leaver_id = 0L;
			new_leader_id = 0L;
			reason = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamLeave_Re teamLeave_Re = new TeamLeave_Re();
			teamLeave_Re.retcode = retcode;
			teamLeave_Re.team_id = team_id;
			teamLeave_Re.leaver_id = leaver_id;
			teamLeave_Re.new_leader_id = new_leader_id;
			teamLeave_Re.reason = reason;
			teamLeave_Re.uclient_sid = uclient_sid;
			return teamLeave_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(team_id);
			os.marshal(leaver_id);
			os.marshal(new_leader_id);
			os.marshal(reason);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref team_id);
			os.unmarshal(ref leaver_id);
			os.unmarshal(ref new_leader_id);
			os.unmarshal(ref reason);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
