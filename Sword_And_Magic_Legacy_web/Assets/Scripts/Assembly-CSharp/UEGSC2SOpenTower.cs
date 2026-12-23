using GNET.Common;

public class UEGSC2SOpenTower : UEGSCmd
{
	public byte mode;

	public UEGSC2SOpenTower()
		: base(212)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mode);
		return octetsStreamLE;
	}
}
