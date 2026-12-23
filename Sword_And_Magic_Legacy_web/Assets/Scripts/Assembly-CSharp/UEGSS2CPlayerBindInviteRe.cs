using GNET.Common;

public class UEGSS2CPlayerBindInviteRe : UEGSCmd
{
	public long invitee;

	public int param;

	public UEGSS2CPlayerBindInviteRe()
		: base(233)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		invitee = os.unmarshal_long();
		param = os.unmarshal_int();
	}
}
