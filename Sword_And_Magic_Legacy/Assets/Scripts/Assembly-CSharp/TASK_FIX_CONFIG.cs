using System.IO;

public class TASK_FIX_CONFIG : DATA_CONFIG
{
	public float[] task_factor = new float[200];

	public float[] task_money_factor = new float[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < task_factor.Length; i++)
		{
			task_factor[i] = br.ReadSingle();
		}
		for (int j = 0; j < task_money_factor.Length; j++)
		{
			task_money_factor[j] = br.ReadSingle();
		}
	}
}
