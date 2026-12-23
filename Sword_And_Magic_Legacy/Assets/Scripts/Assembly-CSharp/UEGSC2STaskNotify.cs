using GNET.Common;

public class UEGSC2STaskNotify : UEGSCmd
{
	public UEGSC2STaskNotifyBase baseData = new UEGSC2STaskNotifyBase();

	public UEGSC2STaskNotify()
		: base(55)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		baseData.Marshal(octetsStreamLE);
		return octetsStreamLE;
	}
}
