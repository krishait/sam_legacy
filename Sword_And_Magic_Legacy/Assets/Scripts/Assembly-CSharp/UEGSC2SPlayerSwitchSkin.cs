using GNET.Common;

public class UEGSC2SPlayerSwitchSkin : UEGSCmd
{
	public ushort skinId;

	public UEGSC2SPlayerSwitchSkin()
		: base(68)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skinId);
		return octetsStreamLE;
	}
}
