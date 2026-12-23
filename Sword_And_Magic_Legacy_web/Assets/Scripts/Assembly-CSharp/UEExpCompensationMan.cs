public class UEExpCompensationMan
{
	public bool CanShowSmalExpBtn;

	public int repuCost1;

	public int repuCost2;

	public int repuCost3;

	public long exp1;

	public long exp2;

	public long exp3;

	public int cashCost1;

	public int cashCost2;

	public int cashCost3;

	public bool Init()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null && specialIDConfig.compensate_exp_info != null && specialIDConfig.compensate_exp_info.Length >= 3)
		{
			repuCost1 = specialIDConfig.compensate_exp_info[0].effort_value;
			repuCost2 = specialIDConfig.compensate_exp_info[1].effort_value;
			repuCost3 = specialIDConfig.compensate_exp_info[2].effort_value;
		}
		return true;
	}

	public void ExpCompensationComming(UEGSS2CCompensateExpInfo cmd)
	{
		CanShowSmalExpBtn = true;
		exp1 = cmd.comp_exp_level1;
		exp2 = cmd.comp_exp_level2;
		exp3 = cmd.comp_exp_level3;
		cashCost1 = cmd.comsume_items_level1;
		cashCost2 = cmd.comsume_items_level2;
		cashCost3 = cmd.comsume_items_level3;
		repuCost1 = cmd.comp_effort_level1;
		repuCost2 = cmd.comp_effort_level2;
		repuCost3 = cmd.comp_effort_level3;
	}

	public void GetCompensation()
	{
		CanShowSmalExpBtn = false;
		UEGlobal.GetUIMan().CloseDialog<DlgExpCompensation>();
	}

	public void Tick(uint deltaTime)
	{
	}
}
