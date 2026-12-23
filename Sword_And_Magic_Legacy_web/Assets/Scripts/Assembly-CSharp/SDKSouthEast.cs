using System;
using System.Collections.Generic;
using Facebook.Unity;
using HttpProc;
using LitJson;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class SDKSouthEast : SDKMan
{
	public class AU_ERROR
	{
		public const uint AU_ERR_SUCCESS = 0u;

		public const uint AU_ERR_GLOBAL = 500u;

		public const uint AU_ERR_USERNAME_CONFILIT = 1041001u;

		public const uint AU_ERR_USERNAME_INVALID = 1041002u;

		public const uint AU_ERR_PASSWORD_INVALID = 1041003u;

		public const uint AU_ERR_PASSWORD_CONFIRM_INVALID = 1041004u;

		public const uint AU_ERR_EMAIL_INVALID = 1041005u;

		public const uint AU_ERR_USER_NOT_EXIST = 1041101u;

		public const uint AU_ERR_PASSWORD_WRONG = 1041102u;

		public const uint AU_ERR_ACCOUNT_STATE = 1041103u;

		public const uint AU_ERR_TOO_MUCH_TRY = 1041104u;
	}

	private bool mIsFacebookLogin;

	public DlgWebView WebView;

	public string apiurl = "";

	public bool IsSelfSDKLogin()
	{
		return !mIsFacebookLogin;
	}

	public override void Awake()
	{
		base.Awake();
	}

	public override void OnApplicationPause(bool pause)
	{
		base.OnApplicationPause(pause);
	}

	public override void Reset()
	{
		base.Reset();
		base.uid = string.Empty;
		base.token = string.Empty;
		base.isLoginSuccess = false;
		CheckIfShowToolBar();
	}

	public override bool InitSDK()
	{
		if (!UEGlobal.IsUseChannelSDK())
		{
			return false;
		}
		UELogMan.LogWarning("SDK INIT!");
		if (base.isSDKInitOver)
		{
			UELogMan.LogWarning("SDK already INIT!");
			return true;
		}
		try
		{
			if (mIsFacebookLogin)
			{
				if (!FB.IsInitialized)
				{
					UELogMan.LogMsg(" Initialize the Facebook SDK");
					FB.Init(() =>
					{
						if (FB.IsInitialized)
						{
							FB.ActivateApp();
							InitSuccessCallBack("Login ===========");
						}
						else
						{
							UELogMan.LogMsg("Failed to Initialize the Facebook SDK");
						}
					}, OnHideUnity);
				}
				else
				{
					FB.ActivateApp();
					Login();
				}
			}
			else
			{
				base.isSDKInitOver = true;
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Init, e = " + ex.ToString());
			return false;
		}
		return true;
	}

	private void OnHideUnity(bool isGameShown)
	{
		if (!isGameShown)
		{
			Time.timeScale = 0f;
		}
		else
		{
			Time.timeScale = 1f;
		}
	}

	public override void InitSuccessCallBack(string msg)
	{
		UELogMan.LogWarning("SDK INIT SUCCESS!");
		base.isSDKInitOver = true;
		CheckIfShowToolBar();
		if (UEGlobal.GetUIMan().GetDialog<DlgLogin>() != null)
		{
			Login();
		}
	}

	public override void LoginSuccessCallBack(string msg)
	{
		base.isLoginSuccess = true;
		CheckIfShowToolBar();
		if (base.isLoginSuccess)
		{
			ReturnBackToLogin();
		}
		else
		{
			base.isLoginSuccess = true;
			CheckIfShowToolBar();
		}
		DataBreakPoint("Game_SDK_Login_Success_Call", null);
		UELogMan.LogWarning("SDK LOGIN SUCCESS, MSG = " + msg);
		string[] array = msg.Split(',');
		if (array.Length < 4)
		{
			UELogMan.LogWarning("sdk login call back data error!");
			return;
		}
		base.uid = array[0];
		base.token = array[1];
		channelId = array[2];
		gameId = array[3];
	}

	public override void LoginFailCallBack(string msg)
	{
		UELogMan.LogWarning("SDK LOGIN FAILED, MSG = " + msg);
	}

	public override void LogoutSuccessCallBack(string msg)
	{
		UELogMan.LogWarning("LogoutSuccessCallBack----" + msg);
		if (base.isLoginSuccess)
		{
			Reset();
			ReturnBackToLogin();
		}
	}

	public override void LogoutFailCallBack(string msg)
	{
		UELogMan.LogWarning("LogoutFailCallBack----" + msg);
	}

	public override void ExitGameSuccessCallBack(string msg)
	{
		UELogMan.LogWarning("SDK EXIT GAME SUCCESS, MSG = " + msg);
		Reset();
		UEGlobal.ExitGame();
	}

	public override void ExitGameFailCallBack(string msg)
	{
		UELogMan.LogWarning("SDK EXIT GAME FAILED, MSG = " + msg);
	}

	public override void Purchase(string roleID, string zoneID, string itemID, string itemTitle, string itemDes, string price, string buyNum, string currency, string rate, string curCash, int itemType)
	{
		try
		{
			UELogMan.LogWarning("SDK purchase, roleID = " + roleID + " zoneID = " + zoneID + " itemID = " + itemID + " itemTitle = " + itemTitle + " itemDes = " + itemDes + " price = " + price + " buyNum = " + buyNum + " currency = " + currency + " rate = " + rate + " curCash = " + curCash);
			string[] value = new string[10] { roleID, zoneID, itemID, itemTitle, itemDes, price, buyNum, currency, rate, curCash };
			DoPurchase_New(UESysUtil.Encrypt(string.Join(",", value)), UESysUtil.CreateGUID());
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Pay, e = " + ex.ToString());
		}
	}

	public override void DoPurchase(string itemid, string orderid)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			UELogMan.LogError("DoPurchase session error!");
			return;
		}
		JsonData jsonData = new JsonData();
		jsonData["OrderId"] = orderid;
		jsonData["AccountId"] = session.AccountID;
		jsonData["RoleId"] = session.CharacterID.ToString();
		jsonData["ClusterId"] = session.curSever.ServerClusterId.ToString();
		jsonData["ChannelId"] = channelId;
		string text = jsonData.ToJson();
		UELogMan.LogMsg(string.Format("SDK DoPurchase item:{0}, payload:{1}", itemid, text));
		UDPMan.Get().Purchase(itemid, text);
	}

	public override void Update()
	{
		base.Update();
	}

	public override string GetGameID()
	{
		string text = string.Empty;
		try
		{
			int gameID = (int)Platform.GameID;
			text = gameID.ToString();
			UELogMan.LogWarning("SDK GET GAME ID ! already init over = " + base.isSDKInitOver + " GAME ID = " + text);
		}
		catch (Exception ex)
		{
			UELogMan.LogError("GetGameID, e = " + ex.ToString());
		}
		return text;
	}

	public override string GetChannelID()
	{
		return channelId;
	}

	public void SelfChannelRegisterAsync(string username, string password, string email, Action<uint> onDone)
	{
		JsonData jsonData = new JsonData();
		jsonData["userName"] = username;
		jsonData["password"] = password;
		jsonData["email"] = email;
		jsonData["devicetype"] = "webgl";
		string postData = jsonData.ToJson();
		ServerChannelManager.PostApiJsonAsync(SecurityConfig.RegistPath, postData, (int statusCode, string text) =>
		{
			UELogMan.LogMsg(text);
			uint result = 500u;
			if (statusCode == 200 && !string.IsNullOrEmpty(text))
			{
				try
				{
					JsonData jsonData2 = JsonMapper.ToObject(text);
					if (jsonData2 != null && jsonData2.Keys.Contains("code") && jsonData2["code"] != null)
					{
						result = Convert.ToUInt32(jsonData2["code"].ToString());
					}
				}
				catch (Exception ex)
				{
					UELogMan.LogError("SelfChannelRegisterAsync parse error: " + ex.Message);
				}
			}
			if (onDone != null) onDone(result);
		}, Platform.SelfAURegisterUrl);
	}

	public uint SelfChannelRegister(string username, string password, string email)
	{
		JsonData jsonData = new JsonData();
		jsonData["userName"] = username;
		jsonData["password"] = password;
		jsonData["email"] = email;
		jsonData["devicetype"] = "android";
		string postData = jsonData.ToJson();
		int statusCode;
		string text = ServerChannelManager.PostApiJson(SecurityConfig.RegistPath, postData, out statusCode, Platform.SelfAURegisterUrl);
		UELogMan.LogMsg(text);
		uint result = 500u;
		if (statusCode == 200)
		{
			JsonData jsonData2 = JsonMapper.ToObject(text);
			if (jsonData2 != null)
			{
				if (jsonData2.Keys.Contains("code") && jsonData2["code"] != null)
				{
					result = Convert.ToUInt32(jsonData2["code"].ToString());
				}
			}
		}
		return result;
	}

	public override void Login()
	{
		UELogMan.LogWarning("SDK LOGIN!");
		try
		{
			UELogMan.LogWarning("SDK LOGIN! already init over = " + base.isSDKInitOver + " already login successed = " + base.isLoginSuccess);
			if (base.isSDKInitOver && !base.isLoginSuccess)
			{
				if (mIsFacebookLogin)
				{
					FacebookLogin();
				}
				else
				{
					SelfChannelLogin();
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Login, e = " + ex.ToString());
		}
	}

	public override void Logout()
	{
		try
		{
			if (!base.isSDKInitOver || !base.isLoginSuccess)
			{
				UELogMan.LogError("Logout, call error isSDKInitOver: " + base.isSDKInitOver + " isLoginSuccess:" + base.isLoginSuccess);
			}
			else
			{
				UELogMan.LogError("Logout, call succed!");
				if (mIsFacebookLogin)
				{
					FacebookLogout();
				}
				else
				{
					SelfChannelLogout();
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Logout, e = " + ex.ToString());
		}
	}

	private void SetLoginSuccessState(bool succed)
	{
		base.isLoginSuccess = succed;
	}

	private void FacebookLogin()
	{
		FB.LogInWithReadPermissions(new List<string> { "public_profile", "email" }, (ILoginResult result) =>
		{
			if (FB.IsLoggedIn)
			{
				base.uid = AccessToken.CurrentAccessToken.UserId;
				base.token = AccessToken.CurrentAccessToken.TokenString;
				int gameID = (int)Platform.GameID;
				gameId = gameID.ToString();
				if (Platform.GameID == GAME_ID.SOUTHEAST_ANDROID_EN)
				{
					channelId = "1480719752";
				}
				else if (Platform.GameID == GAME_ID.SOUTHEAST_ANDROID_TH)
				{
					channelId = "1485809528";
				}
				else if (Platform.GameID == GAME_ID.SOUTHEAST_ANDROID_ID)
				{
					channelId = "1485809356";
				}
				LoginSuccessCallBack(string.Empty);
				UELogMan.LogMsg(string.Format("SDK-FacebookLogin:\n----\n\t uid: {0},\n\t token: {1}\n\t gameId: {2}\n\t channelId: {3}\n----", base.uid, base.token, gameId, channelId));
			}
			else
			{
				SetLoginSuccessState(false);
				if (!string.IsNullOrEmpty(result.Error))
				{
					UELogMan.LogError("Error Response:\n" + result.Error);
				}
				else if (result.Cancelled)
				{
					UELogMan.LogError("Cancelled Response:\n" + result.RawResult);
				}
				else if (!string.IsNullOrEmpty(result.RawResult))
				{
					UELogMan.LogError("Success Response:\n" + result.RawResult);
				}
				else
				{
					UELogMan.LogError("Empty Response\n");
				}
			}
		});
	}

	public void SelfChannelLoginAsync(Action<bool> onDone)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			if (onDone != null) onDone(false);
			return;
		}
		base.uid = string.Empty;
		base.token = string.Empty;
		JsonData jsonData = new JsonData();
		jsonData["userName"] = session.AccountName;
		jsonData["password"] = session.Password;
		jsonData["gameid"] = GetGameID();
		jsonData["version"] = "101";
		jsonData["devicetype"] = "webgl";
		jsonData["lang"] = UELanguage.Get().GetCurLanguage().ToString();
		string postData = jsonData.ToJson();
		ServerChannelManager.PostApiJsonAsync(SecurityConfig.LoginPath, postData, (int statusCode, string text) =>
		{
			UELogMan.LogMsg(text);
			uint num = 500u;
			string serverMsg = string.Empty;
			if (statusCode == 200 && !string.IsNullOrEmpty(text))
			{
				try
				{
					JsonData jsonData2 = JsonMapper.ToObject(text);
					if (jsonData2 != null)
					{
						if (jsonData2.Keys.Contains("code") && jsonData2["code"] != null)
						{
							num = Convert.ToUInt32(jsonData2["code"].ToString());
						}
						if (num == 0)
						{
							if (jsonData2.Keys.Contains("data") && jsonData2["data"] != null)
							{
								if (jsonData2["data"].Keys.Contains("uid") && jsonData2["data"]["uid"] != null)
								{
									base.uid = jsonData2["data"]["uid"].ToString();
								}
								if (jsonData2["data"].Keys.Contains("token") && jsonData2["data"]["token"] != null)
								{
									base.token = jsonData2["data"]["token"].ToString();
								}
							}
							if (jsonData2.Keys.Contains("channelid") && jsonData2["channelid"] != null)
							{
								channelId = jsonData2["channelid"].ToString();
							}
							else if (string.IsNullOrEmpty(channelId))
							{
								channelId = "1485809528";
							}
						}
						if (jsonData2.Keys.Contains("msg") && jsonData2["msg"] != null)
						{
							serverMsg = jsonData2["msg"].ToString();
						}
					}
				}
				catch (Exception ex)
				{
					UELogMan.LogError("SelfChannelLoginAsync parse error: " + ex.Message);
				}
			}
			if (num == 0)
			{
				base.isLoginSuccess = true;
				CheckIfShowToolBar();
				if (onDone != null) onDone(true);
				return;
			}
			base.isLoginSuccess = false;
			string selfChanelLoginErrorMsg = GetSelfChanelLoginErrorMsg(num);
			if (!string.IsNullOrEmpty(serverMsg) && (num == 1041104u || selfChanelLoginErrorMsg == UEGlobal.GetString("AU_ERROR_SYSTEM")))
			{
				selfChanelLoginErrorMsg = serverMsg;
			}
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, selfChanelLoginErrorMsg, string.Empty);
			if (onDone != null) onDone(false);
		}, Platform.SelfAULoginUrl);
	}

	private void SelfChannelLogin()
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return;
		}
		base.uid = string.Empty;
		base.token = string.Empty;
		JsonData jsonData = new JsonData();
		jsonData["userName"] = session.AccountName;
		jsonData["password"] = session.Password;
		jsonData["gameid"] = GetGameID();
		jsonData["version"] = "101";
		jsonData["devicetype"] = "android";
		jsonData["lang"] = UELanguage.Get().GetCurLanguage().ToString();
		string postData = jsonData.ToJson();
		int statusCode;
		string text = ServerChannelManager.PostApiJson(SecurityConfig.LoginPath, postData, out statusCode, Platform.SelfAULoginUrl);
		UELogMan.LogMsg(text);
		uint num = 500u;
		string serverMsg = string.Empty;
		if (statusCode == 200)
		{
			JsonData jsonData2 = JsonMapper.ToObject(text);
			if (jsonData2 != null)
			{
				if (jsonData2.Keys.Contains("code") && jsonData2["code"] != null)
				{
					num = Convert.ToUInt32(jsonData2["code"].ToString());
				}
				if (num == 0)
				{
					if (jsonData2.Keys.Contains("data") && jsonData2["data"] != null)
					{
						if (jsonData2["data"].Keys.Contains("uid") && jsonData2["data"]["uid"] != null)
						{
							base.uid = jsonData2["data"]["uid"].ToString();
						}
						if (jsonData2["data"].Keys.Contains("token") && jsonData2["data"]["token"] != null)
						{
							base.token = jsonData2["data"]["token"].ToString();
						}
					}
					if (jsonData2.Keys.Contains("channelid") && jsonData2["channelid"] != null)
					{
						channelId = jsonData2["channelid"].ToString();
					}
					else if (string.IsNullOrEmpty(channelId))
					{
						channelId = "1485809528";
					}
				}
				if (jsonData2.Keys.Contains("msg") && jsonData2["msg"] != null)
				{
					serverMsg = jsonData2["msg"].ToString();
				}
			}
		}
		if (num == 0)
		{
			base.isLoginSuccess = true;
			CheckIfShowToolBar();
			return;
		}
		base.isLoginSuccess = false;
		string selfChanelLoginErrorMsg = GetSelfChanelLoginErrorMsg(num);
		if (!string.IsNullOrEmpty(serverMsg) && (num == 1041104u || selfChanelLoginErrorMsg == UEGlobal.GetString("AU_ERROR_SYSTEM")))
		{
			selfChanelLoginErrorMsg = serverMsg;
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, selfChanelLoginErrorMsg, string.Empty);
	}

	private string GetSelfChanelLoginErrorMsg(uint retcode)
	{
		string result = UEGlobal.GetString("AU_ERROR_SYSTEM");
		switch (retcode)
		{
		case 1041101u:
			result = UEGlobal.GetString("AU_LOGIN_USER_NOT_EXIST");
			break;
		case 1041102u:
			result = UEGlobal.GetString("AU_LOGIN_PASSWORD_ERROR");
			break;
		case 1041103u:
			result = UEGlobal.GetString("AU_LOGIN_ACCOUNT_EXCEPTION");
			break;
		case 1041104u:
			result = UEGlobal.GetString("AU_LOGIN_ERROR_TOO_MUCH");
			break;
		}
		return result;
	}

	private void FacebookLogout()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("LINE_LOGOUT"), string.Empty, (DlgMsgBox.MB_BUTTON whichBtn1, object info4, object info5, object info6) =>
		{
			if (whichBtn1 == DlgMsgBox.MB_BUTTON.OK)
			{
				FB.LogOut();
				if (base.isLoginSuccess)
				{
					LogoutSuccessCallBack(string.Empty);
				}
				else
				{
					LogoutFailCallBack(string.Empty);
				}
			}
		});
	}

	// Login done outside the SDK (Google sign-in through the website, see GameGoogleLogin):
	// the site returned the same uid + token as samapi/Login.php.
	public void SetExternalLogin(string newUid, string newToken)
	{
		mIsFacebookLogin = false;
		base.uid = newUid;
		base.token = newToken;
		channelId = "1";
		base.isLoginSuccess = true;
	}

	// Logout from the icon on the login screen: tells the account server and resets the SDK login state
	// without the usual callbacks (they would log in again right away or jump back to the login stage).
	public void LogoutFromLoginScreen()
	{
		try
		{
			if (mIsFacebookLogin)
			{
				if (FB.IsLoggedIn)
				{
					FB.LogOut();
				}
			}
			else if (!string.IsNullOrEmpty(base.uid) && !string.IsNullOrEmpty(base.token))
			{
				JsonData jsonData = new JsonData();
				jsonData["uid"] = base.uid;
				jsonData["token"] = base.token;
				string logoutOverride = string.IsNullOrEmpty(Platform.SelfAULoginUrl) ? null : Platform.SelfAULoginUrl.Replace("Login", "Logout");
				string logoutPath = SecurityConfig.LoginPath.Replace("Login", "Logout");
#if UNITY_WEBGL && !UNITY_EDITOR
				ServerChannelManager.PostApiJsonAsync(logoutPath, jsonData.ToJson(), (int sc, string resp) =>
				{
					UELogMan.LogMsg("LogoutFromLoginScreen response: " + resp);
				}, logoutOverride);
#else
				int statusCode;
				string text = ServerChannelManager.PostApiJson(logoutPath, jsonData.ToJson(), out statusCode, logoutOverride);
				UELogMan.LogMsg("LogoutFromLoginScreen response: " + text);
#endif
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("LogoutFromLoginScreen error = " + ex.ToString());
		}
		base.uid = string.Empty;
		base.token = string.Empty;
		base.isLoginSuccess = false;
	}

	private void SelfChannelLogout()
	{
		try
		{
			if (!string.IsNullOrEmpty(base.uid) && !string.IsNullOrEmpty(base.token))
			{
				JsonData jsonData = new JsonData();
				jsonData["uid"] = base.uid;
				jsonData["token"] = base.token;
				string postData = jsonData.ToJson();
				string logoutOverride = string.IsNullOrEmpty(Platform.SelfAULoginUrl) ? null : Platform.SelfAULoginUrl.Replace("Login", "Logout");
				string logoutPath = SecurityConfig.LoginPath.Replace("Login", "Logout");
#if UNITY_WEBGL && !UNITY_EDITOR
				ServerChannelManager.PostApiJsonAsync(logoutPath, postData, (int sc, string resp) =>
				{
					UELogMan.LogMsg("Server Logout Response: " + resp);
				}, logoutOverride);
#else
				int statusCode;
				string text = ServerChannelManager.PostApiJson(logoutPath, postData, out statusCode, logoutOverride);
				UELogMan.LogMsg("Server Logout Response: " + text);
#endif
			}
			base.uid = string.Empty;
			base.token = string.Empty;
			base.isLoginSuccess = false;
			LogoutSuccessCallBack(string.Empty);
		}
		catch (Exception ex)
		{
			UELogMan.LogError("SelfChannelLogout Error = " + ex.ToString());
			base.uid = string.Empty;
			base.token = string.Empty;
			base.isLoginSuccess = false;
			LogoutSuccessCallBack("Local logout after server error");
		}
	}

	public override bool IsInitSucced()
	{
		if (mIsFacebookLogin)
		{
			return FB.IsInitialized;
		}
		return base.isSDKInitOver;
	}

	public override bool IsLoginSucced()
	{
		if (mIsFacebookLogin)
		{
			return FB.IsLoggedIn;
		}
		return base.isLoginSuccess;
	}

	public static void DoPurchase_New(string itemid, string orderid)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			UELogMan.LogError("DoPurchase session error!");
			return;
		}
		JsonData jsonData = new JsonData();
		jsonData["OrderId"] = orderid;
		jsonData["AccountId"] = session.AccountID;
		jsonData["RoleId"] = session.CharacterID.ToString();
		jsonData["ClusterId"] = session.curSever.ServerClusterId.ToString();
		jsonData["ItemId"] = itemid;
		string postData = jsonData.ToJson();
#if UNITY_WEBGL && !UNITY_EDITOR
		ServerChannelManager.PostApiJsonAsync(SecurityConfig.BuyBinPath, postData, (int statusCode, string text) =>
		{
			HandlePurchaseResponse(itemid, statusCode, text);
		});
	}

	private static void HandlePurchaseResponse(string itemid, int statusCode, string text)
	{
#else
		int statusCode;
		string text = ServerChannelManager.PostApiJson(SecurityConfig.BuyBinPath, postData, out statusCode);
#endif
		uint num = 500u;
		string text2 = "";
		Platform.api_topup_url = string.Empty;
		if (statusCode == 200)
		{
			JsonData jsonData2 = JsonMapper.ToObject(text);
			if (jsonData2 != null)
			{
				if (jsonData2.Keys.Contains("code") && jsonData2["code"] != null)
				{
					num = Convert.ToUInt32(jsonData2["code"].ToString());
				}
				if (jsonData2.Keys.Contains("msg") && jsonData2["msg"] != null)
				{
					text2 = jsonData2["msg"].ToString();
				}
				if (jsonData2.Keys.Contains("token") && jsonData2["token"] != null)
				{
					Platform.api_topup_url = jsonData2["token"].ToString();
				}
			}
		}
		// The site coins were spent: the coins indicator (DlgHostTreasure) shows the new balance,
		// so no window with "spent / left" any more, only a short notice.
		if (num == 3 && IsBuybinSuccess(text2))
		{
			SiteBonus.Refresh();
			string[] lines = text2.Split('\n');
			UEGlobal.ShowNotify(lines[0].Trim());
			num = 0;
		}
		if (num != 0)
		{
			DlgMsgBox.MB_STYLE type = DlgMsgBox.MB_STYLE.OK;
			DlgMsgBox.DelegateMsgBox msgBoxCallBack = null;
			if (num == 2 && !string.IsNullOrEmpty(Platform.api_topup_url))
			{
				type = DlgMsgBox.MB_STYLE.OK_CANCEL;
				msgBoxCallBack = new SDKSouthEast().OnOpenApi;
			}
			UEGlobal.PopupMsgBox(type, text2, string.Empty, msgBoxCallBack);
		}
		UELogMan.LogMsg(string.Format("SDK DoPurchase item:{0}, payload:{1}", itemid, text));
	}

	public void OpenUrl(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			UEUtility.OpenUrl(url);
		}
	}

	// Buybin.php answers code 3 both for a purchase ("success title\nspent ... left ...")
	// and for "account not found" (no line break, see samapi/Buybin.php).
	private static bool IsBuybinSuccess(string msg)
	{
		return !string.IsNullOrEmpty(msg) && (msg.IndexOf('\n') >= 0 || msg.IndexOf("\u041D\u0435 \u043D\u0430\u0439\u0434\u0435\u043D\u043E", StringComparison.Ordinal) < 0);
	}

	public void OnOpenApi(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		string url = Platform.api_topup_url ?? string.Empty;
		if (url.IndexOf("top-up", StringComparison.OrdinalIgnoreCase) >= 0 || url.IndexOf("topup", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			// Not enough site coins: the top-up page of the site in the game webview, already signed in.
			SiteBonus.OpenTopUp();
			return;
		}
		OpenUrl(url);
	}
}
