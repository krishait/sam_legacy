using GNET.Common;

public class UEGSS2CMilitaryTitleUpgradeRe : UEGSCmd
{
	public int title_big_level;

	public int title_small_level;

	public UEGSS2CMilitaryTitleUpgradeRe()
		: base(364)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		title_big_level = os.unmarshal_int();
		title_small_level = os.unmarshal_int();
	}
}
