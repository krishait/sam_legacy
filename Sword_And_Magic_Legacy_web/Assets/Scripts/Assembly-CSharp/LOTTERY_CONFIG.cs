using System.IO;

public class LOTTERY_CONFIG : DATA_CONFIG
{
	public class Award
	{
		public int group_id;

		public int type;

		public uint tid;

		public int num;

		public float prob;

		public int min_level_required;

		public int max_level_required;

		public int show_quality;

		public int effect_type;

		public uint broadcast_text_id;

		public uint prof_mask;

		public void load_data(BinaryReader br)
		{
			group_id = br.ReadInt32();
			type = br.ReadInt32();
			tid = br.ReadUInt32();
			num = br.ReadInt32();
			prob = br.ReadSingle();
			min_level_required = br.ReadInt32();
			max_level_required = br.ReadInt32();
			show_quality = br.ReadInt32();
			effect_type = br.ReadInt32();
			broadcast_text_id = br.ReadUInt32();
			prof_mask = br.ReadUInt32();
		}
	}

	public class ProfessionAward
	{
		public int prof_mask;

		public int award_first_one_time_id;

		public int award_firt_one_time_num;

		public void load_data(BinaryReader br)
		{
			prof_mask = br.ReadInt32();
			award_first_one_time_id = br.ReadInt32();
			award_firt_one_time_num = br.ReadInt32();
		}
	}

	public int require_level;

	public int lottery_type;

	public int cost_id;

	public int cost_one_time;

	public int cost_ten_time;

	public int fix_award_one_id1;

	public int fix_award_one_num1;

	public int fix_award_one_id2;

	public int fix_award_one_num2;

	public int fix_award_ten_id;

	public int fix_award_ten_num;

	public int one_times_limit;

	public int ten_times_limit;

	public ProfessionAward[] award_first_one_time = new ProfessionAward[6];

	public int award_first_ten_time_id;

	public int award_first_ten_time_num;

	public uint boardcast_text_id;

	public Award[] awards = new Award[400];

	public override void load_data(BinaryReader br)
	{
		require_level = br.ReadInt32();
		lottery_type = br.ReadInt32();
		cost_id = br.ReadInt32();
		cost_one_time = br.ReadInt32();
		cost_ten_time = br.ReadInt32();
		fix_award_one_id1 = br.ReadInt32();
		fix_award_one_num1 = br.ReadInt32();
		fix_award_one_id2 = br.ReadInt32();
		fix_award_one_num2 = br.ReadInt32();
		fix_award_ten_id = br.ReadInt32();
		fix_award_ten_num = br.ReadInt32();
		one_times_limit = br.ReadInt32();
		ten_times_limit = br.ReadInt32();
		for (int i = 0; i < award_first_one_time.Length; i++)
		{
			award_first_one_time[i] = new ProfessionAward();
			award_first_one_time[i].load_data(br);
		}
		award_first_ten_time_id = br.ReadInt32();
		award_first_ten_time_num = br.ReadInt32();
		boardcast_text_id = br.ReadUInt32();
		for (int j = 0; j < awards.Length; j++)
		{
			awards[j] = new Award();
			awards[j].load_data(br);
		}
	}
}
