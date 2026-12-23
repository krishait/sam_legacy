using System.IO;

public class GEM_ESSENCE : DATA_ESSENCE
{
	public uint equip_mask;

	public int add_on_id;

	public int gem_lvl;

	public int equip_lvl_up;

	public int equip_lvl_down;

	public int compose_lvl_lmt;

	public int gem_type;

	public int composed_id;

	public int compose_need_id;

	public int compose_need_count;

	public int compose_need_essence;

	public int compose_need_money;

	public int inlay_lvl_lmt;

	public int inlay_lvl_money;

	public int uninlay_lvl_money;

	public int item_pick_sound;

	public int item_drop_sound;

	public uint level_icon;

	public override void load_data(BinaryReader br)
	{
		equip_mask = br.ReadUInt32();
		add_on_id = br.ReadInt32();
		gem_lvl = br.ReadInt32();
		equip_lvl_up = br.ReadInt32();
		equip_lvl_down = br.ReadInt32();
		compose_lvl_lmt = br.ReadInt32();
		gem_type = br.ReadInt32();
		composed_id = br.ReadInt32();
		compose_need_id = br.ReadInt32();
		compose_need_count = br.ReadInt32();
		compose_need_essence = br.ReadInt32();
		compose_need_money = br.ReadInt32();
		inlay_lvl_lmt = br.ReadInt32();
		inlay_lvl_money = br.ReadInt32();
		uninlay_lvl_money = br.ReadInt32();
		item_pick_sound = br.ReadInt32();
		item_drop_sound = br.ReadInt32();
		level_icon = br.ReadUInt32();
	}
}
