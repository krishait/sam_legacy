using System.IO;

public class COMMON_MONSTER_CONFIG : DATA_CONFIG
{
	public int[] monster_id = new int[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < monster_id.Length; i++)
		{
			monster_id[i] = br.ReadInt32();
		}
	}
}
