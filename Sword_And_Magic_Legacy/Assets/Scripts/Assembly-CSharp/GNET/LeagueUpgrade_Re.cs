using GNET.Common;

namespace GNET
{
	public class LeagueUpgrade_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 936;

		public LeagueUpgrade_Re()
			: base(936)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			LeagueUpgrade_Re leagueUpgrade_Re = new LeagueUpgrade_Re();
			leagueUpgrade_Re.retcode = retcode;
			leagueUpgrade_Re.roleid = roleid;
			leagueUpgrade_Re.uclient_sid = uclient_sid;
			return leagueUpgrade_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
