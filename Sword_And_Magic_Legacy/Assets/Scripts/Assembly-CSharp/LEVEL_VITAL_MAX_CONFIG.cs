using System.IO;

public class LEVEL_VITAL_MAX_CONFIG : DATA_CONFIG
{
	public int[] max_vital = new int[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < max_vital.Length; i++)
		{
			max_vital[i] = br.ReadInt32();
		}
	}
}
