using GNET.Common;

public class UEGSS2CCampWarSelfInfo : UEGSCmd
{
	public int camp_index;

	public UEGSS2CCampWarSelfInfo()
		: base(283)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		camp_index = os.unmarshal_int();
	}
}
