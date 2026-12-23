using System.IO;

public class VITAL_BUY_CONFIG : DATA_CONFIG
{
	public uint vital_buy_item_tid;

	public int vital_add_each_time;

	public int vital_add_max;

	public int[] vital_cash_price = new int[20];

	public int[] vital_item_num = new int[20];

	public override void load_data(BinaryReader br)
	{
		vital_buy_item_tid = br.ReadUInt32();
		vital_add_each_time = br.ReadInt32();
		vital_add_max = br.ReadInt32();
		for (int i = 0; i < vital_cash_price.Length; i++)
		{
			vital_cash_price[i] = br.ReadInt32();
		}
		for (int j = 0; j < vital_cash_price.Length; j++)
		{
			vital_item_num[j] = br.ReadInt32();
		}
	}
}
