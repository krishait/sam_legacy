using System.IO;

public class GEM_CONVERT_CONFIG : DATA_CONFIG
{
	public int gem_type;

	public int[] gem_tids = new int[11];

	public override void load_data(BinaryReader br)
	{
		gem_type = br.ReadInt32();
		for (int i = 0; i < gem_tids.Length; i++)
		{
			gem_tids[i] = br.ReadInt32();
		}
	}
}
