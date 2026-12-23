using GNET.Common;

public class UEGSC2SWipeoutWeekTask : UEGSCmd
{
	public int taskId;

	public UEGSC2SWipeoutWeekTask()
		: base(187)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(taskId);
		return octetsStreamLE;
	}
}
