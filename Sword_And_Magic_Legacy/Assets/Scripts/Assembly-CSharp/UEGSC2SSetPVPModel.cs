using GNET.Common;

public class UEGSC2SSetPVPModel : UEGSCmd
{
	public sbyte pvpMask;

	public UEGSC2SSetPVPModel()
		: base(111)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(pvpMask);
		return octetsStreamLE;
	}
}
