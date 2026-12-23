using GNET.Common;

public class UEGSS2CPlayerInvaderState : UEGSCmd
{
	public long who;

	public bool bState;

	public UEGSS2CPlayerInvaderState()
		: base(237)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		bState = os.unmarshal_boolean();
	}
}
