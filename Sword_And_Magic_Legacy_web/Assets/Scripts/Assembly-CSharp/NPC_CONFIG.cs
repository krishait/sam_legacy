using System.IO;

public class NPC_CONFIG : DATA_CONFIG
{
	public uint monster_race;

	public uint name_prefix_text_id;

	public uint name_surfix_text_id;

	public float name_pos;

	public float refresh_time;

	public int head_icon;

	public int map_ui_icon;

	public uint show_on_minimap;

	public uint is_visiable_on_whole_map;

	public uint show_injured_info;

	public uint show_damage_info;

	public uint can_selected;

	public uint can_talk;

	public uint is_close_up_when_talk;

	public uint can_turn_round;

	public uint check_visible_by_lua;

	public uint character_combo_id;

	public uint file_model;

	public uint file_icon;

	public uint file_wing;

	public uint id_src_monster;

	public int id_circle;

	public float scale_circle;

	public uint hello_text;

	public int service_using_type;

	public uint id_talk_service;

	public uint id_task_out_service;

	public uint id_task_in_service;

	public uint id_transmit_service;

	public uint id_skill_learn_service;

	public uint id_skillpack_learn_service;

	public uint id_recipe_service;

	public uint dungeon_service;

	public uint battle_field_service;

	public uint item_exchange_service;

	public uint[] combined_services = new uint[2];

	public int id_ai_script;

	public override void load_data(BinaryReader br)
	{
		monster_race = br.ReadUInt32();
		name_prefix_text_id = br.ReadUInt32();
		name_surfix_text_id = br.ReadUInt32();
		name_pos = br.ReadSingle();
		refresh_time = br.ReadSingle();
		head_icon = br.ReadInt32();
		map_ui_icon = br.ReadInt32();
		show_on_minimap = br.ReadUInt32();
		is_visiable_on_whole_map = br.ReadUInt32();
		show_injured_info = br.ReadUInt32();
		show_damage_info = br.ReadUInt32();
		can_selected = br.ReadUInt32();
		can_talk = br.ReadUInt32();
		is_close_up_when_talk = br.ReadUInt32();
		can_turn_round = br.ReadUInt32();
		check_visible_by_lua = br.ReadUInt32();
		character_combo_id = br.ReadUInt32();
		file_model = br.ReadUInt32();
		file_icon = br.ReadUInt32();
		file_wing = br.ReadUInt32();
		id_src_monster = br.ReadUInt32();
		id_circle = br.ReadInt32();
		scale_circle = br.ReadSingle();
		hello_text = br.ReadUInt32();
		service_using_type = br.ReadInt32();
		id_talk_service = br.ReadUInt32();
		id_task_out_service = br.ReadUInt32();
		id_task_in_service = br.ReadUInt32();
		id_transmit_service = br.ReadUInt32();
		id_skill_learn_service = br.ReadUInt32();
		id_skillpack_learn_service = br.ReadUInt32();
		id_recipe_service = br.ReadUInt32();
		dungeon_service = br.ReadUInt32();
		battle_field_service = br.ReadUInt32();
		item_exchange_service = br.ReadUInt32();
		for (int i = 0; i < combined_services.Length; i++)
		{
			combined_services[i] = br.ReadUInt32();
		}
		id_ai_script = br.ReadInt32();
	}
}
