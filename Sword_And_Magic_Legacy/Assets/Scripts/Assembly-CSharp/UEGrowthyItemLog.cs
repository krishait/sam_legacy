using System.Text;

public class UEGrowthyItemLog : UEGrowthyLog
{
	public UEItemParam Param { get; set; }

	public UEGrowthyItemLog(UEItemParam param)
	{
		Param = param;
		base.mLTag = param.TAG.ToString();
	}

	public override string GetGrowthyStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetGrowthyStr());
		stringBuilder.Append(GetQuotationMark("L_ICAT") + ":" + GetQuotationMark(Param.CAT.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_ITEM") + ":" + GetQuotationMark(Param.ITEM_ID) + ",");
		stringBuilder.Append(GetQuotationMark("L_ITEM_NM") + ":" + GetQuotationMark(Param.ITEM_NM) + ",");
		stringBuilder.Append(GetQuotationMark("L_ILV") + ":" + GetQuotationMark(Param.ILV) + ",");
		stringBuilder.Append(GetQuotationMark("L_ILV_S") + ":" + GetQuotationMark(Param.ILV_S) + ",");
		stringBuilder.Append(GetQuotationMark("L_ITEM_C") + ":" + Param.ITEM_C + ",");
		stringBuilder.Append(GetQuotationMark("L_RSLT") + ":" + GetQuotationMark(Param.RSLT.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_RSN") + ":" + GetQuotationMark(Param.RSN.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_RSN_DTL") + ":" + GetQuotationMark(Param.RSN_DTL) + ",");
		stringBuilder.Append(GetQuotationMark("L_STR2") + ":" + GetQuotationMark(Param.STR2));
		return stringBuilder.ToString();
	}
}
