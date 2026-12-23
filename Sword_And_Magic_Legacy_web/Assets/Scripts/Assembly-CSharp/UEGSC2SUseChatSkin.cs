using GNET.Common;

public class UEGSC2SUseChatSkin : UEGSCmd
{
	public int skin_id;

	public UEGSC2SUseChatSkin()
		: base(203)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skin_id);
		return octetsStreamLE;
	}
}
