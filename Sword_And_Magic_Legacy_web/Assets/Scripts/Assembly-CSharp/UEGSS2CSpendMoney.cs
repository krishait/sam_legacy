using GNET.Common;

public class UEGSS2CSpendMoney : UEGSCmd
{
	public long cost;

	public byte reason;

	public UEGSS2CSpendMoney()
		: base(84)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		cost = os.unmarshal_long();
		reason = os.unmarshal_byte();
	}
}
