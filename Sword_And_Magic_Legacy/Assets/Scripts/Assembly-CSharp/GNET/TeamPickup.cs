using GNET.Common;

namespace GNET
{
	public class TeamPickup : Protocol
	{
		public long team_id;

		public long roleid;

		public int item_tid;

		public uint count;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 624;

		public TeamPickup()
			: base(624)
		{
			team_id = 0L;
			roleid = 0L;
			item_tid = 0;
			count = 0u;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamPickup teamPickup = new TeamPickup();
			teamPickup.team_id = team_id;
			teamPickup.roleid = roleid;
			teamPickup.item_tid = item_tid;
			teamPickup.count = count;
			teamPickup.uclient_sid = uclient_sid;
			return teamPickup;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(roleid);
			os.marshal(item_tid);
			os.marshal(count);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(ref roleid);
			os.unmarshal(ref item_tid);
			os.unmarshal(ref count);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
