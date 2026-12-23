using GNET.Common;

public class NotifyFinishTime
{
	public uint timeStampDeliver;

	public uint timeStampComplete;

	public uint finishCount;

	public uint updateTime;

	public void UnMarshal(OctetsStreamLE os)
	{
		timeStampDeliver = os.unmarshal_uint();
		timeStampComplete = os.unmarshal_uint();
		finishCount = os.unmarshal_uint();
		updateTime = os.unmarshal_uint();
	}
}
