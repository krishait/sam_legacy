using GNET.Common;

public class UEGSC2SPlayerWing : UEGSCmd
{
	public uint wingID;

	public byte oper;

	public UEGSC2SPlayerWing()
		: base(121)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(wingID);
		octetsStreamLE.marshal(oper);
		return octetsStreamLE;
	}
}
