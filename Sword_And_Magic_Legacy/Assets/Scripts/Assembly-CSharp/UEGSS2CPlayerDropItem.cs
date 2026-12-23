using GNET.Common;

public class UEGSS2CPlayerDropItem : UEGSCmd
{
	public enum DROP_TYPE
	{
		DROP_TYPE_GM = 0,
		DROP_TYPE_TAKEOUT = 1,
		DROP_TYPE_TASK = 2,
		DROP_TYPE_DESTROY = 3,
		DROP_TYPE_DEATH = 4,
		DROP_TYPE_RESURRECT = 5,
		DROP_TYPE_USE = 6,
		DROP_TYPE_EXPIRE = 7,
		DROP_TYPE_AUTO_DEL = 8,
		DROP_TYPE_COMPOSE = 9,
		DROP_TYPE_REINFORCE = 10,
		DROP_TYPE_DECOMPOSE = 11,
		DROP_TYPE_REFINE = 12,
		DROP_TYPE_INLAY = 13,
		DROP_TYPE_COMPOSE_GEM = 14,
		DROP_TYPE_SERVANT_ACTIVE = 25,
		DROP_TYPE_SERVANT_UPGRADE = 26,
		DROP_TYPE_SERVANT_FEED = 27,
		DROP_TYPE_PAY_VITAL = 28,
		DROP_TYPE_EXCHANGE = 29,
		DROP_TYPE_PAY_ARENA_TICKET = 30,
		DROP_TYPE_SET_INV_SIZE = 31,
		DROP_TYPE_QUICK_GOTO = 32,
		DROP_TYPE_PRODUCE = 50,
		DROP_TYPE_RUNE = 51,
		DROP_TYPE_MERGE = 52,
		DROP_TYPE_BE_EATEN = 53,
		DROP_TYPE_MEDAL = 55,
		DROP_TYPE_SERVANT_EQUIP = 56,
		DROP_TYPE_GENERAL_GROWTH = 57,
		DROP_TYPE_APOCALYPSE_MAZE = 58
	}

	public byte where;

	public ushort index;

	public ushort count;

	public int tid;

	public byte drop_type;

	public long drop_param;

	public UEGSS2CPlayerDropItem()
		: base(85)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		where = os.unmarshal_byte();
		index = os.unmarshal_ushort();
		count = os.unmarshal_ushort();
		tid = os.unmarshal_int();
		drop_type = os.unmarshal_byte();
		drop_param = os.unmarshal_long();
	}
}
