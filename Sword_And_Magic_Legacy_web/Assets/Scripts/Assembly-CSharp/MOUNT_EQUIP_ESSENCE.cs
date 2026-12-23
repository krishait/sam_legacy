using System.IO;

public class MOUNT_EQUIP_ESSENCE : DATA_ESSENCE
{
	public int slot_max_quality;

	public int level;

	public int max_level;

	public int upgrade_id;

	public int limit_level;

	public int load_money;

	public int unload_money;

	public int item_pick_sound;

	public int item_drop_sound;

	public uint level_icon;

	public int affix;

	public int add_on_id;

	public int next_level_tid;

	public int is_piece;

	public override void load_data(BinaryReader br)
	{
		slot_max_quality = br.ReadInt32();
		level = br.ReadInt32();
		max_level = br.ReadInt32();
		upgrade_id = br.ReadInt32();
		limit_level = br.ReadInt32();
		load_money = br.ReadInt32();
		unload_money = br.ReadInt32();
		item_pick_sound = br.ReadInt32();
		item_drop_sound = br.ReadInt32();
		level_icon = br.ReadUInt32();
		affix = br.ReadInt32();
		add_on_id = br.ReadInt32();
		next_level_tid = br.ReadInt32();
		is_piece = br.ReadInt32();
	}
}
