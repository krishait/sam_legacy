using GNET.Common;

namespace GNET
{
	public class TeamInstanceNotify : Protocol
	{
		public long team_id;

		public int line_id;

		public uint instance_id;

		public int templ_id;

		public uint task_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 660;

		public TeamInstanceNotify()
			: base(660)
		{
			team_id = 0L;
			line_id = 0;
			instance_id = 0u;
			templ_id = 0;
			task_id = 0u;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamInstanceNotify teamInstanceNotify = new TeamInstanceNotify();
			teamInstanceNotify.team_id = team_id;
			teamInstanceNotify.line_id = line_id;
			teamInstanceNotify.instance_id = instance_id;
			teamInstanceNotify.templ_id = templ_id;
			teamInstanceNotify.task_id = task_id;
			teamInstanceNotify.uclient_sid = uclient_sid;
			return teamInstanceNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(line_id);
			os.marshal(instance_id);
			os.marshal(templ_id);
			os.marshal(task_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(ref line_id);
			os.unmarshal(ref instance_id);
			os.unmarshal(ref templ_id);
			os.unmarshal(ref task_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
