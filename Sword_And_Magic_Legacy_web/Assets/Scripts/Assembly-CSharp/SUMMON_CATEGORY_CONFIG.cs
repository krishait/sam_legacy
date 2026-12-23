using System.IO;

public class SUMMON_CATEGORY_CONFIG : DATA_CONFIG
{
	public int[] max_count = new int[32];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < max_count.Length; i++)
		{
			max_count[i] = br.ReadInt32();
		}
	}
}
