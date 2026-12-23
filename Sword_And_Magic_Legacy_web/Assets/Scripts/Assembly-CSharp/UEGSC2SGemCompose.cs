using GNET.Common;

public class UEGSC2SGemCompose : UEGSCmd
{
	public uint gem_tid;

	public byte flag;

	public UEGSC2SGemCompose()
		: base(79)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(gem_tid);
		octetsStreamLE.marshal(flag);
		return octetsStreamLE;
	}
}
