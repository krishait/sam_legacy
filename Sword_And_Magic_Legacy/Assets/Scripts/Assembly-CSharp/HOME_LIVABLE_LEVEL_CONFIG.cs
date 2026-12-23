using System.IO;

public class HOME_LIVABLE_LEVEL_CONFIG : DATA_CONFIG
{
	public struct livable_info
	{
		public int nameId;

		public int livable_point;

		public int recover_vital;

		public int wipeout_week_task_max_num;

		public int gift_refresh_limit;
	}

	public livable_info[] need_charge = new livable_info[10];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < need_charge.Length; i++)
		{
			need_charge[i].nameId = br.ReadInt32();
			need_charge[i].livable_point = br.ReadInt32();
			need_charge[i].recover_vital = br.ReadInt32();
			need_charge[i].wipeout_week_task_max_num = br.ReadInt32();
			need_charge[i].gift_refresh_limit = br.ReadInt32();
		}
	}
}
