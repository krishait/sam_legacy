using GNET.Common;

public class UEGSS2CPlayerCruiseEnd : UEGSCmd
{
	public long GroomId;

	public long BrideId;

	public UEGSS2CPlayerCruiseEnd()
		: base(187)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		GroomId = os.unmarshal_long();
		BrideId = os.unmarshal_long();
	}
}
