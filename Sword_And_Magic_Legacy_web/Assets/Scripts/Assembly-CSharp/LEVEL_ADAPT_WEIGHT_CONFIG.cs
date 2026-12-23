using System.IO;

public class LEVEL_ADAPT_WEIGHT_CONFIG : DATA_CONFIG
{
	public int[] weight = new int[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < weight.Length; i++)
		{
			weight[i] = br.ReadInt32();
		}
	}
}
