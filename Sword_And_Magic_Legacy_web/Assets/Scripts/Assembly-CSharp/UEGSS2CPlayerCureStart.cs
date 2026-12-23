using GNET.Common;

public class UEGSS2CPlayerCureStart : UEGSCmd
{
	public long idDoctor;

	public long idDyingPlayer;

	public short use_time_in_sec;

	public UEGSS2CPlayerCureStart()
		: base(200)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idDoctor = os.unmarshal_long();
		idDyingPlayer = os.unmarshal_long();
		use_time_in_sec = os.unmarshal_short();
	}
}
