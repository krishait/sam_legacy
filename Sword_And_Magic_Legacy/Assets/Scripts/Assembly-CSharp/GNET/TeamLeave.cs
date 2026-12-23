using GNET.Common;

namespace GNET
{
	public class TeamLeave : Protocol
	{
		public long roleid;

		public long dest_role_id;

		public int reason;

		public long team_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 611;

		public TeamLeave()
			: base(611)
		{
			roleid = 0L;
			dest_role_id = 0L;
			reason = 0;
			team_id = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamLeave teamLeave = new TeamLeave();
			teamLeave.roleid = roleid;
			teamLeave.dest_role_id = dest_role_id;
			teamLeave.reason = reason;
			teamLeave.team_id = team_id;
			teamLeave.uclient_sid = uclient_sid;
			return teamLeave;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(dest_role_id);
			os.marshal(reason);
			os.marshal(team_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref dest_role_id);
			os.unmarshal(ref reason);
			os.unmarshal(ref team_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
