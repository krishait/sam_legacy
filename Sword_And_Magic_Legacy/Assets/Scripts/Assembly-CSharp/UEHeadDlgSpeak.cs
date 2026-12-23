using UnityEngine;

public class UEHeadDlgSpeak : UEHeadDlgBase
{
	private DlgBgLabel mDlgLabel;

	private float mKeepTime = 5f;

	private float mDeltaTime;

	public UEHeadDlgSpeak(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		mDlgLabel = lableMan.CreateDlgLabel();
		mDlgObj = mDlgLabel.gameObject;
	}

	public void Speak(string str, int chatSkinID = -1)
	{
		mDeltaTime = 0f;
		string text = ChangeToRichText(str);
		mDlgLabel.SetText(text);
		if (mDlgLabel._bg != null && chatSkinID > 0)
		{
			UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
			if (userChatSkin != null)
			{
				CHAT_SKIN_CONFIG config = userChatSkin.GetConfig(chatSkinID);
				if (config != null)
				{
					string iconName = UIUtility.GetIconName((uint)config.skin_path1);
					UEUITools.SetSpriteName(mDlgLabel._bg as UISprite, iconName);
				}
			}
		}
		HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Speak, true);
	}

	public override void Tick()
	{
		base.Tick();
		if (IsShow())
		{
			mDeltaTime += Time.deltaTime;
			if (mDeltaTime >= mKeepTime)
			{
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Speak, false);
				mDeltaTime = 0f;
			}
		}
	}

	public override float GetHeight()
	{
		return mDlgLabel.GetHeight();
	}

	public override void clear()
	{
		base.clear();
		mDlgLabel.SetText(string.Empty);
	}

	private string ChangeToRichText(string text)
	{
		string text2 = text;
		if (HeadDlgMan.emotionNames != null)
		{
			for (int i = 0; i < HeadDlgMan.emotionNames.Count; i++)
			{
				if (!string.IsNullOrEmpty(HeadDlgMan.emotionNames[i]))
				{
					string text3 = GetText(HeadDlgMan.emotionNames[i]);
					if (!string.IsNullOrEmpty(text3) && text2.Contains(text3))
					{
						string linkText = GetLinkText(HeadDlgMan.emotionNames[i]);
						text2 = text2.Replace(text3, linkText);
					}
				}
			}
		}
		return text2;
	}

	private string GetText(string inputstr)
	{
		if (inputstr != null)
		{
			return UEEmotionItem.ChangeShowFomat(inputstr);
		}
		return null;
	}

	private string GetLinkText(string inputstr)
	{
		return "*#img=" + inputstr + "#*";
	}
}
