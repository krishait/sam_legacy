using GNET.Common;

public class UEGSS2CHomeGetMaidRe : UEGSCmd
{
	public int index;

	public int tid;

	public UEGSS2CHomeGetMaidRe()
		: base(311)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		index = os.unmarshal_int();
		tid = os.unmarshal_int();
	}
}
