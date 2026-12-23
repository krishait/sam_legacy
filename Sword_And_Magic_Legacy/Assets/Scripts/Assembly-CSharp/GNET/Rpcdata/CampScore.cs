using GNET.Common;

namespace GNET.Rpcdata
{
	public class CampScore : MarshalData
	{
		public byte camp_id;

		public uint camp_score;

		public uint wood_score;

		public uint mine_score;

		public uint fruit_score;

		public uint boom;

		public CampScore()
		{
			camp_id = 0;
			camp_score = 0u;
			wood_score = 0u;
			mine_score = 0u;
			fruit_score = 0u;
			boom = 0u;
		}

		public override object Clone()
		{
			CampScore campScore = new CampScore();
			campScore.camp_id = camp_id;
			campScore.camp_score = camp_score;
			campScore.wood_score = wood_score;
			campScore.mine_score = mine_score;
			campScore.fruit_score = fruit_score;
			campScore.boom = boom;
			return campScore;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(camp_id);
			os.marshal(camp_score);
			os.marshal(wood_score);
			os.marshal(mine_score);
			os.marshal(fruit_score);
			os.marshal(boom);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref camp_id);
			os.unmarshal(ref camp_score);
			os.unmarshal(ref wood_score);
			os.unmarshal(ref mine_score);
			os.unmarshal(ref fruit_score);
			os.unmarshal(ref boom);
			return os;
		}
	}
}
