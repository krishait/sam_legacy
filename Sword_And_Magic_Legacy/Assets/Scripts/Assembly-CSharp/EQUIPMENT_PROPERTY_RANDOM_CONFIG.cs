using System.IO;

public class EQUIPMENT_PROPERTY_RANDOM_CONFIG : DATA_CONFIG
{
	public int[] hp_point = new int[6];

	public float[] hp_range_prob = new float[5];

	public int[] mp_point = new int[6];

	public float[] mp_range_prob = new float[5];

	public int[] dmg_max_point = new int[6];

	public float[] dmg_max_range_prob = new float[5];

	public int[] dmg_var_point = new int[6];

	public float[] dmg_var_range_prob = new float[5];

	public int[] def_point = new int[6];

	public float[] def_range_prob = new float[5];

	public int[] hit_point = new int[4];

	public float[] hit_range_prob = new float[3];

	public int[] jouk_point = new int[4];

	public float[] jouk_range_prob = new float[3];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < hp_point.Length; i++)
		{
			hp_point[i] = br.ReadInt32();
		}
		for (int j = 0; j < hp_range_prob.Length; j++)
		{
			hp_range_prob[j] = br.ReadSingle();
		}
		for (int k = 0; k < mp_point.Length; k++)
		{
			mp_point[k] = br.ReadInt32();
		}
		for (int l = 0; l < mp_range_prob.Length; l++)
		{
			mp_range_prob[l] = br.ReadSingle();
		}
		for (int m = 0; m < dmg_max_point.Length; m++)
		{
			dmg_max_point[m] = br.ReadInt32();
		}
		for (int n = 0; n < dmg_max_range_prob.Length; n++)
		{
			dmg_max_range_prob[n] = br.ReadSingle();
		}
		for (int num = 0; num < dmg_var_point.Length; num++)
		{
			dmg_var_point[num] = br.ReadInt32();
		}
		for (int num2 = 0; num2 < dmg_var_range_prob.Length; num2++)
		{
			dmg_var_range_prob[num2] = br.ReadSingle();
		}
		for (int num3 = 0; num3 < def_point.Length; num3++)
		{
			def_point[num3] = br.ReadInt32();
		}
		for (int num4 = 0; num4 < def_range_prob.Length; num4++)
		{
			def_range_prob[num4] = br.ReadSingle();
		}
		for (int num5 = 0; num5 < hit_point.Length; num5++)
		{
			hit_point[num5] = br.ReadInt32();
		}
		for (int num6 = 0; num6 < hit_range_prob.Length; num6++)
		{
			hit_range_prob[num6] = br.ReadSingle();
		}
		for (int num7 = 0; num7 < jouk_point.Length; num7++)
		{
			jouk_point[num7] = br.ReadInt32();
		}
		for (int num8 = 0; num8 < jouk_range_prob.Length; num8++)
		{
			jouk_range_prob[num8] = br.ReadSingle();
		}
	}
}
