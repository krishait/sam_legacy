using System.IO;

public class PLAYER_LEVELEXP_CONFIG : DATA_CONFIG
{
	public struct LEVEL_EXP
	{
		public long need_exp;
	}

	public LEVEL_EXP[] player_levels = new LEVEL_EXP[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < player_levels.Length; i++)
		{
			player_levels[i].need_exp = br.ReadInt64();
		}
	}
}
