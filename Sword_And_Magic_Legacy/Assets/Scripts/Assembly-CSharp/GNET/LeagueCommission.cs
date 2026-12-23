using GNET.Common;

namespace GNET
{
	public class LeagueCommission : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long target_player_id;

		public byte caste;

		public const int PROTOCOL_TYPE = 922;

		public LeagueCommission()
			: base(922)
		{
			roleid = 0L;
			uclient_sid = 0u;
			target_player_id = 0L;
			caste = 0;
		}

		public override object Clone()
		{
			LeagueCommission leagueCommission = new LeagueCommission();
			leagueCommission.roleid = roleid;
			leagueCommission.uclient_sid = uclient_sid;
			leagueCommission.target_player_id = target_player_id;
			leagueCommission.caste = caste;
			return leagueCommission;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(target_player_id);
			os.marshal(caste);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref target_player_id);
			os.unmarshal(ref caste);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
