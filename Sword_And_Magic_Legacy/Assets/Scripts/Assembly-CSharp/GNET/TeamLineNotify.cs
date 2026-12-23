using GNET.Common;

namespace GNET
{
	public class TeamLineNotify : Protocol
	{
		public long team_id;

		public long roleid;

		public int line_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 608;

		public TeamLineNotify()
			: base(608)
		{
			team_id = 0L;
			roleid = 0L;
			line_id = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamLineNotify teamLineNotify = new TeamLineNotify();
			teamLineNotify.team_id = team_id;
			teamLineNotify.roleid = roleid;
			teamLineNotify.line_id = line_id;
			teamLineNotify.uclient_sid = uclient_sid;
			return teamLineNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(roleid);
			os.marshal(line_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(ref roleid);
			os.unmarshal(ref line_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
