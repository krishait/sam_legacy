using System.IO;

public class SERVANT_LEVELEXP_CONFIG : DATA_CONFIG
{
	public long[] need_exp = new long[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < need_exp.Length; i++)
		{
			need_exp[i] = br.ReadInt64();
		}
	}
}
