using GNET.Common;

public class UEGSS2CPlayerSetForceAttackRe : UEGSCmd
{
	public sbyte froce_attack;

	public UEGSS2CPlayerSetForceAttackRe()
		: base(236)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		froce_attack = os.unmarshal_sbyte();
	}
}
