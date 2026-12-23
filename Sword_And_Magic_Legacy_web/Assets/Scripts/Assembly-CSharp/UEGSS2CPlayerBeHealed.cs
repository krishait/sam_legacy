using GNET.Common;

public class UEGSS2CPlayerBeHealed : UEGSCmd
{
	public long healer;

	public int heal_life;

	public UEGSS2CPlayerBeHealed()
		: base(169)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		healer = os.unmarshal_long();
		heal_life = os.unmarshal_int();
	}
}
