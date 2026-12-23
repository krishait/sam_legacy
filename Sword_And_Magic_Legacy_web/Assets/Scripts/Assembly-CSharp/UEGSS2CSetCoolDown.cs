using GNET.Common;

public class UEGSS2CSetCoolDown : UEGSCmd
{
	public short idx;

	public int cdTime;

	public UEGSS2CSetCoolDown()
		: base(54)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idx = os.unmarshal_short();
		cdTime = os.unmarshal_int();
	}
}
