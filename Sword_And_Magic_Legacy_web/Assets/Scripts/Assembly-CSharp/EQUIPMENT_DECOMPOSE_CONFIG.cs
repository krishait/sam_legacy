using System.IO;

public class EQUIPMENT_DECOMPOSE_CONFIG : DATA_CONFIG
{
	public struct OUTPUT_ITEM
	{
		public int item_id;

		public int item_count_min;

		public int item_count_max;
	}

	public int is_bind;

	public OUTPUT_ITEM[] output_items = new OUTPUT_ITEM[5];

	public override void load_data(BinaryReader br)
	{
		is_bind = br.ReadInt32();
		for (int i = 0; i < output_items.Length; i++)
		{
			output_items[i].item_id = br.ReadInt32();
			output_items[i].item_count_min = br.ReadInt32();
			output_items[i].item_count_max = br.ReadInt32();
		}
	}
}
