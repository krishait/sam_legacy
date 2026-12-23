using GNET.Common;

public class UEGSS2CObjectLeaveWorld : UEGSCmd
{
	public long id;

	public UEGSS2CObjectLeaveWorld()
		: base(14)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
	}
}
