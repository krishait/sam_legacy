using GNET.Common;

public class UEGSC2SChatSkinUseItem : UEGSCmd
{
	public int skin_id;

	public UEGSC2SChatSkinUseItem()
		: base(199)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skin_id);
		return octetsStreamLE;
	}
}
