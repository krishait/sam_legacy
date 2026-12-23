using GNET.Common;

public class NotifySubTargetFinished
{
	public uint curTime;

	public uint subTargetIdx;

	public void UnMarshal(OctetsStreamLE os)
	{
		curTime = os.unmarshal_uint();
		subTargetIdx = os.unmarshal_uint();
	}
}
