using GNET.Common;

namespace GNET
{
	public class LeagueRefuseAllApply_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 977;

		public LeagueRefuseAllApply_Re()
			: base(977)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			LeagueRefuseAllApply_Re leagueRefuseAllApply_Re = new LeagueRefuseAllApply_Re();
			leagueRefuseAllApply_Re.retcode = retcode;
			leagueRefuseAllApply_Re.roleid = roleid;
			leagueRefuseAllApply_Re.uclient_sid = uclient_sid;
			return leagueRefuseAllApply_Re;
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
			return size < 0 || size <= 64;
		}
	}
}
