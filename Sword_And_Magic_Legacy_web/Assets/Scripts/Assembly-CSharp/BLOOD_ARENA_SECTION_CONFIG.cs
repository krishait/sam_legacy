using System.IO;

public class BLOOD_ARENA_SECTION_CONFIG : DATA_CONFIG
{
	public struct award_infos
	{
		public int award_type;

		public int award_item_tid;

		public int award_item_num;
	}

	public struct Buff_Cumulative
	{
		public int id;

		public int weight;

		public int price;
	}

	public int[] token_num_per_player = new int[3];

	public int dmg_percent;

	public int defense_percent;

	public int hp_percent;

	public int wipeout_cost_bindcash;

	public int award_num;

	public award_infos[] awards = new award_infos[4];

	public int buff_cumulative_num;

	public int buff_non_cumulative_num;

	private Buff_Cumulative[] cumulative_buffs = new Buff_Cumulative[10];

	private Buff_Cumulative[] noncumulative_buffs = new Buff_Cumulative[10];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < token_num_per_player.Length; i++)
		{
			token_num_per_player[i] = br.ReadInt32();
		}
		dmg_percent = br.ReadInt32();
		defense_percent = br.ReadInt32();
		hp_percent = br.ReadInt32();
		wipeout_cost_bindcash = br.ReadInt32();
		award_num = br.ReadInt32();
		for (int j = 0; j < awards.Length; j++)
		{
			awards[j].award_type = br.ReadInt32();
			awards[j].award_item_tid = br.ReadInt32();
			awards[j].award_item_num = br.ReadInt32();
		}
		buff_cumulative_num = br.ReadInt32();
		buff_non_cumulative_num = br.ReadInt32();
		for (int k = 0; k < cumulative_buffs.Length; k++)
		{
			cumulative_buffs[k].id = br.ReadInt32();
			cumulative_buffs[k].weight = br.ReadInt32();
			cumulative_buffs[k].price = br.ReadInt32();
		}
		for (int l = 0; l < noncumulative_buffs.Length; l++)
		{
			noncumulative_buffs[l].id = br.ReadInt32();
			noncumulative_buffs[l].weight = br.ReadInt32();
			noncumulative_buffs[l].price = br.ReadInt32();
		}
	}
}
