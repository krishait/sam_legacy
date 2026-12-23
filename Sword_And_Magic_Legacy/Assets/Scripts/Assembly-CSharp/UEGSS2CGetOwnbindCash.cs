using GNET.Common;

public class UEGSS2CGetOwnbindCash : UEGSCmd
{
	public int bind_cash;

	public UEGSS2CGetOwnbindCash()
		: base(220)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		bind_cash = os.unmarshal_int();
	}
}
