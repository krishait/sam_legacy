using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueMemberInfo : MarshalData
	{
		public long roleid;

		public byte gender;

		public ushort level;

		public byte prof;

		public long league_join_time;

		public long offline_time;

		public byte caste;

		public uint status;

		public Octets name;

		public Octets comment;

		public uint contribution;

		public uint contribution_total;

		public uint fight_value;

		public int reserved1;

		public LeagueMemberInfo()
		{
			roleid = 0L;
			gender = 0;
			level = 0;
			prof = 0;
			league_join_time = 0L;
			offline_time = 0L;
			caste = 0;
			status = 0u;
			name = new Octets();
			comment = new Octets();
			contribution = 0u;
			contribution_total = 0u;
			fight_value = 0u;
			reserved1 = 0;
		}

		public override object Clone()
		{
			LeagueMemberInfo leagueMemberInfo = new LeagueMemberInfo();
			leagueMemberInfo.roleid = roleid;
			leagueMemberInfo.gender = gender;
			leagueMemberInfo.level = level;
			leagueMemberInfo.prof = prof;
			leagueMemberInfo.league_join_time = league_join_time;
			leagueMemberInfo.offline_time = offline_time;
			leagueMemberInfo.caste = caste;
			leagueMemberInfo.status = status;
			leagueMemberInfo.name = (Octets)name.Clone();
			leagueMemberInfo.comment = (Octets)comment.Clone();
			leagueMemberInfo.contribution = contribution;
			leagueMemberInfo.contribution_total = contribution_total;
			leagueMemberInfo.fight_value = fight_value;
			leagueMemberInfo.reserved1 = reserved1;
			return leagueMemberInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(gender);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(league_join_time);
			os.marshal(offline_time);
			os.marshal(caste);
			os.marshal(status);
			os.marshal(name);
			os.marshal(comment);
			os.marshal(contribution);
			os.marshal(contribution_total);
			os.marshal(fight_value);
			os.marshal(reserved1);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref gender);
			os.unmarshal(ref level);
			os.unmarshal(ref prof);
			os.unmarshal(ref league_join_time);
			os.unmarshal(ref offline_time);
			os.unmarshal(ref caste);
			os.unmarshal(ref status);
			os.unmarshal(name);
			os.unmarshal(comment);
			os.unmarshal(ref contribution);
			os.unmarshal(ref contribution_total);
			os.unmarshal(ref fight_value);
			os.unmarshal(ref reserved1);
			return os;
		}
	}
}
