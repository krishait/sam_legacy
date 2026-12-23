using GNET.Common;

public class UEGSS2CLeagueInfoNotify : UEGSCmd
{
	public long pid;

	public long league_id;

	public byte league_rank;

	public UEGSS2CLeagueInfoNotify()
		: base(242)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pid = os.unmarshal_long();
		league_id = os.unmarshal_long();
		league_rank = os.unmarshal_byte();
	}
}
