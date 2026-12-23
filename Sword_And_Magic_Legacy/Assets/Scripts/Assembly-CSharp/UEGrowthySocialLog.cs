using System.Text;

public class UEGrowthySocialLog : UEGrowthyLog
{
	public GROWTHY_SOCIAL_RSN SocialType { get; set; }

	public string FRN_MID { get; set; }

	public UEGrowthySocialLog()
	{
		base.mLTag = "SOCIAL";
	}

	public override string GetGrowthyStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetGrowthyStr());
		stringBuilder.Append(GetQuotationMark("L_RSN") + ":" + GetQuotationMark(SocialType.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_FRN_MID") + ":" + GetQuotationMark(FRN_MID));
		return stringBuilder.ToString();
	}
}
