using System.IO;

public class PARAM_ADJUST_CONFIG : DATA_CONFIG
{
	public class LEVELDIFF_ADJUST
	{
		public int level_diff;

		public float adjust_exp;

		public float adjust_matter;
	}

	public LEVELDIFF_ADJUST[] level_diff_adjust = new LEVELDIFF_ADJUST[16];

	public float[] team_adjust = new float[6];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < level_diff_adjust.Length; i++)
		{
			LEVELDIFF_ADJUST lEVELDIFF_ADJUST = new LEVELDIFF_ADJUST();
			lEVELDIFF_ADJUST.level_diff = br.ReadInt32();
			lEVELDIFF_ADJUST.adjust_exp = br.ReadSingle();
			lEVELDIFF_ADJUST.adjust_matter = br.ReadSingle();
			level_diff_adjust[i] = lEVELDIFF_ADJUST;
		}
		for (int j = 0; j < team_adjust.Length; j++)
		{
			team_adjust[j] = br.ReadSingle();
		}
	}
}
