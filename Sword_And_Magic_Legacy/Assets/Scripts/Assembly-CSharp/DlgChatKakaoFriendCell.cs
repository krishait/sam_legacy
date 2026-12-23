using UnityEngine;

public class DlgChatKakaoFriendCell : DlgChatRoleCellBase
{
	public GameObject KaokaoObj;

	public UITexture KakaoIcon;

	public UILabel KakaoName;

	public UILabel InSameServer;

	public void SetKakaoInfo(string iconUrl, string kakaoName, bool hasRole = false)
	{
		if (KakaoName != null)
		{
			KakaoName.text = kakaoName;
		}
		IsKakaoFriendInSameServer(hasRole);
		if (KakaoIcon != null)
		{
			KakaoIcon.mainTexture = null;
			StartCoroutine(UEUITools.LoadTextureFromUrl(iconUrl, KakaoIcon));
		}
	}

	public void ShowKakaoInfo(bool isShow)
	{
		if (KaokaoObj != null)
		{
			KaokaoObj.SetActive(isShow);
		}
		if (ProfIcon != null)
		{
			ProfIcon.gameObject.SetActive(!isShow);
		}
	}

	public void IsKakaoFriendInSameServer(bool hasRole)
	{
		if (InSameServer != null)
		{
			InSameServer.text = UEGlobal.GetString((!hasRole) ? UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_NO_SAME_SERVER) : UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_IN_SAME_SERVER));
		}
	}
}
