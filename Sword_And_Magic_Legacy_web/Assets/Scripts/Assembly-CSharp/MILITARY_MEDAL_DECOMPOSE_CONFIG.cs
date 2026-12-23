using System.IO;

public class MILITARY_MEDAL_DECOMPOSE_CONFIG : DATA_CONFIG
{
	public int addon_num;

	public int[] decompose_meritorious = new int[100];

	public override void load_data(BinaryReader br)
	{
		addon_num = br.ReadInt32();
		for (int i = 0; i < decompose_meritorious.Length; i++)
		{
			decompose_meritorious[i] = br.ReadInt32();
		}
	}
}
