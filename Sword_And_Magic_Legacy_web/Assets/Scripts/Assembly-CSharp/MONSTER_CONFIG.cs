using System.IO;

public class MONSTER_CONFIG : DATA_CONFIG
{
	public struct SCENE_PARAM
	{
		public int id;

		public int delta;
	}

	public struct COMMON_MONEY_CONF
	{
		public int min;

		public int max;

		public int packs;
	}

	public struct SPEC_MONEY_CONF
	{
		public float min;

		public float max;

		public int packs;
	}

	public struct REPU
	{
		public int id;

		public float value;

		public int assign_type;
	}

	public enum MonsterRank
	{
		NORMAL = 0,
		ELITE = 1,
		BOSS = 2,
		SILVER = 3,
		GOLD = 4
	}

	public struct MonsterEnhance
	{
		public int hero_instance_sensitive;

		public int enhance_damage;

		public int enhance_defense;

		public int enhance_hp;

		public int enhance_bp;

		public int enhance_bp_gen_speed;

		public int enhance_level;

		public int enhance_money_min;

		public int enhance_money_max;

		public int enhance_exp;

		public int enhance_hp_layer_num;
	}

	public uint title_text_id;

	public uint prop_text_id;

	public uint faction;

	public uint monster_faction;

	public uint monster_race;

	public uint file_model;

	public float name_pos;

	public float size;

	public int name_color;

	public int file_icon;

	public uint fade_in_out;

	public float strong_min;

	public float strong_max;

	public uint id_strategy;

	public uint is_player_shadow;

	public uint is_freeze_at_action;

	public string freeze_at_action;

	public int freeze_at_frame;

	public int quest_kill_as;

	public int level;

	public int is_level_selfadaptive;

	public int level_selfadaptive_range;

	public int level_punish;

	public uint show_extra_hp_bar;

	public MonsterRank rank;

	public uint boss_type;

	public uint is_show_special_ring;

	public uint is_play_attacked_action;

	public uint is_blown_on_dead;

	public uint id_adjust_config;

	public uint name_panel;

	public int exp_mode;

	public uint immune_type;

	public uint mp_type;

	public uint hide_aggressive_tag;

	public uint is_notify_hp;

	public uint show_name;

	public uint is_limited_show_name;

	public uint show_on_map;

	public uint show_injured_info;

	public uint show_damage_info;

	public uint show_head_info;

	public uint show_detail_target;

	public uint can_selected;

	public uint can_select_by_tab;

	public uint auto_lock;

	public int id_circle;

	public float scale_circle;

	public float sight_range;

	public uint can_be_attack;

	public uint is_guard;

	public uint aggressive_mode;

	public uint help_request_mode;

	public float help_request_range;

	public uint monster_faction_ask_help;

	public uint monster_faction_can_help;

	public float aggro_range;

	public float attack_follow_range;

	public float aggro_time;

	public float aggro_half_decay;

	public float dead_aggro_time;

	public uint patroll_mode;

	public float patroll_range;

	public uint stand_mode;

	public float walk_speed;

	public float run_speed;

	public uint common_strategy;

	public int random_affix_pack;

	public int[] skills_for_affix = new int[16];

	public uint notify_task_failed_when_disapper;

	public uint fight_shout;

	public uint die_shout;

	public uint is_fast;

	public uint time_refresh_default;

	public int dead_body_exist_time;

	public uint after_death;

	public SCENE_PARAM[] death_change_scene_param = new SCENE_PARAM[4];

	public int[] death_summon_monster = new int[4];

	public int[] death_summon_mine = new int[4];

	public float money_drop_prob;

	public COMMON_MONEY_CONF common_money_config;

	public SPEC_MONEY_CONF spec_money_config;

	public float exp_factor;

	public uint is_release_stored_exp;

	public uint is_inc_team_shared_exp;

	public int hp;

	public float hp_factor;

	public int hp_min;

	public int mp;

	public int bp;

	public int exp;

	public int attack;

	public int armor;

	public float pierce_att_rate;

	public float direct_att_rate;

	public int min_dmg;

	public int max_dmg;

	public int defence;

	public float damage_rate;

	public float phy_anti_rate;

	public float magic_anti_rate;

	public float crit_rate;

	public float anti_crit_rate;

	public int extra_crit_damage;

	public int extra_crit_defance;

	public float[] prop_master = new float[15];

	public float[] prop_resist = new float[15];

	public uint id_normal_attack;

	public int[] diverse_pray_time = new int[4];

	public float walk_around_prob;

	public float stand_by_prob;

	public float walk_around_range;

	public float walk_around_range_fix;

	public float walk_around_max_dist;

	public int walk_around_time;

	public int stand_by_time;

	public float stand_by_dist_min;

	public float stand_by_dist_max;

	public int hp_gen;

	public int mp_gen;

	public int bp_gen;

	public uint role_in_war;

	public REPU[] reputation = new REPU[2];

	public uint is_player_specific_drop;

	public int[] id_drop_table = new int[12];

	public int[] hero_instance_id_drop_table = new int[12];

	public int[] hell_instance_id_drop_table = new int[12];

	public int[] inferno_instance_id_drop_table = new int[12];

	public int[] drop_by_level_config_id = new int[8];

	public uint passive_skill;

	public uint passive_skill_lvl;

	public uint resource_value;

	public uint score_value;

	public int id_damage_award;

	public uint attack_player;

	public uint attack_list;

	public uint[] attack_targets = new uint[16];

	public uint fade_in_empty_time;

	public uint fade_in_time;

	public uint disappear_time;

	public uint fade_out_time;

	public int auto_select_priority;

	public uint fatigue_affect_exp;

	public uint fatigue_affect_money;

	public uint fatigue_affect_drop;

	public uint killed_add_fatigue;

	public uint born_protect_time;

	public MonsterEnhance[] enchance = new MonsterEnhance[3];

	public uint is_def_tower;

	public bool is_transparent;

	public float transparent_alpha;

	public override void load_data(BinaryReader br)
	{
		title_text_id = br.ReadUInt32();
		prop_text_id = br.ReadUInt32();
		faction = br.ReadUInt32();
		monster_faction = br.ReadUInt32();
		monster_race = br.ReadUInt32();
		file_model = br.ReadUInt32();
		name_pos = br.ReadSingle();
		size = br.ReadSingle();
		name_color = br.ReadInt32();
		file_icon = br.ReadInt32();
		fade_in_out = br.ReadUInt32();
		strong_min = br.ReadSingle();
		strong_max = br.ReadSingle();
		id_strategy = br.ReadUInt32();
		is_player_shadow = br.ReadUInt32();
		is_freeze_at_action = br.ReadUInt32();
		freeze_at_action = CommonUtility.ReadUnicodeString(br, 16);
		freeze_at_frame = br.ReadInt32();
		quest_kill_as = br.ReadInt32();
		level = br.ReadInt32();
		is_level_selfadaptive = br.ReadInt32();
		level_selfadaptive_range = br.ReadInt32();
		level_punish = br.ReadInt32();
		show_extra_hp_bar = br.ReadUInt32();
		rank = (MonsterRank)br.ReadUInt32();
		boss_type = br.ReadUInt32();
		is_show_special_ring = br.ReadUInt32();
		is_play_attacked_action = br.ReadUInt32();
		is_blown_on_dead = br.ReadUInt32();
		id_adjust_config = br.ReadUInt32();
		name_panel = br.ReadUInt32();
		exp_mode = br.ReadInt32();
		immune_type = br.ReadUInt32();
		mp_type = br.ReadUInt32();
		hide_aggressive_tag = br.ReadUInt32();
		is_notify_hp = br.ReadUInt32();
		show_name = br.ReadUInt32();
		is_limited_show_name = br.ReadUInt32();
		show_on_map = br.ReadUInt32();
		show_injured_info = br.ReadUInt32();
		show_damage_info = br.ReadUInt32();
		show_head_info = br.ReadUInt32();
		show_detail_target = br.ReadUInt32();
		can_selected = br.ReadUInt32();
		can_select_by_tab = br.ReadUInt32();
		auto_lock = br.ReadUInt32();
		id_circle = br.ReadInt32();
		scale_circle = br.ReadSingle();
		sight_range = br.ReadSingle();
		can_be_attack = br.ReadUInt32();
		is_guard = br.ReadUInt32();
		aggressive_mode = br.ReadUInt32();
		help_request_mode = br.ReadUInt32();
		help_request_range = br.ReadSingle();
		monster_faction_ask_help = br.ReadUInt32();
		monster_faction_can_help = br.ReadUInt32();
		aggro_range = br.ReadSingle();
		attack_follow_range = br.ReadSingle();
		aggro_time = br.ReadSingle();
		aggro_half_decay = br.ReadSingle();
		dead_aggro_time = br.ReadInt32();
		patroll_mode = br.ReadUInt32();
		patroll_range = br.ReadSingle();
		stand_mode = br.ReadUInt32();
		walk_speed = br.ReadSingle();
		run_speed = br.ReadSingle();
		common_strategy = br.ReadUInt32();
		random_affix_pack = br.ReadInt32();
		for (int i = 0; i < skills_for_affix.Length; i++)
		{
			skills_for_affix[i] = br.ReadInt32();
		}
		notify_task_failed_when_disapper = br.ReadUInt32();
		fight_shout = br.ReadUInt32();
		die_shout = br.ReadUInt32();
		is_fast = br.ReadUInt32();
		time_refresh_default = br.ReadUInt32();
		dead_body_exist_time = br.ReadInt32();
		after_death = br.ReadUInt32();
		for (int j = 0; j < death_change_scene_param.Length; j++)
		{
			death_change_scene_param[j].id = br.ReadInt32();
			death_change_scene_param[j].delta = br.ReadInt32();
		}
		for (int k = 0; k < death_summon_monster.Length; k++)
		{
			death_summon_monster[k] = br.ReadInt32();
		}
		for (int l = 0; l < death_summon_mine.Length; l++)
		{
			death_summon_mine[l] = br.ReadInt32();
		}
		money_drop_prob = br.ReadSingle();
		common_money_config.min = br.ReadInt32();
		common_money_config.max = br.ReadInt32();
		common_money_config.packs = br.ReadInt32();
		spec_money_config.min = br.ReadSingle();
		spec_money_config.max = br.ReadSingle();
		spec_money_config.packs = br.ReadInt32();
		exp_factor = br.ReadSingle();
		is_release_stored_exp = br.ReadUInt32();
		is_inc_team_shared_exp = br.ReadUInt32();
		hp = br.ReadInt32();
		hp_factor = br.ReadSingle();
		hp_min = br.ReadInt32();
		mp = br.ReadInt32();
		bp = br.ReadInt32();
		exp = br.ReadInt32();
		attack = br.ReadInt32();
		armor = br.ReadInt32();
		pierce_att_rate = br.ReadSingle();
		direct_att_rate = br.ReadSingle();
		min_dmg = br.ReadInt32();
		max_dmg = br.ReadInt32();
		defence = br.ReadInt32();
		damage_rate = br.ReadSingle();
		phy_anti_rate = br.ReadSingle();
		magic_anti_rate = br.ReadSingle();
		crit_rate = br.ReadSingle();
		anti_crit_rate = br.ReadSingle();
		extra_crit_damage = br.ReadInt32();
		extra_crit_defance = br.ReadInt32();
		for (int m = 0; m < prop_master.Length; m++)
		{
			prop_master[m] = br.ReadSingle();
		}
		for (int n = 0; n < prop_resist.Length; n++)
		{
			prop_resist[n] = br.ReadSingle();
		}
		id_normal_attack = br.ReadUInt32();
		for (int num = 0; num < diverse_pray_time.Length; num++)
		{
			diverse_pray_time[num] = br.ReadInt32();
		}
		walk_around_prob = br.ReadSingle();
		stand_by_prob = br.ReadSingle();
		walk_around_range = br.ReadInt32();
		walk_around_range_fix = br.ReadInt32();
		walk_around_max_dist = br.ReadInt32();
		walk_around_time = br.ReadInt32();
		stand_by_time = br.ReadInt32();
		stand_by_dist_min = br.ReadInt32();
		stand_by_dist_max = br.ReadInt32();
		hp_gen = br.ReadInt32();
		mp_gen = br.ReadInt32();
		bp_gen = br.ReadInt32();
		role_in_war = br.ReadUInt32();
		for (int num2 = 0; num2 < reputation.Length; num2++)
		{
			reputation[num2].id = br.ReadInt32();
			reputation[num2].value = br.ReadSingle();
			reputation[num2].assign_type = br.ReadInt32();
		}
		is_player_specific_drop = br.ReadUInt32();
		for (int num3 = 0; num3 < id_drop_table.Length; num3++)
		{
			id_drop_table[num3] = br.ReadInt32();
		}
		for (int num4 = 0; num4 < hero_instance_id_drop_table.Length; num4++)
		{
			hero_instance_id_drop_table[num4] = br.ReadInt32();
		}
		for (int num5 = 0; num5 < hell_instance_id_drop_table.Length; num5++)
		{
			hell_instance_id_drop_table[num5] = br.ReadInt32();
		}
		for (int num6 = 0; num6 < inferno_instance_id_drop_table.Length; num6++)
		{
			inferno_instance_id_drop_table[num6] = br.ReadInt32();
		}
		for (int num7 = 0; num7 < drop_by_level_config_id.Length; num7++)
		{
			drop_by_level_config_id[num7] = br.ReadInt32();
		}
		passive_skill = br.ReadUInt32();
		passive_skill_lvl = br.ReadUInt32();
		resource_value = br.ReadUInt32();
		score_value = br.ReadUInt32();
		id_damage_award = br.ReadInt32();
		attack_player = br.ReadUInt32();
		attack_list = br.ReadUInt32();
		for (int num8 = 0; num8 < attack_targets.Length; num8++)
		{
			attack_targets[num8] = br.ReadUInt32();
		}
		fade_in_empty_time = br.ReadUInt32();
		fade_in_time = br.ReadUInt32();
		disappear_time = br.ReadUInt32();
		fade_out_time = br.ReadUInt32();
		auto_select_priority = br.ReadInt32();
		fatigue_affect_exp = br.ReadUInt32();
		fatigue_affect_money = br.ReadUInt32();
		fatigue_affect_drop = br.ReadUInt32();
		killed_add_fatigue = br.ReadUInt32();
		born_protect_time = br.ReadUInt32();
		for (int num9 = 0; num9 < enchance.Length; num9++)
		{
			enchance[num9].hero_instance_sensitive = br.ReadInt32();
			enchance[num9].enhance_damage = br.ReadInt32();
			enchance[num9].enhance_defense = br.ReadInt32();
			enchance[num9].enhance_hp = br.ReadInt32();
			enchance[num9].enhance_bp = br.ReadInt32();
			enchance[num9].enhance_bp_gen_speed = br.ReadInt32();
			enchance[num9].enhance_level = br.ReadInt32();
			enchance[num9].enhance_money_min = br.ReadInt32();
			enchance[num9].enhance_money_max = br.ReadInt32();
			enchance[num9].enhance_exp = br.ReadInt32();
			enchance[num9].enhance_hp_layer_num = br.ReadInt32();
		}
		is_def_tower = br.ReadUInt32();
		is_transparent = br.ReadInt32() != 0;
		transparent_alpha = br.ReadSingle();
	}
}
