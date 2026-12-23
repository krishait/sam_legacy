using GNET.Common;

public class UEGSS2CHomeNormalHouseBuyRe : UEGSCmd
{
	public int result;

	public int tid;

	public UEGSS2CHomeNormalHouseBuyRe()
		: base(309)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		tid = os.unmarshal_int();
	}
}
