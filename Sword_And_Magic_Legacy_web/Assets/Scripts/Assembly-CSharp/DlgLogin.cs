using System.Collections;
using LitJson;
using UEEngine;
using UnityEngine;

public class DlgLogin : DlgPanel
{
	public static string LOGIN_TEXTURE_PATH;

	public UIInput _account;

	public UIInput _password;

	public DlgButton _loginButton;

	public DlgButton _registerButton;

	public DlgButton _chooseSeverButton;

	public UILabel _curServer;

	public DlgContainer _mainLogin;

	public UITexture _loginLogo;

	public GameObject ForPCNode;

	public GameObject ForNormalNode;

	public GameObject ForSouthEastNode;

	public DlgButton LoginGuestButton;

	public DlgButton LoginLineButton;

	public DlgButton LoginGoogleButton;

	public GameObject ForRussiaNode;

	public DlgButton LoginRussiaButton;

	public GameObject afterSDKLoginNode;

	private UECounter sdkInitCounter = new UECounter();

	private UECounter sdkLoginCounter = new UECounter();

	private UILabel mVersionText;

	private UILabel mNoticeText;

	public GameObject ForJapanNode;

	public DlgButton JapanChangeAccountBtn;

	private UECounter stopCheckingOverTimeCounter = new UECounter();

	private const int stopCheckingOverTimePeriod = 180000;

	private bool isStopLoginChecking;

	public int CurServerIndex;

	private DlgSelectLanguage mLanguageDialog;

	// Right side icon column (notice / language / account / logout).
	private LoginSideBar mSideBar;

	private const string SIDEBAR_LANGUAGE = "language";

	// PlayerPrefs key: 1 = log in automatically on the next game start (set after a successful login, cleared by logout).
	public const string AUTO_LOGIN_KEY = "autoLogin";

	// Second and later auto logins (after "Back" on the role list) start without the 1 s delay.
	private static bool sAutoLoginTried;

	private bool mAutoLoginPending;

	private float mAutoLoginTime;

	private bool mIsAutoLogin;

	private bool mAutoLoginInFlight;

	private bool mRegisterShown = true;

	// Auto login gives up waiting for the SDK / server list after this many seconds and shows the fields.
	private const float AUTO_LOGIN_MAX_WAIT = 8f;

	private float mAutoLoginGiveUpTime;

	// Google login through the website (GameGoogleLogin): serial number cancels an old wait, code is shown under the icon.
	private int mGoogleLoginSerial;

	private bool mGoogleWaiting;

	private string mGoogleCode = string.Empty;

	// "google" or "telegram": which website sign-in is running / was used.
	private string mSocialProvider = GameGoogleLogin.LOGIN_TYPE_GOOGLE;

	// Client update check ("update" icon). The silent check runs once per game start; the result is kept for the label.
	private static GameClientUpdate.Info sUpdateInfo;

	private static bool sUpdateChecked;

	private bool mUpdateChecking;

	public override void OnInit()
	{
		base.OnInit();
		if (null != _loginLogo && null == _loginLogo.mainTexture)
		{
			UEGlobal.GetUIAsset(LOGIN_TEXTURE_PATH, OnTextureLoaded);
		}
		_loginButton.SetOnClickCallback(OnLoginButtonClick);
		_chooseSeverButton.SetOnClickCallback(OnChooseSeverButtonClick);
		if (_registerButton != null)
		{
			_registerButton.SetOnClickCallback(OnRegisterButtonClick);
		}
		if (LoginGuestButton != null)
		{
			LoginGuestButton.SetOnClickCallback(onLineGuestButttonClick);
		}
		if (LoginLineButton != null)
		{
			LoginLineButton.SetOnClickCallback(onLineButttonClick);
		}
		if ((bool)LoginGoogleButton)
		{
			LoginGoogleButton.SetOnClickCallback(onGoogleButttonClick);
		}
		if ((bool)LoginRussiaButton)
		{
			LoginRussiaButton.SetOnClickCallback(OnRussiaLoginClick);
		}
		InitVersionLabelAndNoticeLabel();
		CreateSideBar();
		// Hidden until ApplyLoginUiState decides what this player needs.
		if (ForPCNode != null)
		{
			ForPCNode.SetActive(false);
		}
		if (_registerButton != null)
		{
			_registerButton.Show(false);
			mRegisterShown = false;
		}
		if (mSideBar != null)
		{
			mSideBar.SetItemVisible(LoginScreenText.GOOGLE, false);
			mSideBar.SetItemVisible(LoginScreenText.TELEGRAM, false);
		}
		LoadUserMsgFromLocal();
		sdkInitCounter.period = 3000u;
		sdkInitCounter.Reset();
		sdkLoginCounter.period = 1000u;
		sdkLoginCounter.Reset();
		if (null != ForSouthEastNode)
		{
			ForSouthEastNode.SetActive(false);
		}
		if (null != ForRussiaNode)
		{
			ForRussiaNode.SetActive(false);
		}
		if (null != afterSDKLoginNode)
		{
			afterSDKLoginNode.SetActive(false);
		}
		bool flag = SDKMan.GetInstance().isSDKInitOver && SDKMan.GetInstance().isLineFirstLogin;
		if (null != ForSouthEastNode)
		{
			ForSouthEastNode.SetActive(flag);
		}
		UELogMan.LogMsg("Southeast DlgLoginInit - SDKInitOver: " + SDKMan.GetInstance().isSDKInitOver + ", IsLINEFirstLogin: " + SDKMan.GetInstance().isLineFirstLogin + ", IsLoginSuccess: " + SDKMan.GetInstance().isLoginSuccess);
		if (null != LoginGuestButton)
		{
			LoginGuestButton.gameObject.SetActive(false);
		}
		isStopLoginChecking = false;
		if (ForJapanNode != null)
		{
			ForJapanNode.SetActive(false);
		}
	}

	public void SetUserNamePwd(string username, string password)
	{
		if (_account != null)
		{
			_account.value = username;
		}
		if (_password != null)
		{
			_password.value = password;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		SetLocalVersionAndLoginNotice();
		UpdateLanguageButtonLabel();
		PrepareAutoLogin();
		ApplyLoginUiState();
		// A check that was running when the dialog was hidden was stopped with it.
		mUpdateChecking = false;
		if (!sUpdateChecked && base.gameObject.activeInHierarchy)
		{
			StartCoroutine(UpdateCheckRoutine(false));
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (null != _loginLogo)
		{
			_loginLogo.mainTexture = null;
			UEUITools.ReleaseAsset(LOGIN_TEXTURE_PATH, OnTextureLoaded);
		}
	}

	public void ShowAfterLoginNode(bool show)
	{
		if (afterSDKLoginNode != null)
		{
			afterSDKLoginNode.SetActive(show);
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && null != _loginLogo)
		{
			_loginLogo.mainTexture = obj as Texture;
		}
	}

	public void SetServerInfo()
	{
		UEServerInfo selectServer = UEGlobal.GetServerListMan().GetSelectServer();
		if (selectServer == null)
		{
			_curServer.text = string.Empty;
		}
		else if (selectServer.SevState == SERVER_STATE.MAINTAIN)
		{
			// Server flagged as maintenance in jymf.txt (state column = 2).
			_curServer.text = selectServer.ServerName + " [c][ff5050](" + LoginScreenText.Get(LoginScreenText.SERVER_MAINTAIN_TAG) + ")[-][/c]";
		}
		else
		{
			_curServer.text = selectServer.ServerName;
		}
	}

	// Servers flagged as maintenance in the server list (jymf.txt) must not be entered.
	private bool CheckServerMaintenance(UEServerInfo server)
	{
		if (server == null || server.SevState != SERVER_STATE.MAINTAIN)
		{
			return false;
		}
		if (server.AccessUnlocked)
		{
			// Access code entered for this server (admins / testers): maintenance does not block.
			UELogMan.LogMsg("OnLoginButtonClick: server " + server.ServerName + " is under maintenance, allowed by access code");
			return false;
		}
		UELogMan.LogMsg("OnLoginButtonClick: server " + server.ServerName + " (" + server.ServerClusterId + ") is under maintenance, login blocked");
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Format(LoginScreenText.SERVER_MAINTAIN, server.ServerName), string.Empty);
		return true;
	}

	public void OnLoginButtonClick()
	{
		if (!mIsAutoLogin)
		{
			mAutoLoginPending = false;
		}
		if (mGoogleWaiting)
		{
			CancelGoogleLogin(false);
		}
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan == null || serverListMan.SelectInfo == null)
		{
			return;
		}
		if (CheckServerMaintenance(serverListMan.SelectInfo))
		{
			return;
		}
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
			game.OnlineType = UEGame.ONLINE_TYPE.NORMAL_LOCAL;
			UELogMan.LogMsg(string.Concat("OnLoginButtonClick,set OnlineType=", game.OnlineType, " time=", game.GetServGMTTime()));
		}
		if (UEGlobal.IsUseChannelSDK())
		{
			UELogMan.LogMsg("Click Button, SDK inited:" + SDKMan.GetInstance().isSDKInitOver);
			if (!SDKMan.GetInstance().isSDKInitOver)
			{
				SDKMan.GetInstance().InitSDK();
				return;
			}
			if (UEDistrictConf.IsJapanBreakPoint() && UEGlobal.IsUseChannelSDK())
			{
				if (SDKMan.GetInstance().isNeedToReportDownLoadConfirm)
				{
					UELogMan.LogError("Report DownLoad Confirm Event When Click Login!");
					SDKMan.GetInstance().isNeedToReportDownLoadConfirm = false;
					UEJapanUtil.ReportDownLoadConfirm();
				}
				if (SDKMan.GetInstance().isNeedToReportDownLoadFinish)
				{
					UELogMan.LogError("Report DownLoad Finsh Event When Click Login!");
					SDKMan.GetInstance().isNeedToReportDownLoadFinish = false;
					UEJapanUtil.ReportDownLoadFinish();
				}
			}
			UELogMan.LogMsg("Click Button, SDK loginsucceed:" + SDKMan.GetInstance().isLoginSuccess);
			if (!SDKMan.GetInstance().IsLoginSucced())
			{
				if (!UEGlobal.IsSelfSDKLogin())
				{
					SDKMan.GetInstance().Login();
					return;
				}
				UESession session = UEGlobal.GetSession();
				if (session == null || _account == null || _password == null)
				{
					return;
				}
				if (!DlgRegisterAccount.IsValidUserName(_account.value))
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("AU_REG_USERNAME_INVALID"), string.Empty);
					return;
				}
				if (!DlgRegisterAccount.IsValidPassword(_password.value))
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("AU_REG_PASSWORD_INVALID"), string.Empty);
					return;
				}
				session.AccountName = _account.value;
				session.Password = _password.value;
				PlayerPrefs.SetString(GameGoogleLogin.PREF_LOGIN_TYPE, GameGoogleLogin.LOGIN_TYPE_PASSWORD);
				ForgetGoogleLogin();
#if UNITY_WEBGL && !UNITY_EDITOR
				SDKSouthEast seSdk = SDKMan.GetInstance() as SDKSouthEast;
				if (seSdk != null)
				{
					seSdk.SelfChannelLoginAsync((bool ok) =>
					{
						if (ok)
						{
							FinishLoginConnect();
						}
					});
					return;
				}
#endif
				SDKMan.GetInstance().Login();
				if (!SDKMan.GetInstance().isLoginSuccess)
				{
					return;
				}
			}
		}
		else
		{
			UESession session2 = UEGlobal.GetSession();
			if (session2 == null || _account == null || _password == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(_account.value) || string.IsNullOrEmpty(_password.value))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("USER_PASSWORD_EMPTY"), string.Empty);
				return;
			}
			session2.AccountName = _account.value;
			session2.Password = _password.value;
		}
		FinishLoginConnect();
	}

	private void FinishLoginConnect()
	{
		if (UEDistrictConf.IsJapanBreakPoint())
		{
			UEJapanUtil.ReportStartServer();
		}
		SaveUserMsgToLocal();
		UEMainFrame.Get().Game.GameSession.Open();
		UELogin.Get().StartLoginWait();
	}

	public void OnRegisterButtonClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgRegisterAccount>();
	}

	public void onLineGuestButttonClick()
	{
		SDKMan.GetInstance().SouthEastLogin(SOUTHEAST_LOGIN_TYPE.GUEST);
	}

	public void onLineButttonClick()
	{
		SDKMan.GetInstance().SouthEastLogin(SOUTHEAST_LOGIN_TYPE.LINE);
	}

	public void onGoogleButttonClick()
	{
		SDKMan.GetInstance().SouthEastLogin(SOUTHEAST_LOGIN_TYPE.GOOGLEPLAY);
	}

	private void OnRussiaLoginClick()
	{
		if (!SDKMan.GetInstance().isSDKInitOver)
		{
			UELogMan.LogError("OnRussiaLoginClick: isSDKInitOver: " + SDKMan.GetInstance().isSDKInitOver);
		}
		else if (!SDKMan.GetInstance().isLoginSuccess)
		{
			UELogMan.LogError("OnRussiaLoginClick: : isLoginSuccess: false");
		}
		else
		{
			SDKMan.GetInstance().ManagedAuthorize();
		}
	}

	private void OnJapanChangeAccountClick()
	{
	}

	private void StopLoginChecking()
	{
	}

	public void StartLoginChecking()
	{
	}

	public void OnChooseSeverButtonClick()
	{
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan != null)
		{
			serverListMan.StartDownLoadServerLst();
		}
		DlgServerSelect dlgServerSelect = UEGlobal.GetUIMan().OpenDialog<DlgServerSelect>();
		if (!(null == dlgServerSelect))
		{
			dlgServerSelect.Show();
			dlgServerSelect.SetInfo();
			if (_mainLogin != null)
			{
				_mainLogin.Hide();
			}
		}
	}

	// Vertical icon column on the right side: notice, language (switch), account, logout.
	// Replaces the old top-right language button.
	private void CreateSideBar()
	{
		if (mSideBar != null)
		{
			return;
		}
		Transform anchorTemplate = base.transform.Find("Anchor_BottomLeft");
		if (anchorTemplate == null)
		{
			UELogMan.LogError("DlgLogin.CreateSideBar: Anchor_BottomLeft not found");
			return;
		}
		Transform parent = (_mainLogin != null) ? _mainLogin.transform : base.transform;
		mSideBar = LoginSideBar.Create(anchorTemplate, parent, _curServer, 60);
		if (mSideBar == null)
		{
			return;
		}
		mSideBar.AddItem(LoginScreenText.NOTICE, "notice", OnNoticeIconClick);
		if (global::Update.UEUpdate.EnsureSupportLanguages())
		{
			mSideBar.AddItem(SIDEBAR_LANGUAGE, "switch", OnLanguageButtonClick);
		}
		mSideBar.AddItem(LoginScreenText.UPDATE, "update", OnUpdateIconClick);
		mSideBar.AddItem(LoginScreenText.ACCOUNT, "account", OnAccountIconClick);
		if (SDKMan.GetInstance() is SDKSouthEast)
		{
			mSideBar.AddItem(LoginScreenText.GOOGLE, "google", OnGoogleIconClick);
			mSideBar.AddItem(LoginScreenText.TELEGRAM, "telegram", OnTelegramIconClick);
		}
		mSideBar.AddItem(LoginScreenText.LOGOUT, "logout", OnLogoutIconClick);
		UpdateSideBarLabels();
	}

	private void UpdateSideBarLabels()
	{
		if (mSideBar == null)
		{
			return;
		}
		mSideBar.SetLabel(LoginScreenText.NOTICE, LoginScreenText.Get(LoginScreenText.NOTICE));
		mSideBar.SetLabel(SIDEBAR_LANGUAGE, LoginScreenText.GetShortLanguageName(UELanguage.Get().GetCurLanguage()));
		mSideBar.SetLabel(LoginScreenText.ACCOUNT, LoginScreenText.Get(LoginScreenText.ACCOUNT));
		mSideBar.SetLabel(LoginScreenText.LOGOUT, LoginScreenText.Get(LoginScreenText.LOGOUT));
		bool updateNew = sUpdateInfo != null && sUpdateInfo.IsNewer;
		mSideBar.SetLabel(LoginScreenText.UPDATE, mUpdateChecking ? LoginScreenText.Get(LoginScreenText.UPDATE_CHECKING) : LoginScreenText.Get(updateNew ? LoginScreenText.UPDATE_NEW : LoginScreenText.UPDATE));
		mSideBar.SetLabelColor(LoginScreenText.UPDATE, updateNew ? new Color(1f, 0.85f, 0.2f) : Color.white);
		string waitLabel = string.IsNullOrEmpty(mGoogleCode) ? "..." : LoginScreenText.Format(LoginScreenText.GOOGLE_WAIT, mGoogleCode);
		bool googleWaiting = mGoogleWaiting && mSocialProvider == GameGoogleLogin.LOGIN_TYPE_GOOGLE;
		bool telegramWaiting = mGoogleWaiting && mSocialProvider == GameGoogleLogin.LOGIN_TYPE_TELEGRAM;
		mSideBar.SetLabel(LoginScreenText.GOOGLE, googleWaiting ? waitLabel : LoginScreenText.Format(LoginScreenText.LOGIN_WITH, "Google"));
		mSideBar.SetLabel(LoginScreenText.TELEGRAM, telegramWaiting ? waitLabel : LoginScreenText.Format(LoginScreenText.LOGIN_WITH, "Telegram"));
	}

	public void UpdateLanguageButtonLabel()
	{
		UpdateSideBarLabels();
	}

	private bool IsLoginBusy()
	{
		if (mAutoLoginInFlight)
		{
			return true;
		}
		DlgWaitingForLogin dlgWaiting = UEGlobal.GetUIMan().GetDialog<DlgWaitingForLogin>();
		return dlgWaiting != null && dlgWaiting.IsShow();
	}

	private void OnUpdateIconClick()
	{
		if (!mUpdateChecking)
		{
			StartCoroutine(UpdateCheckRoutine(true));
		}
	}

	// interactive = the player pressed the icon: always answer with a message box.
	// The silent check at start only changes the label ("New version!").
	private IEnumerator UpdateCheckRoutine(bool interactive)
	{
		mUpdateChecking = true;
		UpdateSideBarLabels();
		GameClientUpdate.Info info = null;
		yield return StartCoroutine(GameClientUpdate.Check(delegate(GameClientUpdate.Info result)
		{
			info = result;
		}));
		mUpdateChecking = false;
		sUpdateChecked = true;
		if (info != null)
		{
			sUpdateInfo = info;
		}
		if (IsClosed())
		{
			yield break;
		}
		UpdateSideBarLabels();
		if (!interactive)
		{
			yield break;
		}
		string title = LoginScreenText.Get(LoginScreenText.UPDATE);
		if (info == null)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Get(LoginScreenText.UPDATE_FAILED), title);
		}
		else if (!info.IsNewer)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Format(LoginScreenText.UPDATE_LATEST, GameClientUpdate.CurrentVersion), title);
		}
		else if (string.IsNullOrEmpty(info.Url))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Format(LoginScreenText.UPDATE_NO_FILE, info.Version), title);
		}
		else
		{
			string url = info.Url;
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, LoginScreenText.Format(LoginScreenText.UPDATE_AVAILABLE, info.Version, GameClientUpdate.CurrentVersion), title, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
			{
				if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					Application.OpenURL(url);
				}
			});
		}
	}

	// Opens the same notice window that is shown when the game starts.
	private void OnNoticeIconClick()
	{
		if (IsLoginBusy())
		{
			return;
		}
		mAutoLoginPending = false;
		UENoticeMan noticeMan = UELogin.Get().NoticeMan;
		if (noticeMan == null)
		{
			return;
		}
		// The notice has no background of its own: hide the login widgets behind it until OK is pressed.
		if (_mainLogin != null)
		{
			_mainLogin.Hide();
		}
		if (!noticeMan.ShowNoticeDlg(OnNoticeClosed))
		{
			OnNoticeClosed();
		}
		else
		{
			DlgNotice dlgNotice = UEGlobal.GetUIMan().GetDialog<DlgNotice>();
			if (dlgNotice != null)
			{
				dlgNotice.ChangeDepth(UIDepthType.Top);
			}
		}
	}

	private void OnNoticeClosed()
	{
		if (_mainLogin != null && !IsClosed())
		{
			_mainLogin.Show();
		}
	}

	private void OnAccountIconClick()
	{
		mAutoLoginPending = false;
		string account = (_account != null) ? _account.value : string.Empty;
		SDKMan sdk = SDKMan.GetInstance();
		bool loggedIn = sdk != null && sdk.isLoginSuccess;
		bool saved = !string.IsNullOrEmpty(PlayerPrefs.GetString("userName")) && HasSavedCredentials();
		if (string.IsNullOrEmpty(account) || (!loggedIn && !saved))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Get(LoginScreenText.NO_ACCOUNT), LoginScreenText.Get(LoginScreenText.ACCOUNT_TITLE));
			return;
		}
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		sb.Append(LoginScreenText.Format(LoginScreenText.ACCOUNT_NAME, account));
		if (loggedIn && !string.IsNullOrEmpty(sdk.uid))
		{
			sb.Append('\n');
			sb.Append(LoginScreenText.Format(LoginScreenText.ACCOUNT_ID, sdk.uid));
		}
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		UEServerInfo selectServer = (serverListMan != null) ? serverListMan.GetSelectServer() : null;
		if (selectServer != null)
		{
			sb.Append('\n');
			sb.Append(LoginScreenText.Format(LoginScreenText.ACCOUNT_SERVER, selectServer.ServerName));
		}
		sb.Append('\n');
		sb.Append(LoginScreenText.Format(LoginScreenText.LOGIN_VIA, IsGoogleLoginSaved() ? GameGoogleLogin.ProviderName(PlayerPrefs.GetString(GameGoogleLogin.PREF_LOGIN_TYPE)) : LoginScreenText.Get(LoginScreenText.METHOD_PASSWORD)));
		sb.Append('\n');
		sb.Append(LoginScreenText.Format(LoginScreenText.ACCOUNT_STATUS, LoginScreenText.Get(loggedIn ? LoginScreenText.STATUS_ONLINE : LoginScreenText.STATUS_SAVED)));
		sb.Append('\n');
		sb.Append(LoginScreenText.Format(LoginScreenText.AUTO_LOGIN, LoginScreenText.Get((PlayerPrefs.GetInt(AUTO_LOGIN_KEY, 0) == 1) ? LoginScreenText.ON : LoginScreenText.OFF)));
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, sb.ToString(), LoginScreenText.Get(LoginScreenText.ACCOUNT_TITLE));
	}

	private void OnLogoutIconClick()
	{
		if (IsLoginBusy())
		{
			return;
		}
		mAutoLoginPending = false;
		string account = (_account != null) ? _account.value : string.Empty;
		SDKMan sdk = SDKMan.GetInstance();
		bool loggedIn = sdk != null && sdk.isLoginSuccess;
		if (!loggedIn && !HasSavedCredentials() && (_password == null || string.IsNullOrEmpty(_password.value)))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Get(LoginScreenText.NO_ACCOUNT), LoginScreenText.Get(LoginScreenText.ACCOUNT_TITLE));
			return;
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, LoginScreenText.Format(LoginScreenText.LOGOUT_CONFIRM, account), LoginScreenText.Get(LoginScreenText.LOGOUT), (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				DoLogout();
			}
		});
	}

	// Logs out on the account server, forgets the saved password and turns auto login off.
	// The login name stays in the field so the player only has to type the password again.
	private void DoLogout()
	{
		SDKSouthEast sdkSouthEast = SDKMan.GetInstance() as SDKSouthEast;
		if (sdkSouthEast != null)
		{
			sdkSouthEast.LogoutFromLoginScreen();
		}
		CancelGoogleLogin(false);
		PlayerPrefs.DeleteKey("password");
		ForgetGoogleLogin();
		PlayerPrefs.SetInt(AUTO_LOGIN_KEY, 0);
		PlayerPrefs.Save();
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.Password = string.Empty;
		}
		if (_password != null)
		{
			_password.value = string.Empty;
		}
		mAutoLoginPending = false;
		EnableLoginOp(true);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Get(LoginScreenText.LOGOUT_DONE), string.Empty);
	}

	private static bool IsGoogleLoginSaved()
	{
		// Google or Telegram sign-in through the website (both keep the site token the same way).
		return GameGoogleLogin.IsSocialType(PlayerPrefs.GetString(GameGoogleLogin.PREF_LOGIN_TYPE)) && !string.IsNullOrEmpty(PlayerPrefs.GetString(GameGoogleLogin.PREF_GOOGLE_TOKEN));
	}

	private static bool HasSavedCredentials()
	{
		return !string.IsNullOrEmpty(PlayerPrefs.GetString("password")) || IsGoogleLoginSaved();
	}

	private static void ForgetGoogleLogin()
	{
		PlayerPrefs.DeleteKey(GameGoogleLogin.PREF_GOOGLE_UID);
		PlayerPrefs.DeleteKey(GameGoogleLogin.PREF_GOOGLE_TOKEN);
		if (GameGoogleLogin.IsSocialType(PlayerPrefs.GetString(GameGoogleLogin.PREF_LOGIN_TYPE)))
		{
			PlayerPrefs.DeleteKey(GameGoogleLogin.PREF_LOGIN_TYPE);
		}
	}

	private void ApplyAccountName(string accountName)
	{
		if (_account != null)
		{
			_account.value = accountName;
		}
		if (_password != null)
		{
			_password.value = string.Empty;
		}
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.AccountName = accountName;
			session.Password = string.Empty;
		}
	}

	// Google icon: opens the site login page in the browser and waits for the player to sign in there.
	// Pressing the icon again while waiting cancels it.
	private void OnGoogleIconClick()
	{
		StartSocialLogin(GameGoogleLogin.LOGIN_TYPE_GOOGLE);
	}

	private void OnTelegramIconClick()
	{
		StartSocialLogin(GameGoogleLogin.LOGIN_TYPE_TELEGRAM);
	}

	private void StartSocialLogin(string provider)
	{
		if (IsLoginBusy())
		{
			return;
		}
		mAutoLoginPending = false;
		if (mGoogleWaiting)
		{
			bool same = mSocialProvider == provider;
			CancelGoogleLogin(same);
			if (same)
			{
				return;
			}
		}
		mSocialProvider = provider;
		mGoogleLoginSerial++;
		StartCoroutine(GoogleLoginRoutine(mGoogleLoginSerial));
	}

	private void CancelGoogleLogin(bool notify)
	{
		if (!mGoogleWaiting)
		{
			return;
		}
		mGoogleLoginSerial++;
		mGoogleWaiting = false;
		mGoogleCode = string.Empty;
		UpdateSideBarLabels();
		if (notify)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Format(LoginScreenText.GOOGLE_CANCELLED, GameGoogleLogin.ProviderName(mSocialProvider)), string.Empty);
		}
	}

	private void FinishGoogleLoginWithError(int serial, string error)
	{
		if (serial != mGoogleLoginSerial)
		{
			return;
		}
		mGoogleWaiting = false;
		mGoogleCode = string.Empty;
		UpdateSideBarLabels();
		string providerName = GameGoogleLogin.ProviderName(mSocialProvider);
		UELogMan.LogWarning(providerName + " login failed: " + error);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Format(GameGoogleLogin.ErrorTextKey(error), providerName), providerName);
	}

	private IEnumerator GoogleLoginRoutine(int serial)
	{
		mGoogleWaiting = true;
		mGoogleCode = string.Empty;
		UpdateSideBarLabels();

		JsonData answer = null;
		string error = null;
		JsonData startBody = new JsonData();
		startBody["lang"] = UELanguage.Get().GetCurLanguage().ToString();
		startBody["provider"] = mSocialProvider;
		yield return StartCoroutine(GameGoogleLogin.Post(GameGoogleLogin.START_PATH, startBody, delegate(JsonData data, string err)
		{
			answer = data;
			error = err;
		}));
		if (serial != mGoogleLoginSerial)
		{
			yield break;
		}
		if (answer == null || !GameGoogleLogin.GetBool(answer, "ok"))
		{
			FinishGoogleLoginWithError(serial, (answer == null) ? error : GameGoogleLogin.GetString(answer, "error"));
			yield break;
		}
		string requestId = GameGoogleLogin.GetString(answer, "req");
		string secret = GameGoogleLogin.GetString(answer, "secret");
		string url = GameGoogleLogin.GetString(answer, "url");
		mGoogleCode = GameGoogleLogin.GetString(answer, "code");
		UpdateSideBarLabels();
		Application.OpenURL(url);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Format(LoginScreenText.GOOGLE_OPENED, mGoogleCode), GameGoogleLogin.ProviderName(mSocialProvider));

		float deadline = Time.realtimeSinceStartup + GameGoogleLogin.MAX_WAIT_SECONDS;
		int networkErrors = 0;
		while (Time.realtimeSinceStartup < deadline)
		{
			yield return new WaitForSecondsRealtime(GameGoogleLogin.POLL_INTERVAL);
			if (serial != mGoogleLoginSerial)
			{
				yield break;
			}
			JsonData pollBody = new JsonData();
			pollBody["req"] = requestId;
			pollBody["secret"] = secret;
			answer = null;
			error = null;
			yield return StartCoroutine(GameGoogleLogin.Post(GameGoogleLogin.POLL_PATH, pollBody, delegate(JsonData data, string err)
			{
				answer = data;
				error = err;
			}));
			if (serial != mGoogleLoginSerial)
			{
				yield break;
			}
			if (answer == null)
			{
				// The phone can lose the connection while the player is in the browser: keep trying for a while.
				if (++networkErrors >= 15)
				{
					FinishGoogleLoginWithError(serial, error);
					yield break;
				}
				continue;
			}
			networkErrors = 0;
			string status = GameGoogleLogin.GetString(answer, "status");
			if (status == "pending")
			{
				continue;
			}
			if (status == "ok")
			{
				mGoogleWaiting = false;
				mGoogleCode = string.Empty;
				UpdateSideBarLabels();
				CompleteGoogleLogin(GameGoogleLogin.GetString(answer, "uid"), GameGoogleLogin.GetString(answer, "token"), GameGoogleLogin.GetString(answer, "username"));
				yield break;
			}
			FinishGoogleLoginWithError(serial, GameGoogleLogin.GetString(answer, "error"));
			yield break;
		}
		FinishGoogleLoginWithError(serial, "expired");
	}

	// The site gave the same uid + token as a password login: mark the SDK as logged in and press Login.
	private void CompleteGoogleLogin(string uid, string token, string accountName)
	{
		SDKSouthEast sdkSouthEast = SDKMan.GetInstance() as SDKSouthEast;
		if (sdkSouthEast == null || string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(token))
		{
			FinishGoogleLoginWithError(mGoogleLoginSerial, "failed");
			return;
		}
		sdkSouthEast.SetExternalLogin(uid, token);
		PlayerPrefs.SetString(GameGoogleLogin.PREF_LOGIN_TYPE, mSocialProvider);
		PlayerPrefs.SetString(GameGoogleLogin.PREF_GOOGLE_UID, uid);
		PlayerPrefs.SetString(GameGoogleLogin.PREF_GOOGLE_TOKEN, token);
		PlayerPrefs.DeleteKey("password");
		PlayerPrefs.Save();
		PlayerPrefs.SetString("userName", accountName);
		PlayerPrefs.SetInt(AUTO_LOGIN_KEY, 1);
		PlayerPrefs.Save();
		ApplyAccountName(accountName);
		// Signed in: login fields and Register are hidden, the player presses Start.
		EnableLoginOp(true);
	}

	// Called by UELogin when the account server accepted the login (role list / create role is shown).
	public static void OnLoginSucceeded()
	{
		if (PlayerPrefs.GetInt(AUTO_LOGIN_KEY, 0) != 1)
		{
			PlayerPrefs.SetInt(AUTO_LOGIN_KEY, 1);
			PlayerPrefs.Save();
		}
	}

	// Login widgets start hidden and only what is needed is shown (no visible "show, then hide"):
	//  - signed in (auto login, Google/Telegram, after Back on the role list): login/password fields,
	//    Register and the Google/Telegram icons stay hidden;
	//  - auto login still running: everything stays hidden until it ends (max AUTO_LOGIN_MAX_WAIT);
	//  - not signed in: fields, Register and Google/Telegram are shown.
	private void ApplyLoginUiState()
	{
		if (IsLoginBusy())
		{
			return; // EnableLoginOp(false) hides the fields while connecting
		}
		SDKMan sdk = SDKMan.GetInstance();
		bool signedIn = sdk != null && sdk.isLoginSuccess;
		bool showFields = !signedIn && !mAutoLoginPending && !mAutoLoginInFlight;
		if (ForPCNode != null && ForPCNode.activeSelf != showFields)
		{
			ForPCNode.SetActive(showFields);
		}
		if (_registerButton != null && mRegisterShown != showFields)
		{
			_registerButton.Show(showFields);
			mRegisterShown = showFields;
		}
		if (mSideBar != null)
		{
			bool showSocial = showFields || mGoogleWaiting;
			mSideBar.SetItemVisible(LoginScreenText.GOOGLE, showSocial);
			mSideBar.SetItemVisible(LoginScreenText.TELEGRAM, showSocial);
		}
	}

	private void PrepareAutoLogin()
	{
		// Runs every time the login screen is shown: at game start, and after "Back" on the role list
		// (that button signs the SDK out on purpose). Turned off only by the Logout icon or a failed attempt.
		if (mAutoLoginPending)
		{
			return;
		}
		SDKMan sdk = SDKMan.GetInstance();
		if (sdk != null && sdk.isLoginSuccess)
		{
			return;
		}
		if (PlayerPrefs.GetInt(AUTO_LOGIN_KEY, 0) != 1 || string.IsNullOrEmpty(PlayerPrefs.GetString("userName")) || !HasSavedCredentials())
		{
			return;
		}
		mAutoLoginPending = true;
		mAutoLoginGiveUpTime = Time.realtimeSinceStartup + AUTO_LOGIN_MAX_WAIT;
		mAutoLoginTime = Time.realtimeSinceStartup + (sAutoLoginTried ? 0.2f : 1f);
		sAutoLoginTried = true;
		UELogMan.LogMsg("DlgLogin: auto login scheduled for " + PlayerPrefs.GetString("userName"));
	}

	// Waits until the SDK is ready and a server is selected, then presses Login with the saved account.
	// Any click on the screen icons cancels it; a failed attempt turns auto login off until the next successful login.
	private void TickAutoLogin()
	{
		if (!mAutoLoginPending || Time.realtimeSinceStartup < mAutoLoginTime)
		{
			return;
		}
		if (Time.realtimeSinceStartup > mAutoLoginGiveUpTime)
		{
			mAutoLoginPending = false; // SDK or server list not ready: let the player log in by hand
			return;
		}
		if (UEGlobal.IsUseChannelSDK() && !SDKMan.GetInstance().isSDKInitOver)
		{
			return;
		}
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan == null || serverListMan.SelectInfo == null || (_mainLogin != null && !_mainLogin.gameObject.activeInHierarchy))
		{
			return;
		}
		if (IsLoginBusy())
		{
			mAutoLoginPending = false;
			return;
		}
		mAutoLoginPending = false;
		if (IsGoogleLoginSaved())
		{
			SDKSouthEast sdkSouthEast = SDKMan.GetInstance() as SDKSouthEast;
			if (sdkSouthEast == null)
			{
				return;
			}
			if (!sdkSouthEast.isLoginSuccess)
			{
				sdkSouthEast.SetExternalLogin(PlayerPrefs.GetString(GameGoogleLogin.PREF_GOOGLE_UID), PlayerPrefs.GetString(GameGoogleLogin.PREF_GOOGLE_TOKEN));
			}
			ApplyAccountName(PlayerPrefs.GetString("userName"));
		}
		else
		{
			if (_account == null || _password == null)
			{
				return;
			}
			_account.value = PlayerPrefs.GetString("userName");
			_password.value = PlayerPrefs.GetString("password");
			if (string.IsNullOrEmpty(_account.value) || string.IsNullOrEmpty(_password.value))
			{
				return;
			}
		}
		// Auto login only signs in to the account (fields and Register are hidden then); the player presses Start.
		PlayerPrefs.SetInt(AUTO_LOGIN_KEY, 0);
		PlayerPrefs.Save();
		SDKMan sdk = SDKMan.GetInstance();
		if (!IsGoogleLoginSaved())
		{
			UESession session = UEGlobal.GetSession();
			if (session == null || sdk == null)
			{
				return;
			}
			UELogMan.LogMsg("DlgLogin: auto login " + _account.value);
			session.AccountName = _account.value;
			session.Password = _password.value;
			if (!sdk.isLoginSuccess)
			{
#if UNITY_WEBGL && !UNITY_EDITOR
				SDKSouthEast seSdk = sdk as SDKSouthEast;
				if (seSdk != null)
				{
					mAutoLoginInFlight = true;
					seSdk.SelfChannelLoginAsync((bool ok) =>
					{
						mAutoLoginInFlight = false;
						if (ok)
						{
							PlayerPrefs.SetInt(AUTO_LOGIN_KEY, 1);
							PlayerPrefs.Save();
						}
						EnableLoginOp(true);
					});
					return;
				}
#endif
				sdk.Login(); // samapi/Login.php; shows the error itself when it fails
			}
		}
		if (sdk != null && sdk.isLoginSuccess)
		{
			PlayerPrefs.SetInt(AUTO_LOGIN_KEY, 1);
			PlayerPrefs.Save();
		}
		EnableLoginOp(true);
	}

	private void OnLanguageButtonClick()
	{
		mAutoLoginPending = false;
		if (mLanguageDialog != null && !mLanguageDialog.IsClosed())
		{
			return;
		}
		mLanguageDialog = DlgPanel.CreateFromResource<DlgSelectLanguage>("Update/DlgSelectLanguage");
		if (mLanguageDialog != null)
		{
			mLanguageDialog.OpenFromLogin();
		}
	}

	private void SaveUserMsgToLocal()
	{
		PlayerPrefs.SetString("userName", _account.value);
		PlayerPrefs.SetString("password", _password.value);
		PlayerPrefs.Save();
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan != null)
		{
			serverListMan.SaveServerSelectRecord();
		}
	}

	private void LoadUserMsgFromLocal()
	{
		_account.value = PlayerPrefs.GetString("userName");
		_password.value = PlayerPrefs.GetString("password");
		bool flag = true;
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan == null)
		{
			return;
		}
		if (flag)
		{
			if (!serverListMan.LoadServerSelectRecord())
			{
				OnChooseSeverButtonClick();
			}
			else
			{
				SetServerInfo();
			}
		}
		else
		{
			serverListMan.NeedOpenDlgServer = true;
		}
	}

	public void EnableLoginOp(bool enable)
	{
		if (ForPCNode != null)
		{
			bool flag = true;
			if (enable & flag)
			{
				ForPCNode.SetActive(true);
				if (_registerButton != null)
				{
					_registerButton.Show(true);
				}
			}
			else
			{
				ForPCNode.SetActive(false);
				if (_registerButton != null)
				{
					_registerButton.Show(false);
				}
			}
		}
		if (ForNormalNode != null)
		{
			ForNormalNode.SetActive(enable);
		}
		mRegisterShown = enable;
		if (SDKMan.GetInstance().isLoginSuccess)
		{
			_registerButton.Show(false);
			ForPCNode.SetActive(false);
			mRegisterShown = false;
		}
		if (mSideBar != null)
		{
			mSideBar.SetVisible(enable);
		}
		if (enable)
		{
			ApplyLoginUiState();
		}
		if (enable)
		{
			UEUITools.ResetTween(this, 1, true);
		}
		else
		{
			UEUITools.PlayTween(this, 1);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		TickAutoLogin();
		ApplyLoginUiState();
		if (UEGlobal.IsUseChannelSDK())
		{
			if (SDKMan.GetInstance().isSDKInitOver && !UEGlobal.IsSelfSDKLogin() && !SDKMan.GetInstance().isLoginSuccess)
			{
				if (SDKMan.GetInstance().isLineFirstLogin && !ForSouthEastNode.activeInHierarchy)
				{
					ForSouthEastNode.SetActive(true);
				}
				if (sdkLoginCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
				{
					UELogMan.LogMsg("Southeast DlgLoginTick TrigLogin - SDKInitOver: " + SDKMan.GetInstance().isSDKInitOver + ", IsLoginSuccess: " + SDKMan.GetInstance().isLoginSuccess);
					UELogMan.LogMsg("SetLineSDKInitAndLogin: SDKMan.GetInstance().Login()!");
					SDKMan.GetInstance().Login();
					sdkLoginCounter.Reset();
					sdkLoginCounter.pause = true;
				}
			}
			if (!SDKMan.GetInstance().isSDKInitOver && sdkInitCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
			{
				UELogMan.LogMsg("Southeast DlgLoginTick TrigInit - SDKInitOver: " + SDKMan.GetInstance().isSDKInitOver + ", IsLoginSuccess: " + SDKMan.GetInstance().isLoginSuccess);
				SDKMan.GetInstance().InitSDK();
				sdkInitCounter.Reset();
			}
			if (SDKMan.GetInstance().isLoginSuccess && ForSouthEastNode != null)
			{
				ForSouthEastNode.SetActive(false);
			}
			if (SDKMan.GetInstance().isSDKInitOver && SDKMan.GetInstance().isLoginSuccess)
			{
				UEServerMan serverListMan = UEGlobal.GetServerListMan();
				if (serverListMan != null && serverListMan.NeedOpenDlgServer)
				{
					if (!serverListMan.LoadServerSelectRecord())
					{
						OnChooseSeverButtonClick();
					}
					else
					{
						SetServerInfo();
					}
					serverListMan.NeedOpenDlgServer = false;
				}
				if (afterSDKLoginNode != null && !afterSDKLoginNode.activeInHierarchy)
				{
					UELogMan.LogMsg("SetLineSDKInitAndLogin: begin show server! " + SDKMan.GetInstance().isLoginSuccess);
					afterSDKLoginNode.SetActive(true);
				}
			}
			else if (UEDistrictConf.CanShowLoginButton())
			{
				if (afterSDKLoginNode != null && !afterSDKLoginNode.activeInHierarchy)
				{
					afterSDKLoginNode.SetActive(true);
				}
			}
			else if (afterSDKLoginNode != null && afterSDKLoginNode.activeInHierarchy)
			{
				afterSDKLoginNode.SetActive(false);
			}
		}
		else if (afterSDKLoginNode != null)
		{
			afterSDKLoginNode.SetActive(true);
		}
	}

	public void SetLocalVersionAndLoginNotice()
	{
		UELoginNoticeMan loginNoticeMan = UELogin.Get().LoginNoticeMan;
		if (loginNoticeMan != null)
		{
			SetVersionInfo(loginNoticeMan.CanShowLocalVersion, loginNoticeMan.GetVersionFromLocal());
			SetLoginNoticeInfo(loginNoticeMan.NoticeContent);
		}
		else
		{
			SetVersionInfo(false, string.Empty);
			SetLoginNoticeInfo(string.Empty);
		}
	}

	private void SetVersionInfo(bool bshow, string text)
	{
		if (!(null == mVersionText))
		{
			if (bshow)
			{
				mVersionText.text = text;
			}
			else
			{
				mVersionText.text = string.Empty;
			}
		}
	}

	public void SetLoginNoticeInfo(string content)
	{
		if (!(null == mNoticeText))
		{
			mNoticeText.text = content;
		}
	}

	private void InitVersionLabelAndNoticeLabel()
	{
		if (!(null == _mainLogin))
		{
			mNoticeText = UEMonoTools.GetComponentInChildrenByName<UILabel>(_mainLogin.gameObject, "NoticeTxt", true);
			mVersionText = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "LocalVer", true);
		}
	}

	static DlgLogin()
	{
		LOGIN_TEXTURE_PATH = "Interface&Atlas&Textures&Texture_BG&Login_logo_ico";
	}
}
