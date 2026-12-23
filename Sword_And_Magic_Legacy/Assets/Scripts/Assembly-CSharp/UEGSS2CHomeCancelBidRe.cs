using GNET.Common;

public class UEGSS2CHomeCancelBidRe : UEGSCmd
{
	public int result;

	public int world_id;

	public int house_id;

	public UEGSS2CHomeCancelBidRe()
		: base(306)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		world_id = os.unmarshal_int();
		house_id = os.unmarshal_int();
	}
}
