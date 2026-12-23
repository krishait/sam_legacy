using GNET.Common;

public class UEGSS2CGemConvert_Re : UEGSCmd
{
	public int num;

	public int src_gem_tid;

	public int dst_gem_tid;

	public int retcode;

	public UEGSS2CGemConvert_Re()
		: base(339)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		num = os.unmarshal_int();
		src_gem_tid = os.unmarshal_int();
		dst_gem_tid = os.unmarshal_int();
		retcode = os.unmarshal_int();
	}
}
