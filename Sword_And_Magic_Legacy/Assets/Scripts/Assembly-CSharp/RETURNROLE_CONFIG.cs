using System.IO;

public class RETURNROLE_CONFIG : DATA_CONFIG
{
	public class award_bracket
	{
		public int mail_num;

		public long[] mail_ids = new long[10];

		public void load_data(BinaryReader br)
		{
			mail_num = br.ReadInt32();
			for (int i = 0; i < mail_ids.Length; i++)
			{
				mail_ids[i] = br.ReadInt64();
			}
		}
	}

	public int days;

	public int level;

	public int interval;

	public int last;

	public int title_id;

	public int bind_times;

	public int bound_times;

	public int bind_award;

	public int bound_award;

	public int charge_award_self;

	public int charge_award_partner;

	public long return_end_mail;

	public long charge_mail;

	public int level_breacket;

	public int[] level_list = new int[5];

	public int time_bracket;

	public award_bracket[][] award_breackets;

	public override void load_data(BinaryReader br)
	{
		days = br.ReadInt32();
		level = br.ReadInt32();
		interval = br.ReadInt32();
		last = br.ReadInt32();
		title_id = br.ReadInt32();
		bind_times = br.ReadInt32();
		bound_times = br.ReadInt32();
		bound_award = br.ReadInt32();
		charge_award_self = br.ReadInt32();
		charge_award_partner = br.ReadInt32();
		return_end_mail = br.ReadInt64();
		charge_mail = br.ReadInt64();
		level_breacket = br.ReadInt32();
		for (int i = 0; i < level_list.Length; i++)
		{
			level_list[i] = br.ReadInt32();
		}
		time_bracket = br.ReadInt32();
		award_breackets = new award_bracket[5][];
		for (int j = 0; j < award_breackets.Length; j++)
		{
			award_breackets[j] = new award_bracket[5];
			for (int k = 0; k < award_breackets[j].Length; k++)
			{
				award_breackets[j][k] = new award_bracket();
				award_breackets[j][k].load_data(br);
			}
		}
	}
}
