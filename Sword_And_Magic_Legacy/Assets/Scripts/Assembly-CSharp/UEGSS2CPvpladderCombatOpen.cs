using GNET.Common;

public class UEGSS2CPvpladderCombatOpen : UEGSCmd
{
	public int open_duration;

	public UEGSS2CPvpladderCombatOpen()
		: base(240)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		open_duration = os.unmarshal_int();
	}
}
