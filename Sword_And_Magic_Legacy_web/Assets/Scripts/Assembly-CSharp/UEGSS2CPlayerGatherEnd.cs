using GNET.Common;

public class UEGSS2CPlayerGatherEnd : UEGSCmd
{
	public long pid;

	public long mid;

	public UEGSS2CPlayerGatherEnd()
		: base(93)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pid = os.unmarshal_long();
		mid = os.unmarshal_long();
	}
}
