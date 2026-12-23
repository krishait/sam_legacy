using GNET.Common;

public class TaskNotifyBase
{
	public UETaskDef.ServerNotification reason;

	public uint id;

	public void UnMarshal(OctetsStreamLE os)
	{
		byte b = os.unmarshal_byte();
		reason = (UETaskDef.ServerNotification)b;
		id = os.unmarshal_uint();
	}
}
