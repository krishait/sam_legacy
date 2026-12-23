using System;
using UEEngine;
using UnityEngine;

public class DlgNewsBase : DlgPanel
{
	public UITexture Texture1;

	public UITexture Texture2;

	public UITexture Texture3;

	public UITexture Texture4;

	public UITexture Texture5;

	public DlgScrollTextView DescTextView;

	public DlgButton Button1;

	public UILabel ButtonText1;

	public DlgButton Button2;

	public UILabel ButtonText2;

	public DlgButton Button3;

	public UILabel ButtonText3;

	public DlgButton Button4;

	public UILabel ButtonText4;

	public DlgButton Button5;

	public UILabel ButtonText5;

	public UILabel[] CommonLabel = new UILabel[20];

	private UIDataWhatsNew mWhatsNew;

	public void InitActivity(UIDataWhatsNew whatsnew)
	{
		mWhatsNew = whatsnew;
		if (mWhatsNew != null)
		{
			OnInitActivity();
		}
	}

	protected virtual void OnInitActivity()
	{
		if (mWhatsNew != null)
		{
			SetTexture(Texture1, mWhatsNew.Texture1);
			SetTexture(Texture2, mWhatsNew.Texture2);
			SetTexture(Texture3, mWhatsNew.Texture3);
			SetTexture(Texture4, mWhatsNew.Texture4);
			SetTexture(Texture5, mWhatsNew.Texture5);
			if (null != DescTextView)
			{
				DescTextView.SetText(mWhatsNew.desc);
			}
			SetButton(Button1, OnClickButton1, ButtonText1, mWhatsNew.buttonText1);
			SetButton(Button2, OnClickButton2, ButtonText2, mWhatsNew.buttonText2);
			SetButton(Button3, OnClickButton3, ButtonText3, mWhatsNew.buttonText3);
			SetButton(Button4, OnClickButton4, ButtonText4, mWhatsNew.buttonText4);
			SetButton(Button5, OnClickButton5, ButtonText5, mWhatsNew.buttonText5);
			for (int i = 0; i < 20; i++)
			{
				SetCommonText(CommonLabel[i], mWhatsNew.commondesc[i]);
			}
		}
	}

	private void SetTexture(UITexture texture, string pathname)
	{
		if (!(null == texture) && !(texture.mainTexture != null) && !string.IsNullOrEmpty(pathname))
		{
			Action<string, object> callback = null;
			if (texture == Texture1)
			{
				callback = OnTextureLoaded1;
			}
			else if (texture == Texture2)
			{
				callback = OnTextureLoaded2;
			}
			else if (texture == Texture3)
			{
				callback = OnTextureLoaded3;
			}
			else if (texture == Texture4)
			{
				callback = OnTextureLoaded4;
			}
			else if (texture == Texture5)
			{
				callback = OnTextureLoaded5;
			}
			UEGlobal.GetUIAsset(pathname, callback);
		}
	}

	private void ClearTexture()
	{
		if (mWhatsNew != null)
		{
			if (Texture1 != null)
			{
				UEUITools.ReleaseAsset(mWhatsNew.Texture1, OnTextureLoaded1);
				Texture1.mainTexture = null;
			}
			if (Texture2 != null)
			{
				UEUITools.ReleaseAsset(mWhatsNew.Texture2, OnTextureLoaded2);
				Texture2.mainTexture = null;
			}
			if (Texture3 != null)
			{
				UEUITools.ReleaseAsset(mWhatsNew.Texture3, OnTextureLoaded3);
				Texture3.mainTexture = null;
			}
			if (Texture4 != null)
			{
				UEUITools.ReleaseAsset(mWhatsNew.Texture4, OnTextureLoaded4);
				Texture4.mainTexture = null;
			}
			if (Texture5 != null)
			{
				UEUITools.ReleaseAsset(mWhatsNew.Texture5, OnTextureLoaded5);
				Texture5.mainTexture = null;
			}
		}
	}

	private void SetButton(DlgButton button, DlgButton.ButtonDelegate callback, UILabel buttontext, string text)
	{
		if (null != button)
		{
			button.SetOnClickCallback(callback);
		}
		if (null != buttontext)
		{
			buttontext.text = text;
		}
	}

	private void SetCommonText(UILabel label, string text)
	{
		if (!(null == label))
		{
			label.text = text;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		ClearTexture();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ClearTexture();
		mWhatsNew = null;
		CommonLabel = null;
	}

	private void OnClickButton1()
	{
		if (mWhatsNew != null)
		{
			UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
			if (linkOperateMan != null)
			{
				linkOperateMan.LinkOperate(mWhatsNew.button1, string.Empty);
			}
		}
	}

	private void OnClickButton2()
	{
		if (mWhatsNew != null)
		{
			UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
			if (linkOperateMan != null)
			{
				linkOperateMan.LinkOperate(mWhatsNew.button2, string.Empty);
			}
		}
	}

	private void OnClickButton3()
	{
		if (mWhatsNew != null)
		{
			UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
			if (linkOperateMan != null)
			{
				linkOperateMan.LinkOperate(mWhatsNew.button3, string.Empty);
			}
		}
	}

	private void OnClickButton4()
	{
		if (mWhatsNew != null)
		{
			UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
			if (linkOperateMan != null)
			{
				linkOperateMan.LinkOperate(mWhatsNew.button4, string.Empty);
			}
		}
	}

	private void OnClickButton5()
	{
		if (mWhatsNew != null)
		{
			UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
			if (linkOperateMan != null)
			{
				linkOperateMan.LinkOperate(mWhatsNew.button5, string.Empty);
			}
		}
	}

	private void OnTextureLoaded1(string str, object obj)
	{
		if (obj == null)
		{
			UELogMan.LogError("DlgNewsBase-OnTextureLoaded1 load texture error obj == null: " + str);
		}
		else if (Texture1 != null)
		{
			Texture1.mainTexture = obj as Texture;
		}
	}

	private void OnTextureLoaded2(string str, object obj)
	{
		if (obj == null)
		{
			UELogMan.LogError("DlgNewsBase-OnTextureLoaded2 load texture error obj == null: " + str);
		}
		else if (Texture2 != null)
		{
			Texture2.mainTexture = obj as Texture;
		}
	}

	private void OnTextureLoaded3(string str, object obj)
	{
		if (obj == null)
		{
			UELogMan.LogError("DlgNewsBase-OnTextureLoaded3 load texture error obj == null: " + str);
		}
		else if (Texture3 != null)
		{
			Texture3.mainTexture = obj as Texture;
		}
	}

	private void OnTextureLoaded4(string str, object obj)
	{
		if (obj == null)
		{
			UELogMan.LogError("DlgNewsBase-OnTextureLoaded4 load texture error obj == null: " + str);
		}
		else if (Texture4 != null)
		{
			Texture4.mainTexture = obj as Texture;
		}
	}

	private void OnTextureLoaded5(string str, object obj)
	{
		if (obj == null)
		{
			UELogMan.LogError("DlgNewsBase-OnTextureLoaded5 load texture error obj == null: " + str);
		}
		else if (Texture5 != null)
		{
			Texture5.mainTexture = obj as Texture;
		}
	}
}
