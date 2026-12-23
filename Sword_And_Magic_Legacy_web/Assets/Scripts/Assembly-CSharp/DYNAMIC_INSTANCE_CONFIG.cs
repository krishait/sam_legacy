using System.IO;

public class DYNAMIC_INSTANCE_CONFIG : DATA_CONFIG
{
	public enum InstanceStarEvaType
	{
		INSTANCE_STAR_EVA_DYING_TIMES = 0,
		INSTANCE_STAR_EVA_TIME_LIMIT = 1,
		INSTANCE_STAR_EVA_HURT = 2
	}

	public class PremiseDungeon
	{
		public int premise_dungeon_id;

		public int premise_dungeon_score;

		public void load_data(BinaryReader br)
		{
			premise_dungeon_id = br.ReadInt32();
			premise_dungeon_score = br.ReadInt32();
		}
	}

	public class PremiseItem
	{
		public int id;

		public int count;

		public int cost;

		public void load_data(BinaryReader br)
		{
			id = br.ReadInt32();
			count = br.ReadInt32();
			cost = br.ReadInt32();
		}
	}

	public class EvaEntry
	{
		public int eva_type;

		public int eva_param;

		public void load_data(BinaryReader br)
		{
			eva_type = br.ReadInt32();
			eva_param = br.ReadInt32();
		}
	}

	public class InstanceEvaluate
	{
		public struct eva_item
		{
			public int eva_item_tid;

			public int eva_item_count;
		}

		public int eva_exp;

		public int eva_money;

		public int repuId;

		public int repuAmount;

		public eva_item[] evaItems = new eva_item[3];

		public void load_data(BinaryReader br)
		{
			eva_exp = br.ReadInt32();
			eva_money = br.ReadInt32();
			repuId = br.ReadInt32();
			repuAmount = br.ReadInt32();
			for (int i = 0; i < evaItems.Length; i++)
			{
				evaItems[i].eva_item_tid = br.ReadInt32();
				evaItems[i].eva_item_count = br.ReadInt32();
			}
		}
	}

	public class RewardItem
	{
		public uint tid;

		public int count;
	}

	public struct TimeStruct
	{
		public int year;

		public int month;

		public int day;

		public int hour;

		public int min;

		public int wday;
	}

	public struct TowerMonsterData
	{
		public uint monster_pack_id;

		public int monster_id;
	}

	public int type;

	public int difficulty;

	public int battle_config_id;

	public int level_mode;

	public int id_instance;

	public int league_occupy_inst_id;

	public uint level;

	public uint auto_modify_level;

	public uint enter_no_loading;

	public uint leave_no_loading;

	public float born_valid_radius;

	public uint can_ride;

	public uint can_fly;

	public int resurrect_wait_seconds;

	public int start_battle_wait_seconds;

	public uint force_dead_leave_inst;

	public int last_seconds;

	public uint win_kill_monster_id;

	public int create_control_id;

	public uint born_place_monster_id;

	public uint resurrent_place_monster_id;

	public uint commander_monster_id;

	public uint auto_task;

	public uint task_on_first_enter;

	public uint count_down_on_finish;

	public uint dungeon_type;

	public int min_team_members;

	public int max_team_members;

	public uint daily_limit;

	public int shared_copy_id;

	public uint copy_wipeout_id;

	public WEEKDAY_TIME daily_limit_reset_time;

	public int min_player_level;

	public int max_player_level;

	public int min_vital_req;

	public int min_fight_value;

	public PremiseDungeon[] premise_dungeon = new PremiseDungeon[2];

	public PremiseItem premise_item;

	public EvaEntry[] eva_entry = new EvaEntry[2];

	public int eva_dying_times;

	public int eva_time_limit;

	public InstanceEvaluate[] instance_evaluate = new InstanceEvaluate[3];

	public RewardItem[] first_3star_reward_item = new RewardItem[3];

	public int first_3star_reward_bind_cash;

	public int first_3star_reward_bind_money;

	public int first_3star_reward_exp;

	public int first_3star_reward_repu_tid;

	public int first_3star_reward_repu_amount;

	public int first_3star_reward_repu_display_item_id;

	public uint is_relink;

	public float[] monster_damage_ratio = new float[5];

	public float[] monster_defense_ratio = new float[5];

	public float[] monster_hp_ratio = new float[5];

	public float[] monster_bp_ratio = new float[5];

	public OPEN_TIME[] openTimes = new OPEN_TIME[4];

	public int not_full_enter;

	public int robot_replacement;

	public int reborn_times_max;

	public TowerMonsterData[] tower_monster_datas = new TowerMonsterData[5];

	public override void load_data(BinaryReader br)
	{
		type = br.ReadInt32();
		difficulty = br.ReadInt32();
		level_mode = br.ReadInt32();
		id_instance = br.ReadInt32();
		league_occupy_inst_id = br.ReadInt32();
		level = br.ReadUInt32();
		auto_modify_level = br.ReadUInt32();
		enter_no_loading = br.ReadUInt32();
		leave_no_loading = br.ReadUInt32();
		born_valid_radius = br.ReadSingle();
		can_ride = br.ReadUInt32();
		can_fly = br.ReadUInt32();
		resurrect_wait_seconds = br.ReadInt32();
		start_battle_wait_seconds = br.ReadInt32();
		force_dead_leave_inst = br.ReadUInt32();
		last_seconds = br.ReadInt32();
		win_kill_monster_id = br.ReadUInt32();
		create_control_id = br.ReadInt32();
		born_place_monster_id = br.ReadUInt32();
		resurrent_place_monster_id = br.ReadUInt32();
		commander_monster_id = br.ReadUInt32();
		auto_task = br.ReadUInt32();
		task_on_first_enter = br.ReadUInt32();
		count_down_on_finish = br.ReadUInt32();
		dungeon_type = br.ReadUInt32();
		min_team_members = br.ReadInt32();
		max_team_members = br.ReadInt32();
		daily_limit = br.ReadUInt32();
		shared_copy_id = br.ReadInt32();
		copy_wipeout_id = br.ReadUInt32();
		daily_limit_reset_time = default(WEEKDAY_TIME);
		daily_limit_reset_time.load_data(br);
		min_player_level = br.ReadInt32();
		max_player_level = br.ReadInt32();
		min_vital_req = br.ReadInt32();
		min_fight_value = br.ReadInt32();
		for (int i = 0; i < premise_dungeon.Length; i++)
		{
			premise_dungeon[i] = new PremiseDungeon();
			premise_dungeon[i].load_data(br);
		}
		premise_item = new PremiseItem();
		premise_item.load_data(br);
		for (int j = 0; j < eva_entry.Length; j++)
		{
			eva_entry[j] = new EvaEntry();
			eva_entry[j].load_data(br);
		}
		for (int k = 0; k < instance_evaluate.Length; k++)
		{
			instance_evaluate[k] = new InstanceEvaluate();
			instance_evaluate[k].load_data(br);
		}
		for (int l = 0; l < first_3star_reward_item.Length; l++)
		{
			RewardItem rewardItem = new RewardItem();
			rewardItem.tid = br.ReadUInt32();
			rewardItem.count = br.ReadInt32();
			first_3star_reward_item[l] = rewardItem;
		}
		first_3star_reward_bind_cash = br.ReadInt32();
		first_3star_reward_bind_money = br.ReadInt32();
		first_3star_reward_exp = br.ReadInt32();
		first_3star_reward_repu_tid = br.ReadInt32();
		first_3star_reward_repu_amount = br.ReadInt32();
		first_3star_reward_repu_display_item_id = br.ReadInt32();
		is_relink = br.ReadUInt32();
		for (int m = 0; m < monster_damage_ratio.Length; m++)
		{
			monster_damage_ratio[m] = br.ReadSingle();
		}
		for (int n = 0; n < monster_defense_ratio.Length; n++)
		{
			monster_defense_ratio[n] = br.ReadSingle();
		}
		for (int num = 0; num < monster_hp_ratio.Length; num++)
		{
			monster_hp_ratio[num] = br.ReadSingle();
		}
		for (int num2 = 0; num2 < monster_bp_ratio.Length; num2++)
		{
			monster_bp_ratio[num2] = br.ReadSingle();
		}
		for (int num3 = 0; num3 < openTimes.Length; num3++)
		{
			openTimes[num3] = new OPEN_TIME();
			openTimes[num3].load_data(br);
		}
		not_full_enter = br.ReadInt32();
		robot_replacement = br.ReadInt32();
		reborn_times_max = br.ReadInt32();
		for (int num4 = 0; num4 < tower_monster_datas.Length; num4++)
		{
			tower_monster_datas[num4] = default(TowerMonsterData);
			tower_monster_datas[num4].monster_pack_id = br.ReadUInt32();
			tower_monster_datas[num4].monster_id = br.ReadInt32();
		}
	}
}
