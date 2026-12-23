using GNET.Common;

public class UEGSS2CSelectTarget : UEGSCmd
{
	public long idTarget;

	public UEGSS2CSelectTarget()
		: base(36)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idTarget = os.unmarshal_long();
	}
}
