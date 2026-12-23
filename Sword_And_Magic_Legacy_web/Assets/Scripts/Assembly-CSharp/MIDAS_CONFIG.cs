using System.IO;

public class MIDAS_CONFIG : DATA_CONFIG
{
	public struct MidasMultiple
	{
		public int multiple;

		public float ratio;
	}

	public int[] midas_cost_cash = new int[50];

	public long[] midas_get_money = new long[50];

	public float[] midas_ration = new float[50];

	public float goldfactor;

	public MidasMultiple[] midasmulti = new MidasMultiple[4];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < 50; i++)
		{
			midas_cost_cash[i] = br.ReadInt32();
		}
		for (int j = 0; j < 50; j++)
		{
			midas_get_money[j] = br.ReadInt64();
		}
		for (int k = 0; k < 50; k++)
		{
			midas_ration[k] = br.ReadSingle();
		}
		goldfactor = br.ReadSingle();
		for (int l = 0; l < 4; l++)
		{
			midasmulti[l].multiple = br.ReadInt32();
			midasmulti[l].ratio = br.ReadSingle();
		}
	}
}
