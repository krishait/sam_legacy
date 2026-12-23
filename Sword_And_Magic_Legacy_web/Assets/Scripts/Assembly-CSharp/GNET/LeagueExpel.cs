using GNET.Common;

namespace GNET
{
	public class LeagueExpel : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long target_player_id;

		public const int PROTOCOL_TYPE = 928;

		public LeagueExpel()
			: base(928)
		{
			roleid = 0L;
			uclient_sid = 0u;
			target_player_id = 0L;
		}

		public override object Clone()
		{
			LeagueExpel leagueExpel = new LeagueExpel();
			leagueExpel.roleid = roleid;
			leagueExpel.uclient_sid = uclient_sid;
			leagueExpel.target_player_id = target_player_id;
			return leagueExpel;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(target_player_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref target_player_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
