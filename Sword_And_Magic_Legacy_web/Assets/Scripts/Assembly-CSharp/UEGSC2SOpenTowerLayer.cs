using GNET.Common;

public class UEGSC2SOpenTowerLayer : UEGSCmd
{
	public byte mode;

	public int layer;

	public UEGSC2SOpenTowerLayer()
		: base(195)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mode);
		octetsStreamLE.marshal(layer);
		return octetsStreamLE;
	}
}
