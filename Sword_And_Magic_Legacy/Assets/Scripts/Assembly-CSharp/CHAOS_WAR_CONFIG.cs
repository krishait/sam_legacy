using System.IO;

public class CHAOS_WAR_CONFIG : DATA_CONFIG
{
	public struct AwardInfo
	{
		public int threshold;

		public int award_chaos_war_item_num;

		public int award_item_tid;

		public int award_item_num;
	}

	public int instance_tid;

	public int chaos_war_item_tid;

	public int chaos_war_item_max_num;

	public AwardInfo[] awardInfos = new AwardInfo[5];

	public override void load_data(BinaryReader br)
	{
		instance_tid = br.ReadInt32();
		chaos_war_item_tid = br.ReadInt32();
		chaos_war_item_max_num = br.ReadInt32();
		for (int i = 0; i < awardInfos.Length; i++)
		{
			awardInfos[i].threshold = br.ReadInt32();
			awardInfos[i].award_chaos_war_item_num = br.ReadInt32();
			awardInfos[i].award_item_tid = br.ReadInt32();
			awardInfos[i].award_item_num = br.ReadInt32();
		}
	}
}
