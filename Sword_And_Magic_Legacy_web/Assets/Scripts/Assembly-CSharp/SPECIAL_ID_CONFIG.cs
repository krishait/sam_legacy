using System.IO;

public class SPECIAL_ID_CONFIG : DATA_CONFIG
{
	public struct ExpCompensate
	{
		public float compensate_exp_ratio;

		public int effort_value;

		public int compensate_exp_item;

		public int compensate_exp_item_num;
	}

	public struct Activity_Internal
	{
		public int min;

		public float bind_adjust_ratio;
	}

	public int world_chat_cost_money;

	public int expand_pack_cost_item;

	public int max_pack_size;

	public uint npc_monster_id_default;

	public uint repu_conf_id;

	public uint player_levelexp_conf_id;

	public uint enemy_faction_conf_id;

	public uint[] character_class_conf_id = new uint[7];

	public int default_task_fix_conf_id;

	public int pk_point_decrease;

	public int cost_per_pk_point;

	public uint drop_money_model;

	public int drop_process_time;

	public int money_drop_show_time;

	public int green_drop_show_time;

	public int blue_drop_show_time;

	public int purple_drop_show_time;

	public uint money_pick_fly_effect;

	public uint money_fly_reach_effect;

	public uint servant_stone_born_effect;

	public uint servant_stone_show_effect;

	public uint servant_stone_pick_fly_effect;

	public uint servant_stone_pick_hit_effect;

	public uint[] quality_matter_born_effect = new uint[8];

	public uint[] quality_matter_show_effect = new uint[8];

	public uint[] quality_pick_fly_effect = new uint[8];

	public uint[] quality_pick_hit_effect = new uint[8];

	public uint[] login_award_item = new uint[7];

	public int[] auction_deposit_fee = new int[8];

	public uint free_lottery_interval;

	public uint free_lottery_perday;

	public uint free_mount_interval;

	public uint free_mount_perDay;

	public uint vital_buy_conf_id;

	public uint instant_revive_id;

	public int instant_revive_cash;

	public uint quick_goto_cash;

	public uint quick_goto_item_id;

	public float playerRunSpeed;

	public float playerBattleRunSpeed;

	public int rename_role_cash;

	public int rename_league_cash;

	public uint wipeout_cost_item;

	public int wipeout_cost_item_num;

	public int reset_normal_instanc_cash_tid;

	public int reset_hero_instance_cash_tid;

	public int reset_hell_instance_cash_tid;

	public int reset_inferno_instance_cash_tid;

	public int buy_pvpladder_cash_tid;

	public int leave_newbie_world_tid;

	public float leave_newbie_x;

	public float leave_newbie_y;

	public float leave_newbie_z;

	public int[] effect_require_gem_lvl = new int[20];

	public int[] effect_require_enhance_lvl = new int[20];

	public uint refresh_bounty_task_tid;

	public int refresh_bounty_task_cash;

	public int quick_action_lvl_unlock_skin;

	public int quick_action_lvl_active_flash;

	public int quick_action_lvl_active_servant;

	public int quick_action_lvl_unlock_mount;

	public int quick_action_lvl_free_lottery;

	public int quick_action_lvl_upgrade_adventure;

	public int skill_tip_level;

	public int passive_skill_tip_level;

	public int active_servant_tip_level;

	public int daily_tip_level;

	public int achievement_tip_level;

	public int activity_tip_level;

	public int skin_tip_level;

	public int flash_tip_level;

	public int lottery_tip_level;

	public int sacrifice_level;

	public int send_mail_cost_money;

	public int gem_inlay_money;

	public int gem_unlay_money;

	public int flower_item_id;

	public int flower_item_price;

	public int[] send_flowers = new int[4];

	public float[] senf_flower_discount = new float[4];

	public int send_flower_recv_money;

	public int recv_flower_recv_cash;

	public int[] unlock_effect_required_player_lvl = new int[20];

	public ExpCompensate[] compensate_exp_info = new ExpCompensate[3];

	public Activity_Internal[] activity_info = new Activity_Internal[4];

	public int spread_living_days;

	public int spread_follower_count_max;

	public int spread_follower_level_max;

	public int spread_gift_id;

	public int spread_award_level;

	public int spread_award_tid;

	public int spread_award_count;

	public int extra_altar_award_task_id;

	public int sacrifice_max_help_num;

	public int sacrifice_refresh_interval;

	public int random_store_refresh_interval;

	public int rename_role_item_tid;

	public int wipeout_bounty_task_min_vip_level;

	public int wipeout_bounty_task_cash;

	public int auction_cell_max_num;

	public int refresh_bounty_task_max_times;

	public int enhance_equio_max_times;

	public int mount_equip_unlock_level;

	public int player_duel_level_req;

	public int player_duel_max_time;

	public int instance_open_wait_max_member;

	public int instance_open_wait_min_member;

	public int instance_open_wait_max_time;

	public int use_LeagueWar_ForbidAutoreborn;

	public int use_CampBattle_ForbidAutoreborn;

	public int use_SpecialArean_ForbidAutoreborn;

	public int cross_chat_cost_cash;

	public int home_world_number;

	public int house_number;

	public int cross_base_time;

	public int cross_base_density;

	public int cross_density_decreate;

	public int home_guest_gather_limit;

	public int home_owner_store_limit;

	public int wipeout_bounty_task_item_id;

	public int wipeout_bounty_swap_item_novip;

	public int wipeout_bounty_swap_item_vip;

	public int[] element_wing_tid = new int[5];

	public float cash_effortvalue_ratio;

	public int battle_open_wait_min_member;

	public int battle_dec_time;

	public int battle_player_num;

	public int switch_prof_min_level;

	public int switch_prof_need_item_id;

	public int switch_prof_need_item_count;

	public int[] gem_switch_cost_money = new int[11];

	public int[] lucky_awake_level_name = new int[10];

	public int tower_challenge_min_level;

	public int return_server_valid_begin;

	public int return_role_level_min;

	public int return_server_stage;

	public int init_max_rage;

	public int dec_rage;

	public int player_playing_time;

	public int player_playing_min_level;

	public int servant_equip_enforce_level_max;

	public int reserved;

	public int player_player_item;

	public int equip_soul_open_max_star;

	public int auction_filter_open_max_quality;

	public int lucky_wheel_temple_id;

	public int servant_equip_enforce_level_min;

	public int servant_equip_enforce_fail_max;

	public int military_title_open_need_level;

	public int[] reserved_int = new int[13];

	public override void load_data(BinaryReader br)
	{
		world_chat_cost_money = br.ReadInt32();
		expand_pack_cost_item = br.ReadInt32();
		max_pack_size = br.ReadInt32();
		npc_monster_id_default = br.ReadUInt32();
		repu_conf_id = br.ReadUInt32();
		player_levelexp_conf_id = br.ReadUInt32();
		enemy_faction_conf_id = br.ReadUInt32();
		for (int i = 0; i < character_class_conf_id.Length; i++)
		{
			character_class_conf_id[i] = br.ReadUInt32();
		}
		default_task_fix_conf_id = br.ReadInt32();
		pk_point_decrease = br.ReadInt32();
		cost_per_pk_point = br.ReadInt32();
		drop_money_model = br.ReadUInt32();
		drop_process_time = br.ReadInt32();
		money_drop_show_time = br.ReadInt32();
		green_drop_show_time = br.ReadInt32();
		blue_drop_show_time = br.ReadInt32();
		purple_drop_show_time = br.ReadInt32();
		money_pick_fly_effect = br.ReadUInt32();
		money_fly_reach_effect = br.ReadUInt32();
		servant_stone_born_effect = br.ReadUInt32();
		servant_stone_show_effect = br.ReadUInt32();
		servant_stone_pick_fly_effect = br.ReadUInt32();
		servant_stone_pick_hit_effect = br.ReadUInt32();
		for (int j = 0; j < quality_matter_born_effect.Length; j++)
		{
			quality_matter_born_effect[j] = br.ReadUInt32();
		}
		for (int k = 0; k < quality_matter_show_effect.Length; k++)
		{
			quality_matter_show_effect[k] = br.ReadUInt32();
		}
		for (int l = 0; l < quality_pick_fly_effect.Length; l++)
		{
			quality_pick_fly_effect[l] = br.ReadUInt32();
		}
		for (int m = 0; m < quality_pick_hit_effect.Length; m++)
		{
			quality_pick_hit_effect[m] = br.ReadUInt32();
		}
		for (int n = 0; n < login_award_item.Length; n++)
		{
			login_award_item[n] = br.ReadUInt32();
		}
		for (int num = 0; num < auction_deposit_fee.Length; num++)
		{
			auction_deposit_fee[num] = br.ReadInt32();
		}
		free_lottery_interval = br.ReadUInt32();
		free_lottery_perday = br.ReadUInt32();
		free_mount_interval = br.ReadUInt32();
		free_mount_perDay = br.ReadUInt32();
		vital_buy_conf_id = br.ReadUInt32();
		instant_revive_id = br.ReadUInt32();
		instant_revive_cash = br.ReadInt32();
		quick_goto_cash = br.ReadUInt32();
		quick_goto_item_id = br.ReadUInt32();
		playerRunSpeed = br.ReadSingle();
		playerBattleRunSpeed = br.ReadSingle();
		rename_role_cash = br.ReadInt32();
		rename_league_cash = br.ReadInt32();
		wipeout_cost_item = br.ReadUInt32();
		wipeout_cost_item_num = br.ReadInt32();
		reset_normal_instanc_cash_tid = br.ReadInt32();
		reset_hero_instance_cash_tid = br.ReadInt32();
		reset_hell_instance_cash_tid = br.ReadInt32();
		reset_inferno_instance_cash_tid = br.ReadInt32();
		buy_pvpladder_cash_tid = br.ReadInt32();
		leave_newbie_world_tid = br.ReadInt32();
		leave_newbie_x = br.ReadSingle();
		leave_newbie_y = br.ReadSingle();
		leave_newbie_z = br.ReadSingle();
		for (int num2 = 0; num2 < effect_require_gem_lvl.Length; num2++)
		{
			effect_require_gem_lvl[num2] = br.ReadInt32();
		}
		for (int num3 = 0; num3 < effect_require_enhance_lvl.Length; num3++)
		{
			effect_require_enhance_lvl[num3] = br.ReadInt32();
		}
		refresh_bounty_task_tid = br.ReadUInt32();
		refresh_bounty_task_cash = br.ReadInt32();
		quick_action_lvl_unlock_skin = br.ReadInt32();
		quick_action_lvl_active_flash = br.ReadInt32();
		quick_action_lvl_active_servant = br.ReadInt32();
		quick_action_lvl_unlock_mount = br.ReadInt32();
		quick_action_lvl_free_lottery = br.ReadInt32();
		quick_action_lvl_upgrade_adventure = br.ReadInt32();
		skill_tip_level = br.ReadInt32();
		passive_skill_tip_level = br.ReadInt32();
		active_servant_tip_level = br.ReadInt32();
		daily_tip_level = br.ReadInt32();
		achievement_tip_level = br.ReadInt32();
		activity_tip_level = br.ReadInt32();
		skin_tip_level = br.ReadInt32();
		flash_tip_level = br.ReadInt32();
		lottery_tip_level = br.ReadInt32();
		sacrifice_level = br.ReadInt32();
		send_mail_cost_money = br.ReadInt32();
		gem_inlay_money = br.ReadInt32();
		gem_unlay_money = br.ReadInt32();
		flower_item_id = br.ReadInt32();
		flower_item_price = br.ReadInt32();
		for (int num4 = 0; num4 < send_flowers.Length; num4++)
		{
			send_flowers[num4] = br.ReadInt32();
		}
		for (int num5 = 0; num5 < senf_flower_discount.Length; num5++)
		{
			senf_flower_discount[num5] = br.ReadSingle();
		}
		send_flower_recv_money = br.ReadInt32();
		recv_flower_recv_cash = br.ReadInt32();
		for (int num6 = 0; num6 < unlock_effect_required_player_lvl.Length; num6++)
		{
			unlock_effect_required_player_lvl[num6] = br.ReadInt32();
		}
		for (int num7 = 0; num7 < compensate_exp_info.Length; num7++)
		{
			compensate_exp_info[num7].compensate_exp_ratio = br.ReadSingle();
			compensate_exp_info[num7].effort_value = br.ReadInt32();
			compensate_exp_info[num7].compensate_exp_item = br.ReadInt32();
			compensate_exp_info[num7].compensate_exp_item_num = br.ReadInt32();
		}
		for (int num8 = 0; num8 < activity_info.Length; num8++)
		{
			activity_info[num8].min = br.ReadInt32();
			activity_info[num8].bind_adjust_ratio = br.ReadSingle();
		}
		spread_living_days = br.ReadInt32();
		spread_follower_count_max = br.ReadInt32();
		spread_follower_level_max = br.ReadInt32();
		spread_gift_id = br.ReadInt32();
		spread_award_level = br.ReadInt32();
		spread_award_tid = br.ReadInt32();
		spread_award_count = br.ReadInt32();
		extra_altar_award_task_id = br.ReadInt32();
		sacrifice_max_help_num = br.ReadInt32();
		sacrifice_refresh_interval = br.ReadInt32();
		random_store_refresh_interval = br.ReadInt32();
		rename_role_item_tid = br.ReadInt32();
		wipeout_bounty_task_min_vip_level = br.ReadInt32();
		wipeout_bounty_task_cash = br.ReadInt32();
		auction_cell_max_num = br.ReadInt32();
		refresh_bounty_task_max_times = br.ReadInt32();
		enhance_equio_max_times = br.ReadInt32();
		mount_equip_unlock_level = br.ReadInt32();
		player_duel_level_req = br.ReadInt32();
		player_duel_max_time = br.ReadInt32();
		instance_open_wait_max_member = br.ReadInt32();
		instance_open_wait_min_member = br.ReadInt32();
		instance_open_wait_max_time = br.ReadInt32();
		use_LeagueWar_ForbidAutoreborn = br.ReadInt32();
		use_CampBattle_ForbidAutoreborn = br.ReadInt32();
		use_SpecialArean_ForbidAutoreborn = br.ReadInt32();
		cross_chat_cost_cash = br.ReadInt32();
		home_world_number = br.ReadInt32();
		house_number = br.ReadInt32();
		cross_base_time = br.ReadInt32();
		cross_base_density = br.ReadInt32();
		cross_density_decreate = br.ReadInt32();
		home_guest_gather_limit = br.ReadInt32();
		home_owner_store_limit = br.ReadInt32();
		wipeout_bounty_task_item_id = br.ReadInt32();
		wipeout_bounty_swap_item_vip = br.ReadInt32();
		wipeout_bounty_swap_item_novip = br.ReadInt32();
		for (int num9 = 0; num9 < element_wing_tid.Length; num9++)
		{
			element_wing_tid[num9] = br.ReadInt32();
		}
		cash_effortvalue_ratio = br.ReadSingle();
		battle_open_wait_min_member = br.ReadInt32();
		battle_dec_time = br.ReadInt32();
		battle_player_num = br.ReadInt32();
		switch_prof_min_level = br.ReadInt32();
		switch_prof_need_item_id = br.ReadInt32();
		switch_prof_need_item_count = br.ReadInt32();
		for (int num10 = 0; num10 < gem_switch_cost_money.Length; num10++)
		{
			gem_switch_cost_money[num10] = br.ReadInt32();
		}
		for (int num11 = 0; num11 < lucky_awake_level_name.Length; num11++)
		{
			lucky_awake_level_name[num11] = br.ReadInt32();
		}
		tower_challenge_min_level = br.ReadInt32();
		return_server_valid_begin = br.ReadInt32();
		return_role_level_min = br.ReadInt32();
		return_server_stage = br.ReadInt32();
		init_max_rage = br.ReadInt32();
		dec_rage = br.ReadInt32();
		player_playing_time = br.ReadInt32();
		player_playing_min_level = br.ReadInt32();
		servant_equip_enforce_level_max = br.ReadInt32();
		reserved = br.ReadInt32();
		player_player_item = br.ReadInt32();
		equip_soul_open_max_star = br.ReadInt32();
		auction_filter_open_max_quality = br.ReadInt32();
		lucky_wheel_temple_id = br.ReadInt32();
		servant_equip_enforce_level_min = br.ReadInt32();
		servant_equip_enforce_fail_max = br.ReadInt32();
		military_title_open_need_level = br.ReadInt32();
		for (int num12 = 0; num12 < reserved_int.Length; num12++)
		{
			reserved_int[num12] = br.ReadInt32();
		}
	}
}
