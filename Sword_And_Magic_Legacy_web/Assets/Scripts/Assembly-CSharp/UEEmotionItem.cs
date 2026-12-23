using System;

public class UEEmotionItem : UEEditItemBase
{
	public const string CHAT_INPUT_EMOTION_FORMAT = "[{0}]";

	public const string CHAT_EMOTION_START = "*#img=";

	public const string CHAT_EMOTION_END = "#*";

	private string mIndexStr;

	public string emotion;

	public override string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				name = ChangeShowFomat(value);
			}
			emotion = value;
		}
	}

	public UEEmotionItem()
		: base(UEEditItemType.Emotion)
	{
	}

	public override string GetText()
	{
		return "*#img=" + emotion + "#*";
	}

	public override void DoLink()
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public static string ChangeShowFomat(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		string[] array = str.Split('_');
		if (array != null && array.Length > 0)
		{
			return string.Format("[{0}]", UEGlobal.GetString("CHAT_EMOTION_" + array[0].ToUpper()));
		}
		return string.Format("[{0}]", str);
	}

	public static string ReplaceEmotionMark(string str)
	{
		string text = str;
		string value = "*#img=";
		string text2 = "#*";
		int startIndex = 0;
		int num = -1;
		int num2 = -1;
		do
		{
			num = text.IndexOf(value, startIndex);
			if (num >= 0)
			{
				num2 = text.IndexOf(text2, num);
			}
			if (num >= 0 && num2 > num)
			{
				string text3 = text.Substring(num, num2 - num + text2.Length);
				string text4 = null;
				if (!string.IsNullOrEmpty(text3))
				{
					int length = "*#img=".Length;
					text4 = text3.Substring("*#img=".Length, text3.Length - "*#img=".Length - "#*".Length);
					text4 = ChangeShowFomat(text4);
				}
				if (!string.IsNullOrEmpty(text4))
				{
					text = text.Replace(text3, text4);
					startIndex = num + text4.Length;
				}
				else
				{
					startIndex = num + text3.Length;
				}
			}
			else
			{
				num = -1;
			}
		}
		while (num >= 0);
		return text;
	}
}
