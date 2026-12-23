using GNET.Common;

public class UEGSS2CHomeInteractionRe : UEGSCmd
{
	public int furniture_index;

	public int interaction_index;

	public long roleId;

	public bool isEnter;

	public UEGSS2CHomeInteractionRe()
		: base(313)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		furniture_index = os.unmarshal_int();
		interaction_index = os.unmarshal_int();
		roleId = os.unmarshal_long();
		isEnter = os.unmarshal_boolean();
	}
}
