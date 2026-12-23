using GNET.Common;

public class UEGSC2SSwitchBloodSKill : UEGSCmd
{
	public uint src;

	public uint to;

	public UEGSC2SSwitchBloodSKill()
		: base(132)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(src);
		octetsStreamLE.marshal(to);
		return octetsStreamLE;
	}
}
