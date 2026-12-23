using GNET.Common;

public class UEGSS2CPlayerInfo0 : UEGSCmd
{
	public long idPlayer;

	public short sLevel;

	public int hp;

	public int maxHp;

	public int mp;

	public int maxMp;

	public int rage;

	public int max_rage;

	public bool rage_state;

	public long target;

	public UEGSS2CPlayerInfo0()
		: base(27)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idPlayer = os.unmarshal_long();
		sLevel = os.unmarshal_short();
		hp = os.unmarshal_int();
		maxHp = os.unmarshal_int();
		mp = os.unmarshal_int();
		maxMp = os.unmarshal_int();
		rage = os.unmarshal_int();
		max_rage = os.unmarshal_int();
		rage_state = os.unmarshal_boolean();
		target = os.unmarshal_long();
	}
}
