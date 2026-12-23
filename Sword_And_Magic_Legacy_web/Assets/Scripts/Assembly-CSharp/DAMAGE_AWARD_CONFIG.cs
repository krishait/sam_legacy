using System.IO;

public class DAMAGE_AWARD_CONFIG : DATA_CONFIG
{
	public class ConfigData
	{
		public class AwardItemData
		{
			public int tid;

			public int count;
		}

		public int rank_max;

		public AwardItemData[] awardItem = new AwardItemData[2];
	}

	public int award_mail_tid;

	public ConfigData[] awardTier = new ConfigData[16];

	public override void load_data(BinaryReader br)
	{
		award_mail_tid = br.ReadInt32();
		for (int i = 0; i < awardTier.Length; i++)
		{
			awardTier[i] = new ConfigData();
			awardTier[i].rank_max = br.ReadInt32();
			for (int j = 0; j < awardTier[i].awardItem.Length; j++)
			{
				awardTier[i].awardItem[j] = new ConfigData.AwardItemData();
				awardTier[i].awardItem[j].tid = br.ReadInt32();
				awardTier[i].awardItem[j].count = br.ReadInt32();
			}
		}
	}
}
