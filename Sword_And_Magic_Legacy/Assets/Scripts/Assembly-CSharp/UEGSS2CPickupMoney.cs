using GNET.Common;

public class UEGSS2CPickupMoney : UEGSCmd
{
	public int amount;

	public UEGSS2CPickupMoney()
		: base(78)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		amount = os.unmarshal_int();
	}
}
