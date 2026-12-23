using System.IO;

public class SERVANT_REFINE_CONFIG : DATA_CONFIG
{
	public struct quality_gen_cfg
	{
		public float factor_sum;

		public float weight;
	}

	public float[] quality_factor = new float[4];

	public quality_gen_cfg[] cfgs = new quality_gen_cfg[10];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < quality_factor.Length; i++)
		{
			quality_factor[i] = br.ReadSingle();
		}
		for (int j = 0; j < cfgs.Length; j++)
		{
			cfgs[j] = default(quality_gen_cfg);
			cfgs[j].factor_sum = br.ReadSingle();
			cfgs[j].weight = br.ReadSingle();
		}
	}
}
