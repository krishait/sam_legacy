using GNET.Common;

public class UEGSS2CFastShoppingRE : UEGSCmd
{
	public int id;

	public uint count;

	public UEGSS2CFastShoppingRE()
		: base(154)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_int();
		count = os.unmarshal_uint();
	}
}
