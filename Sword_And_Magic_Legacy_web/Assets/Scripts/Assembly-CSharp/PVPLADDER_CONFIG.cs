using System.IO;

public class PVPLADDER_CONFIG : DATA_CONFIG
{
	public struct PVPLadderData
	{
		public int rank_limit;

		public int daily_award_cash;

		public int daily_award_token;

		public float rise_award_cash_rate;

		public int shadow_id;

		public int prof;

		public int level;

		public int fight_value;

		public int gender;
	}

	public PVPLadderData[] dataArray = new PVPLadderData[30];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < dataArray.Length; i++)
		{
			dataArray[i].rank_limit = br.ReadInt32();
			dataArray[i].daily_award_cash = br.ReadInt32();
			dataArray[i].daily_award_token = br.ReadInt32();
			dataArray[i].rise_award_cash_rate = br.ReadSingle();
			dataArray[i].shadow_id = br.ReadInt32();
			dataArray[i].prof = br.ReadInt32();
			dataArray[i].level = br.ReadInt32();
			dataArray[i].fight_value = br.ReadInt32();
			dataArray[i].gender = br.ReadInt32();
		}
	}

	public int GetNewHighRankAward(int highRank, int newHighRank)
	{
		if (highRank <= newHighRank || dataArray == null)
		{
			return 0;
		}
		float num = 0f;
		int num2 = dataArray.Length;
		if (dataArray[num2 - 1].rank_limit < newHighRank)
		{
			return 0;
		}
		for (int num3 = num2 - 1; num3 >= 0; num3--)
		{
			int num4 = ((num3 != 0) ? dataArray[num3 - 1].rank_limit : 0);
			int rank_limit = dataArray[num3].rank_limit;
			if ((highRank > num4 && highRank <= rank_limit) || highRank > dataArray[num2 - 1].rank_limit)
			{
				for (int num5 = num3; num5 >= 0; num5--)
				{
					int num6 = ((num5 != 0) ? dataArray[num5 - 1].rank_limit : 0);
					int rank_limit2 = dataArray[num5].rank_limit;
					if (newHighRank > num6 && newHighRank <= rank_limit2)
					{
						if (highRank > num6 && highRank <= rank_limit2)
						{
							float num7 = (float)(highRank - newHighRank) * dataArray[num5].rise_award_cash_rate;
							num = ((!(num7 > 0f)) ? num : (num + num7));
						}
						else
						{
							float num8 = (float)(rank_limit2 - newHighRank + 1) * dataArray[num5].rise_award_cash_rate;
							num = ((!(num8 > 0f)) ? num : (num + num8));
						}
						break;
					}
					if (highRank > num6 && highRank <= rank_limit2)
					{
						float num9 = (float)(highRank - num6 - 1) * dataArray[num5].rise_award_cash_rate;
						num = ((!(num9 > 0f)) ? num : (num + num9));
					}
					else
					{
						float num10 = (float)(rank_limit2 - num6) * dataArray[num5].rise_award_cash_rate;
						num = ((!(num10 > 0f)) ? num : (num + num10));
					}
				}
				break;
			}
		}
		if (num > 0f && num < 1f)
		{
			num = 1f;
		}
		return (int)num;
	}

	public int GetCurIndex(int lv)
	{
		for (int i = 0; i < dataArray.Length; i++)
		{
			if (lv <= dataArray[i].rank_limit)
			{
				return i;
			}
		}
		return -1;
	}
}
