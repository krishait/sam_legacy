using GNET.Common;

public class UEGSS2CObjectIsInvalid : UEGSCmd
{
	public long target;

	public UEGSS2CObjectIsInvalid()
		: base(171)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		target = os.unmarshal_long();
	}
}
