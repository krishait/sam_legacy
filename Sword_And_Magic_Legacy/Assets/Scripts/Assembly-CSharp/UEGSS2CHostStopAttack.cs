using GNET.Common;

public class UEGSS2CHostStopAttack : UEGSCmd
{
	public int iReason;

	public UEGSS2CHostStopAttack()
		: base(18)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		iReason = os.unmarshal_int();
	}
}
