using GNET.Common;

public class UEGSS2CPlayerInfoChange : UEGSCmd
{
	public long roleId;

	public int faction;

	public UEGSS2CPlayerInfoChange()
		: base(280)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		roleId = os.unmarshal_long();
		faction = os.unmarshal_int();
	}
}
