using GNET.Common;

public class UEGSS2CPlayerDied : UEGSCmd
{
	public long idKiller;

	public long idPlayer;

	public UEGSS2CPlayerDied()
		: base(22)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idKiller = os.unmarshal_long();
		idPlayer = os.unmarshal_long();
	}
}
