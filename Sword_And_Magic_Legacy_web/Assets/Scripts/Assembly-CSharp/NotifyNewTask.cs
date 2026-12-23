using GNET.Common;

public class NotifyNewTask
{
	public uint curTime;

	public uint quality;

	public TaskSubTags subTags = new TaskSubTags();

	public void UnMarshal(OctetsStreamLE os)
	{
		curTime = os.unmarshal_uint();
		quality = os.unmarshal_uint();
		subTags.UnMarshal(os);
	}
}
