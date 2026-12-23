using UEEngine;
using UEPlatform;
using UnityEngine;

public class DlgPushSetting : DlgPanel
{
	public GameObject hideKoreaParent;

	public GameObject hideClientServiceParent;

	public DlgButton BtnJoyStickFollow;

	public DlgButton Btn3DView;

	public DlgButton BtnPush;

	public UILabel account;

	public DlgButton BtnCopyBtn;

	public DlgButton BtnLogout;

	public DlgButton BtnDeleteAccount;

	public DlgButton BtnBindKakao;

	public DlgButton BtnForum;

	public DlgButton BtnGm;

	public DlgButton BtnTOU;

	public DlgButton BtnTOP;

	public UITexture logoutTex;

	public UITexture bindKakaoTex;

	public string ForumUrl;

	public string GMUrl;

	public string TOUUrl;

	public string TOPUrl;

	public GameObject LeshiObj;

	public GameObject PushSettingObj;

	public GameObject SoutheastObj;

	public DlgButton BtnLeshi;

	public DlgButton BtnContactUs;

	public GameObject NorthAmericanObj;

	public GameObject GoogPlayObj;

	public DlgButton GPBindBtn;

	public DlgButton GPUnbindBtn;

	public GameObject FaceBookObj;

	public DlgButton FBBindBtn;

	public DlgButton FBUnbindBtn;

	public GameObject GameCenterObj;

	public DlgButton GCBindBtn;

	public DlgButton GCUnbindBtn;

	public DlgButton ChangeAccountBtn;

	public DlgButton PrivacyBtn;

	public DlgButton UserBtn;

	public int animGroup = 4;

	public string PrivacyUrl = "https://support.37.com/about/privacypolicy";

	public string UserUrl = "https://support.37.com/about/termsofuse";

	public GameObject JapanObj;

	public DlgButton JP_Announcement_Btn;

	public DlgButton JP_UseTerms_Btn;

	public DlgButton JP_PrivacyTerms_Btn;

	public DlgButton JP_ChargeTerms_Btn;

	public DlgButton JP_OfficalForum_Btn;

	public DlgButton JP_CustomerCenter_Btn;

	public DlgButton JP_Help_Btn;

	public DlgButton JP_FAQ_Btn;

	public GameObject JapanSdkObj;

	public UILabel JP_UID_Label;

	public UILabel JP_UserName_Label;

	public UILabel JP_GameVer_Label;

	public UISprite JP_Platform_Icon;

	public DlgButton JP_LogOut;

	public DlgButton JP_DeleteAccount;

	public DlgButton JP_BindAccount;

	private string logoutTexPath = "Interface&Atlas&Textures&Texture_Korea&login_button_big_logout";

	private string bindKakaoTexPath = "Interface&Atlas&Textures&Texture_Korea&login_button_big_Bind";

	private bool mChangeGameSetting;

	public override void OnInit()
	{
		if (hideKoreaParent != null)
		{
			hideKoreaParent.SetActive(false);
		}
		if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CLIENT_SERVICE))
		{
			hideClientServiceParent.SetActive(false);
		}
		if (account != null)
		{
			if (UEGlobal.IsUseChannelSDK())
			{
				account.text = SDKMan.GetInstance().uid;
			}
			else
			{
				account.text = string.Empty;
			}
		}
		if (BtnPush != null)
		{
			BtnPush.SetOnClickCallback(OnClickSetPush);
			UEUITools.ResetTween(BtnPush.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.isReceivePush);
		}
		if (BtnCopyBtn != null)
		{
			BtnCopyBtn.SetOnClickCallback(OnClickCopyBtn);
		}
		if (BtnLogout != null)
		{
			BtnLogout.SetOnClickCallback(OnClickLogout);
		}
		if (BtnDeleteAccount != null)
		{
			BtnDeleteAccount.SetOnClickCallback(OnClickDeleteAccount);
		}
		if (BtnBindKakao != null)
		{
			BtnBindKakao.SetOnClickCallback(OnClickBindKakao);
		}
		if (BtnForum != null)
		{
			BtnForum.SetOnClickCallback(OnClickForum);
		}
		if (BtnGm != null)
		{
			BtnGm.SetOnClickCallback(OnClickGM);
		}
		if (BtnTOU != null)
		{
			BtnTOU.SetOnClickCallback(OnClickTOU);
		}
		if (BtnTOP != null)
		{
			BtnTOP.SetOnClickCallback(OnClickTOP);
		}
		if (BtnLeshi != null)
		{
			BtnLeshi.SetOnClickCallback(OnClickLeshiLogout);
		}
		if (LeshiObj != null)
		{
			if (string.Equals(SDKMan.GetInstance().GetChannelID(), 2094.ToString()))
			{
				LeshiObj.SetActive(true);
			}
			else
			{
				LeshiObj.SetActive(false);
			}
		}
		if (BtnJoyStickFollow != null)
		{
			BtnJoyStickFollow.SetOnPressUpCallback(OnClickJoyStickFollow);
		}
		if (Btn3DView != null)
		{
			Btn3DView.SetOnPressUpCallback(OnClick3DView);
		}
		if (BtnContactUs != null)
		{
			BtnContactUs.SetOnClickCallback(OnClickContactUs);
		}
		if (PushSettingObj != null && UEDistrictConf.IsDisablePushSetting())
		{
			PushSettingObj.SetActive(false);
		}
		if (SoutheastObj != null)
		{
			SoutheastObj.SetActive(UEDistrictConf.ShowSoutheastSetting());
		}
		if (NorthAmericanObj != null)
		{
			NorthAmericanObj.SetActive(false);
		}
		if (JapanObj != null)
		{
			JapanObj.SetActive(false);
		}
		if (JapanSdkObj != null)
		{
			JapanSdkObj.SetActive(false);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (Btn3DView != null)
		{
			UEUITools.ResetTween(Btn3DView.gameObject, animGroup, UEGlobal.GetConfig().GameSet.isGameCam2DMode);
		}
		if (BtnJoyStickFollow != null)
		{
			UEUITools.ResetTween(BtnJoyStickFollow.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.joyStickFollow);
		}
		RefreshNorthAmericaBind();
		RefreshJapanAccountInfo();
	}

	public void RefreshNorthAmericaBind()
	{
	}

	private void OnClickPrivacy()
	{
		Application.OpenURL(PrivacyUrl);
	}

	private void OnClickUser()
	{
		Application.OpenURL(UserUrl);
	}

	private void OnClickJoyStickFollow()
	{
		if (UEGlobal.GetConfig().GameSet.joyStickFollow)
		{
			UEUITools.ResetTween(BtnJoyStickFollow.gameObject, animGroup, true);
			UEUITools.PlayTween(BtnJoyStickFollow.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.joyStickFollow = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(BtnJoyStickFollow.gameObject, animGroup, false);
			UEUITools.PlayTween(BtnJoyStickFollow.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.joyStickFollow = true;
			mChangeGameSetting = true;
		}
		DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
		if (dialog != null)
		{
			dialog.SetDynamicJoystic(UEGlobal.GetConfig().GameSet.joyStickFollow);
		}
	}

	private void OnClick3DView()
	{
		bool is2dcam = !UEGlobal.GetConfig().GameSet.isGameCam2DMode;
		UEGlobal.GetConfig().Set2DCamera(is2dcam);
	}

	public void TweenOn3DViewChange(bool is2dmode)
	{
		if (is2dmode)
		{
			UEUITools.ResetTween(Btn3DView.gameObject, animGroup, false);
			UEUITools.PlayTween(Btn3DView.gameObject, animGroup, false);
		}
		else
		{
			UEUITools.ResetTween(Btn3DView.gameObject, animGroup, true);
			UEUITools.PlayTween(Btn3DView.gameObject, animGroup);
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && null != logoutTex)
		{
			logoutTex.mainTexture = obj as Texture;
		}
	}

	private void OnBindTextureLoaded(string str, object obj)
	{
		if (obj != null && null != bindKakaoTex)
		{
			bindKakaoTex.mainTexture = obj as Texture;
		}
	}

	public void OnClickSetPush()
	{
		if (UEGlobal.GetConfig().GameSet.isReceivePush)
		{
			UEUITools.ResetTween(BtnPush.gameObject, animGroup, true);
			UEUITools.PlayTween(BtnPush.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.isReceivePush = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(BtnPush.gameObject, animGroup, false);
			UEUITools.PlayTween(BtnPush.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.isReceivePush = true;
			mChangeGameSetting = true;
		}
		UEGlobal.GetConfig().ApplyPushSetting(UEGlobal.GetConfig().GameSet.isReceivePush);
	}

	public void OnClickCopyBtn()
	{
		if (!(account == null))
		{
			string text = account.text;
			if (!string.IsNullOrEmpty(text))
			{
				UEPlatformUtil.Get().CopyTextToSystemClipboard(text);
			}
		}
	}

	public void OnClickLeshiLogout()
	{
		if (UEGlobal.IsUseChannelSDK() && string.Equals(SDKMan.GetInstance().GetChannelID(), 2094.ToString()))
		{
			SDKMan.GetInstance().Logout();
		}
	}

	public void OnClickLogout()
	{
		if (UEGlobal.IsUseChannelSDK())
		{
			SDKMan.GetInstance().Logout();
		}
	}

	public void OnClickDeleteAccount()
	{
		if (UEGlobal.IsUseChannelSDK())
		{
			SDKMan.GetInstance().KaKaoCancel();
		}
	}

	public void OnClickBindKakao()
	{
		if (UEGlobal.IsUseChannelSDK())
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("KAKAO_BIND_TEXT"), UEGlobal.GetString("KAKAO_BIND_TITLE"), BindBtnCallBack);
		}
	}

	private void BindBtnCallBack(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK && UEGlobal.IsUseChannelSDK())
		{
			SDKMan.GetInstance().BindAccount();
		}
	}

	public void OnClickForum()
	{
		if (!string.IsNullOrEmpty(ForumUrl))
		{
			Application.OpenURL(ForumUrl);
		}
	}

	public void OnClickGM()
	{
		if (!string.IsNullOrEmpty(GMUrl))
		{
			Application.OpenURL(GMUrl);
		}
	}

	public void OnClickTOU()
	{
		if (!string.IsNullOrEmpty(TOUUrl))
		{
			Application.OpenURL(TOUUrl);
		}
	}

	public void OnClickTOP()
	{
		if (!string.IsNullOrEmpty(TOPUrl))
		{
			Application.OpenURL(TOPUrl);
		}
	}

	private void OnClickGPBind()
	{
		UELogMan.LogWarning("OnClickGPBind");
	}

	private void OnClickGPUnBind()
	{
		UELogMan.LogWarning("OnClickGPUnBind");
	}

	private void OnClickFBBind()
	{
		UELogMan.LogWarning("OnClickFBBind");
	}

	private void OnClickFBUnBind()
	{
		UELogMan.LogWarning("OnClickFBUnBind");
	}

	private void OnClickGCBind()
	{
		UELogMan.LogWarning("OnClickGCBind");
	}

	private void OnClickGCUnBind()
	{
		UELogMan.LogWarning("OnClickGCUnBind");
	}

	private void OnClickChangeAccount()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mChangeGameSetting && UEGlobal.GetConfig() != null)
		{
			mChangeGameSetting = false;
			UEGlobal.GetConfig().SaveGameConfigs(true);
		}
	}

	private void OnClickContactUs()
	{
		if (UEGlobal.IsUseChannelSDK())
		{
			SDKMan.GetInstance().SouthEastContactUs();
		}
	}

	private void OnClickJPAnnoucement()
	{
	}

	private void OnClickJPUseTerms()
	{
	}

	private void OnClickJPPrivacyTerms()
	{
	}

	private void OnClickJPChargeTerms()
	{
	}

	private void OnClickJPOfficalForum()
	{
	}

	private void OnClickJPCustomerCenter()
	{
	}

	private void OnClickJPHelp()
	{
	}

	private void OnClickJPFAQ()
	{
	}

	public void RefreshJapanAccountInfo()
	{
		if (JP_UID_Label != null)
		{
			if (SDKMan.GetInstance().uid != null)
			{
				JP_UID_Label.text = SDKMan.GetInstance().uid;
			}
			else
			{
				JP_UID_Label.text = string.Empty;
			}
		}
		if (JP_UserName_Label != null)
		{
			if (SDKMan.GetInstance().username != null)
			{
				JP_UserName_Label.text = SDKMan.GetInstance().username;
			}
			else
			{
				JP_UserName_Label.text = string.Empty;
			}
		}
		if (JP_GameVer_Label != null)
		{
			UELoginNoticeMan loginNoticeMan = UELogin.Get().LoginNoticeMan;
			if (loginNoticeMan != null)
			{
				JP_GameVer_Label.text = loginNoticeMan.GetVersionFromLocal(true);
			}
			else
			{
				JP_GameVer_Label.text = string.Empty;
			}
		}
		JAPAN_LOGIN_TYPE jPLoginType = SDKMan.GetInstance().JPLoginType;
		if (JP_Platform_Icon != null)
		{
			JP_Platform_Icon.spriteName = GetIconNameByPlatformType(jPLoginType);
		}
		if (JP_BindAccount != null)
		{
			if (jPLoginType != JAPAN_LOGIN_TYPE.GUEST)
			{
				JP_BindAccount.Show(false);
			}
			else
			{
				JP_BindAccount.Show(true);
			}
		}
	}

	private string GetIconNameByPlatformType(JAPAN_LOGIN_TYPE type)
	{
		return UEJapanUtil.GetIconNameByPlatformType(type);
	}

	private void OnClickJPLogOut()
	{
	}

	private void OnClickJPBindAccount()
	{
	}

	private void OnClickJPDeleteAccount()
	{
	}
}
