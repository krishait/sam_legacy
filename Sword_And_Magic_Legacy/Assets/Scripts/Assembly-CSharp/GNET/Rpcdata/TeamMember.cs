using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamMember : MarshalData
	{
		public long roleid;

		public Octets name;

		public byte gender;

		public byte prof;

		public byte level;

		public ushort skin_id;

		public RoleItem weapon;

		public long league_id;

		public int line_id;

		public TeamMember()
		{
			roleid = 0L;
			name = new Octets();
			gender = 0;
			prof = 0;
			level = 0;
			skin_id = 0;
			weapon = new RoleItem();
			league_id = 0L;
			line_id = 0;
		}

		public override object Clone()
		{
			TeamMember teamMember = new TeamMember();
			teamMember.roleid = roleid;
			teamMember.name = (Octets)name.Clone();
			teamMember.gender = gender;
			teamMember.prof = prof;
			teamMember.level = level;
			teamMember.skin_id = skin_id;
			teamMember.weapon = (RoleItem)weapon.Clone();
			teamMember.league_id = league_id;
			teamMember.line_id = line_id;
			return teamMember;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(gender);
			os.marshal(prof);
			os.marshal(level);
			os.marshal(skin_id);
			os.marshal(weapon);
			os.marshal(league_id);
			os.marshal(line_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref gender);
			os.unmarshal(ref prof);
			os.unmarshal(ref level);
			os.unmarshal(ref skin_id);
			os.unmarshal(weapon);
			os.unmarshal(ref league_id);
			os.unmarshal(ref line_id);
			return os;
		}
	}
}
