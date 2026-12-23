using System;
using System.Text;
using UEEngine;

public class UEGrowthyLog
{
	public string mCharacterUniqueID { get; set; }

	public int mAccountVipLevel { get; set; }

	public DateTime mClientTime { get; set; }

	public int mServerID { get; set; }

	public string mLTag { get; set; }

	public GROWTHY_TYPE GType { get; private set; }

	public string ProviderKey { get; set; }

	public UEGrowthyLog()
	{
		UEServerInfo hostPlayerServerInfo = UEGlobal.GetHostPlayerServerInfo();
		if (hostPlayerServerInfo != null)
		{
			mServerID = hostPlayerServerInfo.ServerClusterId;
		}
		mCharacterUniqueID = UEGlobal.GetHostPlayerID().ToString();
		mAccountVipLevel = UEGlobal.GetHostVipLevel();
		if (SDKMan.GetInstance() != null)
		{
			ProviderKey = SDKMan.GetInstance().GetLineProviderKey();
		}
	}

	public string GetSendStr()
	{
		string text = "{" + GetGrowthyStr() + "}";
		UELogMan.LogMsg(string.Concat("sendgrowthyevent: ", GetType(), " event: ", text));
		return text;
	}

	public virtual string GetGrowthyStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetQuotationMark("L_TAG") + ":" + GetQuotationMark(mLTag) + ",");
		stringBuilder.Append(GetQuotationMark("L_SVR") + ":" + GetQuotationMark(mServerID.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_ULV") + ":" + UEGlobal.GetHostPlayerLevel() + ",");
		stringBuilder.Append(GetQuotationMark("L_STR1") + ":" + GetQuotationMark(mCharacterUniqueID) + ",");
		stringBuilder.Append(GetQuotationMark("L_NUM1") + ":" + mAccountVipLevel + ",");
		stringBuilder.Append(GetQuotationMark("L_CDT") + ":" + GetQuotationMark(GetLocalTimeStr()) + ",");
		return stringBuilder.ToString();
	}

	protected string GetLocalTimeStr()
	{
		return DateTime.Now.ToString("yyyyMMdd HHmmss");
	}

	protected string GetQuotationMark(string str)
	{
		return "\"" + str + "\"";
	}
}
