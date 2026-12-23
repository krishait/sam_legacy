using UnityEngine;

public class DlgCampReveal : DlgPanel
{
	public UITexture MapTexture;

	public DlgButton HelpBtn;

	private string MapPath;

	private UECampBattleMan campBattleMan;

	public override void OnInit()
	{
		base.OnInit();
		SetMapTexture();
		campBattleMan = UEGlobal.GetCampBattleMan();
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(OnHelpBtnClick);
		}
	}

	private void SetMapTexture()
	{
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (insanceConf == null)
		{
			return;
		}
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(clientSpecialConf.CampSceneId);
			if (instanceInfo != null && MapTexture != null)
			{
				MapPath = "Interface&Atlas&Textures&Texture_Map&" + instanceInfo.mapPath;
				UEGlobal.GetUIAsset(MapPath, TextureLoaded);
			}
		}
	}

	private void TextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			MapTexture.mainTexture = obj as Texture;
		}
	}

	public override void Close()
	{
		base.Close();
		UEUITools.ReleaseAsset(MapPath, TextureLoaded);
	}

	private void OnHelpBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCampBattleInfo>();
	}
}
