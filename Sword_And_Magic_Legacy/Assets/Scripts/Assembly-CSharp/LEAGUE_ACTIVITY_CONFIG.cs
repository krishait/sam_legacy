using System.IO;

public class LEAGUE_ACTIVITY_CONFIG : DATA_CONFIG
{
	public class LeagueBoss
	{
		public uint mine_id;

		public uint boss_id;

		public int call_times_per_week;

		public int cost_kp;

		public int cost_league_repu_money;

		public uint guide_task_id;

		public int boss_war_time;

		public void load_data(BinaryReader br)
		{
			mine_id = br.ReadUInt32();
			boss_id = br.ReadUInt32();
			call_times_per_week = br.ReadInt32();
			cost_kp = br.ReadInt32();
			cost_league_repu_money = br.ReadInt32();
			guide_task_id = br.ReadUInt32();
			boss_war_time = br.ReadInt32();
		}
	}

	public WEEKDAY_TIME freewar_start_time;

	public WEEKDAY_TIME freewar_end_time;

	public int freewar_buff_task_id;

	public int freewar_exp_task_id;

	public int freewar_exp_task_deliver_interval;

	public WEEKDAY_TIME banquet_start_time;

	public WEEKDAY_TIME banquet_end_time;

	public WEEKDAY_TIME banquet_start_time1;

	public WEEKDAY_TIME banquet_end_time1;

	public int banquet_task_id;

	public int banquet_task_deliver_interval;

	public uint banquet_level_max;

	public uint banquet_levelup_cash_required;

	public float banquet_levelup_exp_enhance_ratio;

	public float luxurious_banquet_exp_enhance_ratio;

	public int[] freewar_start_week;

	public int purgatory_war_start_weekday;

	public int banquet_donate_reputation_id;

	public int banquet_donate_reputation_num;

	public int banquet_donate_exp;

	public LeagueBoss[] arr_league_boss = new LeagueBoss[3];

	public int[] free_war_award_kp = new int[4];

	public int free_war_award_threshold;

	private const int FREE_WAR_WEEKDAYS = 2;

	public override void load_data(BinaryReader br)
	{
		freewar_start_time = default(WEEKDAY_TIME);
		freewar_start_time.load_data(br);
		freewar_end_time = default(WEEKDAY_TIME);
		freewar_end_time.load_data(br);
		freewar_buff_task_id = br.ReadInt32();
		freewar_exp_task_id = br.ReadInt32();
		freewar_exp_task_deliver_interval = br.ReadInt32();
		banquet_start_time = default(WEEKDAY_TIME);
		banquet_start_time.load_data(br);
		banquet_end_time = default(WEEKDAY_TIME);
		banquet_end_time.load_data(br);
		banquet_start_time1 = default(WEEKDAY_TIME);
		banquet_start_time1.load_data(br);
		banquet_end_time1 = default(WEEKDAY_TIME);
		banquet_end_time1.load_data(br);
		banquet_task_id = br.ReadInt32();
		banquet_task_deliver_interval = br.ReadInt32();
		banquet_level_max = br.ReadUInt32();
		banquet_levelup_cash_required = br.ReadUInt32();
		banquet_levelup_exp_enhance_ratio = br.ReadSingle();
		luxurious_banquet_exp_enhance_ratio = br.ReadSingle();
		freewar_start_week = new int[2];
		for (int i = 0; i < 2; i++)
		{
			freewar_start_week[i] = br.ReadInt32();
		}
		purgatory_war_start_weekday = br.ReadInt32();
		banquet_donate_reputation_id = br.ReadInt32();
		banquet_donate_reputation_num = br.ReadInt32();
		banquet_donate_exp = br.ReadInt32();
		for (int j = 0; j < arr_league_boss.Length; j++)
		{
			arr_league_boss[j] = new LeagueBoss();
			arr_league_boss[j].load_data(br);
		}
		for (int k = 0; k < free_war_award_kp.Length; k++)
		{
			free_war_award_kp[k] = br.ReadInt32();
		}
		free_war_award_threshold = br.ReadInt32();
	}
}
