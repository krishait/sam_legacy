using System.IO;

public class EQUIPMENT_COMPOSE_CONFIG : DATA_CONFIG
{
	public struct REQUIRE_ITEM
	{
		public int item_id;

		public int item_count;

		public int alternative_item_id;

		public int alternative_item_count;
	}

	public int is_bind;

	public REQUIRE_ITEM[] require_items = new REQUIRE_ITEM[5];

	public override void load_data(BinaryReader br)
	{
		is_bind = br.ReadInt32();
		for (int i = 0; i < require_items.Length; i++)
		{
			require_items[i].item_id = br.ReadInt32();
			require_items[i].item_count = br.ReadInt32();
			require_items[i].alternative_item_id = br.ReadInt32();
			require_items[i].alternative_item_count = br.ReadInt32();
		}
	}
}
