using GNET.Common;

namespace GNET
{
	public class LeagueRename : Protocol
	{
		public Octets league_name;

		public const int PROTOCOL_TYPE = 970;

		public LeagueRename()
			: base(970)
		{
			league_name = new Octets();
		}

		public override object Clone()
		{
			LeagueRename leagueRename = new LeagueRename();
			leagueRename.league_name = (Octets)league_name.Clone();
			return leagueRename;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(league_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(league_name);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
