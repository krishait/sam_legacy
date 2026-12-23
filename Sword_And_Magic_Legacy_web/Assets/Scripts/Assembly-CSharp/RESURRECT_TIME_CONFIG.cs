using System.IO;

public class RESURRECT_TIME_CONFIG : DATA_CONFIG
{
	public struct ResurrectData
	{
		public uint resurrect_cash_price;

		public uint resurrect_item_tid;

		public uint resurrect_item_num;

		public uint resurrect_heart_num;

		public int resurrect_wait_time;

		public float resurrect_hp_recover;
	}

	public int dead_count_reduce_time;

	public float resurrect_free_hp_recover;

	public int resurrect_heart_reduce_time;

	public ResurrectData[] ResurrectList = new ResurrectData[10];

	public override void load_data(BinaryReader br)
	{
		dead_count_reduce_time = br.ReadInt32();
		resurrect_free_hp_recover = br.ReadSingle();
		resurrect_heart_reduce_time = br.ReadInt32();
		for (int i = 0; i < 10; i++)
		{
			ResurrectList[i].resurrect_cash_price = br.ReadUInt32();
			ResurrectList[i].resurrect_item_tid = br.ReadUInt32();
			ResurrectList[i].resurrect_item_num = br.ReadUInt32();
			ResurrectList[i].resurrect_heart_num = br.ReadUInt32();
			ResurrectList[i].resurrect_wait_time = br.ReadInt32();
			ResurrectList[i].resurrect_hp_recover = br.ReadSingle();
		}
	}
}
