using GNET.Common;

namespace GNET
{
	public class LeagueTaskCounterNotify : Protocol
	{
		public long leagueid;

		public Octets taskcounter;

		public const int PROTOCOL_TYPE = 969;

		public LeagueTaskCounterNotify()
			: base(969)
		{
			leagueid = 0L;
			taskcounter = new Octets();
		}

		public override object Clone()
		{
			LeagueTaskCounterNotify leagueTaskCounterNotify = new LeagueTaskCounterNotify();
			leagueTaskCounterNotify.leagueid = leagueid;
			leagueTaskCounterNotify.taskcounter = (Octets)taskcounter.Clone();
			return leagueTaskCounterNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(leagueid);
			os.marshal(taskcounter);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref leagueid);
			os.unmarshal(taskcounter);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
