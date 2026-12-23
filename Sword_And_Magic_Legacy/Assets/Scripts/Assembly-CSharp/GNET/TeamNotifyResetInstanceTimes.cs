using GNET.Common;

namespace GNET
{
	public class TeamNotifyResetInstanceTimes : Protocol
	{
		public long team_id;

		public long roleid;

		public IntVector tids;

		public int cost;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 630;

		public TeamNotifyResetInstanceTimes()
			: base(630)
		{
			team_id = 0L;
			roleid = 0L;
			tids = new IntVector();
			cost = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamNotifyResetInstanceTimes teamNotifyResetInstanceTimes = new TeamNotifyResetInstanceTimes();
			teamNotifyResetInstanceTimes.team_id = team_id;
			teamNotifyResetInstanceTimes.roleid = roleid;
			teamNotifyResetInstanceTimes.tids = (IntVector)tids.Clone();
			teamNotifyResetInstanceTimes.cost = cost;
			teamNotifyResetInstanceTimes.uclient_sid = uclient_sid;
			return teamNotifyResetInstanceTimes;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(roleid);
			os.marshal(tids);
			os.marshal(cost);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(ref roleid);
			os.unmarshal(tids);
			os.unmarshal(ref cost);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
