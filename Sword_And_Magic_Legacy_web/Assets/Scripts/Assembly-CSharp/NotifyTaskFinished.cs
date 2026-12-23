using GNET.Common;

public class NotifyTaskFinished
{
	public uint curTime;

	public int state;

	public void UnMarshal(OctetsStreamLE os)
	{
		curTime = os.unmarshal_uint();
		state = os.unmarshal_int();
	}
}
