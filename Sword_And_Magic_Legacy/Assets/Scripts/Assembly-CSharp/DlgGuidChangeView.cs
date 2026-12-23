using UnityEngine;

public class DlgGuidChangeView : DlgPanel
{
	public static string LOGIN_TEXTURE_PATH_2_5D = "Interface&Atlas&Textures&Texture_Guid&guid_viewchange_pic25D";

	public static string LOGIN_TEXTURE_PATH_3D = "Interface&Atlas&Textures&Texture_Guid&guid_viewchange_pic3D";

	public DlgSimpleTabView _Tab;

	public UITexture Pic2_5;

	public UITexture Pic3;

	public override void OnInit()
	{
		base.OnInit();
		_Tab.Init(SelectCell);
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
		_Tab.UpdateView();
		if (null != Pic2_5 && null == Pic2_5.mainTexture)
		{
			UEGlobal.GetUIAsset(LOGIN_TEXTURE_PATH_2_5D, OnTextureLoaded2_5D);
		}
		if (null != Pic3 && null == Pic3.mainTexture)
		{
			UEGlobal.GetUIAsset(LOGIN_TEXTURE_PATH_3D, OnTextureLoaded3D);
		}
	}

	private void OnTextureLoaded2_5D(string str, object obj)
	{
		if (obj != null && null != Pic2_5)
		{
			Pic2_5.mainTexture = obj as Texture;
		}
	}

	private void OnTextureLoaded3D(string str, object obj)
	{
		if (obj != null && null != Pic3)
		{
			Pic3.mainTexture = obj as Texture;
		}
	}

	private void SelectCell(DlgGridCell cell, int index)
	{
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
		if (uEGameCamCtrl != null)
		{
			if (index == 0)
			{
				uEGameCamCtrl.Set2DMode(true);
				Close();
			}
			else
			{
				uEGameCamCtrl.Set2DMode(false);
				Close();
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (null != Pic2_5)
		{
			Pic2_5.mainTexture = null;
			UEUITools.ReleaseAsset(LOGIN_TEXTURE_PATH_2_5D, OnTextureLoaded2_5D);
		}
		if (null != Pic3)
		{
			Pic3.mainTexture = null;
			UEUITools.ReleaseAsset(LOGIN_TEXTURE_PATH_3D, OnTextureLoaded3D);
		}
	}
}
