using GNET.Common;

public class UEGSC2SConvertGem : UEGSCmd
{
	public int num;

	public int src_gem_index;

	public int src_gem_tid;

	public int dst_gem_tid;

	public UEGSC2SConvertGem()
		: base(202)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(num);
		octetsStreamLE.marshal(src_gem_index);
		octetsStreamLE.marshal(src_gem_tid);
		octetsStreamLE.marshal(dst_gem_tid);
		return octetsStreamLE;
	}
}
