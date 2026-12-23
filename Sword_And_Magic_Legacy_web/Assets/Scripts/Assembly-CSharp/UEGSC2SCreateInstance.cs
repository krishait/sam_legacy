using GNET.Common;

public class UEGSC2SCreateInstance : UEGSCmd
{
	public int tid;

	public long param1;

	public long param2;

	public UEGSC2SCreateInstance()
		: base(40)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		octetsStreamLE.marshal(param1);
		octetsStreamLE.marshal(param2);
		return octetsStreamLE;
	}
}
