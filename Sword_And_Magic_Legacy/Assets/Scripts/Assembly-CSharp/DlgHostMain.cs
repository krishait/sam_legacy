using System;
using UEEngine;
using UnityEngine;

public class DlgHostMain : DlgPanel
{
	public enum HostTabType
	{
		Player = 0,
		HomeLand = 1,
		GameSetting = 2,
		GameNotic = 3
	}

	public DlgTabView _tabView;

	public DlgButton TakePhoto;

	public DlgButton FAQView_Btn;

	public DlgButton FaceBook_Btn;

	private int TAB_MAX = 4;

	private DlgPanel[] childs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (TakePhoto != null)
		{
			if (SDKMan.GetInstance().CanShare())
			{
				TakePhoto.gameObject.SetActive(true);
				TakePhoto.SetOnClickCallback(OnTakePhotoClicked);
			}
			else
			{
				TakePhoto.gameObject.SetActive(false);
			}
		}
		if (UEDistrictConf.IsShowClientSupportContent())
		{
			if (FaceBook_Btn != null)
			{
				FaceBook_Btn.SetOnClickCallback(OnFaceBookBtnClick);
			}
			if (FAQView_Btn != null)
			{
				FAQView_Btn.SetOnClickCallback(OnFAQViewBtnClick);
			}
		}
		else
		{
			if (FaceBook_Btn != null)
			{
				FaceBook_Btn.gameObject.SetActive(false);
			}
			if (FAQView_Btn != null)
			{
				FAQView_Btn.gameObject.SetActive(false);
			}
		}
		childs = new DlgPanel[TAB_MAX];
		_tabView.Init(TAB_MAX, OnTabCellCreate, OnTabCellSelect);
		_tabView.UpdateView(0);
	}

	private void OnTabCellCreate(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (dlgTabCell != null)
		{
			switch (index)
			{
			case 0:
				dlgTabCell.Init(UEGlobal.GetString("HOST_TAB1"));
				break;
			case 1:
				dlgTabCell.Init(UEGlobal.GetString("HOST_TAB2"));
				break;
			case 2:
				dlgTabCell.Init(UEGlobal.GetString("HOST_TAB3"));
				break;
			case 3:
				dlgTabCell.Init(UEGlobal.GetString("HOST_TAB4"));
				break;
			}
		}
	}

	public void TabSelect(int index)
	{
		if (_tabView != null)
		{
			_tabView.SelectCell(index);
		}
	}

	private void OnTabCellSelect(DlgGridCell item, int index)
	{
		for (int i = 0; i < childs.Length; i++)
		{
			if (index != i && childs[i] != null)
			{
				childs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgHostInfo>();
			break;
		case 1:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgHomeInfo>();
			break;
		case 2:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgGameSettingMain>();
			break;
		case 3:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgGameNotice>();
			break;
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < childs.Length; i++)
		{
			if (childs[i] != null)
			{
				childs[i].Close();
			}
		}
	}

	public void OnTakePhotoClicked()
	{
		DlgSharePictures dlgSharePictures = UEGlobal.GetUIMan().OpenDialog<DlgSharePictures>();
		if (dlgSharePictures != null)
		{
			dlgSharePictures.CaptureMainCamera();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		childs = null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && _tabView != null)
		{
			_tabView.SelectCell(result);
		}
	}

	private void OnFaceBookBtnClick()
	{
		if (!UEDistrictConf.IsShowClientSupportContent())
		{
			return;
		}
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			string faceBook37Game_Url = clientSpecialConf.FaceBook37Game_Url;
			if (!string.IsNullOrEmpty(faceBook37Game_Url))
			{
				UEUtility.OpenUrl(faceBook37Game_Url);
			}
		}
	}

	private void OnFAQViewBtnClick()
	{
		UESession session = UEGlobal.GetSession();
		SDKMan sDKMan = UnityEngine.Object.FindAnyObjectByType<SDKMan>();
		if (session != null && sDKMan != null)
		{
			// sam_v3 /game/sso turns the game token into a site session and opens the cabinet
			// (links: Tools > Server & Platform Config Editor, SiteSsoPath / SiteCabinetPath).
			string arg = GameGoogleLogin.SiteLink(GameGoogleLogin.SSO_PATH);
			string arg2 = Uri.EscapeDataString(session.AccountID ?? "");
			string arg3 = Uri.EscapeDataString(sDKMan.token ?? "");
			string url = string.Format("{0}?AccountID={1}&token={2}&next={3}", arg, arg2, arg3, Uri.EscapeDataString(GameGoogleLogin.CABINET_PATH));
			if (UEDistrictConf.IsShowClientSupportContent() && UEGlobal.GetClientSpecialConf() != null)
			{
				UELogMan.LogMsg("Opening player cabinet with token auth (in-game webview)");
				SamWebView.Open(url);
			}
		}
		else
		{
			UELogMan.LogError("Cannot open FAQ: Session or SDK is null");
		}
	}
}
