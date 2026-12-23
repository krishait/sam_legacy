using System;
using System.Collections.Generic;
using System.IO;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using System.Text;
using UEEngine;
using UnityEngine;

public class UELanguage
{
#if UNITY_WEBGL && !UNITY_EDITOR
	[DllImport("__Internal")]
	private static extern void SamWeb_SetLanguage(string lang);

	[DllImport("__Internal")]
	private static extern string SamWeb_GetLanguage();
#endif

	private LANGUAGE mCurLanguage = LANGUAGE.zhcn;

	private List<LANGUAGE> mLstSupportLanguage = new List<LANGUAGE>();

	private bool mSelectionLoaded;

	private static UELanguage mInstance;

	private const string LANGUAGE_SELECTION_KEY = "LanguageSelect";

	public static UELanguage Get()
	{
		return mInstance;
	}

	public List<LANGUAGE> GetSupportLanguages()
	{
		return mLstSupportLanguage;
	}

	private static string GetLanguageSaveFilePath()
	{
		try
		{
			string path = UEEngineRoot.PersistentDataPath;
			if (string.IsNullOrEmpty(path))
			{
				path = Application.persistentDataPath;
			}
			if (!string.IsNullOrEmpty(path))
			{
				return Path.Combine(path, "selected_language.txt");
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("GetLanguageSaveFilePath error: " + ex.Message);
		}
		return null;
	}

	public LANGUAGE GetCurLanguage()
	{
		if (!mSelectionLoaded)
		{
			string value = null;
#if UNITY_WEBGL && !UNITY_EDITOR
			try
			{
				value = SamWeb_GetLanguage();
			}
			catch (Exception ex)
			{
				UELogMan.LogError("SamWeb_GetLanguage error: " + ex.Message);
			}
#endif
			string saveFile = GetLanguageSaveFilePath();
			if (string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(saveFile) && File.Exists(saveFile))
			{
				try
				{
					value = File.ReadAllText(saveFile, Encoding.UTF8).Trim();
				}
				catch (Exception ex)
				{
					UELogMan.LogError("Failed to read language save file: " + ex.Message);
				}
			}
			if (string.IsNullOrEmpty(value))
			{
				value = PlayerPrefs.GetString(LANGUAGE_SELECTION_KEY);
			}
			if (string.IsNullOrEmpty(value))
			{
				mCurLanguage = LANGUAGE.def;
			}
			else
			{
				try
				{
					mCurLanguage = (LANGUAGE)Enum.Parse(typeof(LANGUAGE), value);
				}
				catch (Exception ex)
				{
					mCurLanguage = LANGUAGE.def;
					UELogMan.LogError(ex.ToString() + "\n");
				}
			}
#if UNITY_WEBGL && !UNITY_EDITOR
			if (mCurLanguage == LANGUAGE.def && UEDistrictConf.IsMultiLanguage() && UEPlatform.Platform.SkipUpdate)
			{
				mCurLanguage = GetDefaultWebLanguage();
			}
#endif
			mSelectionLoaded = true;
		}
		return mCurLanguage;
	}

	private static LANGUAGE GetDefaultWebLanguage()
	{
		switch (Application.systemLanguage)
		{
		case SystemLanguage.Russian:
		case SystemLanguage.Ukrainian:
		case SystemLanguage.Belarusian:
			return LANGUAGE.ru;
		case SystemLanguage.ChineseSimplified:
		case SystemLanguage.Chinese:
			return LANGUAGE.zhcn;
		case SystemLanguage.ChineseTraditional:
			return LANGUAGE.zhtw;
		case SystemLanguage.Thai:
			return LANGUAGE.th;
		case SystemLanguage.Indonesian:
			return LANGUAGE.id;
		default:
			return LANGUAGE.en;
		}
	}

	public void SetCurLanguage(LANGUAGE lan)
	{
		mCurLanguage = lan;
		if (!mSelectionLoaded)
		{
			mSelectionLoaded = true;
		}
		PlayerPrefs.SetString(LANGUAGE_SELECTION_KEY, mCurLanguage.ToString());
		PlayerPrefs.Save();
#if UNITY_WEBGL && !UNITY_EDITOR
		try
		{
			SamWeb_SetLanguage(mCurLanguage.ToString());
		}
		catch (Exception ex)
		{
			UELogMan.LogError("SamWeb_SetLanguage error: " + ex.Message);
		}
#endif

		string saveFile = GetLanguageSaveFilePath();
#if !UNITY_WEBGL || UNITY_EDITOR
		if (!string.IsNullOrEmpty(saveFile))
		{
			try
			{
				using (FileStream fs = new FileStream(saveFile, FileMode.Create, FileAccess.Write, FileShare.None))
				using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
				{
					sw.Write(mCurLanguage.ToString());
					sw.Flush();
					fs.Flush(true);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogError("Failed to write language save file: " + ex.Message);
			}
		}
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
				if (activity != null)
				{
					string pkgName = activity.Call<string>("getPackageName");
					string[] prefNames = new string[] { pkgName, pkgName + ".v2.playerprefs" };
					for (int i = 0; i < prefNames.Length; i++)
					{
						try
						{
							using (AndroidJavaObject sp = activity.Call<AndroidJavaObject>("getSharedPreferences", prefNames[i], 0))
							{
								if (sp != null)
								{
									using (AndroidJavaObject editor = sp.Call<AndroidJavaObject>("edit"))
									{
										if (editor != null)
										{
											editor.Call<AndroidJavaObject>("putString", LANGUAGE_SELECTION_KEY, mCurLanguage.ToString());
											editor.Call<bool>("commit");
										}
									}
								}
							}
						}
						catch {}
					}
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Android JNI commit error: " + ex.Message);
		}
#endif
	}

	public bool LoadSupportLanguageList(string filePath)
	{
		bool flag = false;
		mLstSupportLanguage.Clear();
		UEEditTextFile uEEditTextFile = new UEEditTextFile(Encoding.UTF8);
		if (uEEditTextFile.OpenRead(filePath))
		{
			string text = uEEditTextFile.Reader.ReadToEnd();
			string[] array = text.Split(new string[2] { "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length < 1)
			{
				uEEditTextFile.Close();
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					try
					{
						mLstSupportLanguage.Add((LANGUAGE)Enum.Parse(typeof(LANGUAGE), array[i]));
					}
					catch (Exception ex)
					{
						UELogMan.LogError(ex.ToString() + "\n");
					}
				}
			}
			uEEditTextFile.Close();
			flag = mLstSupportLanguage.Count > 0;
		}
		else
		{
			uEEditTextFile.Close();
		}
		if (!flag)
		{
			mLstSupportLanguage = UEDistrictConf.GetSupportLanguageList();
			flag = true;
		}
		return flag;
	}

	public string GetLocalizeFilePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return string.Empty;
		}
		if (GetCurLanguage() != LANGUAGE.def)
		{
			string folder = string.Empty;
			string file = string.Empty;
			string spliter = string.Empty;
			UEEngineFileUtil.SplitPathName(path, ref folder, ref file, ref spliter);
			path = folder + spliter + GetCurLanguage().ToString() + "_" + file;
		}
		return path;
	}

	public string GetLanguageName(LANGUAGE lan)
	{
		string result = string.Empty;
		switch (lan)
		{
		case LANGUAGE.def:
			result = string.Empty;
			break;
		case LANGUAGE.zhcn:
			result = "简体中文";
			break;
		case LANGUAGE.zhtw:
			result = "繁体中文";
			break;
		case LANGUAGE.ar:
			result = "عربية\u200e لغة";
			break;
		case LANGUAGE.th:
			result = "ภาษาไทย";
			break;
		case LANGUAGE.id:
			result = "Bahasa Indonesia";
			break;
		case LANGUAGE.en:
			result = "English";
			break;
		case LANGUAGE.ru:
			result = "Русский";
			break;
		}
		return result;
	}

	public string GetTitleText(LANGUAGE lan)
	{
		string result = string.Empty;
		switch (lan)
		{
		case LANGUAGE.def:
			result = string.Empty;
			break;
		case LANGUAGE.zhcn:
			result = "请选择游戏语言";
			break;
		case LANGUAGE.zhtw:
			result = "請選擇遊戲語言";
			break;
		case LANGUAGE.ar:
			result = "الرجاء اختيار لغة اللعبة";
			break;
		case LANGUAGE.th:
			result = "โปรดเล\u0e37อกภาษา";
			break;
		case LANGUAGE.id:
			result = "Silahkan pilih bahasa";
			break;
		case LANGUAGE.en:
			result = "Please select language";
			break;
		case LANGUAGE.ru:
			result = "Пожалуйста, выберите Игра язык";
			break;
		}
		return result;
	}

	public string GetOKText(LANGUAGE lan)
	{
		string result = string.Empty;
		switch (lan)
		{
		case LANGUAGE.def:
			result = string.Empty;
			break;
		case LANGUAGE.zhcn:
			result = "确定";
			break;
		case LANGUAGE.zhtw:
			result = "確定";
			break;
		case LANGUAGE.ar:
			result = "\u00a0تأكيد";
			break;
		case LANGUAGE.th:
			result = "การย\u0e37นย\u0e31น";
			break;
		case LANGUAGE.id:
			result = "menentukan";
			break;
		case LANGUAGE.en:
			result = "OK";
			break;
		case LANGUAGE.ru:
			result = "Выбрать";
			break;
		}
		return result;
	}

	public string GetTipText(LANGUAGE lan)
	{
		string result = string.Empty;
		switch (lan)
		{
		case LANGUAGE.def:
			result = string.Empty;
			break;
		case LANGUAGE.zhcn:
			result = "如果想更换语言，请卸载后重新安装应用。";
			break;
		case LANGUAGE.zhtw:
			result = "如果想更換語言請卸載後重新安裝應用。";
			break;
		case LANGUAGE.ar:
			result = "إذا كنت تريد استبدال لغة يرجى إلغاء تثبيت وإعادة تثبيت التطبيق";
			break;
		case LANGUAGE.th:
			result = "เม\u0e37\u0e48อเล\u0e37อกภาษาไปแล\u0e49ว หากค\u0e38ณต\u0e49องการเปล\u0e35\u0e48ยนภาษาอ\u0e35กคร\u0e31\u0e49ง ต\u0e49องลบเกมลงใหม\u0e48";
			break;
		case LANGUAGE.id:
			result = "Jika sudah memilih tapi ingin mengganti dengan bahasa yang lain, silahkan install ulang kembali.";
			break;
		case LANGUAGE.en:
			result = "When already choose language but want to change language again, please re-install.";
			break;
		case LANGUAGE.ru:
			result = "Если хотите изменить язык, пожалуйста переустановие игру";
			break;
		}
		return result;
	}

	public bool IsCurLanguageLocalizeFilePath(string filepath)
	{
		if (string.IsNullOrEmpty(filepath))
		{
			return false;
		}
		if (GetCurLanguage() != LANGUAGE.def)
		{
			string folder = string.Empty;
			string file = string.Empty;
			string spliter = string.Empty;
			UEEngineFileUtil.SplitPathName(filepath, ref folder, ref file, ref spliter);
			if (file.StartsWith(GetCurLanguage().ToString()))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public bool IsMultiLanguageFileName(string filename)
	{
		if (string.IsNullOrEmpty(filename))
		{
			return false;
		}
		for (int i = 1; i <= 7; i++)
		{
			LANGUAGE lANGUAGE = (LANGUAGE)i;
			string value = lANGUAGE.ToString();
			if (filename.StartsWith(value))
			{
				return true;
			}
		}
		return false;
	}

	static UELanguage()
	{
		mInstance = new UELanguage();
	}
}
