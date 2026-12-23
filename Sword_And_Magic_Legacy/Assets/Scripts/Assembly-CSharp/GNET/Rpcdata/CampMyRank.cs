using GNET.Common;

namespace GNET.Rpcdata
{
	public class CampMyRank : MarshalData
	{
		public byte rank;

		public int score;

		public CampMyRank()
		{
			rank = 0;
			score = 0;
		}

		public override object Clone()
		{
			CampMyRank campMyRank = new CampMyRank();
			campMyRank.rank = rank;
			campMyRank.score = score;
			return campMyRank;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(rank);
			os.marshal(score);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref rank);
			os.unmarshal(ref score);
			return os;
		}
	}
}
