using System;
using UnityEngine;

public class DlgMarriageInfoSingle : DlgPanel
{
	[Serializable]
	public class CellStateSetting
	{
		public DlgContainer Node;

		public void Hide()
		{
			if (Node != null)
			{
				Node.gameObject.SetActive(false);
			}
		}

		public void Show()
		{
			if (Node != null && !Node.gameObject.activeSelf)
			{
				Node.gameObject.SetActive(true);
				UEUITools.PlayTween(Node, 1);
			}
		}
	}

	public DlgSimpleTabView TabView;

	public CellStateSetting[] Nodes;

	public string Path1;

	public string Path2;

	public string Path3;

	public UITexture Texture1;

	public UITexture Texture2;

	public UITexture Texture3;

	public override void OnInit()
	{
		base.OnInit();
		if (TabView != null)
		{
			TabView.Init(TabSelect);
			TabView.UpdateView(0);
		}
		if (Texture1 != null)
		{
			UEGlobal.GetUIAsset(Path1, TextureLoaded1);
		}
		if (Texture2 != null)
		{
			UEGlobal.GetUIAsset(Path2, TextureLoaded2);
		}
		if (Texture3 != null)
		{
			UEGlobal.GetUIAsset(Path3, TextureLoaded3);
		}
	}

	private void TextureLoaded1(string str, object obj)
	{
		if (obj != null)
		{
			Texture1.mainTexture = obj as Texture;
		}
	}

	private void TextureLoaded2(string str, object obj)
	{
		if (obj != null)
		{
			Texture2.mainTexture = obj as Texture;
		}
	}

	private void TextureLoaded3(string str, object obj)
	{
		if (obj != null)
		{
			Texture3.mainTexture = obj as Texture;
		}
	}

	private void TabSelect(DlgGridCell cell, int index)
	{
		if (Nodes == null)
		{
			return;
		}
		for (int i = 0; i < Nodes.Length; i++)
		{
			if (Nodes[i] != null)
			{
				if (i == index)
				{
					Nodes[i].Show();
				}
				else
				{
					Nodes[i].Hide();
				}
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (Texture1 != null)
		{
			Texture1.mainTexture = null;
			UEUITools.ReleaseAsset(Path1, TextureLoaded1);
		}
		if (Texture2 != null)
		{
			Texture2.mainTexture = null;
			UEUITools.ReleaseAsset(Path2, TextureLoaded2);
		}
		if (Texture3 != null)
		{
			Texture3.mainTexture = null;
			UEUITools.ReleaseAsset(Path3, TextureLoaded3);
		}
	}
}
