using GNET.Common;

public class UEGSS2CMilitaryTitleUnlayMedalRe : UEGSCmd
{
	public int result;

	public int military_big_level;

	public int medal_slot;

	public UEGSS2CMilitaryTitleUnlayMedalRe()
		: base(369)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		military_big_level = os.unmarshal_int();
		medal_slot = os.unmarshal_int();
	}
}
