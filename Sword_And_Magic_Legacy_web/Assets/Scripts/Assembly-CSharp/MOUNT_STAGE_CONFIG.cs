using System.IO;

public class MOUNT_STAGE_CONFIG : DATA_CONFIG
{
	public enum MOUNT_ATTR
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

	public struct MountAttrData
	{
		public uint is_open_attr;

		public int attr_base;

		public int fight_power_base;

		public int incr_attr_each_up;

		public int incr_power_each_up;

		public uint star_config_id;

		public int star_max_num;
	}

	public float speed;

	public uint up_star_need_money;

	public int up_star_need_item_id;

	public int up_star_need_item_num;

	public MountAttrData[] attrs = new MountAttrData[8];

	public uint can_break;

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
		speed = br.ReadSingle();
		up_star_need_money = br.ReadUInt32();
		up_star_need_item_id = br.ReadInt32();
		up_star_need_item_num = br.ReadInt32();
		for (int i = 0; i < attrs.Length; i++)
		{
			attrs[i].is_open_attr = br.ReadUInt32();
			attrs[i].attr_base = br.ReadInt32();
			attrs[i].fight_power_base = br.ReadInt32();
			attrs[i].incr_attr_each_up = br.ReadInt32();
			attrs[i].incr_power_each_up = br.ReadInt32();
			attrs[i].star_config_id = br.ReadUInt32();
			attrs[i].star_max_num = br.ReadInt32();
		}
		can_break = br.ReadUInt32();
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
