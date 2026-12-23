using GNET.Common;

public class UEGSS2CArenaInfo : UEGSCmd
{
	public int status;

	public int day_win_times;

	public int day_total_times;

	public int week_win_times;

	public int week_total_times;

	public int best_day_win_times;

	public int best_day_total_times;

	public int best_week_win_times;

	public int best_week_total_times;

	public int reset_times;

	public UEGSS2CArenaInfo()
		: base(162)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		status = os.unmarshal_int();
		day_win_times = os.unmarshal_int();
		day_total_times = os.unmarshal_int();
		week_win_times = os.unmarshal_int();
		week_total_times = os.unmarshal_int();
		best_day_win_times = os.unmarshal_int();
		best_day_total_times = os.unmarshal_int();
		best_week_win_times = os.unmarshal_int();
		best_week_total_times = os.unmarshal_int();
		reset_times = os.unmarshal_int();
	}
}
