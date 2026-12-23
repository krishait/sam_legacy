using UnityEngine;

public class DlgPlayerTransform : DlgPanel
{
	public UITexture BgTexture;

	public DlgButton AwardInfo_Btn;

	public DlgButton ExchangeGoTo_Btn;

	public DlgButton Register_Btn;

	public DlgButton Cancel_Btn;

	public string BgPath = "Interface&Atlas&Textures&Texture_Activity&PlayerTransform_01";

	public int LinkOpId;

	public override void OnInit()
	{
		base.OnInit();
		if (Register_Btn != null)
		{
			Register_Btn.SetOnClickCallback(OnRegisterButtonClickCallback);
		}
		if (Cancel_Btn != null)
		{
			Cancel_Btn.SetOnClickCallback(OnCancelButtonClickCallback);
		}
		if (AwardInfo_Btn != null)
		{
			AwardInfo_Btn.SetOnClickCallback(OnAwardInfoBtnClick);
		}
		if (ExchangeGoTo_Btn != null)
		{
			ExchangeGoTo_Btn.SetOnClickCallback(OnExchangeBtnClick);
		}
		if (null != BgTexture)
		{
			UEGlobal.GetUIAsset(BgPath, BgTextureLoaded, true);
		}
		ReFreshRegisterState();
	}

	private void BgTextureLoaded(string str, object obj)
	{
		if (obj != null && BgTexture != null)
		{
			BgTexture.mainTexture = obj as Texture;
		}
	}

	private bool IsPlayerTransformCanRegister()
	{
		UEActivityMan activityMan = UEGlobal.GetActivityMan();
		if (activityMan != null)
		{
			UEActivity activityByType = activityMan.GetActivityByType(ACTIVITY_TYPE.ACTIVITY_PLAYERTRANSFORM);
			if (activityByType != null && (activityByType.GetActivityOpenState() == ACTIVITY_OPEN_STATE.LOCK || activityByType.GetActivityOpenState() == ACTIVITY_OPEN_STATE.FINISH))
			{
				return false;
			}
		}
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		ReFreshRegisterState();
	}

	public void ReFreshRegisterState()
	{
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		bool flag = false;
		if (playerTransformMan != null)
		{
			flag = playerTransformMan.GetPlayerTransformState() == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister;
		}
		if (IsPlayerTransformCanRegister())
		{
			if (Register_Btn != null)
			{
				Register_Btn.gameObject.SetActive(flag);
			}
			if (Cancel_Btn != null)
			{
				Cancel_Btn.gameObject.SetActive(!flag);
			}
		}
		else
		{
			if (Register_Btn != null)
			{
				Register_Btn.gameObject.SetActive(false);
			}
			if (Cancel_Btn != null)
			{
				Cancel_Btn.gameObject.SetActive(false);
			}
		}
	}

	private void OnRegisterButtonClickCallback()
	{
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		if (playerTransformMan != null && playerTransformMan.GetPlayerTransformState() == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
		{
			playerTransformMan.PlayerTransformRegister();
		}
	}

	private void OnCancelButtonClickCallback()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("GENERAL_CANCEL"), string.Empty, CancelPlayerTransform);
	}

	private void CancelPlayerTransform(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
			if (playerTransformMan != null)
			{
				playerTransformMan.CancelRegister();
			}
		}
	}

	private void OnAwardInfoBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgPlayerTransformAward>();
	}

	private void OnExchangeBtnClick()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(LinkOpId, string.Empty);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (BgTexture != null)
		{
			BgTexture.mainTexture = null;
			UEUITools.ReleaseAsset(BgPath, BgTextureLoaded);
		}
	}
}
