using GNET.Common;

public class UEGSS2CHomeInteractionEndRe : UEGSCmd
{
	public long roleId;

	public int furniture_index;

	public int interaction_index;

	public UEGSS2CHomeInteractionEndRe()
		: base(315)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		roleId = os.unmarshal_long();
		furniture_index = os.unmarshal_int();
		interaction_index = os.unmarshal_int();
	}
}
