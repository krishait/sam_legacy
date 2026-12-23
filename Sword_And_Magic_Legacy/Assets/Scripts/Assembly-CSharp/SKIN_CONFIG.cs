using System.IO;

public class SKIN_CONFIG : DATA_CONFIG
{
	public uint male_model;

	public uint female_model;

	public uint prof_mask;

	public uint gender;

	public uint unlock_type;

	public uint[] unlock_equip_ids = new uint[6];

	public uint unlock_item_id;

	public uint unlock_item_num_seven;

	public uint unlock_item_num_thirty;

	public uint unlock_item_num_forever;

	public override void load_data(BinaryReader br)
	{
		male_model = br.ReadUInt32();
		female_model = br.ReadUInt32();
		prof_mask = br.ReadUInt32();
		gender = br.ReadUInt32();
		unlock_type = br.ReadUInt32();
		for (int i = 0; i < unlock_equip_ids.Length; i++)
		{
			unlock_equip_ids[i] = br.ReadUInt32();
		}
		unlock_item_id = br.ReadUInt32();
		unlock_item_num_seven = br.ReadUInt32();
		unlock_item_num_thirty = br.ReadUInt32();
		unlock_item_num_forever = br.ReadUInt32();
	}
}
