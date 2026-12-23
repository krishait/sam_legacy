using GNET.Common;

public class UEGSS2CHomeOwnerObtainResult : UEGSCmd
{
	public int result;

	public UEGSS2CHomeOwnerObtainResult()
		: base(326)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
	}
}
