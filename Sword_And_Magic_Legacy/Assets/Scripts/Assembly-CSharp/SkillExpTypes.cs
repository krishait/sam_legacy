using System.IO;
using GNETSKILL;

public class SkillExpTypes
{
	private class Exp
	{
		public const int EXP_SKILL_INTONATE_MP_LIMIT_MAX = 4;

		public const int EXP_PRC_FIRE_LIMIT_MAX = 4;

		public const int EXP_PRC_PRE_REF_PARAMS_NUM = 8;

		public const int EXP_PRC_TARGET_ACCOUNT_DATA_NUM = 16;

		public const int EXP_PRC_EXT_HURT_NUM = 8;

		public const int EXP_PRC_SELF_ACCOUNT_DATA_NUM = 64;

		public const int EXP_SKILL_PROCESS_SUBOBJ_NUM = 8;

		public const int EXP_PRC_TARGET_PACK_NUM = 8;

		public const int EXP_PRC_SELF_PACK_NUM = 4;

		public const int EXP_PRC_STATEPACK_NUM = 12;

		public const int EXP_SRC_PRE_LIFEPROF_NUM = 8;

		public const int EXP_LIMIT_LIFEPROF = 8;

		public const int EXP_SKLSTATE_EX_CONDITION_NUM = 3;

		public const int EXP_SKLSTATE_EFFECT_NUM = 5;

		public const int EXP_SKLSTATE_INURE_EX_CONDITION_NUM = 3;

		public const int EXP_SUBPRC_FIRE_LIMIT_NUM = 4;

		public const int EXP_SUBPRC_PRE_REF_PARAMS_NUM = 8;

		public const int EXP_SUBPRC_TARGET_ACCOUNT_DATA_NUM = 16;

		public const int EXP_SUBPRC_EXT_HURT_NUM = 8;

		public const int EXP_SUBPRC_SELF_ACCOUNT_DATA_NUM = 64;

		public const int EXP_SUBPRC_STATEPACK_NUM = 8;

		public const int EXP_TALENTPRC_FIRE_LIMIT_NUM = 4;

		public const int EXP_TALENTPRC_PRE_REF_PARAMS_NUM = 8;

		public const int EXP_TALENTPRC_TARGET_ACCOUNT_DATA_NUM = 16;

		public const int EXP_TALENTPRC_EXT_HURT_NUM = 8;

		public const int EXP_TALENTPRC_SELF_ACCOUNT_DATA_NUM = 64;

		public const int EXP_TALENTPRC_STATEPACK_NUM = 8;

		public const int EXP_TALENTPRC_PUT_SUBOBJ_NUM = 8;

		public const int EXP_TALENT_PROC_MAX = 32;
	}

	public enum SDATA_TYPE
	{
		SDT_SKILL_ESSENCE = 0,
		SDT_SKILL_PROCESS = 1,
		SDT_SKILL_EFFECT = 2,
		SDT_SKILL_BUFF = 3,
		SDT_SKILL_LEARN = 4,
		SDT_MAX = 5
	}

	public enum PRAY_TYPE
	{
		NORMAL = 0,
		FORWARD_PRAY = 1,
		REVERSE_PRAY = 2
	}

	public class SKILL_ACTION
	{
		public uint exp_name;

		public uint exp_action_time;

		public void ReadData(BinaryReader br)
		{
			exp_name = br.ReadUInt32();
			exp_action_time = br.ReadUInt32();
		}

		public override string ToString()
		{
			string text = "SKILL_ACTION -->";
			string text2 = text;
			text = text2 + "name = " + exp_name + "; ";
			text2 = text;
			return text2 + "action_time = " + exp_action_time + "; ";
		}

		public string GetName(float[] preRefParams = null)
		{
			return SkillExpressionMan.Instance.GetStringByID(exp_name, preRefParams);
		}

		public int GetActionTime(float[] preRefParams = null)
		{
			return (int)SkillExpressionMan.Instance.GetNumByID(exp_action_time, preRefParams);
		}
	}

	public class SKILL_ESSENCE : SKILL_DATA_BASE
	{
		public uint display_name;

		public uint icon_path;

		public uint mask_character;

		public int level_max;

		public uint type;

		public int origin;

		public int use_type;

		public int time_type;

		public int move_type;

		public int time_display_type;

		public int pray_time;

		public int cooldown_id;

		public uint exp_cooldown_time;

		public int cooldown_id2;

		public uint exp_cooldown_time2;

		public bool ignore_big_control;

		public uint exp_mp_value_premise;

		public int select_target_type;

		public int player_state_required;

		public uint buff_premise;

		public uint exp_pray_pursue_distance;

		public uint exp_pray_max_distance;

		public uint learn_id;

		public uint exp_fight_value;

		public uint fight_value_type;

		public uint process_num;

		public uint[] process_id = new uint[16];

		public override void ReadData(BinaryReader br)
		{
			base.ReadData(br);
			display_name = br.ReadUInt32();
			icon_path = br.ReadUInt32();
			mask_character = br.ReadUInt32();
			level_max = br.ReadInt32();
			type = br.ReadUInt32();
			origin = br.ReadInt32();
			use_type = br.ReadInt32();
			time_type = br.ReadInt32();
			move_type = br.ReadInt32();
			time_display_type = br.ReadInt32();
			pray_time = br.ReadInt32();
			cooldown_id = br.ReadInt32();
			exp_cooldown_time = br.ReadUInt32();
			cooldown_id2 = br.ReadInt32();
			exp_cooldown_time2 = br.ReadUInt32();
			ignore_big_control = br.ReadInt32() != 0;
			exp_mp_value_premise = br.ReadUInt32();
			select_target_type = br.ReadInt32();
			player_state_required = br.ReadInt32();
			buff_premise = br.ReadUInt32();
			exp_pray_pursue_distance = br.ReadUInt32();
			exp_pray_max_distance = br.ReadUInt32();
			learn_id = br.ReadUInt32();
			exp_fight_value = br.ReadUInt32();
			fight_value_type = br.ReadUInt32();
			for (int i = 0; i < process_id.Length; i++)
			{
				process_id[i] = br.ReadUInt32();
				if (process_id[i] != 0)
				{
					process_num++;
				}
			}
		}

		public override string ToString()
		{
			string text = "ESSENCE -->";
			string text2 = text;
			text = text2 + "id = " + id + ";\n";
			text = text + "name = " + name + ";\n";
			text2 = text;
			text = text2 + "display_name = " + display_name + ";\n";
			text2 = text;
			text = text2 + "icon_path = " + icon_path + ";\n";
			text2 = text;
			text = text2 + "mask_character = " + mask_character + ";\n";
			text2 = text;
			text = text2 + "level_max = " + level_max + ";\n";
			text2 = text;
			text = text2 + "type = " + type + ";\n";
			text2 = text;
			text = text2 + "origin = " + origin + ";\n";
			text2 = text;
			text = text2 + "use_type = " + use_type + ";\n";
			text2 = text;
			text = text2 + "time_type = " + time_type + ";\n";
			text2 = text;
			text = text2 + "move_type = " + move_type + ";\n";
			text2 = text;
			text = text2 + "time_display_type = " + time_display_type + ";\n";
			text2 = text;
			text = text2 + "cooldown_id = " + cooldown_id + ";\n";
			text2 = text;
			text = text2 + "exp_cooldown_time = " + exp_cooldown_time + ";\n";
			text2 = text;
			text = text2 + "cooldown_id2 = " + cooldown_id2 + ";\n";
			text2 = text;
			text = text2 + "exp_cooldown_time2 = " + exp_cooldown_time2 + ";\n";
			text2 = text;
			text = text2 + "mp_type_premise = " + ignore_big_control + ";\n";
			text2 = text;
			text = text2 + "exp_mp_value_premise = " + exp_mp_value_premise + ";\n";
			text2 = text;
			text = text2 + "select_target_type = " + select_target_type + ";\n";
			text2 = text;
			text = text2 + "player_state_required = " + player_state_required + ";\n";
			text2 = text;
			text = text2 + "buff_premise = " + buff_premise + ";\n";
			text2 = text;
			text = text2 + "exp_pray_pursue_distance = " + exp_pray_pursue_distance + ";\n";
			text2 = text;
			text = text2 + "exp_pray_max_distance = " + exp_pray_max_distance + ";\n";
			text2 = text;
			text = text2 + "learn_id = " + learn_id + ";\n";
			text2 = text;
			text = text2 + "fight_value = " + exp_fight_value + ";\n";
			text2 = text;
			text = text2 + "fight_value_type = " + fight_value_type + ";\n";
			return text + "process_id = " + CommonUtility.ConvertListToString(process_id) + ";\n";
		}

		public int GetFightValue()
		{
			return (int)UESkill.GetExprNumValueByIndex(exp_fight_value);
		}
	}

	public class SKILL_PROCESS : SKILL_DATA_BASE
	{
		public struct ExtDamage
		{
			public int ext_damage_type;

			public uint ext_damage_vale;
		}

		public struct State_param
		{
			public uint state_param;

			public uint state_data;
		}

		public class State
		{
			public uint state_id;

			public State_param[] exp_state_param = new State_param[5];

			public uint exp_state_time;

			public uint exp_state_probability;

			public override string ToString()
			{
				string text = "State -->";
				string text2 = text;
				text = text2 + "state_id = " + state_id + "; ";
				text = text + "exp_state_param = " + CommonUtility.ConvertListToString(exp_state_param) + "; ";
				text2 = text;
				text = text2 + "exp_state_time = " + exp_state_time + "; ";
				text2 = text;
				return text2 + "exp_state_probability = " + exp_state_probability + "; ";
			}
		}

		public class SubObj
		{
			public uint exp_subobj_id;

			public uint exp_subobj_gen_type;

			public uint exp_subobj_gen_angle;

			public uint exp_subobj_gen_distance;

			public uint exp_subobj_gen_prob;

			public uint exp_subobj_replace_perform_id;

			public uint exp_subobj_delay;

			public uint exp_subobj_is3ddir;

			public uint exp_subobj_height;

			public uint exp_subobj_size_ratio;

			public uint[] exp_reserved = new uint[4];

			public void ReadData(BinaryReader br)
			{
				exp_subobj_id = br.ReadUInt32();
				exp_subobj_gen_type = br.ReadUInt32();
				exp_subobj_gen_angle = br.ReadUInt32();
				exp_subobj_gen_distance = br.ReadUInt32();
				exp_subobj_gen_prob = br.ReadUInt32();
				exp_subobj_replace_perform_id = br.ReadUInt32();
				exp_subobj_delay = br.ReadUInt32();
				exp_subobj_is3ddir = br.ReadUInt32();
				exp_subobj_height = br.ReadUInt32();
				exp_subobj_size_ratio = br.ReadUInt32();
				for (int i = 0; i < exp_reserved.Length; i++)
				{
					exp_reserved[i] = br.ReadUInt32();
				}
			}
		}

		public int type;

		public int damage_type;

		public int req_mp_type;

		public uint exp_req_map_value;

		public uint exp_duration;

		public int player_dir_adjust;

		public int camera_adjust;

		public uint exp_circle_break_condition;

		public uint exp_quit_condition;

		public uint exp_max_charge_time;

		public uint exp_skip_condition;

		public int immune_mask;

		public uint[] exp_pre_ref_params = new uint[8];

		public uint[] exp_target_account_data = new uint[16];

		public int move_type;

		public int move_style;

		public uint exp_move_dis_scale;

		public int move_param;

		public uint exp_move_dis_min;

		public uint exp_move_dis_max;

		public uint[] exp_self_account_data = new uint[64];

		public int range_type;

		public uint exp_range_param1;

		public uint exp_range_param2;

		public int target_type;

		public uint exp_max_coverage;

		public int target_affect_dt;

		public int target_affect_dl;

		public uint exp_target_affect_fs;

		public State[] states = new State[12];

		public SKILL_ACTION action = new SKILL_ACTION();

		public SKILL_ACTION servant_action = new SKILL_ACTION();

		public SKILL_ACTION following_action = new SKILL_ACTION();

		public float cam_modify_pitch;

		public float cam_modify_yaw;

		public float cam_modify_distance;

		public int cam_modify_time;

		public SKILL_ACTION victim_action = new SKILL_ACTION();

		public uint cam_animation_path;

		public SubObj[] subobj = new SubObj[8];

		public int id_summon_monster;

		public GEN_MONSTER_TYPE generate_type;

		public uint exp_gen_range;

		public uint exp_gen_angle;

		public uint exp_gen_distance;

		public uint exp_gen_time;

		public uint exp_gen_number;

		public uint exp_gen_maxhp;

		public uint exp_gen_level;

		public uint exp_gen_attack;

		public MONSTER_CAMP_TYPE camp_type;

		public EXP_CAMP_MASK camp_mask;

		public int count_ctrl_group_id;

		public uint exp_count_max;

		public MAX_PROC_TYPE max_proc_type;

		public SUMMONER_DIE_PROC_TYPE summoner_die_proc;

		public float min_judge_height;

		public float max_judge_height;

		public override void ReadData(BinaryReader br)
		{
			base.ReadData(br);
			type = br.ReadInt32();
			damage_type = br.ReadInt32();
			req_mp_type = br.ReadInt32();
			exp_req_map_value = br.ReadUInt32();
			exp_duration = br.ReadUInt32();
			player_dir_adjust = br.ReadInt32();
			camera_adjust = br.ReadInt32();
			exp_circle_break_condition = br.ReadUInt32();
			exp_quit_condition = br.ReadUInt32();
			exp_max_charge_time = br.ReadUInt32();
			exp_skip_condition = br.ReadUInt32();
			immune_mask = br.ReadInt32();
			for (int i = 0; i < exp_pre_ref_params.Length; i++)
			{
				exp_pre_ref_params[i] = br.ReadUInt32();
			}
			for (int j = 0; j < exp_target_account_data.Length; j++)
			{
				exp_target_account_data[j] = br.ReadUInt32();
			}
			move_type = br.ReadInt32();
			move_style = br.ReadInt32();
			exp_move_dis_scale = br.ReadUInt32();
			move_param = br.ReadInt32();
			exp_move_dis_min = br.ReadUInt32();
			exp_move_dis_max = br.ReadUInt32();
			for (int k = 0; k < exp_self_account_data.Length; k++)
			{
				exp_self_account_data[k] = br.ReadUInt32();
			}
			range_type = br.ReadInt32();
			exp_range_param1 = br.ReadUInt32();
			exp_range_param2 = br.ReadUInt32();
			target_type = br.ReadInt32();
			exp_max_coverage = br.ReadUInt32();
			target_affect_dt = br.ReadInt32();
			target_affect_dl = br.ReadInt32();
			exp_target_affect_fs = br.ReadUInt32();
			for (int l = 0; l < states.Length; l++)
			{
				states[l] = new State();
				states[l].state_id = br.ReadUInt32();
				for (int m = 0; m < states[l].exp_state_param.Length; m++)
				{
					states[l].exp_state_param[m].state_param = br.ReadUInt32();
					states[l].exp_state_param[m].state_data = br.ReadUInt32();
				}
				states[l].exp_state_time = br.ReadUInt32();
				states[l].exp_state_probability = br.ReadUInt32();
			}
			action.ReadData(br);
			servant_action.ReadData(br);
			following_action.ReadData(br);
			cam_modify_pitch = br.ReadSingle();
			cam_modify_yaw = br.ReadSingle();
			cam_modify_distance = br.ReadSingle();
			cam_modify_time = br.ReadInt32();
			victim_action.ReadData(br);
			cam_animation_path = br.ReadUInt32();
			for (int n = 0; n < subobj.Length; n++)
			{
				subobj[n] = new SubObj();
				subobj[n].ReadData(br);
			}
			id_summon_monster = br.ReadInt32();
			generate_type = (GEN_MONSTER_TYPE)br.ReadInt32();
			exp_gen_range = br.ReadUInt32();
			exp_gen_angle = br.ReadUInt32();
			exp_gen_distance = br.ReadUInt32();
			exp_gen_time = br.ReadUInt32();
			exp_gen_number = br.ReadUInt32();
			exp_gen_maxhp = br.ReadUInt32();
			exp_gen_level = br.ReadUInt32();
			exp_gen_attack = br.ReadUInt32();
			camp_type = (MONSTER_CAMP_TYPE)br.ReadInt32();
			camp_mask = (EXP_CAMP_MASK)br.ReadInt32();
			count_ctrl_group_id = br.ReadInt32();
			exp_count_max = br.ReadUInt32();
			max_proc_type = (MAX_PROC_TYPE)br.ReadInt32();
			summoner_die_proc = (SUMMONER_DIE_PROC_TYPE)br.ReadInt32();
			min_judge_height = br.ReadSingle();
			max_judge_height = br.ReadSingle();
		}

		public override string ToString()
		{
			string text = "PROCESS -->";
			string text2 = text;
			text = text2 + "id = " + id + ";\n";
			text = text + "name = " + name + ";\n";
			text2 = text;
			text = text2 + "type = " + type + ";\n";
			text2 = text;
			text = text2 + "damage_type = " + damage_type + ";\n";
			text2 = text;
			text = text2 + "req_mp_type = " + req_mp_type + ";\n";
			text2 = text;
			text = text2 + "exp_req_map_value = " + exp_req_map_value + ";\n";
			text2 = text;
			text = text2 + "exp_duration = " + exp_duration + ";\n";
			text2 = text;
			text = text2 + "player_dir_adjust = " + player_dir_adjust + ";\n";
			text2 = text;
			text = text2 + "camera_adjust = " + camera_adjust + ";\n";
			text2 = text;
			text = text2 + "exp_circle_break_condition = " + exp_circle_break_condition + ";\n";
			text2 = text;
			text = text2 + "exp_quit_condition = " + exp_quit_condition + ";\n";
			text2 = text;
			text = text2 + "exp_max_charge_time = " + exp_max_charge_time + ";\n";
			text2 = text;
			text = text2 + "exp_skip_condition = " + exp_skip_condition + ";\n";
			text2 = text;
			text = text2 + "immune_mask = " + immune_mask + ";\n";
			text2 = text;
			text = text2 + "camera_adjust = " + camera_adjust + ";\n";
			text = text + "exp_pre_ref_params = " + CommonUtility.ConvertListToString(exp_pre_ref_params) + ";\n";
			text = text + "exp_target_account_data = " + CommonUtility.ConvertListToString(exp_target_account_data) + ";\n";
			text2 = text;
			text = text2 + "move_type = " + move_type + ";\n";
			text2 = text;
			text = text2 + "move_style = " + move_style + ";\n";
			text2 = text;
			text = text2 + "exp_move_dis_scale = " + exp_move_dis_scale + ";\n";
			text2 = text;
			text = text2 + "move_dir_angle = " + move_param + ";\n";
			text2 = text;
			text = text2 + "exp_move_dis_min = " + exp_move_dis_min + ";\n";
			text2 = text;
			text = text2 + "move_dis_max = " + exp_move_dis_max + ";\n";
			text = text + "exp_self_account_data = " + CommonUtility.ConvertListToString(exp_self_account_data) + ";\n";
			text2 = text;
			text = text2 + "range_type = " + range_type + ";\n";
			text2 = text;
			text = text2 + "exp_range_param1 = " + exp_range_param1 + ";\n";
			text2 = text;
			text = text2 + "exp_range_param2 = " + exp_range_param2 + ";\n";
			text2 = text;
			text = text2 + "target_type = " + target_type + ";\n";
			text2 = text;
			text = text2 + "exp_max_coverage = " + exp_max_coverage + ";\n";
			text2 = text;
			text = text2 + "target_affect_dt = " + target_affect_dt + ";\n";
			text2 = text;
			text = text2 + "target_affect_dl = " + target_affect_dl + ";\n";
			text2 = text;
			text = text2 + "exp_target_affect_fs = " + exp_target_affect_fs + ";\n";
			text += "states = \n";
			int num = 0;
			for (int i = 0; i < states.Length; i++)
			{
				text2 = text;
				text = text2 + num + " " + states[i].ToString() + "\n";
				num++;
			}
			text = text + "action = " + action.ToString() + ";\n";
			text = text + "action = " + servant_action.ToString() + ";\n";
			text = text + "action = " + following_action.ToString() + ";\n";
			text = text + "action = " + victim_action.ToString() + ";\n";
			text2 = text;
			text = text2 + "id_summon_monster = " + id_summon_monster + ";\n";
			text2 = text;
			return text2 + "count_max = " + exp_count_max + ";\n";
		}

		public string GetName(float[] preRefParams = null)
		{
			return SkillExpressionMan.Instance.GetStringByID(cam_animation_path, preRefParams);
		}
	}

	public class SKILL_EFFECT : SKILL_DATA_BASE
	{
		public string execute_way;

		public string mask;

		public override void ReadData(BinaryReader br)
		{
			base.ReadData(br);
			execute_way = CommonUtility.ReadUnicodeString(br, 32);
			mask = CommonUtility.ReadUnicodeString(br, 32);
		}

		public override string ToString()
		{
			string text = "Effect -->";
			string text2 = text;
			text = text2 + "id = " + id + ";\n";
			text = text + "name = " + name + ";\n";
			text = text + "execute_way = " + execute_way + ";\n";
			return text + "mask = " + mask + ";\n";
		}
	}

	public class SKILL_BUFF : SKILL_DATA_BASE
	{
		public struct WorkCondition
		{
			public int condition_ex;

			public int condition_ex_param;

			public int condition_ex_max;

			public void ReadData(BinaryReader br)
			{
				condition_ex = br.ReadInt32();
				condition_ex_param = br.ReadInt32();
				condition_ex_max = br.ReadInt32();
			}
		}

		public struct Effect
		{
			public uint effect;

			public float effect_data;

			public int effect_param;

			public void ReadData(BinaryReader br)
			{
				effect = br.ReadUInt32();
				effect_data = br.ReadSingle();
				effect_param = br.ReadInt32();
			}
		}

		public struct QuitCondition
		{
			public int condition_ex;

			public int condition_ex_param;

			public void ReadData(BinaryReader br)
			{
				condition_ex = br.ReadInt32();
				condition_ex_param = br.ReadInt32();
			}
		}

		public const int EXP_SKLSTATE_WORK_CONDITION_NUM = 3;

		public const int EXP_SKLSTATE_EFFECT_NUM = 5;

		public const int EXP_SKLSTATE_QUIT_CONDITION_NUM = 3;

		public uint icon;

		public int priority;

		public int attach_visual_id;

		public int activate_visual_id;

		public uint takeEffectDes;

		public int buffdes;

		public int reserved;

		public int attNameID;

		public uint shaderid;

		public float shape_change;

		public float color_change;

		public uint type;

		public int level_lower_limit;

		public int level_upper_limit;

		public uint character_limit;

		public int time_type;

		public int duration;

		public bool is_count_buff;

		public int buff_count;

		public int debuff;

		public int attrib_state_anti;

		public int condition;

		public int initial;

		public WorkCondition[] workConditon = new WorkCondition[3];

		public Effect[] effect = new Effect[5];

		public QuitCondition[] quitCondition = new QuitCondition[3];

		public int pile_up;

		public int pile_num_max;

		public uint props;

		public bool doModifyCam;

		public float camPitchMax;

		public float camPitchMin;

		public float camDistance;

		public override void ReadData(BinaryReader br)
		{
			base.ReadData(br);
			icon = br.ReadUInt32();
			priority = br.ReadInt32();
			attach_visual_id = br.ReadInt32();
			activate_visual_id = br.ReadInt32();
			takeEffectDes = br.ReadUInt32();
			buffdes = br.ReadInt32();
			reserved = br.ReadInt32();
			attNameID = br.ReadInt32();
			shaderid = br.ReadUInt32();
			shape_change = br.ReadSingle();
			color_change = br.ReadSingle();
			type = br.ReadUInt32();
			level_lower_limit = br.ReadInt32();
			level_upper_limit = br.ReadInt32();
			character_limit = br.ReadUInt32();
			time_type = br.ReadInt32();
			duration = br.ReadInt32();
			is_count_buff = br.ReadInt32() != 0;
			buff_count = br.ReadInt32();
			debuff = br.ReadInt32();
			attrib_state_anti = br.ReadInt32();
			condition = br.ReadInt32();
			initial = br.ReadInt32();
			for (int i = 0; i < workConditon.Length; i++)
			{
				workConditon[i].ReadData(br);
			}
			for (int j = 0; j < effect.Length; j++)
			{
				effect[j].ReadData(br);
			}
			for (int k = 0; k < quitCondition.Length; k++)
			{
				quitCondition[k].ReadData(br);
			}
			pile_up = br.ReadInt32();
			pile_num_max = br.ReadInt32();
			props = br.ReadUInt32();
			doModifyCam = br.ReadInt32() != 0;
			camPitchMax = br.ReadSingle();
			camPitchMin = br.ReadSingle();
			camDistance = br.ReadSingle();
		}

		public string GetAttName()
		{
			return SkillExpressionMan.Instance.GetStringByID((uint)attNameID);
		}
	}

	public class SKILL_DATA_BASE
	{
		public uint id;

		public string name;

		public virtual void ReadData(BinaryReader br)
		{
			id = br.ReadUInt32();
			name = CommonUtility.ReadUnicodeString(br, 32);
		}
	}

	public class SKILL_LEARN : SKILL_DATA_BASE
	{
		public int skill_id;

		public int init_unlock_level;

		public int init_unlock_money;

		public int init_unlock_tool_id;

		public int init_unlock_tool_num;

		public int upgrade_tool_id;

		public int[] upgradeMoney;

		public int[] upgradetool_num;

		public int[] upgradeContribute;

		public override void ReadData(BinaryReader br)
		{
			base.ReadData(br);
			skill_id = br.ReadInt32();
			init_unlock_level = br.ReadInt32();
			init_unlock_money = br.ReadInt32();
			init_unlock_tool_id = br.ReadInt32();
			init_unlock_tool_num = br.ReadInt32();
			upgrade_tool_id = br.ReadInt32();
			upgradeMoney = new int[120];
			for (int i = 0; i < upgradeMoney.Length; i++)
			{
				upgradeMoney[i] = br.ReadInt32();
			}
			upgradetool_num = new int[120];
			for (int j = 0; j < upgradetool_num.Length; j++)
			{
				upgradetool_num[j] = br.ReadInt32();
			}
			upgradeContribute = new int[120];
			for (int k = 0; k < upgradeContribute.Length; k++)
			{
				upgradeContribute[k] = br.ReadInt32();
			}
		}
	}

	public const uint SKILLDATA_VERSION = 26u;
}
