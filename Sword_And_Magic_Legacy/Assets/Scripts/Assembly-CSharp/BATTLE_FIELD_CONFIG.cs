using System.IO;

public class BATTLE_FIELD_CONFIG : DATA_CONFIG
{
	public struct monster_info
	{
		public int monster_tid;

		public float damage_monster_coef;

		public int kill_monster_score;

		public int kill_monster_faction_score;
	}

	public struct mine_info
	{
		public int mine_tid;

		public int gather_mine_score;

		public int gather_mine_faction_score;
	}

	public struct award_info
	{
		public int threshold;

		public int award_item_num;
	}

	public struct batch_info
	{
		public int level;

		public float coef;
	}

	public int instance_id;

	public int win_score;

	public int killer_score;

	public int killer_faction_score;

	public int assist_score;

	public int assist_faction_score;

	public monster_info[] monster_infos = new monster_info[4];

	public mine_info[] mine_infos = new mine_info[4];

	public long base_exp;

	public int exp_fix_config;

	public float win_exp_coef;

	public float lose_exp_coef;

	public float win_item_coef;

	public float lose_item_coef;

	public int award_item_tid;

	public award_info[] award_infos = new award_info[5];

	public batch_info[] batch_infos = new batch_info[4];

	public override void load_data(BinaryReader br)
	{
		instance_id = br.ReadInt32();
		win_score = br.ReadInt32();
		killer_score = br.ReadInt32();
		killer_faction_score = br.ReadInt32();
		assist_score = br.ReadInt32();
		assist_faction_score = br.ReadInt32();
		for (int i = 0; i < monster_infos.Length; i++)
		{
			monster_infos[i].monster_tid = br.ReadInt32();
			monster_infos[i].damage_monster_coef = br.ReadSingle();
			monster_infos[i].kill_monster_score = br.ReadInt32();
			monster_infos[i].kill_monster_faction_score = br.ReadInt32();
		}
		for (int j = 0; j < mine_infos.Length; j++)
		{
			mine_infos[j].mine_tid = br.ReadInt32();
			mine_infos[j].gather_mine_score = br.ReadInt32();
			mine_infos[j].gather_mine_faction_score = br.ReadInt32();
		}
		base_exp = br.ReadInt64();
		exp_fix_config = br.ReadInt32();
		win_exp_coef = br.ReadSingle();
		lose_exp_coef = br.ReadSingle();
		win_item_coef = br.ReadSingle();
		lose_item_coef = br.ReadSingle();
		award_item_tid = br.ReadInt32();
		for (int k = 0; k < award_infos.Length; k++)
		{
			award_infos[k].threshold = br.ReadInt32();
			award_infos[k].award_item_num = br.ReadInt32();
		}
		for (int l = 0; l < batch_infos.Length; l++)
		{
			batch_infos[l].level = br.ReadInt32();
			batch_infos[l].coef = br.ReadSingle();
		}
	}
}
