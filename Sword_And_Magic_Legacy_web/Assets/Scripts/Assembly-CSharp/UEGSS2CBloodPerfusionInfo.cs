using GNET.Common;

public class UEGSS2CBloodPerfusionInfo : UEGSCmd
{
	public int cur_skill_type;

	public int choose_skill_type;

	public int choose_skill_addon;

	public int choose_skill_perfusion_times;

	public int cur_perfusion_value;

	public int last_refresh_skill_time;

	public UEGSS2CBloodPerfusionInfo()
		: base(327)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		cur_skill_type = os.unmarshal_int();
		choose_skill_type = os.unmarshal_int();
		choose_skill_addon = os.unmarshal_int();
		choose_skill_perfusion_times = os.unmarshal_int();
		cur_perfusion_value = os.unmarshal_int();
		last_refresh_skill_time = os.unmarshal_int();
	}
}
