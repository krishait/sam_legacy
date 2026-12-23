using System;
using System.IO;

public abstract class DATA_ESSENCE : DATA_BASE
{
	public uint id;

	public string name;

	public ITEM_PROP item_prop;

	public abstract void load_data(BinaryReader br);

	public void load_id_name(BinaryReader br)
	{
		id = br.ReadUInt32();
		uint idName = br.ReadUInt32();
		name = dataman.GetNameByID(ID_SPACE.ID_SPACE_ESSENCE, idName);
	}

	public void load_item_prop(BinaryReader br)
	{
		item_prop.item_quality = br.ReadInt32();
		item_prop.drop_model = br.ReadUInt32();
		item_prop.icon_path = br.ReadUInt32();
		item_prop.sell_price = br.ReadInt32();
		item_prop.pile_num_max = br.ReadInt32();
		item_prop.max_hold = br.ReadInt32();
		item_prop.proc_type = br.ReadUInt32();
		item_prop.auction_type0 = br.ReadInt32();
		item_prop.auction_type1 = br.ReadInt32();
		item_prop.auction_type2 = br.ReadInt32();
		item_prop.auction_price_min = br.ReadUInt32();
		item_prop.auction_price_max = br.ReadUInt32();
	}

	public override void load(Stream s)
	{
		BinaryReader br = new BinaryReader(s);
		load_id_name(br);
		load_data(br);
		load_item_prop(br);
		if (s.Position != s.Length)
		{
			throw new Exception();
		}
	}
}
