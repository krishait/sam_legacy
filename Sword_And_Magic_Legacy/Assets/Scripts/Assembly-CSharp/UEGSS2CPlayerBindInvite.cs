using GNET.Common;

public class UEGSS2CPlayerBindInvite : UEGSCmd
{
	public long inviter;

	public UEGSS2CPlayerBindInvite()
		: base(232)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		inviter = os.unmarshal_long();
	}
}
