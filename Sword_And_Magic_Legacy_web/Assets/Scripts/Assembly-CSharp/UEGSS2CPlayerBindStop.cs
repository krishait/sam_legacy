using GNET.Common;

public class UEGSS2CPlayerBindStop : UEGSCmd
{
	public long who;

	public UEGSS2CPlayerBindStop()
		: base(235)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
	}
}
