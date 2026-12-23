using System.IO;

public class MINE_CONFIG : DATA_CONFIG
{
	public struct FACTION
	{
		public uint faction_mask;

		public uint monster_controller;
	}

	public class modify_scene_param_when_success
	{
		public int id;

		public int delta;
	}

	public int item_quality;

	public int level_min;

	public int level_max;

	public float start_gather_dist;

	public float stop_gather_dist;

	public int refresh_time;

	public uint mine_find_type;

	public uint id_equipment_required;

	public uint eliminate_tool;

	public uint time_min;

	public uint time_max;

	public uint smart_camera_on_start;

	public uint smart_camera_on_success;

	public uint need_buff;

	public uint exclusive_buff;

	public uint cast_on_gather_begin;

	public uint cast_on_gather_success;

	public uint cast_on_success_level;

	public uint gather_success_task_id;

	public uint file_matter;

	public uint is_need_roll;

	public uint[] drop_table = new uint[4];

	public uint taskID;

	public uint taskID2;

	public uint uninterruptable;

	public uint id_summon_pack;

	public uint id_summon_mine_pack;

	public uint angry_monster_faction;

	public float angry_radius;

	public int angry_value;

	public uint role_in_war;

	public uint map_ui_icon;

	public uint permenent;

	public uint activate_controller_mode;

	public uint[] activate_controller_id = new uint[4];

	public uint deactivate_controller_mode;

	public uint[] deactivate_controller_id = new uint[4];

	public int vocation_action_type;

	public string player_action;

	public uint sound;

	public string mine_action;

	public float colddown;

	public float protect_time_on_born;

	public uint is_show_progress;

	public uint progress_text_id;

	public uint is_show_collectable_effect;

	public uint desc;

	public uint hide_when_uncollectable;

	public uint is_multiple;

	public int times_min;

	public int times_max;

	public float prop_eliminate;

	public uint is_faction_limited;

	public FACTION[] faction_conf = new FACTION[3];

	public uint is_share_in_team;

	public int player_max_share_num;

	public uint is_hint_cool_time;

	public uint is_league_mine;

	public int exclusive_map_id;

	public modify_scene_param_when_success[] modify_scene_params = new modify_scene_param_when_success[4];

	public int instance_tid_when_success;

	public int chaos_element_tid;

	public int camp_war_pvp_core;

	public uint home_type;

	public bool isChaosMazeTransferPoint;

	public override void load_data(BinaryReader br)
	{
		item_quality = br.ReadInt32();
		level_min = br.ReadInt32();
		level_max = br.ReadInt32();
		start_gather_dist = br.ReadSingle();
		stop_gather_dist = br.ReadSingle();
		refresh_time = br.ReadInt32();
		mine_find_type = br.ReadUInt32();
		id_equipment_required = br.ReadUInt32();
		eliminate_tool = br.ReadUInt32();
		time_min = br.ReadUInt32();
		time_max = br.ReadUInt32();
		smart_camera_on_start = br.ReadUInt32();
		smart_camera_on_success = br.ReadUInt32();
		need_buff = br.ReadUInt32();
		exclusive_buff = br.ReadUInt32();
		cast_on_gather_begin = br.ReadUInt32();
		cast_on_gather_success = br.ReadUInt32();
		cast_on_success_level = br.ReadUInt32();
		gather_success_task_id = br.ReadUInt32();
		file_matter = br.ReadUInt32();
		is_need_roll = br.ReadUInt32();
		for (int i = 0; i < drop_table.Length; i++)
		{
			drop_table[i] = br.ReadUInt32();
		}
		taskID = br.ReadUInt32();
		taskID2 = br.ReadUInt32();
		uninterruptable = br.ReadUInt32();
		id_summon_pack = br.ReadUInt32();
		id_summon_mine_pack = br.ReadUInt32();
		angry_monster_faction = br.ReadUInt32();
		angry_radius = br.ReadSingle();
		angry_value = br.ReadInt32();
		role_in_war = br.ReadUInt32();
		map_ui_icon = br.ReadUInt32();
		permenent = br.ReadUInt32();
		activate_controller_mode = br.ReadUInt32();
		for (int j = 0; j < activate_controller_id.Length; j++)
		{
			activate_controller_id[j] = br.ReadUInt32();
		}
		deactivate_controller_mode = br.ReadUInt32();
		for (int k = 0; k < deactivate_controller_id.Length; k++)
		{
			deactivate_controller_id[k] = br.ReadUInt32();
		}
		vocation_action_type = br.ReadInt32();
		player_action = CommonUtility.ReadUnicodeString(br, 16);
		sound = br.ReadUInt32();
		mine_action = CommonUtility.ReadUnicodeString(br, 16);
		colddown = br.ReadSingle();
		protect_time_on_born = br.ReadSingle();
		is_show_progress = br.ReadUInt32();
		progress_text_id = br.ReadUInt32();
		is_show_collectable_effect = br.ReadUInt32();
		desc = br.ReadUInt32();
		hide_when_uncollectable = br.ReadUInt32();
		is_multiple = br.ReadUInt32();
		times_min = br.ReadInt32();
		times_max = br.ReadInt32();
		prop_eliminate = br.ReadSingle();
		is_faction_limited = br.ReadUInt32();
		for (int l = 0; l < faction_conf.Length; l++)
		{
			faction_conf[l].faction_mask = br.ReadUInt32();
			faction_conf[l].monster_controller = br.ReadUInt32();
		}
		is_share_in_team = br.ReadUInt32();
		player_max_share_num = br.ReadInt32();
		is_hint_cool_time = br.ReadUInt32();
		is_league_mine = br.ReadUInt32();
		exclusive_map_id = br.ReadInt32();
		for (int m = 0; m < modify_scene_params.Length; m++)
		{
			modify_scene_params[m] = new modify_scene_param_when_success();
			modify_scene_params[m].id = br.ReadInt32();
			modify_scene_params[m].delta = br.ReadInt32();
		}
		instance_tid_when_success = br.ReadInt32();
		chaos_element_tid = br.ReadInt32();
		camp_war_pvp_core = br.ReadInt32();
		home_type = br.ReadUInt32();
		isChaosMazeTransferPoint = br.ReadInt32() == 1;
	}
}
