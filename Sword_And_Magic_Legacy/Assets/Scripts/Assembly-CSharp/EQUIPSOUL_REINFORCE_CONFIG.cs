using System.IO;

public class EQUIPSOUL_REINFORCE_CONFIG : DATA_CONFIG
{
	public class material
	{
		public uint reinforce_item_id;

		public uint reinforce_item_num;
	}

	public float upgarade_ratio;

	public uint[] unlock_addon_prop = new uint[5];

	public material[] items = new material[20];

	public override void load_data(BinaryReader br)
	{
		upgarade_ratio = br.ReadSingle();
		for (int i = 0; i < unlock_addon_prop.Length; i++)
		{
			unlock_addon_prop[i] = br.ReadUInt32();
		}
		for (int j = 0; j < items.Length; j++)
		{
			items[j] = new material();
			items[j].reinforce_item_id = br.ReadUInt32();
			items[j].reinforce_item_num = br.ReadUInt32();
		}
	}
}
