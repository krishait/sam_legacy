using GNET.Common;

public class UEGSC2SSelectTarget : UEGSCmd
{
	public long idTarget;

	public UEGSC2SSelectTarget()
		: base(2)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(idTarget);
		return octetsStreamLE;
	}
}
