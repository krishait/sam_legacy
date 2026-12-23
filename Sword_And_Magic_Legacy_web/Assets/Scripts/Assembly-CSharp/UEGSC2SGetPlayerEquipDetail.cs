using GNET.Common;

public class UEGSC2SGetPlayerEquipDetail : UEGSCmd
{
	public long playerID;

	public UEGSC2SGetPlayerEquipDetail()
		: base(49)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(playerID);
		return octetsStreamLE;
	}
}
