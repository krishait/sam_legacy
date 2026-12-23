using GNET.Common;

public class UEGSS2CMidasGetMoney : UEGSCmd
{
	public int use_cash;

	public int use_bindcash;

	public long get_money;

	public short times_today;

	public UEGSS2CMidasGetMoney()
		: base(231)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		use_cash = os.unmarshal_int();
		use_bindcash = os.unmarshal_int();
		get_money = os.unmarshal_long();
		times_today = os.unmarshal_short();
	}
}
