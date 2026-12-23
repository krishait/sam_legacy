using GNET.Common;

public class UEGSS2CGemComposeResult : UEGSCmd
{
	public int gem_id;

	public int dest_gem_id;

	public int result;

	public UEGSS2CGemComposeResult()
		: base(257)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		gem_id = os.unmarshal_int();
		dest_gem_id = os.unmarshal_int();
		result = os.unmarshal_int();
	}
}
