using GNET.Common;

namespace GNET
{
	public class LeagueCommission_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public long target_player_id;

		public byte caste;

		public const int PROTOCOL_TYPE = 923;

		public LeagueCommission_Re()
			: base(923)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			target_player_id = 0L;
			caste = 0;
		}

		public override object Clone()
		{
			LeagueCommission_Re leagueCommission_Re = new LeagueCommission_Re();
			leagueCommission_Re.retcode = retcode;
			leagueCommission_Re.roleid = roleid;
			leagueCommission_Re.uclient_sid = uclient_sid;
			leagueCommission_Re.target_player_id = target_player_id;
			leagueCommission_Re.caste = caste;
			return leagueCommission_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(target_player_id);
			os.marshal(caste);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
