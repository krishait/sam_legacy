using GNET.Common;

public class UEGSC2SQueryPortraitInfo : UEGSCmd
{
	public long id;

	public UEGSC2SQueryPortraitInfo()
		: base(113)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(id);
		return octetsStreamLE;
	}
}
