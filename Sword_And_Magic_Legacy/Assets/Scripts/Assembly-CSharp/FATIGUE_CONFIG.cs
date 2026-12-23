using System.IO;

public class FATIGUE_CONFIG : DATA_CONFIG
{
	public struct LevelData
	{
		public int fatigue_value;

		public float exp_ratio;

		public float money_ratio;

		public float drop_ratio;
	}

	public int max_fatigue_value;

	public LevelData[] level_data = new LevelData[2];

	public int[] clear_times_cost_vital = new int[10];

	public override void load_data(BinaryReader br)
	{
		max_fatigue_value = br.ReadInt32();
		for (int i = 0; i < level_data.Length; i++)
		{
			level_data[i].fatigue_value = br.ReadInt32();
			level_data[i].exp_ratio = br.ReadSingle();
			level_data[i].money_ratio = br.ReadSingle();
			level_data[i].drop_ratio = br.ReadSingle();
		}
		for (int j = 0; j < clear_times_cost_vital.Length; j++)
		{
			clear_times_cost_vital[j] = br.ReadInt32();
		}
	}
}
