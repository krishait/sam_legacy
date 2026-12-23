using GNET.Common;

public class UEGSS2CBROADBECOMECOUPLE : UEGSCmd
{
	public long husband;

	public long wife;

	public int status;

	public UEGSS2CBROADBECOMECOUPLE()
		: base(270)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		husband = os.unmarshal_long();
		wife = os.unmarshal_long();
		status = os.unmarshal_int();
	}
}
