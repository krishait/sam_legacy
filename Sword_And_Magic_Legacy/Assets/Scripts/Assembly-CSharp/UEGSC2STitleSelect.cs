using GNET.Common;

public class UEGSC2STitleSelect : UEGSCmd
{
	public byte op;

	public int title;

	public UEGSC2STitleSelect()
		: base(73)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(op);
		octetsStreamLE.marshal(title);
		return octetsStreamLE;
	}
}
