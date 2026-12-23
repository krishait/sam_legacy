public class UERedPointSevenDays : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetWelfareMan() != null)
		{
			UEWelfareActivity sevenDayActivity = UEGlobal.GetWelfareMan().GetSevenDayActivity();
			if (sevenDayActivity != null)
			{
				return sevenDayActivity.HasUngetedAward();
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
