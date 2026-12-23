using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueApplyInfo : MarshalData
	{
		public long roleid;

		public byte gender;

		public ushort level;

		public byte prof;

		public uint fight_value;

		public Octets name;

		public long apply_time;

		public int reserved0;

		public int reserved1;

		public LeagueApplyInfo()
		{
			roleid = 0L;
			gender = 0;
			level = 0;
			prof = 0;
			fight_value = 0u;
			name = new Octets();
			apply_time = 0L;
			reserved0 = 0;
			reserved1 = 0;
		}

		public override object Clone()
		{
			LeagueApplyInfo leagueApplyInfo = new LeagueApplyInfo();
			leagueApplyInfo.roleid = roleid;
			leagueApplyInfo.gender = gender;
			leagueApplyInfo.level = level;
			leagueApplyInfo.prof = prof;
			leagueApplyInfo.fight_value = fight_value;
			leagueApplyInfo.name = (Octets)name.Clone();
			leagueApplyInfo.apply_time = apply_time;
			leagueApplyInfo.reserved0 = reserved0;
			leagueApplyInfo.reserved1 = reserved1;
			return leagueApplyInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(gender);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(fight_value);
			os.marshal(name);
			os.marshal(apply_time);
			os.marshal(reserved0);
			os.marshal(reserved1);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref gender);
			os.unmarshal(ref level);
			os.unmarshal(ref prof);
			os.unmarshal(ref fight_value);
			os.unmarshal(name);
			os.unmarshal(ref apply_time);
			os.unmarshal(ref reserved0);
			os.unmarshal(ref reserved1);
			return os;
		}
	}
}
