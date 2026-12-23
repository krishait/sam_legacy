using GNET.Common;

public class UEGSC2SNPCSevHello : UEGSCmd
{
	public long idNPC;

	public UEGSC2SNPCSevHello()
		: base(5)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(idNPC);
		return octetsStreamLE;
	}
}
