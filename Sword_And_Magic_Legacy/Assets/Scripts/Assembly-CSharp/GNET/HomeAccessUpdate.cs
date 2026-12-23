using GNET.Common;

namespace GNET
{
	public class HomeAccessUpdate : Protocol
	{
		public long roleid;

		public sbyte is_couple;

		public sbyte is_friend;

		public sbyte is_league;

		public sbyte is_team;

		public sbyte is_strange;

		public const int PROTOCOL_TYPE = 1539;

		public HomeAccessUpdate()
			: base(1539)
		{
			roleid = 0L;
			is_couple = 0;
			is_friend = 0;
			is_league = 0;
			is_team = 0;
			is_strange = 0;
		}

		public override object Clone()
		{
			HomeAccessUpdate homeAccessUpdate = new HomeAccessUpdate();
			homeAccessUpdate.roleid = roleid;
			homeAccessUpdate.is_couple = is_couple;
			homeAccessUpdate.is_friend = is_friend;
			homeAccessUpdate.is_league = is_league;
			homeAccessUpdate.is_team = is_team;
			homeAccessUpdate.is_strange = is_strange;
			return homeAccessUpdate;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(is_couple);
			os.marshal(is_friend);
			os.marshal(is_league);
			os.marshal(is_team);
			os.marshal(is_strange);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref is_couple);
			os.unmarshal(ref is_friend);
			os.unmarshal(ref is_league);
			os.unmarshal(ref is_team);
			os.unmarshal(ref is_strange);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
