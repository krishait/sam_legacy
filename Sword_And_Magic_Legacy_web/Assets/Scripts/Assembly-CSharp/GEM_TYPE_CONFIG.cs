using System.IO;

public class GEM_TYPE_CONFIG : DATA_CONFIG
{
	public int[] gem_type_mask = new int[14];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < gem_type_mask.Length; i++)
		{
			gem_type_mask[i] = br.ReadInt32();
		}
	}
}
