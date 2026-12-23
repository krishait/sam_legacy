using GNET.Common;

public class UEGSS2CFatigueInfo : UEGSCmd
{
	public int fatigue;

	public short clear_times;

	public UEGSS2CFatigueInfo()
		: base(161)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		fatigue = os.unmarshal_int();
		clear_times = os.unmarshal_short();
	}
}
