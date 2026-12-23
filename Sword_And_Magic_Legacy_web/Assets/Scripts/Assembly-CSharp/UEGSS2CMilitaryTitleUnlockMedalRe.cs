using GNET.Common;

public class UEGSS2CMilitaryTitleUnlockMedalRe : UEGSCmd
{
	public int title_big_level;

	public int medal_slot;

	public UEGSS2CMilitaryTitleUnlockMedalRe()
		: base(366)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		title_big_level = os.unmarshal_int();
		medal_slot = os.unmarshal_int();
	}
}
