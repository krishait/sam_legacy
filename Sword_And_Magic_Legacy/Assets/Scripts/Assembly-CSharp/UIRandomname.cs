using System.Collections.Generic;
using System.Text;
using UEEngine;
using UnityEngine;

internal class UIRandomname
{
	private static List<string> maleNames = new List<string>();

	private static List<string> femaleNames = new List<string>();

	private static List<string> neuterNames = new List<string>();

	private const string maleNamePath = "Config&Language&male_names";

	private const string femaleNamePath = "Config&Language&female_names";

	private const string neuterNamePath = "Config&Language&neuter_names";

	private const int NAME_GEN_METHOD_NUM = 6;

	private static float[] randomMaleNameWeight = new float[6];

	private static float[] randomFemaleNameWeight = new float[6];

	private static bool isFirstInit = true;

	private static LANGUAGE lastLanguage = LANGUAGE.def;

	private static void RenameInit()
	{
		lastLanguage = (UELanguage.Get() != null) ? UELanguage.Get().GetCurLanguage() : LANGUAGE.en;
		maleNames.Clear();
		femaleNames.Clear();
		neuterNames.Clear();

		string localizeFilePath = (UELanguage.Get() != null) ? UELanguage.Get().GetLocalizeFilePath("Config&Language&male_names") : "Config&Language&en_male_names";
		LoadNames(maleNames, localizeFilePath);
		if (maleNames.Count == 0)
		{
			LoadNames(maleNames, "Config&Language&en_male_names");
		}

		localizeFilePath = (UELanguage.Get() != null) ? UELanguage.Get().GetLocalizeFilePath("Config&Language&female_names") : "Config&Language&en_female_names";
		LoadNames(femaleNames, localizeFilePath);
		if (femaleNames.Count == 0)
		{
			LoadNames(femaleNames, "Config&Language&en_female_names");
		}

		localizeFilePath = (UELanguage.Get() != null) ? UELanguage.Get().GetLocalizeFilePath("Config&Language&neuter_names") : "Config&Language&en_neuter_names";
		LoadNames(neuterNames, localizeFilePath);
		if (neuterNames.Count == 0)
		{
			LoadNames(neuterNames, "Config&Language&en_neuter_names");
		}

		// Hardcoded fallback pool to ensure lists are never empty
		if (maleNames.Count == 0)
		{
			maleNames.AddRange(new string[] { "Aldor", "Ace", "Aed", "Ain", "Alf", "Art", "Ash", "Avis", "Baron", "Blade", "Cole", "Dain", "Drake", "Finn", "Gale", "Hawk", "Jace", "Kane", "Leon", "Nash", "Rex", "Rune", "Sage", "Thor", "Vale", "Wolf", "Zack" });
		}
		if (femaleNames.Count == 0)
		{
			femaleNames.AddRange(new string[] { "Ada", "Aja", "Ala", "Ali", "Ame", "Amy", "Ana", "Ann", "Aria", "Dawn", "Elsa", "Faye", "Gwen", "Iris", "Jade", "Luna", "Maya", "Nora", "Rose", "Tara", "Vera", "Zara" });
		}
		if (neuterNames.Count == 0)
		{
			neuterNames.AddRange(new string[] { "Lorrain", "Edwina", "Enid", "Erica", "Esther", "Eudora", "Hazel", "Heloise", "Hermosa", "Hadara", "Storm", "Frost", "Shadow", "Flame", "Star", "Moon", "Sky" });
		}

		int[] pDiscreateValues = new int[6]
		{
			maleNames.Count,
			neuterNames.Count,
			maleNames.Count * neuterNames.Count,
			maleNames.Count * neuterNames.Count,
			maleNames.Count * Mathf.Max(1, neuterNames.Count - 1),
			maleNames.Count * Mathf.Max(1, neuterNames.Count - 1)
		};
		DistributeProbFunction(randomMaleNameWeight, pDiscreateValues, 6);

		int[] pDiscreateValues2 = new int[6]
		{
			femaleNames.Count,
			neuterNames.Count,
			femaleNames.Count * neuterNames.Count,
			femaleNames.Count * neuterNames.Count,
			femaleNames.Count * Mathf.Max(1, neuterNames.Count - 1),
			femaleNames.Count * Mathf.Max(1, neuterNames.Count - 1)
		};
		DistributeProbFunction(randomFemaleNameWeight, pDiscreateValues2, 6);
		isFirstInit = false;
	}

	private static void DistributeProbFunction(float[] pWeights, int[] pDiscreateValues, int iValueNum)
	{
		int num = 0;
		for (int i = 0; i < iValueNum; i++)
		{
			num += pDiscreateValues[i];
		}
		if (num <= 0)
		{
			for (int k = 0; k < iValueNum; k++)
			{
				pWeights[k] = (float)(k + 1) / (float)iValueNum;
			}
			return;
		}
		pWeights[0] = (float)pDiscreateValues[0] / (float)num;
		for (int j = 1; j < iValueNum - 1; j++)
		{
			pWeights[j] = pWeights[j - 1] + (float)pDiscreateValues[j] / (float)num;
		}
		pWeights[iValueNum - 1] = 1f;
	}

	private static void LoadNames(List<string> nameList, string filePath)
	{
		string text = null;
		TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(filePath) as TextAsset;
		if (textAsset != null && textAsset.bytes != null && textAsset.bytes.Length > 0)
		{
			UETextFile uETextFile = new UETextFile(Encoding.UTF8);
			if (uETextFile.OpenRead(textAsset.bytes))
			{
				do
				{
					if (!string.IsNullOrEmpty(text))
					{
						string trimmed = text.Trim();
						if (!string.IsNullOrEmpty(trimmed))
						{
							nameList.Add(trimmed);
						}
					}
					text = uETextFile.Reader.ReadLine();
				}
				while (text != null);
			}
			uETextFile.Close();
		}
		UEEngineRoot.ResMgr.ReleaseAsset(filePath, true);
	}

	public static string GetRandomName()
	{
		LANGUAGE curLang = (UELanguage.Get() != null) ? UELanguage.Get().GetCurLanguage() : LANGUAGE.en;
		if (isFirstInit || curLang != lastLanguage || maleNames.Count == 0 || femaleNames.Count == 0 || neuterNames.Count == 0)
		{
			RenameInit();
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return string.Empty;
		}
		string strName = string.Empty;
		float num = Random.Range(0f, 1f);
		int iRuleIndex = 0;
		for (int i = 0; i < 6; i++)
		{
			if (hostPlayer.Gender == 0)
			{
				if (num <= randomMaleNameWeight[i])
				{
					iRuleIndex = i;
					break;
				}
			}
			else if (num <= randomFemaleNameWeight[i])
			{
				iRuleIndex = i;
				break;
			}
		}
		RandomName(iRuleIndex, (hostPlayer.Gender != 0) ? femaleNames : maleNames, ref strName);
		return strName;
	}

	public static void RandomName(int iRuleIndex, List<string> vecNames, ref string strName)
	{
		if (vecNames == null || vecNames.Count == 0)
		{
			vecNames = maleNames;
		}
		if (neuterNames == null || neuterNames.Count == 0)
		{
			neuterNames = new List<string> { "Lorrain", "Edwina", "Enid", "Erica" };
		}

		int attempts = 0;
		const int MAX_ATTEMPTS = 50;
		do
		{
			attempts++;
			if (attempts >= MAX_ATTEMPTS)
			{
				strName = ((vecNames.Count > 0) ? vecNames[Random.Range(0, vecNames.Count)] : "Hero") + Random.Range(10, 999);
				break;
			}

			switch (iRuleIndex)
			{
			default:
				strName = vecNames[Random.Range(0, vecNames.Count)];
				break;
			case 0:
				strName = vecNames[Random.Range(0, vecNames.Count)];
				break;
			case 1:
				strName = neuterNames[Random.Range(0, neuterNames.Count)];
				break;
			case 2:
				strName = vecNames[Random.Range(0, vecNames.Count)] + neuterNames[Random.Range(0, neuterNames.Count)];
				break;
			case 3:
				strName = neuterNames[Random.Range(0, neuterNames.Count)] + vecNames[Random.Range(0, vecNames.Count)];
				break;
			case 4:
			{
				if (vecNames.Count < 2)
				{
					strName = (vecNames.Count > 0) ? vecNames[0] : "Hero";
					break;
				}
				int num3 = Random.Range(0, vecNames.Count);
				int num4 = Random.Range(0, vecNames.Count);
				int subAttempts = 0;
				while (num3 == num4 && subAttempts++ < 10)
				{
					num4 = Random.Range(0, vecNames.Count);
				}
				strName = vecNames[num3] + vecNames[num4];
				break;
			}
			case 5:
			{
				if (neuterNames.Count < 2)
				{
					strName = (neuterNames.Count > 0) ? neuterNames[0] : "Storm";
					break;
				}
				int num = Random.Range(0, neuterNames.Count);
				int num2 = Random.Range(0, neuterNames.Count);
				int subAttempts = 0;
				while (num == num2 && subAttempts++ < 10)
				{
					num2 = Random.Range(0, neuterNames.Count);
				}
				strName = neuterNames[num] + neuterNames[num2];
				break;
			}
			}
		}
		while (strName.Length > 16 || strName.Length > UEDistrictConf.GetMaxNameLen() || !UEGlobal.CheckNameBadWords(strName));
	}
}
