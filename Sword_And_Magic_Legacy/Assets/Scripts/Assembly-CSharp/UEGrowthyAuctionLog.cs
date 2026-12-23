using System.Text;

public class UEGrowthyAuctionLog : UEGrowthyLog
{
	public int UserLevel { get; set; }

	public string ItemName { get; set; }

	public int ItemPrice { get; set; }

	public string BuyerInfo { get; set; }

	public UEGrowthyAuctionLog(GROWTHY_AUCTION_TAG tag)
	{
		base.mLTag = tag.ToString();
		UserLevel = UEGlobal.GetHostPlayerLevel();
	}

	public override string GetGrowthyStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetGrowthyStr());
		stringBuilder.Append(GetQuotationMark("L_STR2") + ":" + GetQuotationMark(string.Empty) + ",");
		stringBuilder.Append(GetQuotationMark("L_STR3") + ":" + GetQuotationMark(ItemName) + ",");
		stringBuilder.Append(GetQuotationMark("L_STR4") + ":" + GetQuotationMark(BuyerInfo) + ",");
		stringBuilder.Append(GetQuotationMark("L_NUM2") + ":" + ItemPrice);
		return stringBuilder.ToString();
	}
}
