using GNET.Common;

namespace GNET
{
	public class TeamAbdicate : Protocol
	{
		public long roleid;

		public long candidate_id;

		public long team_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 619;

		public TeamAbdicate()
			: base(619)
		{
			roleid = 0L;
			candidate_id = 0L;
			team_id = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamAbdicate teamAbdicate = new TeamAbdicate();
			teamAbdicate.roleid = roleid;
			teamAbdicate.candidate_id = candidate_id;
			teamAbdicate.team_id = team_id;
			teamAbdicate.uclient_sid = uclient_sid;
			return teamAbdicate;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(candidate_id);
			os.marshal(team_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref candidate_id);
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
