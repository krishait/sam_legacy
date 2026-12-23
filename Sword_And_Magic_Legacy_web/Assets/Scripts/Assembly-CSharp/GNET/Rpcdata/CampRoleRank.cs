using GNET.Common;

namespace GNET.Rpcdata
{
	public class CampRoleRank : MarshalData
	{
		public byte rank;

		public byte camp_id;

		public byte prof;

		public byte gender;

		public Octets name;

		public int score;

		public CampRoleRank()
		{
			rank = 0;
			camp_id = 0;
			prof = 0;
			gender = 0;
			name = new Octets();
			score = 0;
		}

		public override object Clone()
		{
			CampRoleRank campRoleRank = new CampRoleRank();
			campRoleRank.rank = rank;
			campRoleRank.camp_id = camp_id;
			campRoleRank.prof = prof;
			campRoleRank.gender = gender;
			campRoleRank.name = (Octets)name.Clone();
			campRoleRank.score = score;
			return campRoleRank;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(rank);
			os.marshal(camp_id);
			os.marshal(prof);
			os.marshal(gender);
			os.marshal(name);
			os.marshal(score);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref rank);
			os.unmarshal(ref camp_id);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			os.unmarshal(name);
			os.unmarshal(ref score);
			return os;
		}
	}
}
