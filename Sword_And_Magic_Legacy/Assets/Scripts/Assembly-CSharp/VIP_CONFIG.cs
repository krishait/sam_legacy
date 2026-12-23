using System.IO;

public class VIP_CONFIG : DATA_CONFIG
{
	public class VipData
	{
		public int need_charge;

		public int portrait_path;

		public float auction_tax;

		public int max_dungeon_buy_times;

		public int hell_instance_reset_time;

		public int inferno_instance_reset_time;

		public int max_challenge_tower_buy_time;

		public int max_vital_buy_times;

		public int max_midas_times;

		public int award_title_id;

		public int donation_1;

		public int donation_2;

		public int donation_3;

		public int max_fatigue_clear_times;

		public float fatigue_exp_ratio;

		public float fatigue_money_ratio;

		public float fatigue_drop_ratio;

		public int award_content_id;

		public int award_gift_price;

		public int award_gift_original_price;

		public int treasure_task_wipeout;

		public float bounty_exp_ratio;

		public float compensate_ext_ratio;

		public int friends_max;

		public int wipeout_blood;
	}

	public VipData[] level_conf = new VipData[21];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < level_conf.Length; i++)
		{
			level_conf[i] = new VipData();
			level_conf[i].need_charge = br.ReadInt32();
			level_conf[i].portrait_path = br.ReadInt32();
			level_conf[i].auction_tax = br.ReadSingle();
			level_conf[i].max_dungeon_buy_times = br.ReadInt32();
			level_conf[i].hell_instance_reset_time = br.ReadInt32();
			level_conf[i].inferno_instance_reset_time = br.ReadInt32();
			level_conf[i].max_challenge_tower_buy_time = br.ReadInt32();
			level_conf[i].max_vital_buy_times = br.ReadInt32();
			level_conf[i].max_midas_times = br.ReadInt32();
			level_conf[i].award_title_id = br.ReadInt32();
			level_conf[i].donation_1 = br.ReadInt32();
			level_conf[i].donation_2 = br.ReadInt32();
			level_conf[i].donation_3 = br.ReadInt32();
			level_conf[i].max_fatigue_clear_times = br.ReadInt32();
			level_conf[i].fatigue_exp_ratio = br.ReadSingle();
			level_conf[i].fatigue_money_ratio = br.ReadSingle();
			level_conf[i].fatigue_drop_ratio = br.ReadSingle();
			level_conf[i].award_content_id = br.ReadInt32();
			level_conf[i].award_gift_price = br.ReadInt32();
			level_conf[i].award_gift_original_price = br.ReadInt32();
			level_conf[i].treasure_task_wipeout = br.ReadInt32();
			level_conf[i].bounty_exp_ratio = br.ReadSingle();
			level_conf[i].compensate_ext_ratio = br.ReadSingle();
			level_conf[i].friends_max = br.ReadInt32();
			level_conf[i].wipeout_blood = br.ReadInt32();
		}
	}
}
