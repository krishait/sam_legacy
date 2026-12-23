using System.IO;

public class LEAGUE_CONFIG : DATA_CONFIG
{
	public class leave_cost_reputation
	{
		public uint id;

		public float ratio;
	}

	public class league_level_up
	{
		public class require_repu
		{
			public int id;

			public int value;
		}

		public require_repu[] require_repus = new require_repu[3];

		public uint caste_2_num;

		public uint caste_3_num;

		public uint caste_4_num;

		public uint member_num;

		public uint reserve_num;

		public void load_data(BinaryReader br)
		{
			for (int i = 0; i < require_repus.Length; i++)
			{
				require_repus[i] = new require_repu();
				require_repus[i].id = br.ReadInt32();
				require_repus[i].value = br.ReadInt32();
			}
			caste_2_num = br.ReadUInt32();
			caste_3_num = br.ReadUInt32();
			caste_4_num = br.ReadUInt32();
			member_num = br.ReadUInt32();
			reserve_num = br.ReadUInt32();
		}
	}

	public class cash_create_init_repu
	{
		public int id;

		public int value;
	}

	public class league_skill
	{
		public uint skill_id;

		public uint buff_id;

		public int require_league_caste;
	}

	public class league_caste_skill_item
	{
		public int item_num;

		public int league_repu;
	}

	public uint create_require_player_level;

	public uint create_require_money;

	public uint create_require_cash;

	public leave_cost_reputation[] active_reputations = new leave_cost_reputation[2];

	public leave_cost_reputation[] leave_reputations = new leave_cost_reputation[2];

	public league_level_up[] league_level_ups = new league_level_up[20];

	public uint cash_create_init_level;

	public cash_create_init_repu[] cash_init_repu = new cash_create_init_repu[2];

	public uint auto_become_regular_mem_con;

	public league_skill[] league_skills = new league_skill[7];

	public int[] league_level_skill_level_max = new int[20];

	public int caste_skill_item_id;

	public league_caste_skill_item[] league_caste_skill_items = new league_caste_skill_item[5];

	public int chairman_offline_days;

	public int[] impeach_caste_modules = new int[6];

	public override void load_data(BinaryReader br)
	{
		create_require_player_level = br.ReadUInt32();
		create_require_money = br.ReadUInt32();
		create_require_cash = br.ReadUInt32();
		for (int i = 0; i < active_reputations.Length; i++)
		{
			active_reputations[i] = new leave_cost_reputation();
			active_reputations[i].id = br.ReadUInt32();
			active_reputations[i].ratio = br.ReadSingle();
		}
		for (int j = 0; j < leave_reputations.Length; j++)
		{
			leave_reputations[j] = new leave_cost_reputation();
			leave_reputations[j].id = br.ReadUInt32();
			leave_reputations[j].ratio = br.ReadSingle();
		}
		for (int k = 0; k < league_level_ups.Length; k++)
		{
			league_level_ups[k] = new league_level_up();
			league_level_ups[k].load_data(br);
		}
		cash_create_init_level = br.ReadUInt32();
		for (int l = 0; l < cash_init_repu.Length; l++)
		{
			cash_init_repu[l] = new cash_create_init_repu();
			cash_init_repu[l].id = br.ReadInt32();
			cash_init_repu[l].value = br.ReadInt32();
		}
		auto_become_regular_mem_con = br.ReadUInt32();
		for (int m = 0; m < league_skills.Length; m++)
		{
			league_skills[m] = new league_skill();
			league_skills[m].skill_id = br.ReadUInt32();
			league_skills[m].buff_id = br.ReadUInt32();
			league_skills[m].require_league_caste = br.ReadInt32();
		}
		for (int n = 0; n < league_level_skill_level_max.Length; n++)
		{
			league_level_skill_level_max[n] = br.ReadInt32();
		}
		caste_skill_item_id = br.ReadInt32();
		for (int num = 0; num < league_caste_skill_items.Length; num++)
		{
			league_caste_skill_items[num] = new league_caste_skill_item();
			league_caste_skill_items[num].item_num = br.ReadInt32();
			league_caste_skill_items[num].league_repu = br.ReadInt32();
		}
		chairman_offline_days = br.ReadInt32();
		for (int num2 = 0; num2 < impeach_caste_modules.Length; num2++)
		{
			impeach_caste_modules[num2] = br.ReadInt32();
		}
	}
}
