using UEEngine;
using UnityEngine;

public class DlgChatKakaoFriendInviteCell : DlgChatRoleCellBase
{
	public DlgButton InviteBtn;

	public GameObject InvitedMarkObj;

	public GameObject KaokaoObj;

	public UITexture KakaoIcon;

	public UILabel KakaoName;

	public GameObject KakaoPrizeObj;

	public GameObject LinePrizeObj;

	private UEFriendMan.FRIEND mFriend;

	public override void OnInit()
	{
		base.OnInit();
		if (InviteBtn != null)
		{
			InviteBtn.SetOnClickCallback(InviteBtnOnClick);
		}
		ShowKakaoPrize(false);
	}

	private void ShowKakaoPrize(bool isShow)
	{
		if (KakaoPrizeObj != null)
		{
			KakaoPrizeObj.SetActive(isShow);
		}
		if (LinePrizeObj != null)
		{
			LinePrizeObj.SetActive(!isShow);
		}
	}

	public override void Init(UEFriendMan.ROLE_BASE roleBase)
	{
		base.Init(roleBase);
		mFriend = roleBase as UEFriendMan.FRIEND;
		if (mFriend.IsKakaoFriend())
		{
			ShowKakaoInfo(true);
			SetKakaoInfo(mFriend.GetKakaoIconURL(), mFriend.GetKakaoName());
		}
		else
		{
			ShowKakaoInfo(false);
		}
		ShowInvitedState(mFriend.IsInvitedKakaoFriend());
	}

	public void SetKakaoInfo(string iconUrl, string kakaoName)
	{
		if (KakaoName != null)
		{
			KakaoName.text = kakaoName;
		}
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

	public void ShowInvitedState(bool isInvited)
	{
		if (InviteBtn != null)
		{
			InviteBtn.Show(!isInvited);
		}
		if (InvitedMarkObj != null)
		{
			InvitedMarkObj.SetActive(isInvited);
		}
	}

	private void InviteBtnOnClick()
	{
		if (UEGlobal.GetFriendMan() == null)
		{
			return;
		}
		if (UEGlobal.GetFriendMan().GetThirdPartyFriendTodayInvitedCount() >= UEGlobal.GetFriendMan().GetThirdPartyFriendInvitePerDayLimitNum())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("FIREND_THIRD_PARTY_INVITE_MAX_NUM"));
		}
		else
		{
			if (mFriend == null)
			{
				return;
			}
			string thirdPartyTextKey = UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_FRIEND_SEND_INVITE_MSG);
			string text = string.Format(UEGlobal.GetString(thirdPartyTextKey), mFriend.GetKakaoName());
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
			{
				if (witchbth == DlgMsgBox.MB_BUTTON.OK)
				{
					SDKMan.GetInstance().KaKaoFriendSendInviteMessage(mFriend.GetAccountID(), SuccessCallback, FailCallback);
				}
			});
		}
	}

	private void SuccessCallback(string kakaoID)
	{
		UEGlobal.ShowNotify(UEGlobal.GetString(UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_FRIEND_SEND_INVITE_MSG_SUCCESS)));
		UELogMan.LogError("SuccessCallback.......kakaoID == " + kakaoID);
		if (mFriend != null && UEGlobal.GetFriendMan() != null)
		{
			UEGlobal.GetFriendMan().SendInviteKakaoFriend(mFriend.GetAccountID());
		}
	}

	private void FailCallback(string kakaoID, int code, string msg)
	{
		UEGlobal.ShowNotify(UEGlobal.GetString(UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_FRIEND_SEND_INVITE_MSG_FAIL) + code));
		UELogMan.LogError("FailCallback.......kakaoID == " + kakaoID + ", code == " + code + ", msg == " + msg);
	}
}
