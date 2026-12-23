using GNET.Common;

public class UEGSS2CReturnIntegral : UEGSCmd
{
	public int value;

	public int addVale;

	public UEGSS2CReturnIntegral()
		: base(357)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		value = os.unmarshal_int();
		addVale = os.unmarshal_int();
	}
}
