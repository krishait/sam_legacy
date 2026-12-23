using System.IO;

public class FACTOR_DROP_CONFIG : DATA_CONFIG
{
	public struct TimeStruct
	{
		public int year;

		public int month;

		public int day;

		public int hour;

		public int min;

		public int wday;
	}

	public class open_time_type
	{
		public int time_type;

		public TimeStruct start_time;

		public TimeStruct end_time;

		public void load_data(BinaryReader br)
		{
			time_type = br.ReadInt32();
			start_time = default(TimeStruct);
			start_time.year = br.ReadInt32();
			start_time.month = br.ReadInt32();
			start_time.day = br.ReadInt32();
			start_time.hour = br.ReadInt32();
			start_time.min = br.ReadInt32();
			start_time.wday = br.ReadInt32();
			end_time = default(TimeStruct);
			end_time.year = br.ReadInt32();
			end_time.month = br.ReadInt32();
			end_time.day = br.ReadInt32();
			end_time.hour = br.ReadInt32();
			end_time.min = br.ReadInt32();
			end_time.wday = br.ReadInt32();
		}
	}

	public open_time_type open_time = new open_time_type();

	public int factor;

	public int[] instance_tid;

	public int[] world_tid;

	public int[] task_tid;

	public int[] drop_tid;

	public override void load_data(BinaryReader br)
	{
		open_time.load_data(br);
		factor = br.ReadInt32();
		int num = 100;
		instance_tid = new int[num];
		for (int i = 0; i < instance_tid.Length; i++)
		{
			instance_tid[i] = br.ReadInt32();
		}
		world_tid = new int[num];
		for (int j = 0; j < world_tid.Length; j++)
		{
			world_tid[j] = br.ReadInt32();
		}
		task_tid = new int[num];
		for (int k = 0; k < task_tid.Length; k++)
		{
			task_tid[k] = br.ReadInt32();
		}
		drop_tid = new int[num];
		for (int l = 0; l < drop_tid.Length; l++)
		{
			drop_tid[l] = br.ReadInt32();
		}
	}
}
