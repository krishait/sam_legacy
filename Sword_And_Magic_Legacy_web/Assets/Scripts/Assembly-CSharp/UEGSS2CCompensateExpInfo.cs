using GNET.Common;

public class UEGSS2CCompensateExpInfo : UEGSCmd
{
	public int comsume_items_level1;

	public int comp_effort_level1;

	public long comp_exp_level1;

	public int comsume_items_level2;

	public int comp_effort_level2;

	public long comp_exp_level2;

	public int comsume_items_level3;

	public int comp_effort_level3;

	public long comp_exp_level3;

	public UEGSS2CCompensateExpInfo()
		: base(261)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		comsume_items_level1 = os.unmarshal_int();
		comp_effort_level1 = os.unmarshal_int();
		comp_exp_level1 = os.unmarshal_long();
		comsume_items_level2 = os.unmarshal_int();
		comp_effort_level2 = os.unmarshal_int();
		comp_exp_level2 = os.unmarshal_long();
		comsume_items_level3 = os.unmarshal_int();
		comp_effort_level3 = os.unmarshal_int();
		comp_exp_level3 = os.unmarshal_long();
	}
}
