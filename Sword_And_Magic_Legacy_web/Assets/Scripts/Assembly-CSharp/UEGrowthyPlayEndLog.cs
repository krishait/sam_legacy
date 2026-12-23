using System.Text;

public class UEGrowthyPlayEndLog : UEGrowthyLog
{
	public UEPlayEndParam Param { get; set; }

	public UEGrowthyPlayEndLog(UEPlayEndParam param)
	{
		Param = param;
		base.mLTag = param.LTG.ToString();
	}

	public override string GetGrowthyStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetGrowthyStr());
		stringBuilder.Append(GetQuotationMark("L_ULV_S") + ":" + GetQuotationMark(Param.ULVS) + ",");
		stringBuilder.Append(GetQuotationMark("L_PID") + ":" + GetQuotationMark(Param.PID) + ",");
		stringBuilder.Append(GetQuotationMark("L_GMOD") + ":" + GetQuotationMark(Param.Mod.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_STG") + ":" + GetQuotationMark(Param.PlayedStage) + ",");
		stringBuilder.Append(GetQuotationMark("L_PWIN") + ":" + GetQuotationMark(Param.Win.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_PWIN_DTL") + ":" + GetQuotationMark(Param.WinDtl.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_SCR") + ":" + Param.SCR + ",");
		stringBuilder.Append(GetQuotationMark("L_KMON") + ":" + Param.KMON + ",");
		stringBuilder.Append(GetQuotationMark("L_CASH_G") + ":" + Param.CASH + ",");
		stringBuilder.Append(GetQuotationMark("L_GOLD_G") + ":" + Param.GOLD + ",");
		stringBuilder.Append(GetQuotationMark("L_EXPR_G") + ":" + Param.EXPR + ",");
		stringBuilder.Append(GetQuotationMark("L_PTM") + ":" + Param.PTM + ",");
		stringBuilder.Append(GetQuotationMark("L_REP") + ":" + GetQuotationMark(Param.REP) + ",");
		stringBuilder.Append(GetQuotationMark("L_IREP") + ":" + GetQuotationMark(Param.IREP) + ",");
		stringBuilder.Append(GetQuotationMark("L_AUTO") + ":" + GetQuotationMark(Param.AUTO) + ",");
		stringBuilder.Append(GetQuotationMark("L_ITEM") + ":" + GetQuotationMark(Param.GetItemStr()) + ",");
		stringBuilder.Append(GetQuotationMark("L_PGID") + ":" + GetQuotationMark(Param.PGID) + ",");
		stringBuilder.Append(GetQuotationMark("L_FCHAR") + ":" + GetQuotationMark(Param.GetFCharStr()) + ",");
		stringBuilder.Append(GetQuotationMark("L_STR2") + ":" + GetQuotationMark(Param.STR2) + ",");
		stringBuilder.Append(GetQuotationMark("L_STR3") + ":" + GetQuotationMark(Param.STR3));
		return stringBuilder.ToString();
	}
}
