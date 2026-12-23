using GNET.Common;

namespace GNET
{
	public class LeagueModifyCasteName_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 927;

		public LeagueModifyCasteName_Re()
			: base(927)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			LeagueModifyCasteName_Re leagueModifyCasteName_Re = new LeagueModifyCasteName_Re();
			leagueModifyCasteName_Re.retcode = retcode;
			leagueModifyCasteName_Re.roleid = roleid;
			leagueModifyCasteName_Re.uclient_sid = uclient_sid;
			return leagueModifyCasteName_Re;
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
