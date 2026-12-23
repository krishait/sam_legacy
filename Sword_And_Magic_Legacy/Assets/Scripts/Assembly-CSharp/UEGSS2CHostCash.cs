using GNET.Common;

public class UEGSS2CHostCash : UEGSCmd
{
	public int amount;

	public UEGSS2CHostCash()
		: base(125)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		amount = os.unmarshal_int();
	}
}
