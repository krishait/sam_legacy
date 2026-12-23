using GNET.Common;

namespace GNET
{
	public class LeagueInvite_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public long target_player_id;

		public const int PROTOCOL_TYPE = 911;

		public LeagueInvite_Re()
			: base(911)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			target_player_id = 0L;
		}

		public override object Clone()
		{
			LeagueInvite_Re leagueInvite_Re = new LeagueInvite_Re();
			leagueInvite_Re.retcode = retcode;
			leagueInvite_Re.roleid = roleid;
			leagueInvite_Re.uclient_sid = uclient_sid;
			leagueInvite_Re.target_player_id = target_player_id;
			return leagueInvite_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(target_player_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
