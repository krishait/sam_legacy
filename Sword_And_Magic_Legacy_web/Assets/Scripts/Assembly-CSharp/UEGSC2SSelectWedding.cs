using GNET.Common;

public class UEGSC2SSelectWedding : UEGSCmd
{
	public int flag;

	public int type;

	public int index;

	public UEGSC2SSelectWedding()
		: base(136)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(flag);
		octetsStreamLE.marshal(type);
		octetsStreamLE.marshal(index);
		return octetsStreamLE;
	}
}
