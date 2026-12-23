using GNET.Common;

public class UEGSC2SGatherMatter : UEGSCmd
{
	public long mid;

	public uint task_id;

	public uint task_id_2;

	public UEGSC2SGatherMatter()
		: base(32)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mid);
		octetsStreamLE.marshal(task_id);
		octetsStreamLE.marshal(task_id_2);
		return octetsStreamLE;
	}
}
