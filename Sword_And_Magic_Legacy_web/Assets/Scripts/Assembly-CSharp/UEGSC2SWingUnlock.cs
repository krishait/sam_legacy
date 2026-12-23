using GNET.Common;

public class UEGSC2SWingUnlock : UEGSCmd
{
	public uint wingID;

	public UEGSC2SWingUnlock()
		: base(118)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(wingID);
		return octetsStreamLE;
	}
}
