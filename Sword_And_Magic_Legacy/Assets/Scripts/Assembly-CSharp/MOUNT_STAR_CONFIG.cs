using System.IO;

public class MOUNT_STAR_CONFIG : DATA_CONFIG
{
	public float[] up_star_ratio = new float[10];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < up_star_ratio.Length; i++)
		{
			up_star_ratio[i] = br.ReadSingle();
		}
	}
}
