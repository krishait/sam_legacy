using GNET.Common;

public class UEGSS2CServantUnlockShape : UEGSCmd
{
	public uint shape_id;

	public UEGSS2CServantUnlockShape()
		: base(218)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		shape_id = os.unmarshal_uint();
	}
}
