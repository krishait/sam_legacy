using GNET.Common;

namespace GNET.Rpcdata
{
	public class SpreadMember : MarshalData
	{
		public long roleid;

		public Octets name;

		public byte level;

		public int vip_level;

		public int timeout;

		public long award_status;

		public byte prof;

		public byte gender;

		public SpreadMember()
		{
			roleid = 0L;
			name = new Octets();
			level = 0;
			vip_level = 0;
			timeout = 0;
			award_status = 0L;
			prof = 0;
			gender = 0;
		}

		public override object Clone()
		{
			SpreadMember spreadMember = new SpreadMember();
			spreadMember.roleid = roleid;
			spreadMember.name = (Octets)name.Clone();
			spreadMember.level = level;
			spreadMember.vip_level = vip_level;
			spreadMember.timeout = timeout;
			spreadMember.award_status = award_status;
			spreadMember.prof = prof;
			spreadMember.gender = gender;
			return spreadMember;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(level);
			os.marshal(vip_level);
			os.marshal(timeout);
			os.marshal(award_status);
			os.marshal(prof);
			os.marshal(gender);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref level);
			os.unmarshal(ref vip_level);
			os.unmarshal(ref timeout);
			os.unmarshal(ref award_status);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			return os;
		}
	}
}
