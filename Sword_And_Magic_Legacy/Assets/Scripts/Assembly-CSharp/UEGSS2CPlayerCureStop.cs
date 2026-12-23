using GNET.Common;

public class UEGSS2CPlayerCureStop : UEGSCmd
{
	public long idDoctor;

	public long idDyingPlayer;

	public byte reason;

	public UEGSS2CPlayerCureStop()
		: base(201)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idDoctor = os.unmarshal_long();
		idDyingPlayer = os.unmarshal_long();
		reason = os.unmarshal_byte();
	}
}
