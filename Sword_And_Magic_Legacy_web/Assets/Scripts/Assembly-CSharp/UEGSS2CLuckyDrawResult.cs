using GNET.Common;

public class UEGSS2CLuckyDrawResult : UEGSCmd
{
	public class Item
	{
		public int id;

		public ushort count;

		public short index;
	}

	public byte fund_type;

	public byte item_count;

	public Item[] items;

	public byte free_single_draw_times;

	public int next_free_timestamp;

	public int one_times_limit_left;

	public int ten_times_limit_left;

	public UEGSS2CLuckyDrawResult()
		: base(146)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		fund_type = os.unmarshal_byte();
		item_count = os.unmarshal_byte();
		if (item_count > 0)
		{
			items = new Item[item_count];
			for (int i = 0; i < items.Length; i++)
			{
				items[i] = new Item();
				items[i].id = os.unmarshal_int();
				items[i].count = os.unmarshal_ushort();
				items[i].index = os.unmarshal_short();
			}
		}
		free_single_draw_times = os.unmarshal_byte();
		next_free_timestamp = os.unmarshal_int();
		one_times_limit_left = os.unmarshal_int();
		ten_times_limit_left = os.unmarshal_int();
	}
}
