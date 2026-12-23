using System.IO;

public class ENHANCE_RATIO_CONFIG : DATA_CONFIG
{
	public class ENHANCE_DATA_CONFIG
	{
		public float enhance_ratio_by_level;

		public uint enhance_item_id1;

		public uint enhance_item_id2;

		public uint enhance_item_num;

		public uint enhance_item_money;

		public void load_data(BinaryReader br)
		{
			enhance_ratio_by_level = br.ReadSingle();
			enhance_item_id1 = br.ReadUInt32();
			enhance_item_id2 = br.ReadUInt32();
			enhance_item_num = br.ReadUInt32();
			enhance_item_money = br.ReadUInt32();
		}
	}

	public ENHANCE_DATA_CONFIG[] data_conf = new ENHANCE_DATA_CONFIG[120];

	public uint id_enhance_show_conf_type;

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < data_conf.Length; i++)
		{
			data_conf[i] = new ENHANCE_DATA_CONFIG();
			data_conf[i].load_data(br);
		}
		id_enhance_show_conf_type = br.ReadUInt32();
	}
}
