using System.IO;

public class CampBattleConfig : DATA_CONFIG
{
	public struct LevelAward
	{
		public int item_id;

		public int item_num;
	}

	public class PveRewardLevel
	{
		public LevelAward[] awards = new LevelAward[4];

		public void load_data(BinaryReader br)
		{
			for (int i = 0; i < awards.Length; i++)
			{
				awards[i] = default(LevelAward);
				awards[i].item_id = br.ReadInt32();
				awards[i].item_num = br.ReadInt32();
			}
		}
	}

	public class AwardMail
	{
		public uint campA_mailId;

		public uint campB_mailId;

		public void load_data(BinaryReader br)
		{
			campA_mailId = br.ReadUInt32();
			campB_mailId = br.ReadUInt32();
		}
	}

	public class BuildPos
	{
		public int buildId;

		public int posX;

		public int posZ;

		public void load_data(BinaryReader br)
		{
			buildId = br.ReadInt32();
			posX = br.ReadInt32();
			posZ = br.ReadInt32();
		}
	}

	public WEEKDAY_TIME time_start;

	public WEEKDAY_TIME time_end;

	public int time_each_battle;

	public int time_count_down;

	public int time_syn;

	public int time_syn_start;

	public WEEKDAY_TIME statement_time;

	public int statement_week;

	public int close_Scene_VarData;

	public float res_ratio;

	public int[] faction_mask = new int[2];

	public int camp_battle_player_limit;

	public int enter_camp_battle_radio;

	public int camp_battle_min_player_threshold;

	public int camp_battle_close_num;

	public int limit_join_camp_param;

	public int encourage_join_camp_param;

	public int winner_need_pvp_point;

	public int killer_gain_pvp_point;

	public int tower_gain_pvp_point;

	public int win_gain_score;

	public int max_boss;

	public int campA_boss;

	public int campB_boss;

	public int campA_boss_id;

	public int campB_boss_id;

	public int[] score_monster_ids = new int[5];

	public int[] score_mine_ids = new int[4];

	public int boos_die_score;

	public int killer_gain_score;

	public int assists_gain_score;

	public int tower_gain_score;

	public int gather_gain_score;

	public int monster_gain_score;

	public int killer_gain_self_score;

	public int assists_gain_self_score;

	public int gather_gain_self_score;

	public int monster_gain_self_score;

	public int killer_gain_effort;

	public int assists_gain_effort;

	public int gather_gain_effort;

	public int monster_gain_effort;

	public int[] self_score_lv = new int[5];

	public int score_reward_item_num;

	public int score_reward_item_id;

	public uint disadvantaged_camp_reward;

	public int[] score_camp_reward_mailIds = new int[9];

	public PveRewardLevel[] campA_lvAwards = new PveRewardLevel[5];

	public PveRewardLevel[] campB_lvAwards = new PveRewardLevel[5];

	public BuildPos[] campA_tower = new BuildPos[18];

	public BuildPos[] campB_tower = new BuildPos[18];

	public BuildPos[] campA_strongholds = new BuildPos[2];

	public BuildPos[] campB_strongholds = new BuildPos[2];

	public override void load_data(BinaryReader br)
	{
		time_start = default(WEEKDAY_TIME);
		time_start.load_data(br);
		time_end = default(WEEKDAY_TIME);
		time_end.load_data(br);
		time_each_battle = br.ReadInt32();
		time_count_down = br.ReadInt32();
		time_syn = br.ReadInt32();
		time_syn_start = br.ReadInt32();
		statement_time = default(WEEKDAY_TIME);
		statement_time.load_data(br);
		statement_week = br.ReadInt32();
		close_Scene_VarData = br.ReadInt32();
		res_ratio = br.ReadSingle();
		for (int i = 0; i < faction_mask.Length; i++)
		{
			faction_mask[i] = br.ReadInt32();
		}
		camp_battle_player_limit = br.ReadInt32();
		enter_camp_battle_radio = br.ReadInt32();
		camp_battle_min_player_threshold = br.ReadInt32();
		camp_battle_close_num = br.ReadInt32();
		limit_join_camp_param = br.ReadInt32();
		encourage_join_camp_param = br.ReadInt32();
		winner_need_pvp_point = br.ReadInt32();
		killer_gain_pvp_point = br.ReadInt32();
		tower_gain_pvp_point = br.ReadInt32();
		win_gain_score = br.ReadInt32();
		max_boss = br.ReadInt32();
		campA_boss = br.ReadInt32();
		campB_boss = br.ReadInt32();
		campA_boss_id = br.ReadInt32();
		campB_boss_id = br.ReadInt32();
		for (int j = 0; j < score_monster_ids.Length; j++)
		{
			score_monster_ids[j] = br.ReadInt32();
		}
		for (int k = 0; k < score_mine_ids.Length; k++)
		{
			score_mine_ids[k] = br.ReadInt32();
		}
		boos_die_score = br.ReadInt32();
		killer_gain_score = br.ReadInt32();
		assists_gain_score = br.ReadInt32();
		tower_gain_score = br.ReadInt32();
		gather_gain_score = br.ReadInt32();
		monster_gain_score = br.ReadInt32();
		killer_gain_self_score = br.ReadInt32();
		assists_gain_self_score = br.ReadInt32();
		gather_gain_self_score = br.ReadInt32();
		monster_gain_self_score = br.ReadInt32();
		killer_gain_effort = br.ReadInt32();
		assists_gain_effort = br.ReadInt32();
		gather_gain_effort = br.ReadInt32();
		monster_gain_effort = br.ReadInt32();
		for (int l = 0; l < self_score_lv.Length; l++)
		{
			self_score_lv[l] = br.ReadInt32();
		}
		score_reward_item_num = br.ReadInt32();
		score_reward_item_id = br.ReadInt32();
		disadvantaged_camp_reward = br.ReadUInt32();
		for (int m = 0; m < score_camp_reward_mailIds.Length; m++)
		{
			score_camp_reward_mailIds[m] = br.ReadInt32();
		}
		for (int n = 0; n < campA_lvAwards.Length; n++)
		{
			campA_lvAwards[n] = new PveRewardLevel();
			campA_lvAwards[n].load_data(br);
		}
		for (int num = 0; num < campB_lvAwards.Length; num++)
		{
			campB_lvAwards[num] = new PveRewardLevel();
			campB_lvAwards[num].load_data(br);
		}
		for (int num2 = 0; num2 < campA_tower.Length; num2++)
		{
			campA_tower[num2] = new BuildPos();
			campA_tower[num2].load_data(br);
		}
		for (int num3 = 0; num3 < campB_tower.Length; num3++)
		{
			campB_tower[num3] = new BuildPos();
			campB_tower[num3].load_data(br);
		}
		for (int num4 = 0; num4 < campA_strongholds.Length; num4++)
		{
			campA_strongholds[num4] = new BuildPos();
			campA_strongholds[num4].load_data(br);
		}
		for (int num5 = 0; num5 < campB_strongholds.Length; num5++)
		{
			campB_strongholds[num5] = new BuildPos();
			campB_strongholds[num5].load_data(br);
		}
	}
}
