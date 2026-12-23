using System.IO;

public class DUNGEON_TIMES_PRICE_CONFIG : DATA_CONFIG
{
	public int[] price_conf = new int[30];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < price_conf.Length; i++)
		{
			price_conf[i] = br.ReadInt32();
		}
	}
}
