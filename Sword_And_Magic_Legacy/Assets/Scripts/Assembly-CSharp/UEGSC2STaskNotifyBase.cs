using GNET.Common;

public class UEGSC2STaskNotifyBase
{
	public byte reason;

	public uint tid;

	public OctetsStreamLE Marshal(OctetsStreamLE os)
	{
		os.marshal(reason);
		os.marshal(tid);
		return os;
	}
}
