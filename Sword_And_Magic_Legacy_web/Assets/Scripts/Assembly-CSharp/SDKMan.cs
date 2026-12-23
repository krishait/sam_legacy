using System;
using System.Collections.Generic;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class SDKMan : MonoBehaviour
{
	protected string channelId;

	protected string gameId;

	public bool DeviceOrientationLandscapeLeft = true;

	private static SDKMan mInstance;

	private AndroidJavaObject mJavaObject;

	private bool mTouch3DStartCheck;

	private float mTouch3DStartTime;

	private float mTouch3DActiveInterval = 1.5f;

	public string ScreenShotUrl;

	public bool isShowNoticePage;

	public string sdkGameID = string.Empty;

	public bool isNeedToReportDownLoadConfirm;

	public bool isNeedToReportDownLoadFinish;

	public JAPAN_LOGIN_TYPE JPLoginType;

	public bool IsFBBind;

	public bool IsGCBind;

	public bool IsGPBind;

	public string TimeStamp = string.Empty;

	public int NorthAmericaPlatform;

	public string uid { get; protected set; }

	public string token { get; protected set; }

	public string username { get; protected set; }

	public bool isSDKInitOver { get; protected set; }

	public bool isLoginSuccess { get; protected set; }

	public bool isShareSDKInit { get; protected set; }

	public bool isRightPermit { get; protected set; }

	public bool isLineFirstLogin { get; protected set; }

	public Action<List<AccountFriendInfo>> KaKaoFriendLst { get; protected set; }

	public List<PageNoticeInfo> NoticePage { get; protected set; }

	public virtual void InitSuccessCallBack(string msg)
	{
	}

	public virtual void InitFailCallBack(string msg)
	{
	}

	public virtual void ShareInitSuccessCallBack(string msg)
	{
	}

	public virtual void ShareInitFailCallBack(string msg)
	{
	}

	public virtual void LoginSuccessCallBack(string msg)
	{
	}

	public virtual void LoginFailCallBack(string msg)
	{
	}

	public virtual void PaySuccessCallBack(string msg)
	{
	}

	public virtual void PayFailCallBack(string msg)
	{
	}

	public virtual void BillingFinishPurchaseSuccessCallBack(string msg)
	{
	}

	public virtual void BillingFinishPurchaseFailCallBack(string msg)
	{
	}

	public virtual void LogoutSuccessCallBack(string msg)
	{
	}

	public virtual void LogoutFailCallBack(string msg)
	{
	}

	public virtual void ExitGameSuccessCallBack(string msg)
	{
	}

	public virtual void ExitGameFailCallBack(string msg)
	{
	}

	public virtual void ShareSuccessCallBack(string msg)
	{
	}

	public virtual void ShareFailCallBack(string msg)
	{
	}

	public virtual void ShareCancelCallBack(string msg)
	{
	}

	public virtual void VideoFinishCallBack()
	{
	}

	public virtual void KaKaoKeepDeleteAccountCallBack(string msg)
	{
	}

	public virtual void KaKaoCancelSuccessCallBack(string msg)
	{
	}

	public virtual void KaKaoCancelFailCallBack(string msg)
	{
	}

	public virtual void KaKaoGetFriendsSuccessCallBack(string msg)
	{
	}

	public virtual void KaKaoGetFriendsFailCallBack(string msg)
	{
	}

	public virtual void KaKaoGetRightFriendsSuccessCallBack(string msg)
	{
	}

	public virtual void KaKaoGetRightFriendsFailCallBack(string msg)
	{
	}

	public virtual void KaKaoGetInviteFriendsSuccessCallBack(string msg)
	{
	}

	public virtual void KaKaoGetInviteFriendsFailCallBack(string msg)
	{
	}

	public virtual void KaKaoSendMessageSuccessCallBack(string msg)
	{
	}

	public virtual void KaKaoSendMessageFailCallBack(string msg)
	{
	}

	public virtual void KaKaoEventSuccessCallBack(string msg)
	{
	}

	public virtual void KaKaoEventFailCallBack(string msg)
	{
	}

	public virtual void BillingInitSuccessCallBack(string msg)
	{
	}

	public virtual void BillingInitFailCallBack(string msg)
	{
	}

	public virtual void BillingGetProductSuccessCallBack(string msg)
	{
	}

	public virtual void BillingGetProductFailCallBack(string msg)
	{
	}

	public virtual void LineMaintenanceCallBack(string msg)
	{
	}

	public virtual void SwitchAccountSuccessCallBack(string msg)
	{
	}

	public virtual void SwitchAccountFailCallBack(string msg)
	{
	}

	public virtual void BindSuccessCallBack(string msg)
	{
	}

	public virtual void BindFailCallBack(string msg)
	{
	}

	public virtual void DeleteAccountSuccessCallBack(string msg)
	{
	}

	public virtual void DeleteAccountFailCallBack(string msg)
	{
	}

	public virtual void BatterCallBack(string msg)
	{
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
			game.LocalInfo.SetPower(msg);
		}
	}

	public virtual void Touch3DCallBack(string msg)
	{
		if (UEGlobal.GetConfig() != null && !UEGlobal.GetConfig().SysSet.Set3DTouch)
		{
			return;
		}
		DlgMainSendVoice dialog = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
		if (!(dialog != null))
		{
			return;
		}
		float result = 0f;
		float.TryParse(msg, out result);
		if (dialog.IsRecording())
		{
			return;
		}
		DlgLoading dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
		if (dialog2 != null)
		{
			mTouch3DStartCheck = false;
			dialog.PressUpCallBack(false);
			return;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null || !curWorld.WorldLoaded)
		{
			mTouch3DStartCheck = false;
			dialog.PressUpCallBack(false);
		}
		else if (result < 0.1f)
		{
			mTouch3DStartCheck = false;
			dialog.PressUpCallBack(false);
		}
		else if (!mTouch3DStartCheck)
		{
			mTouch3DStartCheck = true;
			mTouch3DStartTime = Time.realtimeSinceStartup;
		}
	}

	public virtual void Touch3DCancelCallBack(string msg)
	{
		if (UEGlobal.GetConfig() == null || UEGlobal.GetConfig().SysSet.Set3DTouch)
		{
			mTouch3DStartCheck = false;
			DlgMainSendVoice dialog = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
			if (dialog != null && dialog.IsRecording())
			{
				dialog.PressUpCallBack(true);
			}
		}
	}

	public virtual string GetGameID()
	{
		return string.Empty;
	}

	public virtual string GetChannelID()
	{
		return string.Empty;
	}

	public virtual bool InitSDK()
	{
		return false;
	}

	public virtual bool IsInitSucced()
	{
		return false;
	}

	public virtual bool IsLoginSucced()
	{
		return false;
	}

	public virtual void Login()
	{
	}

	public virtual void DataBreakPoint(string type, string extension)
	{
	}

	public virtual void GetKaKaoFriends(Action<List<AccountFriendInfo>> callback = null)
	{
	}

	public virtual void SDKGetLineFriends()
	{
	}

	public virtual void GetKaKaoRightFriends(List<string> lst, Action<List<string>> callback = null)
	{
	}

	public virtual void GetKaKaoInviteFriends(Action<List<AccountFriendInfo>> callback = null)
	{
	}

	public virtual void KaKaoFriendSendInviteMessage(string id, Action<string> succedcallback, Action<string, int, string> failcallback)
	{
	}

	public virtual void KakaoShowMsgSetting()
	{
	}

	public virtual bool HasSDKExit()
	{
		return false;
	}

	public virtual void ExitGame()
	{
	}

	public virtual void SDKPlayVideo()
	{
	}

	public virtual void LoginRoleInfo(RoleInfoSendType sendType, long roleid, string rolename, byte rolelevel, long roleleagueid, string rolecreatetime = "", string roleleveltime = "")
	{
	}

	public virtual void Purchase(string roleID, string zoneID, string itemID, string itemTitle, string itemDes, string price, string buyNum, string currency, string rate, string curCash, int itemType)
	{
	}

	public virtual void Logout()
	{
	}

	public virtual void KaKaoCancel()
	{
	}

	public virtual void SDKKaKaoEvent()
	{
	}

	public virtual bool IsSDKSupportShare()
	{
		return false;
	}

	public virtual bool CanShare()
	{
		return false;
	}

	public virtual string GetLoginDeviceToken()
	{
		return string.Empty;
	}

	public virtual void Share(string title, string summary, string imageurl)
	{
	}

	public virtual void DoPurchase(string itemid, string shopid)
	{
	}

	public virtual string GetLineProviderType()
	{
		return string.Empty;
	}

	public virtual bool IsGuestAccountLogin()
	{
		return false;
	}

	public virtual string GetLineProviderKey()
	{
		return string.Empty;
	}

	public virtual void LineSequentialEvent(string val, string key)
	{
	}

	public virtual void StopGrowthy()
	{
	}

	public virtual void SendTuneSDKEvent(string eventname)
	{
	}

	public virtual void BindLineAccount()
	{
	}

	public virtual void SouthEastLogin(SOUTHEAST_LOGIN_TYPE loginType)
	{
	}

	public virtual void SouthEastContactUs()
	{
	}

	public virtual void SetTridentUILanguage()
	{
	}

	public virtual void AnalyticsTask(string eventkey, Dictionary<string, string> dic)
	{
	}

	public virtual void ManagedAuthorize()
	{
	}

	public virtual void DiaLogComment()
	{
	}

	public virtual void SelectRoleAnalyticsTask()
	{
	}

	public virtual bool IsGuestLogin()
	{
		return false;
	}

	public virtual void BindAccount()
	{
	}

	public virtual void UpdateRoleLevelInfo(string zoneId, long roleId, int roleLevel)
	{
	}

	public virtual void NorthAmeriacOperation(int platform, int operation)
	{
	}

	public virtual void ReportServerID(int serverid, long roleId, string roleName)
	{
	}

	public virtual void BindCallBack(string msg)
	{
	}

	public virtual void UnBindCallBack(string msg)
	{
	}

	public virtual void FAQView()
	{
	}

	public virtual void NorthAmericanPersonCenter()
	{
	}

	public virtual void ReportEvent(int lv)
	{
	}

	public virtual void SDKOpenWebBrowser(string url)
	{
	}

	public virtual void ShowPersonCenter()
	{
	}

	public virtual void ShowCafeCenter()
	{
	}

	public virtual void ReportClientEvent(string eventName, params string[] eventParams)
	{
	}

	public virtual void SDKPayAgeLimit()
	{
	}

	public virtual void BindJapanAccount()
	{
	}

	public virtual void DeleteJapanAccount()
	{
	}

	protected void SetReceiverName(string name)
	{
		if (GetJavaObject() == null)
		{
			return; // Claude: no Android activity (Editor / desktop)
		}
		try
		{
			GetInstance().GetJavaObject().CallStatic("SDKSetReceiverName", name);
		}
		catch (Exception ex)
		{
			UELogMan.LogError("SetReceiverName, e = " + ex.ToString());
		}
	}

	public static SDKMan GetInstance()
	{
		return mInstance;
	}

	public static void CreateInstance()
	{
		if (mInstance == null)
		{
			GameObject gameObject = UEMonoTools.NewGameObject("SDKMan");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			mInstance = gameObject.AddComponent<SDKSouthEast>();
			mInstance.isSDKInitOver = false;
			mInstance.Reset();
		}
		mInstance.SetReceiverName(mInstance.transform.name);
	}

	public AndroidJavaObject GetJavaObject()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		if (mJavaObject == null)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			mJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		}
#endif
		return mJavaObject;
	}

	protected void ReturnBackToLogin()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.Close();
		}
		UEMainFrame.Get().LogoutGame(UEMainFrame.LOGOUT_TYPE.BACKLOGIN);
		UEGlobal.GetServerListMan().ResetChangeLineInfo();
	}

	public virtual void CheckIfShowToolBar()
	{
	}

	public virtual void Awake()
	{
	}

	public virtual void OnApplicationPause(bool pause)
	{
	}

	public virtual void Reset()
	{
	}

	public virtual void Update()
	{
		if (!mTouch3DStartCheck || !(Time.realtimeSinceStartup - mTouch3DStartTime > mTouch3DActiveInterval))
		{
			return;
		}
		DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
		if (dialog != null)
		{
			return;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null && curWorld.WorldLoaded)
		{
			DlgMainSendVoice dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
			if (dialog2 != null)
			{
				dialog2.LongPressCallBack();
			}
		}
		mTouch3DStartCheck = false;
	}

	public void ScreenShot(string url)
	{
		ScreenShotUrl = url;
		UELogMan.LogError("ScreenShot url=" + url);
	}

	public bool IsFullScreenCutout()
	{
		try
		{
			if (GetInstance().GetJavaObject() != null)
			{
				return GetInstance().GetJavaObject().CallStatic<bool>("IsFullScreenCutout", new object[0]);
			}
		}
		catch {}
		return false;
	}

	public bool GetDeviceOrientationLandscapeLeft()
	{
		try
		{
			if (GetInstance().GetJavaObject() != null)
			{
				return GetInstance().GetJavaObject().CallStatic<bool>("IsOrientationLeft", new object[0]);
			}
		}
		catch {}
		return true;
	}

	public bool IsDeviceOrientationLandscapeLeft()
	{
		return DeviceOrientationLandscapeLeft;
	}

	public void SDKOrientationChange(string sdkOrientation)
	{
		UELogMan.LogError("SDKOrientationChange::  " + sdkOrientation);
		bool flag = sdkOrientation.Equals("0");
		if (DeviceOrientationLandscapeLeft != flag)
		{
			DeviceOrientationLandscapeLeft = flag;
			UEPlatformUtil.OnDeviceOrientationChanged(DeviceOrientationLandscapeLeft);
		}
	}
}
