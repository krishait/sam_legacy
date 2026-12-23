using GNET.Common;

namespace GNET
{
	public class TeamMemberNotify : Protocol
	{
		public long roleid;

		public byte prof;

		public byte level;

		public long league_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 623;

		public TeamMemberNotify()
			: base(623)
		{
			roleid = 0L;
			prof = 0;
			level = 0;
			league_id = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamMemberNotify teamMemberNotify = new TeamMemberNotify();
			teamMemberNotify.roleid = roleid;
			teamMemberNotify.prof = prof;
			teamMemberNotify.level = level;
			teamMemberNotify.league_id = league_id;
			teamMemberNotify.uclient_sid = uclient_sid;
			return teamMemberNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(prof);
			os.marshal(level);
			os.marshal(league_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref prof);
			os.unmarshal(ref level);
			os.unmarshal(ref league_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
