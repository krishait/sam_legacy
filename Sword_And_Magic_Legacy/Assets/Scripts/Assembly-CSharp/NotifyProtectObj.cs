using GNET.Common;

public class NotifyProtectObj
{
	public long objID;

	public void UnMarshal(OctetsStreamLE os)
	{
		objID = os.unmarshal_long();
	}
}
