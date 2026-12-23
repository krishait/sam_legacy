using GNET.Common;

public class UEGSS2CPlayerBindStart : UEGSCmd
{
	public long mover;

	public long follower;

	public UEGSS2CPlayerBindStart()
		: base(234)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mover = os.unmarshal_long();
		follower = os.unmarshal_long();
	}
}
