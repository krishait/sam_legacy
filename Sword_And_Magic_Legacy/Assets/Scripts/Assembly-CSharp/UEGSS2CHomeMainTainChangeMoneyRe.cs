using GNET.Common;

public class UEGSS2CHomeMainTainChangeMoneyRe : UEGSCmd
{
	public bool result;

	public int money;

	public UEGSS2CHomeMainTainChangeMoneyRe()
		: base(314)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_boolean();
		money = os.unmarshal_int();
	}
}
