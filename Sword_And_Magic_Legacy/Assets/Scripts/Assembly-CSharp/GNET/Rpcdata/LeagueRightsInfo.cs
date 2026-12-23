using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueRightsInfo : MarshalData
	{
		public byte caste;

		public long rights;

		public LeagueRightsInfo()
		{
			caste = 0;
			rights = 0L;
		}

		public override object Clone()
		{
			LeagueRightsInfo leagueRightsInfo = new LeagueRightsInfo();
			leagueRightsInfo.caste = caste;
			leagueRightsInfo.rights = rights;
			return leagueRightsInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(caste);
			os.marshal(rights);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref caste);
			os.unmarshal(ref rights);
			return os;
		}
	}
}
