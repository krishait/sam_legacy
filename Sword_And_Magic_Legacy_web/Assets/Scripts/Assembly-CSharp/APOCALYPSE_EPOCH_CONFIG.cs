using System.IO;

public class APOCALYPSE_EPOCH_CONFIG : DATA_CONFIG
{
	public int[,] epoch_monster_config_id = new int[10, 5];

	public int level_interval_num;

	public int[,] level_interval = new int[5, 2];

	public override void load_data(BinaryReader br)
	{
		int length = epoch_monster_config_id.GetLength(0);
		int length2 = epoch_monster_config_id.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				epoch_monster_config_id[i, j] = br.ReadInt32();
			}
		}
		level_interval_num = br.ReadInt32();
		length = level_interval.GetLength(0);
		length2 = level_interval.GetLength(1);
		for (int k = 0; k < length; k++)
		{
			for (int l = 0; l < length2; l++)
			{
				level_interval[k, l] = br.ReadInt32();
			}
		}
	}
}
