using System;
using UnityEngine;

public class DlgLocalize : MonoBehaviour
{
	public enum Language
	{
		ZH_CN = 0,
		ZH_TW = 1,
		KOREAN = 2,
		EN = 3,
		RUSSIA = 4
	}

	[Serializable]
	public class LableLocalize
	{
		public UILabel label;

		public string key;
	}

	[Serializable]
	public class FontLocalize
	{
		public UILabel label;

		public UIAtlasMan.BitmapFontType fontType;

		public LanguageSetting[] languageSettings;

		public bool UseLanguageSetting()
		{
			return languageSettings != null && languageSettings.Length > 0;
		}

		public LabelSetting GetCustomSetting(Language language)
		{
			if (languageSettings != null)
			{
				for (int i = 0; i < languageSettings.Length; i++)
				{
					if (languageSettings[i] != null && languageSettings[i].language == language)
					{
						return languageSettings[i].labelSetting;
					}
				}
			}
			return null;
		}
	}

	[Serializable]
	public class LanguageSetting
	{
		public Language language;

		public LabelSetting labelSetting;
	}

	[Serializable]
	public class LabelSetting
	{
		public bool enableSetting;

		public bool applyColor;

		public Color labelColor;

		public bool applySize;

		public int fontSize;

		public bool applyEffect;

		public UILabel.Effect effectStyle;

		public Color effectColor;

		public Vector2 effectDistance;

		public bool applySpacing;

		public Vector2 spacing;

		public bool applyfontStyle;

		public FontStyle fontStyle;

		public bool ApplySetting(UILabel label)
		{
			if (label == null)
			{
				return false;
			}
			if (!enableSetting)
			{
				return false;
			}
			if (applyColor)
			{
				label.color = labelColor;
			}
			if (applySize)
			{
				label.fontSize = fontSize;
			}
			if (applyEffect)
			{
				label.effectStyle = effectStyle;
				label.effectColor = effectColor;
				label.effectDistance = effectDistance;
			}
			if (applySpacing)
			{
				label.spacingX = (int)spacing.x;
				label.spacingY = (int)spacing.y;
			}
			if (applyfontStyle)
			{
				label.fontStyle = fontStyle;
			}
			return true;
		}
	}

	public LableLocalize[] StaticLabels;

	public FontLocalize[] BitmapLabels;

	public void Translate(bool reload = false)
	{
		DlgLocalizeMan localizeMan = UIManager.Instance.GetLocalizeMan();
		if (localizeMan == null)
		{
			return;
		}
		if (reload)
		{
			localizeMan.Init();
		}
		if (StaticLabels != null)
		{
			for (int i = 0; i < StaticLabels.Length; i++)
			{
				if (StaticLabels[i] != null && StaticLabels[i].label != null && !string.IsNullOrEmpty(StaticLabels[i].key) && !string.IsNullOrEmpty(StaticLabels[i].key.Trim()))
				{
					StaticLabels[i].label.text = localizeMan.GetString(StaticLabels[i].key.Trim());
				}
			}
		}
		if (BitmapLabels == null)
		{
			return;
		}
		for (int j = 0; j < BitmapLabels.Length; j++)
		{
			if (BitmapLabels[j] == null || !(BitmapLabels[j].label != null) || !BitmapLabels[j].UseLanguageSetting())
			{
				continue;
			}
			LabelSetting globalSetting = localizeMan.GetGlobalSetting(BitmapLabels[j].fontType);
			if (globalSetting != null && globalSetting.ApplySetting(BitmapLabels[j].label))
			{
				BitmapLabels[j].label.bitmapFont = null;
				BitmapLabels[j].label.ambigiousFont = UIAtlasMan.Instance.GetCommonFont();
				LabelSetting customSetting = BitmapLabels[j].GetCustomSetting(localizeMan.GetCurLanguage());
				if (customSetting != null)
				{
					customSetting.ApplySetting(BitmapLabels[j].label);
				}
			}
		}
	}

	public void Clear()
	{
		if (StaticLabels == null)
		{
			return;
		}
		for (int i = 0; i < StaticLabels.Length; i++)
		{
			if (StaticLabels[i] != null && StaticLabels[i].label != null && !string.IsNullOrEmpty(StaticLabels[i].key) && !string.IsNullOrEmpty(StaticLabels[i].key.Trim()))
			{
				StaticLabels[i].label.text = string.Empty;
			}
		}
	}

	public int FindStaticLabel(UILabel label)
	{
		if (StaticLabels != null && label != null)
		{
			for (int i = 0; i < StaticLabels.Length; i++)
			{
				if (StaticLabels[i] != null && StaticLabels[i].label != null && StaticLabels[i].label == label)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public LableLocalize GetStaticLabel(int index)
	{
		if (StaticLabels != null && index >= 0 && index < StaticLabels.Length)
		{
			return StaticLabels[index];
		}
		return null;
	}
}
