using System.IO;

public class WING_UPGRADE_CONFIG : DATA_CONFIG
{
	public enum ATTR
	{
		DMG_ATTR = 0,
		DEF_ATTR = 1,
		HP_ATTR = 2,
		HIT_ATTR = 3,
		DODGE_ATTR = 4,
		CRIT_ATTR = 5,
		ANTICRIT_ATTR = 6,
		PIERCE_ATTR = 7,
		MASTER = 8,
		RESIST = 9,
		ATTR_NUM = 10
	}

	public class UpgradeItem
	{
		public int up_req_item_tid;

		public int up_req_item_num;

		public int up_star_req_substitute_tid;

		public int up_star_req_substitute_num;

		public int up_req_item_ratio;
	}

	public class WingAttrData
	{
		public int is_open_attr;

		public int attr_base;

		public int fight_power_base;

		public int incr_attr_each_up;

		public int incr_power_each_up;

		public int times;

		public int attr_max_num;
	}

	public uint up_need_money;

	public UpgradeItem[] up_req_item;

	public WingAttrData[] attr_item;

	public uint active_need_item_id;

	public int active_need_item_num;

	public uint active_need_money;

	public float active_need_item_ratio;

	public int bless_limit;

	public int incr_bless_down_limit;

	public int incr_bless_up_limit;

	public override void load_data(BinaryReader br)
	{
		up_need_money = br.ReadUInt32();
		up_req_item = new UpgradeItem[5];
		for (int i = 0; i < up_req_item.Length; i++)
		{
			up_req_item[i] = new UpgradeItem();
			up_req_item[i].up_req_item_tid = br.ReadInt32();
			up_req_item[i].up_req_item_num = br.ReadInt32();
			up_req_item[i].up_star_req_substitute_tid = br.ReadInt32();
			up_req_item[i].up_star_req_substitute_num = br.ReadInt32();
			up_req_item[i].up_req_item_ratio = br.ReadInt32();
		}
		attr_item = new WingAttrData[10];
		for (int j = 0; j < attr_item.Length; j++)
		{
			attr_item[j] = new WingAttrData();
			attr_item[j].is_open_attr = br.ReadInt32();
			attr_item[j].attr_base = br.ReadInt32();
			attr_item[j].fight_power_base = br.ReadInt32();
			attr_item[j].incr_attr_each_up = br.ReadInt32();
			attr_item[j].incr_power_each_up = br.ReadInt32();
			attr_item[j].times = br.ReadInt32();
			attr_item[j].attr_max_num = br.ReadInt32();
		}
		active_need_item_id = br.ReadUInt32();
		active_need_item_num = br.ReadInt32();
		active_need_money = br.ReadUInt32();
		active_need_item_ratio = br.ReadSingle();
		bless_limit = br.ReadInt32();
		incr_bless_down_limit = br.ReadInt32();
		incr_bless_up_limit = br.ReadInt32();
	}
}
