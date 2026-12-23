using GNET.Common;

public class UEGSS2CWIPEOUTTASKINFO : UEGSCmd
{
	public int week_wipeout_times;

	public UEGSS2CWIPEOUTTASKINFO()
		: base(323)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		week_wipeout_times = os.unmarshal_int();
	}
}
