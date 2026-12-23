using GNET.Common;

public class UEGSS2CNotifyHealer : UEGSCmd
{
	public long who;

	public int heal_life;

	public UEGSS2CNotifyHealer()
		: base(170)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		heal_life = os.unmarshal_int();
	}
}
