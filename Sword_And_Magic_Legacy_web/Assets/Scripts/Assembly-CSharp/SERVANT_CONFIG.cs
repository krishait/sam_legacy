using System.IO;

public class SERVANT_CONFIG : DATA_CONFIG
{
	public class SERVANT_SKILL
	{
		public uint skill_id;

		public int active_req_level;

		public int init_point;
	}

	public int quality;

	public uint icon_path;

	public uint model_path;

	public int req_level;

	public uint stone_id;

	public int init_star;

	public int base_power;

	public int init_attack;

	public float attack_grow;

	public int init_hp;

	public float hp_grow;

	public int init_defense;

	public float defense_grow;

	public SERVANT_SKILL[] skills = new SERVANT_SKILL[4];

	public float model_scale;

	public int refine_tool_id;

	public int refine_tool_num;

	public SERVANT_SKILL assist_skill;

	public override void load_data(BinaryReader br)
	{
		quality = br.ReadInt32();
		icon_path = br.ReadUInt32();
		model_path = br.ReadUInt32();
		req_level = br.ReadInt32();
		stone_id = br.ReadUInt32();
		init_star = br.ReadInt32();
		base_power = br.ReadInt32();
		init_attack = br.ReadInt32();
		attack_grow = br.ReadSingle();
		init_hp = br.ReadInt32();
		hp_grow = br.ReadSingle();
		init_defense = br.ReadInt32();
		defense_grow = br.ReadSingle();
		for (int i = 0; i < skills.Length; i++)
		{
			skills[i] = new SERVANT_SKILL();
			skills[i].skill_id = br.ReadUInt32();
			skills[i].active_req_level = br.ReadInt32();
			skills[i].init_point = br.ReadInt32();
		}
		model_scale = br.ReadSingle();
		refine_tool_id = br.ReadInt32();
		refine_tool_num = br.ReadInt32();
		assist_skill = new SERVANT_SKILL();
		assist_skill.skill_id = br.ReadUInt32();
		assist_skill.active_req_level = 1;
		assist_skill.init_point = 0;
	}
}
