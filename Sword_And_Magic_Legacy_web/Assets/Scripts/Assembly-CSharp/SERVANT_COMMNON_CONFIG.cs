using System.IO;

public class SERVANT_COMMNON_CONFIG : DATA_CONFIG
{
	public struct STAR_PROPERTY
	{
		public float coefficient;

		public int cost_stone_num;

		public int payback_stone_num;
	}

	public STAR_PROPERTY[] star_conf = new STAR_PROPERTY[5];

	public int[] summon_pos_unlock_level = new int[5];

	public int[] summon_pos_unlock_price = new int[5];

	public uint servant_exp_stone_id1;

	public uint servant_exp_stone_id2;

	public uint servant_exp_stone_id3;

	public int[] skill_level_point_req = new int[3];

	public float exp_scale;

	public float[] skill_star_scale = new float[5];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < star_conf.Length; i++)
		{
			star_conf[i].coefficient = br.ReadSingle();
			star_conf[i].cost_stone_num = br.ReadInt32();
			star_conf[i].payback_stone_num = br.ReadInt32();
		}
		for (int j = 0; j < summon_pos_unlock_price.Length; j++)
		{
			summon_pos_unlock_level[j] = br.ReadInt32();
		}
		for (int k = 0; k < summon_pos_unlock_price.Length; k++)
		{
			summon_pos_unlock_price[k] = br.ReadInt32();
		}
		servant_exp_stone_id1 = br.ReadUInt32();
		servant_exp_stone_id2 = br.ReadUInt32();
		servant_exp_stone_id3 = br.ReadUInt32();
		for (int l = 0; l < skill_level_point_req.Length; l++)
		{
			skill_level_point_req[l] = br.ReadInt32();
		}
		exp_scale = br.ReadSingle();
		for (int m = 0; m < skill_star_scale.Length; m++)
		{
			skill_star_scale[m] = br.ReadSingle();
		}
	}
}
