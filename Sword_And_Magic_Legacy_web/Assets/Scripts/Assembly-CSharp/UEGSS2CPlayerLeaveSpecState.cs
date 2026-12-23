using GNET.Common;

public class UEGSS2CPlayerLeaveSpecState : UEGSCmd
{
	public long playerId;

	public byte state;

	public UEGSS2CPlayerLeaveSpecState()
		: base(206)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerId = os.unmarshal_long();
		state = os.unmarshal_byte();
	}
}
