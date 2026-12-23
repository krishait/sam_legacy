using GNET.Common;

public class UEGSC2SLeagueRename : UEGSCmd
{
	public string name;

	public UEGSC2SLeagueRename()
		: base(970)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(name);
		return octetsStreamLE;
	}
}
