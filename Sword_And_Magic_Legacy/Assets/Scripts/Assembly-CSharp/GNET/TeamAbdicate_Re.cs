using GNET.Common;

namespace GNET
{
	public class TeamAbdicate_Re : Protocol
	{
		public int retcode;

		public long team_id;

		public long old_leader_id;

		public long new_leader_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 620;

		public TeamAbdicate_Re()
			: base(620)
		{
			retcode = 0;
			team_id = 0L;
			old_leader_id = 0L;
			new_leader_id = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamAbdicate_Re teamAbdicate_Re = new TeamAbdicate_Re();
			teamAbdicate_Re.retcode = retcode;
			teamAbdicate_Re.team_id = team_id;
			teamAbdicate_Re.old_leader_id = old_leader_id;
			teamAbdicate_Re.new_leader_id = new_leader_id;
			teamAbdicate_Re.uclient_sid = uclient_sid;
			return teamAbdicate_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(team_id);
			os.marshal(old_leader_id);
			os.marshal(new_leader_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref team_id);
			os.unmarshal(ref old_leader_id);
			os.unmarshal(ref new_leader_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
