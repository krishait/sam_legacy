using UEEngine;
using UnityEngine;

public class DlgHostRename : DlgPanel
{
	public UIInput _newName;

	public DlgButton _btnOK;

	public DlgButton _randomName;

	public UITexture _loginLogo;

	public UITexture TopBg;

	public string TopBgPath = "Interface&Atlas&Textures&Texture_BG&Rename_Bg";

	private string mRandomNameMark;

	public override void OnInit()
	{
		SDKMan.GetInstance().LineSequentialEvent("NICKNAME_S", "INFLOW_SEQUENTIAL");
		base.OnInit();
		if (_btnOK != null)
		{
			_btnOK.SetOnClickCallback(OnClickOK);
		}
		if (_newName != null)
		{
			_newName.characterLimit = UEDistrictConf.GetMaxNameLen();
		}
		if (_randomName != null)
		{
			if (UEDistrictConf.IsEnableRadomName())
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null)
				{
					UEC2SDlv.GetRandomRoleName(hostPlayer.CID, (byte)hostPlayer.Gender);
				}
				_randomName.SetOnClickCallback(OnCommandRandomName);
				mRandomNameMark = GetRandomName();
				if (_newName != null)
				{
					_newName.value = mRandomNameMark;
				}
			}
			else
			{
				_randomName.gameObject.SetActive(false);
			}
		}
		if (null != _loginLogo && null == _loginLogo.mainTexture)
		{
			UEGlobal.GetUIAsset(DlgLogin.LOGIN_TEXTURE_PATH, OnTextureLoaded);
		}
		if (null != TopBg && null == TopBg.mainTexture)
		{
			UEGlobal.GetUIAsset(TopBgPath, MapTextureLoaded);
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && null != _loginLogo)
		{
			_loginLogo.mainTexture = obj as Texture;
		}
	}

	private void OnCommandRandomName()
	{
		if (_newName != null)
		{
			mRandomNameMark = GetRandomName();
			_newName.value = mRandomNameMark;
		}
	}

	private void OnClickOK()
	{
		if (_newName != null)
		{
			string text = UEUITools.RemoveNewLine(_newName.value);
			if (string.IsNullOrEmpty(text))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EMPTY_NAME"));
			}
			else if (_newName.label != null && _newName.label.printedSize.x <= 0.01f)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME_INVISIBLE"));
			}
			else if (text.Length <= 1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOLITTLE_NAME"));
			}
			else if (text.Length > UEDistrictConf.GetMaxNameLen())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOLONG_NAME"));
			}
			else if (UEGlobal.CheckNameBadWords(text))
			{
				bool random = string.Compare(mRandomNameMark, text) == 0;
				UEC2SCmd.UEGSC2SRename(text, random);
				UELogMan.LogError("send changname");
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME"));
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (null != _loginLogo)
		{
			_loginLogo.mainTexture = null;
			UEUITools.ReleaseAsset(DlgLogin.LOGIN_TEXTURE_PATH, OnTextureLoaded);
		}
		if (TopBg != null)
		{
			TopBg.mainTexture = null;
			UEUITools.ReleaseAsset(TopBgPath, MapTextureLoaded);
		}
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			TopBg.mainTexture = obj as Texture;
		}
	}

	private string GetRandomName()
	{
		UEGame game = UEGlobal.GetGame();
		if (game != null && game.CacheRoleName != null && game.CacheRoleName.Count > 0)
		{
			string text = game.CacheRoleName.Dequeue();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return UIRandomname.GetRandomName();
	}
}
