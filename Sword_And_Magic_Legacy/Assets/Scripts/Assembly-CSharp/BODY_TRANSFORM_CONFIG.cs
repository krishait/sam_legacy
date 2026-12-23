using System.IO;

public class BODY_TRANSFORM_CONFIG : DATA_CONFIG
{
	public class ADDON_PASSIVE_SKILL
	{
		public uint id;

		public int level;
	}

	public const int TRANS_TYPE_SIMPLE = 0;

	public const int TRANS_TYPE_WHOLE = 1;

	public int transform_type;

	public uint transform_name_text_id;

	public uint whole_trans_model;

	public uint skin_id;

	public uint weapon_id;

	public uint wing_id;

	public int effect_lvl;

	public uint is_forbid_prof_skill;

	public uint is_unsummon_pet;

	public uint is_hide_fight_power_wing;

	public uint addon_skill_macro;

	public int addon_normal_skill_level;

	public int[] addon_macro_skill_level = new int[4];

	public ADDON_PASSIVE_SKILL[] addon_passive_skill = new ADDON_PASSIVE_SKILL[2];

	public uint is_replace_shortcut_bar;

	public uint is_disable_jump;

	public uint is_disable_dash;

	public uint is_disable_mounting;

	public uint is_disable_fly;

	public uint is_disable_name_info;

	public uint is_detail_target;

	public override void load_data(BinaryReader br)
	{
		transform_type = br.ReadInt32();
		transform_name_text_id = br.ReadUInt32();
		whole_trans_model = br.ReadUInt32();
		skin_id = br.ReadUInt32();
		weapon_id = br.ReadUInt32();
		wing_id = br.ReadUInt32();
		effect_lvl = br.ReadInt32();
		is_forbid_prof_skill = br.ReadUInt32();
		is_unsummon_pet = br.ReadUInt32();
		is_hide_fight_power_wing = br.ReadUInt32();
		addon_skill_macro = br.ReadUInt32();
		addon_normal_skill_level = br.ReadInt32();
		for (int i = 0; i < addon_macro_skill_level.Length; i++)
		{
			addon_macro_skill_level[i] = br.ReadInt32();
		}
		for (int j = 0; j < addon_passive_skill.Length; j++)
		{
			ADDON_PASSIVE_SKILL aDDON_PASSIVE_SKILL = new ADDON_PASSIVE_SKILL();
			aDDON_PASSIVE_SKILL.id = br.ReadUInt32();
			aDDON_PASSIVE_SKILL.level = br.ReadInt32();
			addon_passive_skill[j] = aDDON_PASSIVE_SKILL;
		}
		is_replace_shortcut_bar = br.ReadUInt32();
		is_disable_jump = br.ReadUInt32();
		is_disable_dash = br.ReadUInt32();
		is_disable_mounting = br.ReadUInt32();
		is_disable_fly = br.ReadUInt32();
		is_disable_name_info = br.ReadUInt32();
		is_detail_target = br.ReadUInt32();
	}
}
