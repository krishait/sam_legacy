using System.Text;

public class UEGrowthyGuildLog : UEGrowthyLog
{
	protected long mGuildID;

	protected short mGuildLevel;

	public UEGrowthyGuildLog(GROWTHY_GUILD_TAG tag, long guildid = 0L, short guildlevel = 0)
	{
		base.mLTag = tag.ToString();
		mGuildID = guildid;
		mGuildLevel = guildlevel;
	}

	public override string GetGrowthyStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetGrowthyStr());
		stringBuilder.Append(GetQuotationMark("L_STR2") + ":" + GetQuotationMark((mGuildID != 0) ? mGuildID.ToString() : string.Empty) + ",");
		stringBuilder.Append(GetQuotationMark("L_NUM2") + ":" + mGuildLevel + ",");
		stringBuilder.Append(GetQuotationMark("L_STR3") + ":" + GetQuotationMark(string.Empty));
		return stringBuilder.ToString();
	}
}
