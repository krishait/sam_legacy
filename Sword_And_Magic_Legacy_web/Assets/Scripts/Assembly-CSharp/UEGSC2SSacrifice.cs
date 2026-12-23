using GNET.Common;

public class UEGSC2SSacrifice : UEGSCmd
{
	public int altar_id;

	public UEGSC2SSacrifice()
		: base(86)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(altar_id);
		return octetsStreamLE;
	}
}
