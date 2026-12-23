using System.Text;

public class UEGrowthyAchievementLog : UEGrowthyLog
{
	public string Name { get; set; }

	public string ID { get; set; }

	public GROWTHY_ACHIEVEMENT_CAT LCat { get; set; }

	public UEGrowthyAchievementLog(GROWTHY_ACHIEVEMENT_TAG tag)
	{
		base.mLTag = tag.ToString();
	}

	public override string GetGrowthyStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetGrowthyStr());
		stringBuilder.Append(GetQuotationMark("L_CAT") + ":" + GetQuotationMark(LCat.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_ANM") + ":" + GetQuotationMark(Name) + ",");
		stringBuilder.Append(GetQuotationMark("L_ARLT") + ":" + GetQuotationMark("SUCCESS") + ",");
		stringBuilder.Append(GetQuotationMark("L_STR2") + ":" + GetQuotationMark(ID));
		return stringBuilder.ToString();
	}
}
