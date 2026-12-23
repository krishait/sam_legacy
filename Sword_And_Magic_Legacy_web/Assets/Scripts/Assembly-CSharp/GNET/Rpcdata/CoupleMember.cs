using GNET.Common;

namespace GNET.Rpcdata
{
	public class CoupleMember : MarshalData
	{
		public long marry_id;

		public long husband;

		public long wife;

		public long remove_eng_timeout;

		public long remove_eng_sponser;

		public int wedding_index;

		public sbyte marry_status;

		public byte husband_level;

		public byte wife_level;

		public byte husband_prof;

		public byte wife_prof;

		public Octets husband_name;

		public Octets wife_name;

		public byte husband_gender;

		public byte wife_gender;

		public long divorce_timeout;

		public long divorce_sponser;

		public sbyte husband_first;

		public sbyte wife_first;

		public long husband_time;

		public long wife_time;

		public int intimacy;

		public int reserved0;

		public int reserved1;

		public int reserved2;

		public int reserved3;

		public CoupleMember()
		{
			marry_id = 0L;
			husband = 0L;
			wife = 0L;
			remove_eng_timeout = 0L;
			remove_eng_sponser = 0L;
			wedding_index = 0;
			marry_status = 0;
			husband_level = 0;
			wife_level = 0;
			husband_prof = 0;
			wife_prof = 0;
			husband_name = new Octets();
			wife_name = new Octets();
			husband_gender = 0;
			wife_gender = 0;
			divorce_timeout = 0L;
			divorce_sponser = 0L;
			husband_first = 0;
			wife_first = 0;
			husband_time = 0L;
			wife_time = 0L;
			intimacy = 0;
			reserved0 = 0;
			reserved1 = 0;
			reserved2 = 0;
			reserved3 = 0;
		}

		public override object Clone()
		{
			CoupleMember coupleMember = new CoupleMember();
			coupleMember.marry_id = marry_id;
			coupleMember.husband = husband;
			coupleMember.wife = wife;
			coupleMember.remove_eng_timeout = remove_eng_timeout;
			coupleMember.remove_eng_sponser = remove_eng_sponser;
			coupleMember.wedding_index = wedding_index;
			coupleMember.marry_status = marry_status;
			coupleMember.husband_level = husband_level;
			coupleMember.wife_level = wife_level;
			coupleMember.husband_prof = husband_prof;
			coupleMember.wife_prof = wife_prof;
			coupleMember.husband_name = (Octets)husband_name.Clone();
			coupleMember.wife_name = (Octets)wife_name.Clone();
			coupleMember.husband_gender = husband_gender;
			coupleMember.wife_gender = wife_gender;
			coupleMember.divorce_timeout = divorce_timeout;
			coupleMember.divorce_sponser = divorce_sponser;
			coupleMember.husband_first = husband_first;
			coupleMember.wife_first = wife_first;
			coupleMember.husband_time = husband_time;
			coupleMember.wife_time = wife_time;
			coupleMember.intimacy = intimacy;
			coupleMember.reserved0 = reserved0;
			coupleMember.reserved1 = reserved1;
			coupleMember.reserved2 = reserved2;
			coupleMember.reserved3 = reserved3;
			return coupleMember;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(marry_id);
			os.marshal(husband);
			os.marshal(wife);
			os.marshal(remove_eng_timeout);
			os.marshal(remove_eng_sponser);
			os.marshal(wedding_index);
			os.marshal(marry_status);
			os.marshal(husband_level);
			os.marshal(wife_level);
			os.marshal(husband_prof);
			os.marshal(wife_prof);
			os.marshal(husband_name);
			os.marshal(wife_name);
			os.marshal(husband_gender);
			os.marshal(wife_gender);
			os.marshal(divorce_timeout);
			os.marshal(divorce_sponser);
			os.marshal(husband_first);
			os.marshal(wife_first);
			os.marshal(husband_time);
			os.marshal(wife_time);
			os.marshal(intimacy);
			os.marshal(reserved0);
			os.marshal(reserved1);
			os.marshal(reserved2);
			os.marshal(reserved3);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref marry_id);
			os.unmarshal(ref husband);
			os.unmarshal(ref wife);
			os.unmarshal(ref remove_eng_timeout);
			os.unmarshal(ref remove_eng_sponser);
			os.unmarshal(ref wedding_index);
			os.unmarshal(ref marry_status);
			os.unmarshal(ref husband_level);
			os.unmarshal(ref wife_level);
			os.unmarshal(ref husband_prof);
			os.unmarshal(ref wife_prof);
			os.unmarshal(husband_name);
			os.unmarshal(wife_name);
			os.unmarshal(ref husband_gender);
			os.unmarshal(ref wife_gender);
			os.unmarshal(ref divorce_timeout);
			os.unmarshal(ref divorce_sponser);
			os.unmarshal(ref husband_first);
			os.unmarshal(ref wife_first);
			os.unmarshal(ref husband_time);
			os.unmarshal(ref wife_time);
			os.unmarshal(ref intimacy);
			os.unmarshal(ref reserved0);
			os.unmarshal(ref reserved1);
			os.unmarshal(ref reserved2);
			os.unmarshal(ref reserved3);
			return os;
		}
	}
}
