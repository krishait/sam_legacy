using System.IO;

public class EQUIPSOUL_DECOMPOSE_CONFIG : DATA_CONFIG
{
	public class decompose_item
	{
		public uint decompose_item_id;

		public uint decompose_item_num;
	}

	public class decompose_info
	{
		public decompose_item[] items = new decompose_item[2];

		public void load_data(BinaryReader br)
		{
			for (int i = 0; i < items.Length; i++)
			{
				items[i] = new decompose_item();
				items[i].decompose_item_id = br.ReadUInt32();
				items[i].decompose_item_num = br.ReadUInt32();
			}
		}
	}

	public decompose_info[] decomposeInfos = new decompose_info[21];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < decomposeInfos.Length; i++)
		{
			decomposeInfos[i] = new decompose_info();
			decomposeInfos[i].load_data(br);
		}
	}
}
