using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class LeagueGet_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public LeagueInfo league_info;

		public const int PROTOCOL_TYPE = 949;

		public LeagueGet_Re()
			: base(949)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			league_info = new LeagueInfo();
		}

		public override object Clone()
		{
			LeagueGet_Re leagueGet_Re = new LeagueGet_Re();
			leagueGet_Re.retcode = retcode;
			leagueGet_Re.roleid = roleid;
			leagueGet_Re.uclient_sid = uclient_sid;
			leagueGet_Re.league_info = (LeagueInfo)league_info.Clone();
			return leagueGet_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(league_info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(league_info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1310720;
		}
	}
}
