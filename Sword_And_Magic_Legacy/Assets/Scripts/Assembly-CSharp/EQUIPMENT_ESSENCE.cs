using System.IO;

public class EQUIPMENT_ESSENCE : DATA_ESSENCE
{
	public uint equip_type;

	public uint equip_mask;

	public uint file_model_male;

	public uint file_model_female;

	public uint file_model_male_l;

	public uint file_model_female_l;

	public int skin_id;

	public uint is_can_change_color;

	public uint show_suit_flag;

	public int level;

	public uint character_combo_id;

	public uint require_gender;

	public int require_level;

	public int hp;

	public int mp;

	public int min_dmg;

	public int max_dmg;

	public int defence;

	public int hit;

	public int dodge;

	public int fight_power;

	public int prop_ran_id;

	public int addon_num;

	public uint refine_slot_id;

	public uint refine_slot_num;

	public uint random_all_id;

	public uint random_all_num;

	public uint refine_slot_money;

	public uint[] id_prop_storage = new uint[6];

	public uint id_spe_prop_storate;

	public uint id_suit_conf;

	public uint gem_slot_num;

	public uint id_gem_slot_type_rand_conf;

	public uint max_enhance_level;

	public uint ext_ID;

	public uint id_enhance_data_conf;

	public uint compose_conf_id;

	public uint money_compose;

	public uint decompose_conf_id;

	public uint money_decompose;

	public bool can_upgrade;

	public int upgrade_min;

	public int upgrade_max;

	public uint upgrade_config_id;

	public uint casting_tmpl_id;

	public int casting_res_tid;

	public bool can_be_merged;

	public int equipsoul_limit_star;

	public int max_advance_level;

	public override void load_data(BinaryReader br)
	{
		equip_type = br.ReadUInt32();
		equip_mask = br.ReadUInt32();
		file_model_male = br.ReadUInt32();
		file_model_female = br.ReadUInt32();
		file_model_male_l = br.ReadUInt32();
		file_model_female_l = br.ReadUInt32();
		skin_id = br.ReadInt32();
		is_can_change_color = br.ReadUInt32();
		show_suit_flag = br.ReadUInt32();
		level = br.ReadInt32();
		character_combo_id = br.ReadUInt32();
		require_gender = br.ReadUInt32();
		require_level = br.ReadInt32();
		hp = br.ReadInt32();
		mp = br.ReadInt32();
		min_dmg = br.ReadInt32();
		max_dmg = br.ReadInt32();
		defence = br.ReadInt32();
		hit = br.ReadInt32();
		dodge = br.ReadInt32();
		fight_power = br.ReadInt32();
		prop_ran_id = br.ReadInt32();
		addon_num = br.ReadInt32();
		refine_slot_id = br.ReadUInt32();
		refine_slot_num = br.ReadUInt32();
		random_all_id = br.ReadUInt32();
		random_all_num = br.ReadUInt32();
		refine_slot_money = br.ReadUInt32();
		for (int i = 0; i < id_prop_storage.Length; i++)
		{
			id_prop_storage[i] = br.ReadUInt32();
		}
		id_spe_prop_storate = br.ReadUInt32();
		id_suit_conf = br.ReadUInt32();
		gem_slot_num = br.ReadUInt32();
		id_gem_slot_type_rand_conf = br.ReadUInt32();
		max_enhance_level = br.ReadUInt32();
		ext_ID = br.ReadUInt32();
		id_enhance_data_conf = br.ReadUInt32();
		compose_conf_id = br.ReadUInt32();
		money_compose = br.ReadUInt32();
		decompose_conf_id = br.ReadUInt32();
		money_decompose = br.ReadUInt32();
		can_upgrade = br.ReadInt32() != 0;
		upgrade_min = br.ReadInt32();
		upgrade_max = br.ReadInt32();
		upgrade_config_id = br.ReadUInt32();
		casting_tmpl_id = br.ReadUInt32();
		casting_res_tid = br.ReadInt32();
		can_be_merged = br.ReadInt32() == 1;
		equipsoul_limit_star = br.ReadInt32();
		max_advance_level = br.ReadInt32();
	}
}
