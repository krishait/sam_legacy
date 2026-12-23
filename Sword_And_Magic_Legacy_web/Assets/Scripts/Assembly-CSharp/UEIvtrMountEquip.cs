public class UEIvtrMountEquip : UEIvtrItem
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

	public bool is_piece;

	public MOUNT_EQUIP_ESSENCE DBEssence { get; set; }

	public UEIvtrMountEquip(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_MOUNTEQUIP;
		DBEssence = UEDataUtil.GetMountEquipEssence(tid);
		if (DBEssence != null)
		{
			InitItemCommonData(DBEssence.item_prop);
			base.Name = DBEssence.name;
			slot_max_quality = DBEssence.slot_max_quality;
			level = DBEssence.level;
			max_level = DBEssence.max_level;
			upgrade_id = DBEssence.upgrade_id;
			limit_level = DBEssence.limit_level;
			load_money = DBEssence.load_money;
			unload_money = DBEssence.unload_money;
			item_pick_sound = DBEssence.item_pick_sound;
			item_drop_sound = DBEssence.item_drop_sound;
			level_icon = DBEssence.level_icon;
			affix = DBEssence.affix;
			add_on_id = DBEssence.add_on_id;
			next_level_tid = DBEssence.next_level_tid;
			is_piece = DBEssence.is_piece > 0;
		}
		else
		{
			slot_max_quality = 0;
			level = 0;
			max_level = 0;
			upgrade_id = 0;
			limit_level = 0;
			load_money = 0;
			unload_money = 0;
			item_pick_sound = 0;
			item_drop_sound = 0;
			level_icon = 0u;
			affix = 0;
			add_on_id = 0;
			next_level_tid = 0;
			is_piece = false;
		}
	}

	public override uint GetLevelPathId()
	{
		if (DBEssence != null)
		{
			return DBEssence.level_icon;
		}
		return 0u;
	}
}
