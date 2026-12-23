using System.IO;

public class EXCHANGE_STORE_CONFIG : DATA_CONFIG
{
	public struct StroeItem
	{
		public int item_id;

		public int item_weight;
	}

	public uint icon_path;

	public uint token_type;

	public uint store_name_id;

	public int active_task_id;

	public int is_random_store;

	public int random_item_count;

	public int mannual_reset_privce;

	public StroeItem[] store_items = new StroeItem[256];

	public int daily_limit_item_tid;

	public override void load_data(BinaryReader br)
	{
		icon_path = br.ReadUInt32();
		token_type = br.ReadUInt32();
		store_name_id = br.ReadUInt32();
		active_task_id = br.ReadInt32();
		is_random_store = br.ReadInt32();
		random_item_count = br.ReadInt32();
		mannual_reset_privce = br.ReadInt32();
		for (int i = 0; i < store_items.Length; i++)
		{
			store_items[i] = default(StroeItem);
			store_items[i].item_id = br.ReadInt32();
			store_items[i].item_weight = br.ReadInt32();
		}
		daily_limit_item_tid = br.ReadInt32();
	}
}
