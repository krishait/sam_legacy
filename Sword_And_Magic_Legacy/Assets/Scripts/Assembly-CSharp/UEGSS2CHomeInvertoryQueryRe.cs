using GNET.Common;

public class UEGSS2CHomeInvertoryQueryRe : UEGSCmd
{
	public int num;

	public UEGSS2CHomeInvertoryQueryRe()
		: base(308)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		num = os.unmarshal_int();
	}
}
