using GNET.Common;

public class UEGSC2SPayAddVital : UEGSCmd
{
	public byte flag;

	public UEGSC2SPayAddVital()
		: base(48)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(flag);
		return octetsStreamLE;
	}
}
