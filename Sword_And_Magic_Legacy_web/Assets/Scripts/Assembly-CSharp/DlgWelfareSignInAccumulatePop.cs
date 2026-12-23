using UnityEngine;

public class DlgWelfareSignInAccumulatePop : DlgPanel
{
	public DlgButton buyBtn;

	public UITexture bgTexture;

	public string bgPath = "Interface&Atlas&Textures&Texture_Welfare&welfare_activity_58_North";

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null && bgTexture != null)
		{
			bgTexture.mainTexture = obj as Texture;
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		UEGlobal.GetUIAsset(bgPath, MapTextureLoaded);
		buyBtn.SetOnClickCallback(ActionGoToChargeDlg);
	}

	private void ActionGoToChargeDlg()
	{
		DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
		if (dlgChargeMain != null)
		{
			dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
		}
		Close();
	}
}
