using System.IO;

public class HORCRUX_STAGE_CONFIG : DATA_CONFIG
{
	public enum HORCRUX_ATTR
	{
		DMG_ATTR = 0,
		DEF_ATTR = 1,
		HP_ATTR = 2,
		HIT_ATTR = 3,
		DODGE_ATTR = 4,
		CRIT_ATTR = 5,
		ANTICRIT_ATTR = 6,
		PIERCE_ATTR = 7,
		ATTR_NUM = 8
	}

	public class HORCRUX_ATTR_ITEM
	{
		public int attrType;

		public bool is_open;

		public int attr_base;

		public int fight_power_base;

		public int attr_each_up;

		public int power_each_up;

		public int upper_limit;

		public int attr_max;

		public void load_data(BinaryReader br)
		{
			is_open = br.ReadInt32() > 0;
			attr_base = br.ReadInt32();
			fight_power_base = br.ReadInt32();
			attr_each_up = br.ReadInt32();
			power_each_up = br.ReadInt32();
			upper_limit = br.ReadInt32();
			attr_max = br.ReadInt32();
		}
	}

	public int up_need_glod;

	public uint up_need_item_id;

	public int up_need_item_num;

	public HORCRUX_ATTR_ITEM[] atr_items = new HORCRUX_ATTR_ITEM[8];

	public bool can_break;

	public int break_next_req_level;

	public int break_next_req_power;

	public uint break_next_need_item_id;

	public int break_next_need_item_num;

	public float break_success_ratio;

	public uint break_next_need_money;

	public int break_bless_top;

	public int break_failed_get_bless_downlimit;

	public int break_failed_get_bless_uplimit;

	public override void load_data(BinaryReader br)
	{
		up_need_glod = br.ReadInt32();
		up_need_item_id = br.ReadUInt32();
		up_need_item_num = br.ReadInt32();
		for (int i = 0; i < atr_items.Length; i++)
		{
			atr_items[i] = new HORCRUX_ATTR_ITEM();
			atr_items[i].load_data(br);
			atr_items[i].attrType = i;
		}
		can_break = br.ReadUInt32() != 0;
		break_next_req_level = br.ReadInt32();
		break_next_req_power = br.ReadInt32();
		break_next_need_item_id = br.ReadUInt32();
		break_next_need_item_num = br.ReadInt32();
		break_success_ratio = br.ReadSingle();
		break_next_need_money = br.ReadUInt32();
		break_bless_top = br.ReadInt32();
		break_failed_get_bless_downlimit = br.ReadInt32();
		break_failed_get_bless_uplimit = br.ReadInt32();
	}
}
