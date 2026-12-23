using UnityEngine;

public class UEScreenshotUI : MonoBehaviour
{
	public UILabel DescLabel;

	public UITexture Tex;

	public Camera CurCamera;

	public UILabel NameLabel;

	public UISprite ProSp;

	public UILabel IdLabel;

	public GameObject PowerNode;

	public UILabel PowerLabel;

	public UILabel ServerNameLabel;

	public UITexture CodeText;

	public string CodePath;

	public void Init()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (IdLabel != null)
			{
				IdLabel.text = hostPlayer.CID.ToString();
			}
			if (NameLabel != null)
			{
				NameLabel.text = hostPlayer.Name;
			}
			if (ProSp != null)
			{
				UEUITools.SetSpriteName(ProSp, UEPlayerUtil.GetProfIcon(hostPlayer.Profession));
			}
			if (PowerLabel != null)
			{
				PowerLabel.text = hostPlayer.FightPower.ToString();
			}
			if (ServerNameLabel != null)
			{
				ServerNameLabel.text = UEGlobal.GetHostPlayerServerName();
			}
			if (CodeText != null && !string.IsNullOrEmpty(CodePath))
			{
				UEGlobal.GetUIAsset(CodePath, CodeTextureLoaded);
			}
		}
	}

	private void CodeTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			CodeText.mainTexture = obj as Texture;
		}
	}

	public void ShowPower(bool show)
	{
		if (PowerNode != null)
		{
			PowerNode.SetActive(show);
		}
	}

	public void SetTexture(Texture2D curTex)
	{
		if (Tex != null)
		{
			Tex.mainTexture = curTex;
			Tex.width = curTex.width;
			Tex.height = curTex.height;
		}
	}

	public void SetShareText(string str)
	{
		if (DescLabel != null)
		{
			DescLabel.text = str;
		}
	}

	public void Clear()
	{
		if (Tex != null)
		{
			Tex.mainTexture = null;
		}
	}
}
