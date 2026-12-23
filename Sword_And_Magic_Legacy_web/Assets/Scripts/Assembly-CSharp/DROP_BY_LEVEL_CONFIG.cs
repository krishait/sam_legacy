using System.IO;

public class DROP_BY_LEVEL_CONFIG : DATA_CONFIG
{
	public int[] drop_table_id = new int[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < drop_table_id.Length; i++)
		{
			drop_table_id[i] = br.ReadInt32();
		}
	}
}
