using System;
using UEEngine;
using UnityEngine;

public class DlgLocalizeMan
{
	private StringsMap mStaticLableMap;

	private StringsMap mLocalizeConf;

	private DlgLocalize.LabelSetting[] mGlobalSettings;

	private DlgLocalize.Language mCurLanguage;

	public DlgLocalizeMan()
	{
		mStaticLableMap = new StringsMap();
		mLocalizeConf = new StringsMap();
		mGlobalSettings = new DlgLocalize.LabelSetting[2];
	}

	public bool Init()
	{
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&static_label");
		if (!mStaticLableMap.LoadData(localizeFilePath))
		{
			UELogMan.LogError("file load error! path=" + localizeFilePath);
			return false;
		}
		if (!mLocalizeConf.LoadData("Config&Language&localize_conf"))
		{
			UELogMan.LogError("localize_conf load error!");
			return false;
		}
		string text = mLocalizeConf.GetString("CUR_LANGUAGE");
		mCurLanguage = (DlgLocalize.Language)Enum.Parse(typeof(DlgLocalize.Language), text);
		for (int i = 0; i < mGlobalSettings.Length; i++)
		{
			mGlobalSettings[i] = new DlgLocalize.LabelSetting();
			UIAtlasMan.BitmapFontType bitmapFontType = (UIAtlasMan.BitmapFontType)i;
			string text2 = text + "_" + bitmapFontType.ToString().ToUpper();
			mGlobalSettings[i].enableSetting = CommonUtility.GetBool(mLocalizeConf.GetString(text2 + "_ENABLE_SETTING"));
			mGlobalSettings[i].applyColor = CommonUtility.GetBool(mLocalizeConf.GetString(text2 + "_COLOR_APPLY"));
			mGlobalSettings[i].applySize = CommonUtility.GetBool(mLocalizeConf.GetString(text2 + "_SIZE_APPLY"));
			mGlobalSettings[i].applyEffect = CommonUtility.GetBool(mLocalizeConf.GetString(text2 + "_EFFECT_APPLY"));
			mGlobalSettings[i].applySpacing = CommonUtility.GetBool(mLocalizeConf.GetString(text2 + "_SPACING_APPLY"));
			mGlobalSettings[i].applyfontStyle = CommonUtility.GetBool(mLocalizeConf.GetString(text2 + "_FONT_STYLE_APPLY"));
			mGlobalSettings[i].labelColor = UEUITools.CovertStringToColor(mLocalizeConf.GetString(text2 + "_COLOR"));
			mGlobalSettings[i].fontSize = CommonUtility.GetInt(mLocalizeConf.GetString(text2 + "_SIZE"));
			string value = mLocalizeConf.GetString(text2 + "_EFFECT");
			mGlobalSettings[i].effectStyle = (UILabel.Effect)Enum.Parse(typeof(UILabel.Effect), value);
			mGlobalSettings[i].effectColor = UEUITools.CovertStringToColor(mLocalizeConf.GetString(text2 + "_EFFECT_COLOR"));
			mGlobalSettings[i].effectDistance = CommonUtility.GetVector(mLocalizeConf.GetString(text2 + "_EFFECT_DISTANCE"));
			mGlobalSettings[i].spacing = CommonUtility.GetVector(mLocalizeConf.GetString(text2 + "_SPACING"));
			string value2 = mLocalizeConf.GetString(text2 + "_FONT_STYLE");
			mGlobalSettings[i].fontStyle = (FontStyle)Enum.Parse(typeof(FontStyle), value2);
		}
		return true;
	}

	public string GetString(string key)
	{
		string result = null;
		if (mStaticLableMap != null)
		{
			result = mStaticLableMap.GetString(key);
			result = UEUITools.GetTextByPlatfrom(result);
		}
		return result;
	}

	public DlgLocalize.LabelSetting GetGlobalSetting(UIAtlasMan.BitmapFontType fontType)
	{
		if (mGlobalSettings != null && fontType >= UIAtlasMan.BitmapFontType.number1 && (int)fontType < mGlobalSettings.Length)
		{
			return mGlobalSettings[(int)fontType];
		}
		return null;
	}

	public DlgLocalize.Language GetCurLanguage()
	{
		return mCurLanguage;
	}
}
