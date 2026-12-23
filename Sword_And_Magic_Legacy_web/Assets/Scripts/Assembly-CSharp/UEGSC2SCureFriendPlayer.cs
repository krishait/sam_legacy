using GNET.Common;

public class UEGSC2SCureFriendPlayer : UEGSCmd
{
	public long idPlayer;

	public UEGSC2SCureFriendPlayer()
		: base(100)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(idPlayer);
		return octetsStreamLE;
	}
}
