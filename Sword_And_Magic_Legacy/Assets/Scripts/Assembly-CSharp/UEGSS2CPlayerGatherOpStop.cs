using GNET.Common;

public class UEGSS2CPlayerGatherOpStop : UEGSCmd
{
	public long pid;

	public UEGSS2CPlayerGatherOpStop()
		: base(92)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pid = os.unmarshal_long();
	}
}
