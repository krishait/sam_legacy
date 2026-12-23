using System.IO;

public class APOCALYPSE_MAZE_CONFIG : DATA_CONFIG
{
	public class blood_interval
	{
		public int blood_interval_min;

		public int blood_interval_max;

		public int blood_interval_floor;

		public void load_data(BinaryReader br)
		{
			blood_interval_min = br.ReadInt32();
			blood_interval_max = br.ReadInt32();
			blood_interval_floor = br.ReadInt32();
		}
	}

	public int[] impossible_barrier_num = new int[2];

	public int[] special_barrier_num = new int[2];

	public int[] less_barrier_num = new int[2];

	public int camp_barrier_max_num;

	public int chest_barrier_max_num;

	public int shop_barrier_max_num;

	public int mystic_barrier_max_num;

	public int big_map_num;

	public uint cost_item_id;

	public int cost_item_buy_limit;

	public int[] cash_buy_price = new int[8];

	public int change_layer_maze;

	public int apocalypse_maze_open_level;

	public int impossible_barrier_id_num;

	public uint[] barrier_icon = new uint[10];

	public int blood_interval_num;

	public blood_interval[] blood_intervals = new blood_interval[5];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < impossible_barrier_num.Length; i++)
		{
			impossible_barrier_num[i] = br.ReadInt32();
		}
		for (int j = 0; j < special_barrier_num.Length; j++)
		{
			special_barrier_num[j] = br.ReadInt32();
		}
		for (int k = 0; k < less_barrier_num.Length; k++)
		{
			less_barrier_num[k] = br.ReadInt32();
		}
		camp_barrier_max_num = br.ReadInt32();
		chest_barrier_max_num = br.ReadInt32();
		shop_barrier_max_num = br.ReadInt32();
		mystic_barrier_max_num = br.ReadInt32();
		big_map_num = br.ReadInt32();
		cost_item_id = br.ReadUInt32();
		cost_item_buy_limit = br.ReadInt32();
		for (int l = 0; l < cash_buy_price.Length; l++)
		{
			cash_buy_price[l] = br.ReadInt32();
		}
		change_layer_maze = br.ReadInt32();
		apocalypse_maze_open_level = br.ReadInt32();
		impossible_barrier_id_num = br.ReadInt32();
		for (int m = 0; m < barrier_icon.Length; m++)
		{
			barrier_icon[m] = br.ReadUInt32();
		}
		blood_interval_num = br.ReadInt32();
		for (int n = 0; n < blood_intervals.Length; n++)
		{
			blood_intervals[n] = new blood_interval();
			blood_intervals[n].load_data(br);
		}
	}
}
