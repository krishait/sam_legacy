using System.IO;

public class COMMON_CULTIVATE_STAGE_CONFIG : DATA_CONFIG
{
	public struct CultivateAttr
	{
		public int upgrade_per_times;

		public int base_times;
	}

	public int cultivate_need_money;

	public uint need_item_id;

	public int need_item_num;

	public int cultivate_max_times;

	public CultivateAttr[] cultivate_attrs = new CultivateAttr[6];

	public bool is_open_break;

	public uint break_item_id;

	public int break_item_num;

	public float break_ratio;

	public int break_need_money;

	public int bless_max_num;

	public int bless_fail_get_downlimit;

	public int bless_fail_get_uplimit;

	public override void load_data(BinaryReader br)
	{
		cultivate_need_money = br.ReadInt32();
		need_item_id = br.ReadUInt32();
		need_item_num = br.ReadInt32();
		cultivate_max_times = br.ReadInt32();
		for (int i = 0; i < cultivate_attrs.Length; i++)
		{
			cultivate_attrs[i].upgrade_per_times = br.ReadInt32();
			cultivate_attrs[i].base_times = br.ReadInt32();
		}
		is_open_break = br.ReadInt32() != 0;
		break_item_id = br.ReadUInt32();
		break_item_num = br.ReadInt32();
		break_ratio = br.ReadSingle();
		break_need_money = br.ReadInt32();
		bless_max_num = br.ReadInt32();
		bless_fail_get_downlimit = br.ReadInt32();
		bless_fail_get_uplimit = br.ReadInt32();
	}
}
