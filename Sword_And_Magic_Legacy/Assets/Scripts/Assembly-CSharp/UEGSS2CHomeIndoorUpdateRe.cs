using GNET.Common;

public class UEGSS2CHomeIndoorUpdateRe : UEGSCmd
{
	public int result;

	public UEGSS2CHomeIndoorUpdateRe()
		: base(321)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
	}
}
