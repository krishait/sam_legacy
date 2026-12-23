using System.IO;

public class DAILY_EXCHANGE_LIMIT_ITEM_CONFIG : DATA_CONFIG
{
	public int item_tid;

	public int limit_times;

	public override void load_data(BinaryReader br)
	{
		item_tid = br.ReadInt32();
		limit_times = br.ReadInt32();
	}
}
