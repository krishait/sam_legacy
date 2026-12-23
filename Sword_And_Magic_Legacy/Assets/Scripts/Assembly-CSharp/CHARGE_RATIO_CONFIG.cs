using System.IO;

public class CHARGE_RATIO_CONFIG : DATA_CONFIG
{
	public float[] greenProb = new float[6];

	public float[] blueProb = new float[6];

	public float[] purpleProb = new float[6];

	public float[] orangeProb = new float[6];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < greenProb.Length; i++)
		{
			greenProb[i] = br.ReadInt32();
		}
		for (int j = 0; j < blueProb.Length; j++)
		{
			blueProb[j] = br.ReadInt32();
		}
		for (int k = 0; k < purpleProb.Length; k++)
		{
			purpleProb[k] = br.ReadInt32();
		}
		for (int l = 0; l < orangeProb.Length; l++)
		{
			orangeProb[l] = br.ReadInt32();
		}
	}
}
