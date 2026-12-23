using GNET.Common;

namespace GNET
{
	public class TeamNotifyAddVital : Protocol
	{
		public long team_id;

		public long roleid;

		public byte flag;

		public int vital;

		public int cost;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 629;

		public TeamNotifyAddVital()
			: base(629)
		{
			team_id = 0L;
			roleid = 0L;
			flag = 0;
			vital = 0;
			cost = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamNotifyAddVital teamNotifyAddVital = new TeamNotifyAddVital();
			teamNotifyAddVital.team_id = team_id;
			teamNotifyAddVital.roleid = roleid;
			teamNotifyAddVital.flag = flag;
			teamNotifyAddVital.vital = vital;
			teamNotifyAddVital.cost = cost;
			teamNotifyAddVital.uclient_sid = uclient_sid;
			return teamNotifyAddVital;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(roleid);
			os.marshal(flag);
			os.marshal(vital);
			os.marshal(cost);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(ref roleid);
			os.unmarshal(ref flag);
			os.unmarshal(ref vital);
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
