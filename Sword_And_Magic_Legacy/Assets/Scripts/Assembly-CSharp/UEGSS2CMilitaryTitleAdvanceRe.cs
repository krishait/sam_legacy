using GNET.Common;

public class UEGSS2CMilitaryTitleAdvanceRe : UEGSCmd
{
	public int title_big_level;

	public int title_small_level;

	public UEGSS2CMilitaryTitleAdvanceRe()
		: base(365)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		title_big_level = os.unmarshal_int();
		title_small_level = os.unmarshal_int();
	}
}
