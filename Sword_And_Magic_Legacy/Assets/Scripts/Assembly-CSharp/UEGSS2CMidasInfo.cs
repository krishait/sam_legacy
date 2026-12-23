using GNET.Common;

public class UEGSS2CMidasInfo : UEGSCmd
{
	public short times_today;

	public UEGSS2CMidasInfo()
		: base(230)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		times_today = os.unmarshal_short();
	}
}
