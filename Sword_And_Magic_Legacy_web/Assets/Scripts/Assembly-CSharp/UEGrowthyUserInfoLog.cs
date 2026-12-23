using System.Text;
using UEEngine;

public class UEGrowthyUserInfoLog : UEGrowthyLog
{
	public string PCash = "0";

	public string FCash = "0";

	public string FRN = "0";

	public string LFRN = "0";

	public UEGrowthyUserInfoLog()
	{
		if (UEGlobal.GetHostTreasure() != null)
		{
			PCash = UEGlobal.GetHostTreasure().GetTotalCashStr();
			FCash = UEGlobal.GetHostTreasure().GetMoneyStr();
		}
		if (UEGlobal.GetFriendMan() != null)
		{
			FRN = UEGlobal.GetFriendMan().GetFriendCount().ToString();
			LFRN = UEGlobal.GetFriendMan().GetThirdPartyFriendCount().ToString();
		}
	}

	public string GetProf(int prof)
	{
		GROWTHY_USERCHAR_PROFESSION gROWTHY_USERCHAR_PROFESSION = GROWTHY_USERCHAR_PROFESSION.WARRIOR;
		if (UEGlobal.GetHostPlayer() != null)
		{
			switch (prof)
			{
			case 1:
				gROWTHY_USERCHAR_PROFESSION = GROWTHY_USERCHAR_PROFESSION.WARRIOR;
				break;
			case 2:
				gROWTHY_USERCHAR_PROFESSION = GROWTHY_USERCHAR_PROFESSION.ROGUE;
				break;
			case 3:
				gROWTHY_USERCHAR_PROFESSION = GROWTHY_USERCHAR_PROFESSION.WIZARD;
				break;
			case 4:
				gROWTHY_USERCHAR_PROFESSION = GROWTHY_USERCHAR_PROFESSION.DANCER;
				break;
			case 5:
				gROWTHY_USERCHAR_PROFESSION = GROWTHY_USERCHAR_PROFESSION.ARCHER;
				break;
			}
		}
		return gROWTHY_USERCHAR_PROFESSION.ToString();
	}

	public string GetCharacterString(GROWTHY_USERCHAR_STAT state)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostPlayer != null && hostUser != null)
		{
			stringBuilder.Append("{");
			stringBuilder.Append(GetQuotationMark("L_SVR") + ":" + GetQuotationMark(base.mServerID.ToString()) + ",");
			stringBuilder.Append(GetQuotationMark("L_CDT") + ":" + GetQuotationMark(GetLocalTimeStr()) + ",");
			stringBuilder.Append(GetQuotationMark("L_MID") + ":" + GetQuotationMark(base.ProviderKey.ToString()) + ",");
			stringBuilder.Append(GetQuotationMark("L_CUID") + ":" + GetQuotationMark(string.Empty) + ",");
			stringBuilder.Append(GetQuotationMark("L_CID") + ":" + GetQuotationMark(hostPlayer.CID.ToString()) + ",");
			stringBuilder.Append(GetQuotationMark("L_LEV") + ":" + hostPlayer.Level + ",");
			stringBuilder.Append(GetQuotationMark("L_HP") + ":" + hostPlayer.CurHP + ",");
			stringBuilder.Append(GetQuotationMark("L_OFP") + ":" + hostPlayer.ExtProp.dmgLow + ",");
			stringBuilder.Append(GetQuotationMark("L_DFP") + ":" + hostPlayer.ExtProp.def + ",");
			stringBuilder.Append(GetQuotationMark("L_NUM1") + ":" + hostPlayer.FightPower + ",");
			stringBuilder.Append(GetQuotationMark("L_STR1") + ":" + GetQuotationMark("Y") + ",");
			if (hostPlayer.GetLeagueID() != 0)
			{
				stringBuilder.Append(GetQuotationMark("L_STR2") + ":" + GetQuotationMark("Y") + ",");
			}
			else
			{
				stringBuilder.Append(GetQuotationMark("L_STR2") + ":" + GetQuotationMark("N") + ",");
			}
			stringBuilder.Append(GetQuotationMark("L_CAT") + ":" + GetQuotationMark(GetProf(hostPlayer.Profession)) + ",");
			stringBuilder.Append(GetQuotationMark("L_STAT") + ":" + GetQuotationMark(state.ToString()));
			stringBuilder.Append("}");
		}
		stringBuilder.Append("]");
		UELogMan.LogError("UserCharInfo----------" + stringBuilder.ToString());
		return stringBuilder.ToString();
	}

	public string GetItemString(GROWTHY_USERITEM_CLASS itemClass, GROWTHY_USERITEM_STATETYPE itemState, string itemID, string itemLevel)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[{");
		stringBuilder.Append(GetQuotationMark("L_SVR") + ":" + GetQuotationMark(base.mServerID.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_MID") + ":" + GetQuotationMark(base.ProviderKey.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_CDT") + ":" + GetQuotationMark(GetLocalTimeStr()) + ",");
		stringBuilder.Append(GetQuotationMark("L_IUID") + ":" + GetQuotationMark(string.Empty) + ",");
		stringBuilder.Append(GetQuotationMark("L_IID") + ":" + GetQuotationMark(itemID.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_LEV") + ":" + GetQuotationMark(itemLevel.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_CAT") + ":" + GetQuotationMark(itemClass.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_STAT") + ":" + GetQuotationMark(itemState.ToString()) + ",");
		if (itemState == GROWTHY_USERITEM_STATETYPE.EQUIP)
		{
			stringBuilder.Append(GetQuotationMark("L_CID") + ":" + GetQuotationMark(UEGlobal.GetHostPlayerID().ToString()) + ",");
		}
		else
		{
			stringBuilder.Append(GetQuotationMark("L_CID") + ":" + GetQuotationMark(string.Empty) + ",");
		}
		stringBuilder.Append(GetQuotationMark("L_CNT") + ":" + 1);
		stringBuilder.Append("}]");
		UELogMan.LogError("UserCharItemInfo----------" + stringBuilder.ToString());
		return stringBuilder.ToString();
	}

	public string GetGrowthyUserInfoStr()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append(GetQuotationMark("L_SVR") + ":" + GetQuotationMark(base.mServerID.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_CDT") + ":" + GetQuotationMark(GetLocalTimeStr()) + ",");
		stringBuilder.Append(GetQuotationMark("L_NUM1") + ":" + base.mAccountVipLevel + ",");
		stringBuilder.Append(GetQuotationMark("L_MID") + ":" + GetQuotationMark(base.ProviderKey.ToString()) + ",");
		stringBuilder.Append(GetQuotationMark("L_ULV") + ":" + GetQuotationMark(string.Empty) + ",");
		stringBuilder.Append(GetQuotationMark("L_PCASH") + ":" + PCash + ",");
		stringBuilder.Append(GetQuotationMark("L_FCASH") + ":" + FCash + ",");
		stringBuilder.Append(GetQuotationMark("L_FRN") + ":" + FRN + ",");
		stringBuilder.Append(GetQuotationMark("L_LFRN") + ":" + LFRN);
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	public string GetGrowthyItemStr(GROWTHY_USERITEM_CLASS itemClass, GROWTHY_USERITEM_STATETYPE itemState, string itemID, string itemLevel)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append(GetQuotationMark("L_ITEM") + ":" + GetItemString(itemClass, itemState, itemID, itemLevel));
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	public string GetGrowthyCharStr(GROWTHY_USERCHAR_STAT state)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append(GetQuotationMark("L_CHAR") + ":" + GetCharacterString(state));
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
