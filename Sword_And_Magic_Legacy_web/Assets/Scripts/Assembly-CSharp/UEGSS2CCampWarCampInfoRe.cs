using GNET.Common;

public class UEGSS2CCampWarCampInfoRe : UEGSCmd
{
	public int campAScore;

	public int campBScore;

	public UEGSS2CCampWarCampInfoRe()
		: base(331)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		campAScore = os.unmarshal_int();
		campBScore = os.unmarshal_int();
	}
}
