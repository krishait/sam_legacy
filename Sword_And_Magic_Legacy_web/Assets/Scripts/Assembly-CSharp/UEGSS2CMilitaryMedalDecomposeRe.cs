using GNET.Common;

public class UEGSS2CMilitaryMedalDecomposeRe : UEGSCmd
{
	public int result;

	public UEGSS2CMilitaryMedalDecomposeRe()
		: base(371)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
	}
}
