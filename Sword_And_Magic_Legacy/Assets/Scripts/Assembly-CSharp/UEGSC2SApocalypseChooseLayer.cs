using GNET.Common;

public class UEGSC2SApocalypseChooseLayer : UEGSCmd
{
	public int instance_layer;

	public UEGSC2SApocalypseChooseLayer()
		: base(237)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(instance_layer);
		return octetsStreamLE;
	}
}
