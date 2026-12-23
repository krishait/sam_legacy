using GNET.Common;

public class UEGSS2CPlayerInfoForObserve : UEGSCmd
{
	public InfoPlayer info;

	public byte effectlevel;

	public byte gender;

	public long leagueId;

	public byte leagueCast;

	public UEGSS2CPlayerInfoForObserve()
		: base(252)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info = new InfoPlayer();
		info.UnMarshal(os);
		effectlevel = os.unmarshal_byte();
		gender = os.unmarshal_byte();
		leagueId = os.unmarshal_long();
		leagueCast = os.unmarshal_byte();
	}
}
