using GNET.Common;

public class UEGSC2SApocalypseMovePosition : UEGSCmd
{
	public int instance_grid;

	public UEGSC2SApocalypseMovePosition()
		: base(240)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(instance_grid);
		return octetsStreamLE;
	}
}
