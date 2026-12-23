using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueBriefInfo : MarshalData
	{
		public long league_id;

		public Octets league_name;

		public ushort level;

		public uint status;

		public LeagueBriefInfo()
		{
			league_id = 0L;
			league_name = new Octets();
			level = 0;
			status = 0u;
		}

		public override object Clone()
		{
			LeagueBriefInfo leagueBriefInfo = new LeagueBriefInfo();
			leagueBriefInfo.league_id = league_id;
			leagueBriefInfo.league_name = (Octets)league_name.Clone();
			leagueBriefInfo.level = level;
			leagueBriefInfo.status = status;
			return leagueBriefInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(league_id);
			os.marshal(league_name);
			os.marshal(level);
			os.marshal(status);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref league_id);
			os.unmarshal(league_name);
			os.unmarshal(ref level);
			os.unmarshal(ref status);
			return os;
		}
	}
}
