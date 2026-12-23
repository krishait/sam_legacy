using UEWelfare;

public class DlgWelfareContiLoginCell : DlgWelfareBatchAwardCellSingle
{
	public UILabel ratioLabel;

	protected override void OnInitAward()
	{
		base.OnInitAward();
		if (ratioLabel != null && UEGlobal.GetWelfareMan() != null)
		{
			WelfareCardType specialMonthCardOwned = UEGlobal.GetWelfareMan().GetSpecialMonthCardOwned();
			if (specialMonthCardOwned == WelfareCardType.Invalid)
			{
				ratioLabel.enabled = false;
			}
			else
			{
				ratioLabel.text = "x" + UEGlobal.GetWelfareMan().getExtraAwardRatio(specialMonthCardOwned);
			}
		}
	}
}
