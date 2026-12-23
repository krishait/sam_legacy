using GNET.Common;

public class UEGSC2SResurrect : UEGSCmd
{
	public byte free;

	public UEGSC2SResurrect()
		: base(56)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(free);
		return octetsStreamLE;
	}
}
