using GNET.Common;

public class UEGSS2CMilitaryMedalUpgradeRe : UEGSCmd
{
	public int result;

	public int big_level;

	public int index;

	public int medal_tid;

	public int medal_level;

	public UEGSS2CMilitaryMedalUpgradeRe()
		: base(370)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		big_level = os.unmarshal_int();
		index = os.unmarshal_int();
		medal_tid = os.unmarshal_int();
		medal_level = os.unmarshal_int();
	}
}
