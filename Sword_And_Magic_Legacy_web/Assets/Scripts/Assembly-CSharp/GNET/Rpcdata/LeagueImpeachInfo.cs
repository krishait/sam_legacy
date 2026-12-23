using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueImpeachInfo : MarshalData
	{
		public long roleid;

		public LeagueImpeachInfo()
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			LeagueImpeachInfo leagueImpeachInfo = new LeagueImpeachInfo();
			leagueImpeachInfo.roleid = roleid;
			return leagueImpeachInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			return os;
		}
	}
}
