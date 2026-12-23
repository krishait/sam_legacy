using System;
using System.Text;
using UEEngine;
using UnityEngine;

namespace UEPlatform
{
	public class Platform
	{
		public static string DEBUG_CONFIG_FILE;

		public static bool UseDebugSet;

		public static PLATFORM_TYPE CurPlatform;

		public static string VersionServerUrl;

		public static string VersionServerPort;

		public static string UpdateServerUrl;

		public static string UpdateServerPort;

		public static string SecondUpdateServerUrl;

		public static string SecondUpdateServerPort;

		public static GAME_ID GameID;

		public static string ServerListUrl;

		public static string ServerListPort;

		public static string JYMFFileName;

		public static bool SkipUpdate;

		public static bool SkipAccessServerList;

		public static string SelfAURegisterUrl;

		public static string SelfAULoginUrl;

		public static bool ForceNoSDK;

		public static bool UseUDP;

		public static RES_LOAD_TYPE CurResLoadType;

		public static bool ShowLoadDebugLog;

		public static int MaxBundleLoadCount;

		public static int MaxAssetLoadCount;

		public static float DelayTimeToCreate;

		public static bool EnableVoice;

		public static bool EnableUIAdapterOnPC;

		public static LOG_TYPE LogType;

		public static bool LogStackTrace;

		public static bool SoundMute;

		public static int DefaultLine;

		public static bool IgnoreVersionCheck;

		public static bool iPhoneXScreenTest;

		public static bool ForcePhone;

		public static bool ForcePad;

		public static string api_topup_url;

		public static string[] ApiDomains;

		public static string[] CdnDomains;

		public static string[] SiteUrls;

		public static string[] VoiceUrls;

		private static bool sHasExplicitApiDomainsInDebug;

		private static bool sHasExplicitCdnDomainsInDebug;

		public static void LoadDebugInfo()
		{
			sHasExplicitApiDomainsInDebug = false;
			sHasExplicitCdnDomainsInDebug = false;
			UEEditTextFile uEEditTextFile = new UEEditTextFile(Encoding.UTF8);
			if (uEEditTextFile.OpenRead(DEBUG_CONFIG_FILE))
			{
				UseDebugSet = true;
				string[] array = uEEditTextFile.Reader.ReadToEnd().Split(new string[2] { "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
				if (array == null || array.Length < 1)
				{
					uEEditTextFile.Close();
				}
				for (int i = 0; i < array.Length; i++)
				{
					SetDebugInfo(array[i]);
				}
				uEEditTextFile.Close();
				if (!sHasExplicitApiDomainsInDebug && !string.IsNullOrEmpty(VersionServerUrl))
				{
					ApiDomains = new string[] { VersionServerUrl };
				}
				if (!sHasExplicitCdnDomainsInDebug)
				{
					if (!string.IsNullOrEmpty(UpdateServerUrl) && !string.IsNullOrEmpty(SecondUpdateServerUrl) && !string.Equals(UpdateServerUrl, SecondUpdateServerUrl, StringComparison.OrdinalIgnoreCase))
					{
						CdnDomains = new string[] { UpdateServerUrl, SecondUpdateServerUrl };
					}
					else if (!string.IsNullOrEmpty(UpdateServerUrl))
					{
						CdnDomains = new string[] { UpdateServerUrl };
					}
				}
				ServerChannelManager.ReloadFromConfig();
			}
			else
			{
				uEEditTextFile.Close();
			}
		}

		private static string[] ParseDomainList(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return new string[0];
			string cleaned = raw.Replace("\"", string.Empty);
			return cleaned.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		}

		private static bool SetDebugInfo(string line)
		{
			int num = line.IndexOf(":");
			if (num == -1)
			{
				return false;
			}
			string[] array = new string[2]
			{
				line.Substring(0, num),
				line.Substring(num + 1).Replace(" ", string.Empty)
			};
			if (array == null || array.Length <= 1)
			{
				return false;
			}
			switch (array[0])
			{
			case "UseDebugSet":
				// Claude: debug mode switch from the config editor (file present + "UseDebugSet: false" = debug off)
				UseDebugSet = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "Platform":
				CurPlatform = (PLATFORM_TYPE)UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			case "ApiDomains":
				ApiDomains = ParseDomainList(array[1]);
				sHasExplicitApiDomainsInDebug = true;
				break;
			case "CdnDomains":
				CdnDomains = ParseDomainList(array[1]);
				sHasExplicitCdnDomainsInDebug = true;
				break;
			case "SiteUrls":
				SiteUrls = ParseDomainList(array[1]);
				break;
			case "VoiceUrls":
				VoiceUrls = ParseDomainList(array[1]);
				break;
			case "VersionServerUrl":
				VersionServerUrl = array[1].Replace("\"", string.Empty);
				break;
			case "VersionServerPort":
				VersionServerPort = array[1];
				break;
			case "UpdateServerUrl":
				UpdateServerUrl = array[1].Replace("\"", string.Empty);
				break;
			case "UpdateServerPort":
				UpdateServerPort = array[1];
				break;
			case "SecondUpdateServerUrl":
				SecondUpdateServerUrl = array[1].Replace("\"", string.Empty);
				break;
			case "SecondUpdateServerPort":
				SecondUpdateServerPort = array[1];
				break;
			case "ServerListUrl":
				ServerListUrl = array[1].Replace("\"", string.Empty);
				break;
			case "ServerListPort":
				ServerListPort = array[1].Replace("\"", string.Empty);
				break;
			case "SelfAURegisterUrl":
				SelfAURegisterUrl = array[1].Replace("\"", string.Empty);
				break;
			case "SelfAULoginUrl":
				SelfAULoginUrl = array[1].Replace("\"", string.Empty);
				break;
			case "SkipUpdate":
				SkipUpdate = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "CurResLoadType":
				CurResLoadType = (RES_LOAD_TYPE)UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			case "ShowLoadDebugLog":
				ShowLoadDebugLog = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "LogType":
				LogType = (LOG_TYPE)UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			case "LogStackTrace":
				LogStackTrace = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "SoundMute":
				SoundMute = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "DefaultLine":
				DefaultLine = UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			case "IgnoreVersionCheck":
				IgnoreVersionCheck = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "GameID":
				GameID = (GAME_ID)UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			case "MaxBundleLoadCount":
				MaxBundleLoadCount = UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			case "MaxAssetLoadCount":
				MaxAssetLoadCount = UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			case "DelayTimeToCreate":
				DelayTimeToCreate = UEEditTextFile.ParseValueByStr<float>(array[1]);
				break;
			case "EnableVoice":
				EnableVoice = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "EnableUIAdapterOnPC":
				EnableUIAdapterOnPC = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "JYMFFileName":
				JYMFFileName = array[1];
				break;
			case "SkipAccessServerList":
				SkipAccessServerList = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "ForceNoSDK":
				ForceNoSDK = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "UseUDP":
				UseUDP = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "iPhoneXScreenTest":
				iPhoneXScreenTest = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "ForcePhone":
				ForcePhone = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "ForcePad":
				ForcePad = UEEditTextFile.ParseValueByStr<bool>(array[1]);
				break;
			case "GameVersion":
				UEGame.gameVersion = (uint)UEEditTextFile.ParseValueByStr<int>(array[1]);
				break;
			}
			return true;
		}

		public static int CalcGeneralSettingLevel()
		{
			try
			{
#if UNITY_EDITOR || !UNITY_ANDROID
				return 2;
#else
				return CalcAndroidLevel();
#endif
			}
			catch
			{
				return 2;
			}
		}

		public static int CalcAndroidLevel()
		{
			try
			{
				if (CalcMemoryLv() == SETTING_LEVEL.LEVEL_LOW)
				{
					UELogMan.LogMsg("CalcAndroidLevel: 0");
					return 0;
				}
				switch (CalcCpuLv())
				{
				case SETTING_LEVEL.LEVEL_HIGH:
					UELogMan.LogMsg("CalcAndroidLevel: 2");
					return 2;
				case SETTING_LEVEL.LEVEL_MIDDLE:
					if (GetPPILv() != SETTING_LEVEL.LEVEL_LOW)
					{
						UELogMan.LogMsg("CalcAndroidLevel: 1");
						return 1;
					}
					break;
				}
			}
			catch {}
			UELogMan.LogMsg("CalcAndroidLevel fallback: 2");
			return 2;
		}

		public static SETTING_LEVEL CalcMemoryLv()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return SETTING_LEVEL.LEVEL_HIGH;
#else
			try
			{
				SETTING_LEVEL result = ((SystemInfo.systemMemorySize >= 1000) ? ((SystemInfo.systemMemorySize < 2000) ? SETTING_LEVEL.LEVEL_MIDDLE : SETTING_LEVEL.LEVEL_HIGH) : SETTING_LEVEL.LEVEL_LOW);
				UELogMan.LogMsg("CalcMemory : " + SystemInfo.systemMemorySize);
				return result;
			}
			catch
			{
				return SETTING_LEVEL.LEVEL_HIGH;
			}
#endif
		}

		public static SETTING_LEVEL CalcCpuLv()
		{
			try
			{
				if (SystemInfo.processorFrequency > 2000)
				{
					return SETTING_LEVEL.LEVEL_HIGH;
				}
				if (SystemInfo.processorFrequency >= 1200)
				{
					return SETTING_LEVEL.LEVEL_MIDDLE;
				}
				if (SystemInfo.processorFrequency > 0)
				{
					return SETTING_LEVEL.LEVEL_LOW;
				}
			}
			catch {}
			return SETTING_LEVEL.LEVEL_HIGH;
		}

		public static float GetClockSpeed()
		{
			float result = 1.4f;
			string processorType = SystemInfo.processorType;
			int num = processorType.IndexOf("@");
			if (num == -1 || num + 1 >= processorType.Length)
			{
				UELogMan.LogMsg("ClockSpeed calc error: " + SystemInfo.processorType + " size: " + result);
				return result;
			}
			processorType = processorType.Substring(num + 1).Replace("GHz", string.Empty);
			processorType = processorType.Trim(UEEngineFileUtil.CharTrim);
			float.TryParse(processorType, out result);
			UELogMan.LogMsg("ClockSpeed: " + SystemInfo.processorType + " size: " + result);
			return result;
		}

		public static SETTING_LEVEL GetPPILv()
		{
			int num = Screen.currentResolution.height * Screen.currentResolution.width;
			int num2 = 2073600;
			int num3 = 921600;
			if (num > num2)
			{
				return SETTING_LEVEL.LEVEL_LOW;
			}
			if (num > num3)
			{
				return SETTING_LEVEL.LEVEL_MIDDLE;
			}
			return SETTING_LEVEL.LEVEL_HIGH;
		}

		static Platform()
		{
			DEBUG_CONFIG_FILE = UEEngineRoot.PersistentDataPath + "/debugconf.txt";
			UseDebugSet = false;
			CurPlatform = PLATFORM_TYPE.PLATFORM_ANDROID;
			ApiDomains = SecurityConfig.ApiDomains;
			CdnDomains = SecurityConfig.CdnDomains;
			SiteUrls = SecurityConfig.SiteUrls;
			VoiceUrls = SecurityConfig.VoiceUrls;
			string primaryApi = (ApiDomains != null && ApiDomains.Length > 0) ? ApiDomains[0] : string.Empty;
			string primaryCdn = (CdnDomains != null && CdnDomains.Length > 0) ? CdnDomains[0] : primaryApi;
			string secondCdn = (CdnDomains != null && CdnDomains.Length > 1) ? CdnDomains[1] : primaryCdn;
			VersionServerUrl = primaryApi;
			VersionServerPort = "80";
			UpdateServerUrl = primaryCdn;
			UpdateServerPort = "80";
			SecondUpdateServerUrl = secondCdn;
			SecondUpdateServerPort = "80";
			GameID = (GAME_ID)520038;
			ServerListUrl = primaryApi;
			ServerListPort = "80";
			JYMFFileName = string.Empty;
#if UNITY_WEBGL && !UNITY_EDITOR
			SkipUpdate = false;
#else
			SkipUpdate = false;
#endif
			SkipAccessServerList = false;
			SelfAURegisterUrl = ServerChannelManager.BuildApiUrl(primaryApi, SecurityConfig.RegistPath);
			SelfAULoginUrl = ServerChannelManager.BuildApiUrl(primaryApi, SecurityConfig.LoginPath);
			ForceNoSDK = false;
			UseUDP = false; // Claude: Unity Distribution Portal is not used
			CurResLoadType = (RES_LOAD_TYPE)1;
			ShowLoadDebugLog = false;
			MaxBundleLoadCount = 3;
			MaxAssetLoadCount = 6;
			DelayTimeToCreate = 0f;
			EnableVoice = false;
			EnableUIAdapterOnPC = false;
#if UNITY_EDITOR || UNITY_WEBGL
			// Claude: internal client logs enabled in the Editor and WebGL (console only on WebGL)
			LogType = LOG_TYPE.LOG_FILE_AND_CONSOLE;
#else
			LogType = LOG_TYPE.LOG_NO;
#endif
			LogStackTrace = false;
			SoundMute = false;
			DefaultLine = 0;
			IgnoreVersionCheck = false;
			iPhoneXScreenTest = false;
			ForcePhone = false;
			ForcePad = false;
			api_topup_url = string.Empty;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || UNITY_STANDALONE
			try { LoadDebugInfo(); } catch {}
#endif
			ServerChannelManager.ReloadFromConfig();
		}
	}
}
