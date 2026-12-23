using GNET.Common;

public class UEGSS2CHomeBeginDecorationRe : UEGSCmd
{
	public int result;

	public UEGSS2CHomeBeginDecorationRe()
		: base(305)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
	}
}
