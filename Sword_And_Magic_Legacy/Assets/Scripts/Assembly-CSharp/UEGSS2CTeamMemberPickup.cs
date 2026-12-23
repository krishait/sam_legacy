using GNET.Common;

public class UEGSS2CTeamMemberPickup : UEGSCmd
{
	public long id;

	public int type;

	public int count;

	public UEGSS2CTeamMemberPickup()
		: base(114)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		type = os.unmarshal_int();
		count = os.unmarshal_int();
	}
}
