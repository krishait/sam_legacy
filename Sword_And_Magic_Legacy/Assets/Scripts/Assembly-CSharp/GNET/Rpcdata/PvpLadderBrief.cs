using GNET.Common;

namespace GNET.Rpcdata
{
	public class PvpLadderBrief : MarshalData
	{
		public byte level;

		public uint fight_value;

		public byte gender;

		public Octets league_name;

		public PvpLadderBrief()
		{
			level = 0;
			fight_value = 0u;
			gender = 0;
			league_name = new Octets();
		}

		public override object Clone()
		{
			PvpLadderBrief pvpLadderBrief = new PvpLadderBrief();
			pvpLadderBrief.level = level;
			pvpLadderBrief.fight_value = fight_value;
			pvpLadderBrief.gender = gender;
			pvpLadderBrief.league_name = (Octets)league_name.Clone();
			return pvpLadderBrief;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(level);
			os.marshal(fight_value);
			os.marshal(gender);
			os.marshal(league_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref level);
			os.unmarshal(ref fight_value);
			os.unmarshal(ref gender);
			os.unmarshal(league_name);
			return os;
		}
	}
}
