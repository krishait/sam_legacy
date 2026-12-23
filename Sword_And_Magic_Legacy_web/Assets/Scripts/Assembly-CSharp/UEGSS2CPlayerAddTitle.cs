using GNET.Common;

public class UEGSS2CPlayerAddTitle : UEGSCmd
{
	public int title;

	public long timeout;

	public UEGSS2CPlayerAddTitle()
		: base(134)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		title = os.unmarshal_int();
		timeout = os.unmarshal_long();
	}
}
