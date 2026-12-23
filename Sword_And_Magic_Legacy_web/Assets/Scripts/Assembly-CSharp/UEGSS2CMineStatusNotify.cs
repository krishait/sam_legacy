using GNET.Common;

public class UEGSS2CMineStatusNotify : UEGSCmd
{
	public long mid;

	public byte status;

	public long pid;

	public UEGSS2CMineStatusNotify()
		: base(94)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mid = os.unmarshal_long();
		status = os.unmarshal_byte();
		pid = os.unmarshal_long();
	}
}
