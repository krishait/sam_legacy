using System.IO;

public class CHARACTER_CLASS_CONFIG : DATA_CONFIG
{
	public class PROF_LVL_PROP
	{
		public int level_required;

		public float hp;

		public float mp;

		public float xp;

		public float min_att;

		public float max_att;

		public float defence;

		public float hit;

		public float evade;

		public float crit_rate;

		public float crit_damage;

		public float anti_crit_rate;

		public float anti_crit_damage;

		public float[] prop_master = new float[15];

		public float[] prop_resist = new float[15];

		public int initial_combat;

		public float lvlup_hp;

		public float lvlup_mp;

		public float lvlup_xp;

		public float lvlup_min_att;

		public float lvlup_max_att;

		public float lvlup_defence;

		public float lvlup_hit;

		public float lvlup_evade;

		public float lvlup_crit_rate;

		public float lvlup_crit_damage;

		public float lvlup_anti_crit_rate;

		public float lvlup_anti_crit_damage;

		public float[] lvlup_prop_master = new float[15];

		public float[] lvlup_prop_resist = new float[15];

		public int lvlup_combat;
	}

	public struct SHADOW_ATK
	{
		public int skill_id;

		public int skill_level;

		public float prob;
	}

	public struct QTE_BTN
	{
		public float posX;

		public float posY;

		public int show_duration_mill;

		public int show_delay_mill;
	}

	public class QTE_STAGE
	{
		public QTE_BTN[] btns = new QTE_BTN[6];

		public int trigger_skill_id;

		public int valuePerLevel;
	}

	public class PASSIVE_SKILL
	{
		public int skill_id;

		public int premise_skill_id;

		public int premise_skill_level;

		public int related_skill_id;

		public int related_skill_enhance_lvl;
	}

	public class INNATE_PASSIVE_SKILL
	{
		public int skillid;
	}

	public class BLOOD_SKILL
	{
		public int skill_id;

		public int premise_skill_id;

		public int premise_skill_level;
	}

	public uint character_class_id;

	public int attack_skill_id;

	public int attack_range;

	public uint unarmed_normal_attack_skill_id;

	public int permit_second_prof;

	public PROF_LVL_PROP[] lvl_prop_data = new PROF_LVL_PROP[6];

	public float pierce_att;

	public float direct_att;

	public float damage_rate;

	public float phy_dmg_anti;

	public float magic_dmg_anti;

	public int cure_fix;

	public float cure_rate;

	public int[] hp_gen = new int[2];

	public int[] mp_gen = new int[2];

	public int[] xp_gen = new int[2];

	public float smash;

	public float parry;

	public float shell;

	public float penetration;

	public int qte_enter_skill_id;

	public int qte_stage_num;

	public QTE_STAGE[] qte_stage = new QTE_STAGE[6];

	public SHADOW_ATK[] shadow_monster_attack_skill = new SHADOW_ATK[2];

	public uint default_skin_id;

	public PASSIVE_SKILL[] passive_skill = new PASSIVE_SKILL[10];

	public INNATE_PASSIVE_SKILL[] innate_passive_skill = new INNATE_PASSIVE_SKILL[5];

	public int blood_skill_stage_num;

	public int blood_skill_rune_num;

	public BLOOD_SKILL[] blood_skill = new BLOOD_SKILL[20];

	public override void load_data(BinaryReader br)
	{
		character_class_id = br.ReadUInt32();
		attack_skill_id = br.ReadInt32();
		attack_range = br.ReadInt32();
		unarmed_normal_attack_skill_id = br.ReadUInt32();
		permit_second_prof = br.ReadInt32();
		for (int i = 0; i < lvl_prop_data.Length; i++)
		{
			lvl_prop_data[i] = new PROF_LVL_PROP();
			lvl_prop_data[i].level_required = br.ReadInt32();
			lvl_prop_data[i].hp = br.ReadSingle();
			lvl_prop_data[i].mp = br.ReadSingle();
			lvl_prop_data[i].xp = br.ReadSingle();
			lvl_prop_data[i].min_att = br.ReadSingle();
			lvl_prop_data[i].max_att = br.ReadSingle();
			lvl_prop_data[i].defence = br.ReadSingle();
			lvl_prop_data[i].hit = br.ReadSingle();
			lvl_prop_data[i].evade = br.ReadSingle();
			lvl_prop_data[i].crit_rate = br.ReadSingle();
			lvl_prop_data[i].crit_damage = br.ReadSingle();
			lvl_prop_data[i].anti_crit_rate = br.ReadSingle();
			lvl_prop_data[i].anti_crit_damage = br.ReadSingle();
			for (int j = 0; j < lvl_prop_data[i].prop_master.Length; j++)
			{
				lvl_prop_data[i].prop_master[j] = br.ReadSingle();
			}
			for (int k = 0; k < lvl_prop_data[i].prop_resist.Length; k++)
			{
				lvl_prop_data[i].prop_resist[k] = br.ReadSingle();
			}
			lvl_prop_data[i].initial_combat = br.ReadInt32();
			lvl_prop_data[i].lvlup_hp = br.ReadSingle();
			lvl_prop_data[i].lvlup_mp = br.ReadSingle();
			lvl_prop_data[i].lvlup_xp = br.ReadSingle();
			lvl_prop_data[i].lvlup_min_att = br.ReadSingle();
			lvl_prop_data[i].lvlup_max_att = br.ReadSingle();
			lvl_prop_data[i].lvlup_defence = br.ReadSingle();
			lvl_prop_data[i].lvlup_hit = br.ReadSingle();
			lvl_prop_data[i].lvlup_evade = br.ReadSingle();
			lvl_prop_data[i].lvlup_crit_rate = br.ReadSingle();
			lvl_prop_data[i].lvlup_crit_damage = br.ReadSingle();
			lvl_prop_data[i].lvlup_anti_crit_rate = br.ReadSingle();
			lvl_prop_data[i].lvlup_anti_crit_damage = br.ReadSingle();
			for (int l = 0; l < lvl_prop_data[i].lvlup_prop_master.Length; l++)
			{
				lvl_prop_data[i].lvlup_prop_master[l] = br.ReadSingle();
			}
			for (int m = 0; m < lvl_prop_data[i].lvlup_prop_resist.Length; m++)
			{
				lvl_prop_data[i].lvlup_prop_resist[m] = br.ReadSingle();
			}
			lvl_prop_data[i].lvlup_combat = br.ReadInt32();
		}
		pierce_att = br.ReadSingle();
		direct_att = br.ReadSingle();
		damage_rate = br.ReadSingle();
		phy_dmg_anti = br.ReadSingle();
		magic_dmg_anti = br.ReadSingle();
		cure_fix = br.ReadInt32();
		cure_rate = br.ReadSingle();
		for (int n = 0; n < hp_gen.Length; n++)
		{
			hp_gen[n] = br.ReadInt32();
		}
		for (int num = 0; num < mp_gen.Length; num++)
		{
			mp_gen[num] = br.ReadInt32();
		}
		for (int num2 = 0; num2 < xp_gen.Length; num2++)
		{
			xp_gen[num2] = br.ReadInt32();
		}
		smash = br.ReadSingle();
		parry = br.ReadSingle();
		shell = br.ReadSingle();
		penetration = br.ReadSingle();
		qte_enter_skill_id = br.ReadInt32();
		qte_stage_num = br.ReadInt32();
		for (int num3 = 0; num3 < qte_stage.Length; num3++)
		{
			qte_stage[num3] = new QTE_STAGE();
			for (int num4 = 0; num4 < qte_stage[num3].btns.Length; num4++)
			{
				qte_stage[num3].btns[num4].posX = br.ReadSingle();
				qte_stage[num3].btns[num4].posY = br.ReadSingle();
				qte_stage[num3].btns[num4].show_duration_mill = br.ReadInt32();
				qte_stage[num3].btns[num4].show_delay_mill = br.ReadInt32();
			}
			qte_stage[num3].trigger_skill_id = br.ReadInt32();
			qte_stage[num3].valuePerLevel = br.ReadInt32();
		}
		for (int num5 = 0; num5 < shadow_monster_attack_skill.Length; num5++)
		{
			shadow_monster_attack_skill[num5].skill_id = br.ReadInt32();
			shadow_monster_attack_skill[num5].skill_level = br.ReadInt32();
			shadow_monster_attack_skill[num5].prob = br.ReadSingle();
		}
		default_skin_id = br.ReadUInt32();
		for (int num6 = 0; num6 < passive_skill.Length; num6++)
		{
			passive_skill[num6] = new PASSIVE_SKILL();
			passive_skill[num6].skill_id = br.ReadInt32();
			passive_skill[num6].premise_skill_id = br.ReadInt32();
			passive_skill[num6].premise_skill_level = br.ReadInt32();
			passive_skill[num6].related_skill_id = br.ReadInt32();
			passive_skill[num6].related_skill_enhance_lvl = br.ReadInt32();
		}
		for (int num7 = 0; num7 < innate_passive_skill.Length; num7++)
		{
			innate_passive_skill[num7] = new INNATE_PASSIVE_SKILL();
			innate_passive_skill[num7].skillid = br.ReadInt32();
		}
		blood_skill_stage_num = br.ReadInt32();
		blood_skill_rune_num = br.ReadInt32();
		for (int num8 = 0; num8 < blood_skill.Length; num8++)
		{
			blood_skill[num8] = new BLOOD_SKILL();
			blood_skill[num8].skill_id = br.ReadInt32();
			blood_skill[num8].premise_skill_id = br.ReadInt32();
			blood_skill[num8].premise_skill_level = br.ReadInt32();
		}
	}
}
