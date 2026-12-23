using GNET.Common;

public class UEGSC2SPlayerUnlockServantShape : UEGSCmd
{
	public uint servantShapeID;

	public UEGSC2SPlayerUnlockServantShape()
		: base(103)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(servantShapeID);
		return octetsStreamLE;
	}
}
