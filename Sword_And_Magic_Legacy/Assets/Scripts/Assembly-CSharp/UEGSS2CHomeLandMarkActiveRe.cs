using GNET.Common;

public class UEGSS2CHomeLandMarkActiveRe : UEGSCmd
{
	public int result;

	public UEGSS2CHomeLandMarkActiveRe()
		: base(322)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
	}
}
