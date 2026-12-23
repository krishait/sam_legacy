using GNET.Common;

public class UEGSS2CGetHostMoney : UEGSCmd
{
	public long amount;

	public long capacity;

	public UEGSS2CGetHostMoney()
		: base(126)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		amount = os.unmarshal_long();
		capacity = os.unmarshal_long();
	}
}
