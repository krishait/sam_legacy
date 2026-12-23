using System.IO;

public class COMPENSATE_EXP_CONFIG : DATA_CONFIG
{
	private int[] player_level_exp_eff = new int[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < player_level_exp_eff.Length; i++)
		{
			player_level_exp_eff[i] = br.ReadInt32();
		}
	}
}
