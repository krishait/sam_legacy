using System.IO;

public class DROPTABLE_CONFIG : DATA_CONFIG
{
	public struct SPECIAL_DROP_ITEM
	{
		public uint item_id;

		public int item_num;

		public float probability;
	}

	public struct DROP_ITEM
	{
		public uint item_id;

		public int prof;

		public int item_num;

		public float probability;
	}

	public uint is_fix_by_level;

	public int instance_difficulty;

	public float bound_ratio;

	public float team_bound_ratio;

	public int is_fix_by_prof;

	public float ratio_by_prof;

	public SPECIAL_DROP_ITEM[] special_items = new SPECIAL_DROP_ITEM[8];

	public float[] num_probability = new float[5];

	public DROP_ITEM[] drop_items = new DROP_ITEM[128];

	public override void load_data(BinaryReader br)
	{
		is_fix_by_level = br.ReadUInt32();
		instance_difficulty = br.ReadInt32();
		bound_ratio = br.ReadSingle();
		team_bound_ratio = br.ReadSingle();
		is_fix_by_prof = br.ReadInt32();
		ratio_by_prof = br.ReadSingle();
		for (int i = 0; i < special_items.Length; i++)
		{
			special_items[i].item_id = br.ReadUInt32();
			special_items[i].item_num = br.ReadInt32();
			special_items[i].probability = br.ReadSingle();
		}
		for (int j = 0; j < num_probability.Length; j++)
		{
			num_probability[j] = br.ReadSingle();
		}
		for (int k = 0; k < drop_items.Length; k++)
		{
			drop_items[k].item_id = br.ReadUInt32();
			drop_items[k].prof = br.ReadInt32();
			drop_items[k].item_num = br.ReadInt32();
			drop_items[k].probability = br.ReadSingle();
		}
	}
}
