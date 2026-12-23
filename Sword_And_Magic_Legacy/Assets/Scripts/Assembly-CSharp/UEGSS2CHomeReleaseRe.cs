using GNET.Common;

public class UEGSS2CHomeReleaseRe : UEGSCmd
{
	public int releaseType;

	public int result;

	public UEGSS2CHomeReleaseRe()
		: base(310)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		releaseType = os.unmarshal_int();
		result = os.unmarshal_int();
	}
}
