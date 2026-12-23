using GNET.Common;

public class UEGSS2CSacrifiteRe : UEGSCmd
{
	public int altar_id;

	public long helper_id;

	public UEGSS2CSacrifiteRe()
		: base(179)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		altar_id = os.unmarshal_int();
		helper_id = os.unmarshal_long();
	}
}
