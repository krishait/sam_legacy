using System.Collections.Generic;
using UEEngine;

public class SkillKeywordPairMan
{
	public class KeywordValue
	{
		public delegate float DelegateSkillKeyword(string arg1, string arg2, string arg3);

		public DelegateSkillKeyword skillDelegate;

		public string arg1;

		public string arg2;

		public string arg3;

		public KeywordValue(DelegateSkillKeyword skillDelegate, string arg1, string arg2, string arg3)
		{
			this.skillDelegate = skillDelegate;
			this.arg1 = arg1;
			this.arg2 = arg2;
			this.arg3 = arg3;
		}

		public float CallDelegate()
		{
			if (skillDelegate != null)
			{
				return skillDelegate(arg1, arg2, arg3);
			}
			return -1f;
		}
	}

	private Dictionary<string, KeywordValue> mKeywordDic;

	public SkillKeywordPairMan()
	{
		mKeywordDic = new Dictionary<string, KeywordValue>();
		SkillKeywordPairConfig.RegisterKeywordPair(this);
	}

	public void Register(string keyword, KeywordValue.DelegateSkillKeyword keywordDelegate)
	{
		mKeywordDic.Add(keyword, new KeywordValue(keywordDelegate, null, null, null));
	}

	public string ReplaceKeyword(string exp)
	{
		string text = exp;
		Dictionary<string, KeywordValue>.Enumerator enumerator = mKeywordDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string key = enumerator.Current.Key;
			KeywordValue value3;
			if (key.EndsWith("()"))
			{
				string value = key.Substring(0, key.Length - 2);
				KeywordValue value2;
				if (!exp.Contains(value) || !mKeywordDic.TryGetValue(key, out value2))
				{
					continue;
				}
				while (text.Contains(value))
				{
					int num = text.IndexOf(value, 0, text.Length);
					int num2 = text.IndexOf("(", num, text.Length - num);
					int num3 = text.IndexOf(")", num, text.Length - num);
					string text2 = text.Substring(num2, num3 - num2 + 1);
					string oldValue = text.Substring(num, num3 - num + 1);
					text2 = text2.TrimStart('(');
					text2 = text2.TrimEnd(')');
					string[] array = text2.Split(',');
					if (array != null && array.Length > 0)
					{
						for (int i = 0; i < array.Length; i++)
						{
							switch (i)
							{
							case 0:
								value2.arg1 = array[i];
								break;
							case 1:
								value2.arg2 = array[i];
								break;
							case 2:
								value2.arg3 = array[i];
								break;
							default:
								UELogMan.LogError("Params count is more than 3!");
								break;
							}
						}
					}
					else
					{
						UELogMan.LogError("No param!");
					}
					text = text.Replace(oldValue, value2.CallDelegate().ToString());
				}
			}
			else if (exp.Contains(key) && mKeywordDic.TryGetValue(key, out value3))
			{
				text = text.Replace(key, value3.CallDelegate().ToString());
			}
		}
		return text;
	}
}
