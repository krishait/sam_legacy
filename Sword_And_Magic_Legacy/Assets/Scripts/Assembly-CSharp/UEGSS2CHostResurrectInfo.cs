using GNET.Common;

public class UEGSS2CHostResurrectInfo : UEGSCmd
{
	public int dead_count;

	public int resurrect_delay;

	public int instance_reborn_times;

	public UEGSS2CHostResurrectInfo()
		: base(149)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		dead_count = os.unmarshal_int();
		resurrect_delay = os.unmarshal_int();
		instance_reborn_times = os.unmarshal_int();
	}
}
