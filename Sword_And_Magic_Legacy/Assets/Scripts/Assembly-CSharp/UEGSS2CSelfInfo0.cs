using GNET.Common;

public class UEGSS2CSelfInfo0 : UEGSCmd
{
	public short level;

	public byte fight;

	public int hp;

	public int maxHp;

	public int mp;

	public int maxMp;

	public int xp;

	public int maxXp;

	public int rage;

	public int max_rage;

	public bool rage_state;

	public UEGSS2CSelfInfo0()
		: base(34)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		level = os.unmarshal_short();
		fight = os.unmarshal_byte();
		hp = os.unmarshal_int();
		maxHp = os.unmarshal_int();
		mp = os.unmarshal_int();
		maxMp = os.unmarshal_int();
		xp = os.unmarshal_int();
		maxXp = os.unmarshal_int();
		rage = os.unmarshal_int();
		max_rage = os.unmarshal_int();
		rage_state = os.unmarshal_boolean();
	}
}
