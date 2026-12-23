using GNET.Common;

public class UEGSS2CPlayerBroadFightValue : UEGSCmd
{
	public long roleid;

	public int fightPower;

	public UEGSS2CPlayerBroadFightValue()
		: base(130)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		roleid = os.unmarshal_long();
		fightPower = os.unmarshal_int();
	}
}
