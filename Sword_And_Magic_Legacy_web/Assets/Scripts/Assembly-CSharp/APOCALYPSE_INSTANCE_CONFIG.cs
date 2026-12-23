using System.IO;

public class APOCALYPSE_INSTANCE_CONFIG : DATA_CONFIG
{
	public int big_map_type;

	public int barrier_type;

	public int instance_id_num;

	public int[] instance_id = new int[50];

	public override void load_data(BinaryReader br)
	{
		big_map_type = br.ReadInt32();
		barrier_type = br.ReadInt32();
		instance_id_num = br.ReadInt32();
		for (int i = 0; i < instance_id.Length; i++)
		{
			instance_id[i] = br.ReadInt32();
		}
	}
}
