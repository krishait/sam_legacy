using System.IO;

public class MILITARY_MEDAL_UPGRADE_CONFIG : DATA_CONFIG
{
	public int addon_num;

	public int[] need_meritorious = new int[100];

	public float[] addon_prop_add = new float[100];

	public override void load_data(BinaryReader br)
	{
		addon_num = br.ReadInt32();
		for (int i = 0; i < need_meritorious.Length; i++)
		{
			need_meritorious[i] = br.ReadInt32();
		}
		for (int j = 0; j < addon_prop_add.Length; j++)
		{
			addon_prop_add[j] = br.ReadSingle();
		}
	}
}
