using System.IO;

public class SYSTEM_MAIL_CONFIG : DATA_CONFIG
{
	public class Item
	{
		public uint item_id;

		public int item_count;
	}

	public uint sender_text_id;

	public uint title_text_id;

	public uint content;

	public Item[] items = new Item[5];

	public int money;

	public int bind_cash;

	public int exp;

	public int base_exp;

	public int exp_ratio_cfg_id;

	public uint hint_text_id;

	public override void load_data(BinaryReader br)
	{
		sender_text_id = br.ReadUInt32();
		title_text_id = br.ReadUInt32();
		content = br.ReadUInt32();
		for (int i = 0; i < items.Length; i++)
		{
			items[i] = new Item();
			items[i].item_id = br.ReadUInt32();
			items[i].item_count = br.ReadInt32();
		}
		money = br.ReadInt32();
		bind_cash = br.ReadInt32();
		exp = br.ReadInt32();
		base_exp = br.ReadInt32();
		exp_ratio_cfg_id = br.ReadInt32();
		hint_text_id = br.ReadUInt32();
	}
}
