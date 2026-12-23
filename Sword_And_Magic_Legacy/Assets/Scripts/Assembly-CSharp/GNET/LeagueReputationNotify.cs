using GNET.Common;

namespace GNET
{
	public class LeagueReputationNotify : Protocol
	{
		public long leagueid;

		public sbyte category;

		public Octets reputation;

		public const int PROTOCOL_TYPE = 966;

		public LeagueReputationNotify()
			: base(966)
		{
			leagueid = 0L;
			category = 0;
			reputation = new Octets();
		}

		public override object Clone()
		{
			LeagueReputationNotify leagueReputationNotify = new LeagueReputationNotify();
			leagueReputationNotify.leagueid = leagueid;
			leagueReputationNotify.category = category;
			leagueReputationNotify.reputation = (Octets)reputation.Clone();
			return leagueReputationNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(leagueid);
			os.marshal(category);
			os.marshal(reputation);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref leagueid);
			os.unmarshal(ref category);
			os.unmarshal(reputation);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 8192;
		}
	}
}
