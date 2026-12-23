using GNET.Common;

public class UEGSS2CHomeActiveMaidRe : UEGSCmd
{
	public int index;

	public int tid;

	public UEGSS2CHomeActiveMaidRe()
		: base(312)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		index = os.unmarshal_int();
		tid = os.unmarshal_int();
	}
}
