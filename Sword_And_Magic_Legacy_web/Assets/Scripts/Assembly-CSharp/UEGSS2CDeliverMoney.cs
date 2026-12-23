using GNET.Common;

public class UEGSS2CDeliverMoney : UEGSCmd
{
	public long amount;

	public long curMoney;

	public int reason;

	public UEGSS2CDeliverMoney()
		: base(118)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		amount = os.unmarshal_long();
		curMoney = os.unmarshal_long();
		reason = os.unmarshal_int();
	}
}
