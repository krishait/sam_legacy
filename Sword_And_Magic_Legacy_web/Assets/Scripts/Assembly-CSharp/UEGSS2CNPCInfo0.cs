using GNET.Common;

public class UEGSS2CNPCInfo0 : UEGSCmd
{
	public long idNPC;

	public int hp;

	public int maxHp;

	public int mp;

	public int maxMp;

	public int bp;

	public int maxBp;

	public long target;

	public UEGSS2CNPCInfo0()
		: base(28)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idNPC = os.unmarshal_long();
		hp = os.unmarshal_int();
		maxHp = os.unmarshal_int();
		mp = os.unmarshal_int();
		maxMp = os.unmarshal_int();
		bp = os.unmarshal_int();
		maxBp = os.unmarshal_int();
		target = os.unmarshal_long();
	}
}
