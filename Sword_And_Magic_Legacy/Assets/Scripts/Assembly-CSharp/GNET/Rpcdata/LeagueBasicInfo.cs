using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueBasicInfo : MarshalData
	{
		public long league_id;

		public Octets league_name;

		public Octets chairman_name;

		public ushort level;

		public ushort member_num;

		public uint development;

		public uint status;

		public byte camp_id;

		public LeagueBasicInfo()
		{
			league_id = 0L;
			league_name = new Octets();
			chairman_name = new Octets();
			level = 0;
			member_num = 0;
			development = 0u;
			status = 0u;
			camp_id = 0;
		}

		public override object Clone()
		{
			LeagueBasicInfo leagueBasicInfo = new LeagueBasicInfo();
			leagueBasicInfo.league_id = league_id;
			leagueBasicInfo.league_name = (Octets)league_name.Clone();
			leagueBasicInfo.chairman_name = (Octets)chairman_name.Clone();
			leagueBasicInfo.level = level;
			leagueBasicInfo.member_num = member_num;
			leagueBasicInfo.development = development;
			leagueBasicInfo.status = status;
			leagueBasicInfo.camp_id = camp_id;
			return leagueBasicInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(league_id);
			os.marshal(league_name);
			os.marshal(chairman_name);
			os.marshal(level);
			os.marshal(member_num);
			os.marshal(development);
			os.marshal(status);
			os.marshal(camp_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref league_id);
			os.unmarshal(league_name);
			os.unmarshal(chairman_name);
			os.unmarshal(ref level);
			os.unmarshal(ref member_num);
			os.unmarshal(ref development);
			os.unmarshal(ref status);
			os.unmarshal(ref camp_id);
			return os;
		}
	}
}
