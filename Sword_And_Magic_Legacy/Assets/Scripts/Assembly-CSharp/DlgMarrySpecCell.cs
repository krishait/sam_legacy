using UnityEngine;

public class DlgMarrySpecCell : DlgTabCell
{
	public UITexture TextureBg;

	public GameObject GotNode1;

	public GameObject GotNode2;

	public string mBasePath = "Interface&Atlas&Textures&Texture_Map&";

	private int mWedSpecIndex;

	private string mTexturePath;

	public void SetWedSpecIndex(int index)
	{
		mWedSpecIndex = index;
		if (TextureBg != null)
		{
			mTexturePath = mBasePath + index;
			UEGlobal.GetUIAsset(mTexturePath, TextureLoaded);
		}
	}

	private void TextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			TextureBg.mainTexture = obj as Texture;
		}
	}

	public void Refresh()
	{
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry != null || hostMerry.CoupleInfo != null)
		{
			if (GotNode1 != null)
			{
				GotNode1.SetActive(hostMerry.CoupleInfo.wedding_index == 0);
			}
			if (GotNode2 != null)
			{
				GotNode2.SetActive(hostMerry.CoupleInfo.wedding_index == 1);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (TextureBg != null)
		{
			TextureBg.mainTexture = null;
			UEUITools.ReleaseAsset(mTexturePath, TextureLoaded);
		}
	}
}
