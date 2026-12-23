using GNET.Common;

public class UEGSC2SNPCSevGetContent : UEGSCmd
{
	public int idService;

	public UEGSC2SNPCSevGetContent()
		: base(6)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(idService);
		return octetsStreamLE;
	}
}
