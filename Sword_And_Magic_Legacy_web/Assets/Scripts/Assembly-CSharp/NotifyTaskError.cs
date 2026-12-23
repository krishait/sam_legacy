using GNET.Common;

public class NotifyTaskError
{
	public uint errCode;

	public void UnMarshal(OctetsStreamLE os)
	{
		errCode = os.unmarshal_uint();
	}
}
