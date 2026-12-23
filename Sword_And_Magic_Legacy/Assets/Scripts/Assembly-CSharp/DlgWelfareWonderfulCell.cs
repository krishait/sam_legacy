using UnityEngine;

public class DlgWelfareWonderfulCell : DlgScrollCell
{
	public UITexture bgTexture;

	public UILabel title1;

	public UILabel title2;

	private UIDataWonderfulActivity data;

	private void InitEmpty()
	{
		if (title1 != null)
		{
			title1.text = string.Empty;
		}
		if (title2 != null)
		{
			title2.text = string.Empty;
		}
		if (bgTexture != null)
		{
			bgTexture.mainTexture = null;
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && bgTexture != null)
		{
			bgTexture.mainTexture = obj as Texture;
		}
	}

	public void InitCell(UIDataWonderfulActivity info)
	{
		data = info;
		if (data != null)
		{
			if (title1 != null)
			{
				title1.text = data.title1;
			}
			if (title2 != null)
			{
				title2.text = data.title2;
			}
			if (bgTexture != null && bgTexture.mainTexture == null && !string.IsNullOrEmpty(data.texturePath))
			{
				UEGlobal.GetUIAsset(data.texturePath, OnTextureLoaded);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (bgTexture != null && data != null && !string.IsNullOrEmpty(data.texturePath))
		{
			UEUITools.ReleaseAsset(data.texturePath, OnTextureLoaded);
			bgTexture.mainTexture = null;
		}
	}
}
