using GNET.Common;

public class UEGSS2CPlayerDelTitle : UEGSCmd
{
	public int title;

	public UEGSS2CPlayerDelTitle()
		: base(135)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		title = os.unmarshal_int();
	}
}
