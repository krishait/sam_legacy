using System.IO;

public class SUMMON_MONSTER_NPC_PACK_CONFIG : DATA_CONFIG
{
	public uint monster_npc_pack_id;

	public int num;

	public int level_mode;

	public int exist_time;

	public float summon_range;

	public int summon_range_type;

	public int summon_range_angle;

	public int follow_on_summon;

	public int unsummon_on_logout;

	public int follow_attack;

	public int exclusive_mode;

	public uint is_exclusively_visible;

	public uint is_show_master_name;

	public uint link_aggro_to_master;

	public uint link_kill_to_master;

	public uint link_pk_mode_to_master;

	public uint link_combo_to_master;

	public uint summon_master_cast_skill;

	public int summon_master_cast_level;

	public uint is_summon_to_specific_pos;

	public int summon_category;

	public int summon_direction_type;

	public int summon_angle;

	public uint is_show_extra_ui;

	public int extra_ui_skill_id;

	public int extra_ui_icon;

	public uint is_icon_affects_policy;

	public uint summon_prop_inherit_mask;

	public uint summon_param_inherit_servant_id;

	public override void load_data(BinaryReader br)
	{
		monster_npc_pack_id = br.ReadUInt32();
		num = br.ReadInt32();
		level_mode = br.ReadInt32();
		exist_time = br.ReadInt32();
		summon_range = br.ReadSingle();
		summon_range_type = br.ReadInt32();
		summon_range_angle = br.ReadInt32();
		follow_on_summon = br.ReadInt32();
		unsummon_on_logout = br.ReadInt32();
		follow_attack = br.ReadInt32();
		exclusive_mode = br.ReadInt32();
		is_exclusively_visible = br.ReadUInt32();
		is_show_master_name = br.ReadUInt32();
		link_aggro_to_master = br.ReadUInt32();
		link_kill_to_master = br.ReadUInt32();
		link_pk_mode_to_master = br.ReadUInt32();
		link_combo_to_master = br.ReadUInt32();
		summon_master_cast_skill = br.ReadUInt32();
		summon_master_cast_level = br.ReadInt32();
		is_summon_to_specific_pos = br.ReadUInt32();
		summon_category = br.ReadInt32();
		summon_direction_type = br.ReadInt32();
		summon_angle = br.ReadInt32();
		is_show_extra_ui = br.ReadUInt32();
		extra_ui_skill_id = br.ReadInt32();
		extra_ui_icon = br.ReadInt32();
		is_icon_affects_policy = br.ReadUInt32();
		summon_prop_inherit_mask = br.ReadUInt32();
		summon_param_inherit_servant_id = br.ReadUInt32();
	}
}
