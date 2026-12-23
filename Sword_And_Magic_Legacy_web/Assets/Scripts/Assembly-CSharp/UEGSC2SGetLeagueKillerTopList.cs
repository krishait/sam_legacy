using GNET.Common;

public class UEGSC2SGetLeagueKillerTopList : UEGSCmd
{
	public long league_id;

	public UEGSC2SGetLeagueKillerTopList()
		: base(130)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(league_id);
		return octetsStreamLE;
	}
}
