using System.Collections.Generic;

public class UEDistrictConf
{
	public static bool IsAuctionGetBindCash()
	{
		return true;
	}

	public static bool IsEnableRadomName()
	{
		return true;
	}

	public static int GetMaxNameLen()
	{
		return 24;
	}

	public static bool IsEnableLocalNotify()
	{
		return true;
	}

	public static bool StopUpdateAudio()
	{
		return false;
	}

	public static bool IsSouthEastMobileControl()
	{
		return false;
	}

	public static bool IsMailSupportAddonAndMoney()
	{
		return true;
	}

	public static string GetLoginApplicationID()
	{
		return string.Empty;
	}

	public static string GetThirdPartyTextKey(ThirdPartyTextType textType)
	{
		string text = string.Empty;
		switch (textType)
		{
		case ThirdPartyTextType.THIRD_PARTY_FRIEND:
			text = "FIREND_KAKAO_FRIEND";
			break;
		case ThirdPartyTextType.THIRD_PARTY_FRIEND_INVITE:
			text = "FIREND_KAKAO_FRIEND_INVITE";
			break;
		case ThirdPartyTextType.THIRD_PARTY_FRIEND_IN_GAME:
			text = "FIREND_KAKAO_FRIEND_IN_GAME";
			break;
		case ThirdPartyTextType.THIRD_PARTY_IN_SAME_SERVER:
			text = "FRIEND_KAKAO_IN_SAME_SERVER";
			break;
		case ThirdPartyTextType.THIRD_PARTY_NO_SAME_SERVER:
			text = "FRIEND_KAKAO_NO_SAME_SERVER";
			break;
		case ThirdPartyTextType.THIRD_PARTY_FRIEND_SEND_INVITE_MSG:
			text = "FIREND_KAKAO_FRIEND_SEND_INVITE_MSG";
			break;
		case ThirdPartyTextType.THIRD_PARTY_FRIEND_SEND_INVITE_MSG_SUCCESS:
			text = "FIREND_KAKAO_FRIEND_SEND_INVITE_MSG_SUCCESS";
			break;
		case ThirdPartyTextType.THIRD_PARTY_FRIEND_SEND_INVITE_MSG_FAIL:
			text = "FIREND_KAKAO_FRIEND_SEND_INVITE_MSG_FAIL";
			break;
		case ThirdPartyTextType.THIRD_PARTY_BIND_GUEST:
			text = "FIREND_KAKAO_FRIEND_BIND_GUEST";
			break;
		}
		return text.Replace("KAKAO", "LINE");
	}

	public static bool CanBindThirdPartyAccount()
	{
		return SDKMan.GetInstance().IsGuestAccountLogin();
	}

	public static bool IsDisableGiftCard()
	{
		return false;
	}

	public static bool IsDisablePushSetting()
	{
		return false;
	}

	public static bool IsMultiLanguage()
	{
		return true;
	}

	public static bool IsSouthEastLotteryHelp()
	{
		return true;
	}

	public static List<LANGUAGE> GetSupportLanguageList()
	{
		return new List<LANGUAGE>
		{
			LANGUAGE.en,
			LANGUAGE.ru,
			LANGUAGE.zhcn,
			LANGUAGE.zhtw,
			LANGUAGE.th,
			LANGUAGE.id
		};
	}

	public static bool Is3rdPartyWhatsNew()
	{
		return true;
	}

	public static bool IsAccountFriendFuncOpen()
	{
		if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_ACCOUNT_FRIEND))
		{
			return false;
		}
		return false;
	}

	public static bool CanShowLoginButton()
	{
		return true;
	}

	public static bool ShowSoutheastSetting()
	{
		return true;
	}

	public static bool IsIntegerGrade(int level)
	{
		return false;
	}

	public static bool IsQuickGoToUseCash()
	{
		return true;
	}

	public static bool IsOpenPreviewPush()
	{
		return true;
	}

	public static bool IsShowTimeZonesDiff()
	{
		return true;
	}

	public static bool IsShowClientSupportContent()
	{
		return true;
	}

	public static bool IsDiaLogComment()
	{
		return true;
	}

	public static bool IsShowChatTranslate()
	{
		return true;
	}

	public static bool IsRussiaSelectRole()
	{
		return false;
	}

	public static bool IsNeedToAskPermit()
	{
		return false;
	}

	public static bool IsJapanBreakPoint()
	{
		return false;
	}

	public static bool IsOpenYunvaVoice()
	{
		return true;
	}
}
