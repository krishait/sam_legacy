using System.Text.RegularExpressions;

public class DlgRegisterAccount : DlgPanel
{
	private const uint REGISTER_TIMEOUT_CNT = 10000u;

	private const uint ACCOUNT_LEN_MIN = 6u;

	private const uint ACCOUNT_LEN_MAX = 20u;

	private const uint PWD_LEN_MIN = 6u;

	private const uint PWD_LEN_MAX = 20u;

	private const string ACCOUNT_REG_EXPRESSION = "^\\w+$";

	private const string PWD_REG_EXPRESSION = "^\\w+$";

	private const string EMAIL_REG_EXPRESSION = "^([a-zA-Z0-9_-])+@([a-zA-Z0-9_-])+(.[a-zA-Z0-9_-])";

	public UIInput _iptAccount;

	public UIInput _iptPassword1;

	public UIInput _iptPassword2;

	public UIInput _iptEmailAddr;

	public DlgButton _btnRegister;

	public override void OnInit()
	{
		base.OnInit();
		if (_btnRegister != null)
		{
			_btnRegister.SetOnClickCallback(OnRegisterButtonClick);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		ClearInfo();
		EnableOperate(true);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	protected override void Tick()
	{
		base.Tick();
	}

	private void ClearInfo()
	{
		if (_iptAccount != null)
		{
			_iptAccount.value = string.Empty;
		}
		if (_iptPassword1 != null)
		{
			_iptPassword1.value = string.Empty;
		}
		if (_iptPassword2 != null)
		{
			_iptPassword2.value = string.Empty;
		}
		if (_iptEmailAddr != null)
		{
			_iptEmailAddr.value = string.Empty;
		}
	}

	private void EnableOperate(bool enable)
	{
		if (_iptAccount != null)
		{
			_iptAccount.enabled = enable;
		}
		if (_iptPassword1 != null)
		{
			_iptPassword1.enabled = enable;
		}
		if (_iptPassword2 != null)
		{
			_iptPassword2.enabled = enable;
		}
		if (_iptEmailAddr != null)
		{
			_iptEmailAddr.enabled = enable;
		}
		if (_btnRegister != null)
		{
			_btnRegister.enabled = enable;
		}
	}

	public static bool IsValidUserName(string username)
	{
		if (string.IsNullOrEmpty(username) || (long)username.Length < 6L || (long)username.Length > 20L)
		{
			return false;
		}
		return Regex.IsMatch(username, "^\\w+$");
	}

	public static bool IsValidPassword(string pwd)
	{
		if (string.IsNullOrEmpty(pwd) || pwd.Length < 6 || pwd.Length > 72)
		{
			return false;
		}
		return true;
	}

	private bool IsValidEmailAddr(string emailaddr)
	{
		if (string.IsNullOrEmpty(emailaddr))
		{
			return false;
		}
		return Regex.IsMatch(emailaddr, "^([a-zA-Z0-9_-])+@([a-zA-Z0-9_-])+(.[a-zA-Z0-9_-])");
	}

	public void OnRegisterButtonClick()
	{
		string username = ((!(_iptAccount != null)) ? null : _iptAccount.value);
		if (!IsValidUserName(username))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AU_REG_USERNAME_INVALID"));
			return;
		}
		string text = ((!(_iptPassword1 != null)) ? null : _iptPassword1.value);
		if (!IsValidPassword(text))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AU_REG_PASSWORD_INVALID"));
			return;
		}
		string text2 = ((!(_iptPassword2 != null)) ? null : _iptPassword2.value);
		if (string.IsNullOrEmpty(text2) || string.Compare(text, text2) != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AU_REG_PASSWORD_DIFFERENT"));
			return;
		}
		string text3 = ((!(_iptEmailAddr != null)) ? null : _iptEmailAddr.value);
		if (!IsValidEmailAddr(text3))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AU_REG_EMAIL_INVALID"));
			return;
		}
		SDKSouthEast sDKSouthEast = SDKMan.GetInstance() as SDKSouthEast;
		if (!(sDKSouthEast != null))
		{
			return;
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		EnableOperate(false);
		sDKSouthEast.SelfChannelRegisterAsync(username, text, text3, (uint num) =>
		{
			EnableOperate(true);
			if (num == 0)
			{
				DlgLogin dialog = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
				if ((bool)dialog)
				{
					dialog.SetUserNamePwd(username, text);
				}
				Close();
			}
			else
			{
				NotifyLoginError(num);
			}
		});
#else
		uint num = sDKSouthEast.SelfChannelRegister(username, text, text3);
		if (num == 0)
		{
			DlgLogin dialog = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
			if ((bool)dialog)
			{
				dialog.SetUserNamePwd(username, text);
			}
			Close();
		}
		else
		{
			NotifyLoginError(num);
		}
#endif
	}

	private void NotifyLoginError(uint retcode)
	{
		string msg = UEGlobal.GetString("AU_ERROR_SYSTEM");
		switch (retcode)
		{
		case 1041001u:
			msg = UEGlobal.GetString("AU_REG_USERNAME_CONFLICT");
			break;
		case 1041002u:
			msg = UEGlobal.GetString("AU_REG_USERNAME_INVALID");
			break;
		case 1041003u:
			msg = UEGlobal.GetString("AU_REG_PASSWORD_INVALID");
			break;
		case 1041005u:
			msg = UEGlobal.GetString("AU_REG_EMAIL_INVALID");
			break;
		}
		UEGlobal.ShowNotify(msg);
	}
}
