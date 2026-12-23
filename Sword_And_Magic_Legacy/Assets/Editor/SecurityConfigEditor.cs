using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UEEngine;
using UEPlatform;
using UnityEditor;
using UnityEngine;

namespace UEPlatform.Editor
{
	public class SecurityConfigEditor : EditorWindow
	{
		private const byte OBFUSCATION_KEY = 0x5D;

		private enum ConfigTab
		{
			Servers = 0,
			Platform = 1,
			Versions = 2,
			Parameters = 3,
			Presets = 4
		}

		private ConfigTab currentTab = ConfigTab.Servers;
		private Vector2 scrollPos;

		// --- 1. SERVERS & ENDPOINTS ---
		private string apiDomainsCsv = "api.snmo.fun, api.swordandmagic.online";
		private string cdnDomainsCsv = "cdn.snmo.fun, cdn.swordandmagic.online";
		private string siteUrlsCsv = "https://snmo.fun, https://swordandmagic.online";
		private string voiceUrlsCsv = "http://api.snmo.fun:8080, http://api.swordandmagic.online:8080";

		private string registPath = "/samapi/regist";
		private string loginPath = "/samapi/Login";
		private string getCodePath = "/samapi/Getcode";
		private string buyBinPath = "/samapi/Buybin";
		private string serverInfo297Path = "/samapi/serverinfo297";
		private string translateKeyPath = "/samapi/get_api_key.php";
		private string siteWebLoginPath = "/login";

		// Derived primary domains & full URLs (kept in sync with the channel lists and paths above)
		private string apiDomain = "api.snmo.fun";
		private string cdnDomain = "cdn.snmo.fun";
		private string cdn2Domain = "cdn.swordandmagic.online";

		private string registUrl = "http://api.snmo.fun/samapi/regist";
		private string loginUrl = "http://api.snmo.fun/samapi/Login";
		private string getCodeUrl = "http://api.snmo.fun/samapi/Getcode";
		private string buyBinUrl = "http://api.snmo.fun/samapi/Buybin";
		private string serverInfo297Url = "http://api.snmo.fun/samapi/serverinfo297";
		private string voiceBaseUrl = "http://api.snmo.fun:8080";
		private string translateKeyUrl = "http://api.snmo.fun/samapi/get_api_key.php";
		private string webLoginUrl = "https://snmo.fun/login";

		// Website links of the game buttons (GameGoogleLogin.Site*, empty = built-in default)
		private string siteUrl = "https://snmo.fun";
		private string siteSsoPath = "/game/sso";
		private string siteCabinetPath = "/cabinet";
		private string siteBonusesPath = "/game/bonuses";
		private string siteTopUpPath = "/topup";
		private string siteBonusCountPath = "/api/game/bonus-count";
		private string siteVersionPath = "/api/game/version";
		private string siteLoginStartPath = "/api/game/login/start";
		private string siteLoginPollPath = "/api/game/login/poll";

		private string versionServerPort = "80";
		private string updateServerPort = "80";
		private string secondUpdateServerPort = "80";
		private string serverListPort = "80";

		// Named address presets (Servers & URL tab), stored in ProjectSettings/SamAddressPresets.json
		private const string ADDRESS_PRESETS_FILE = "ProjectSettings/SamAddressPresets.json";
		private const string ADDRESS_PRESET_PREF = "SamConfigEditor.AddressPreset";

		[Serializable]
		private class AddressPreset
		{
			public string name;
			public string savedAt;
			public string[] apiDomains;
			public string[] cdnDomains;
			public string[] siteUrls;
			public string[] voiceUrls;
			public string registPath;
			public string loginPath;
			public string getCodePath;
			public string buyBinPath;
			public string serverInfo297Path;
			public string translateKeyPath;
			public string siteWebLoginPath;
			public string apiDomain;
			public string cdnDomain;
			public string cdn2Domain;
			public string registUrl;
			public string loginUrl;
			public string getCodeUrl;
			public string buyBinUrl;
			public string serverInfo297Url;
			public string voiceBaseUrl;
			public string translateKeyUrl;
			public string webLoginUrl;
			public string siteUrl;
			public string siteSsoPath;
			public string siteCabinetPath;
			public string siteBonusesPath;
			public string siteTopUpPath;
			public string siteBonusCountPath;
			public string siteVersionPath;
			public string siteLoginStartPath;
			public string siteLoginPollPath;
			public string versionServerPort;
			public string updateServerPort;
			public string secondUpdateServerPort;
			public string serverListPort;
		}

		[Serializable]
		private class AddressPresetList
		{
			public System.Collections.Generic.List<AddressPreset> presets = new System.Collections.Generic.List<AddressPreset>();
		}

		private AddressPresetList addressPresets;
		private int selectedPresetIndex = -1;
		private string newPresetName = string.Empty;

		// --- DEBUG MODE (Platform.UseDebugSet: ` console, F12/F11/F10/F9/F6, T, Space, F1-F5) ---
		private bool useDebugMode = false;

		// --- 2. PLATFORM & GAME ID ---
		private PLATFORM_TYPE curPlatform = PLATFORM_TYPE.PLATFORM_PC;
		private GAME_ID gameId = GAME_ID.PC_EXTERNAL_RELEASE;
		private bool forceNoSDK = false;
		private bool enableUIAdapterOnPC = true;

		// --- 3. VERSIONS ---
		private uint gameVersion = 250u;
		private string bundleVersion = "3.0.2";
		private int androidBundleVersionCode = 250;
		private string iosBuildNumber = "250";
		private int serverlistVersion = 1;

		private bool ignoreVersionCheck = false;
		private bool skipUpdate = false;

		// --- 4. PARAMETERS & FLAGS ---
		private bool skipAccessServerList = false;
		private bool useUDP = false;
		private bool enableVoice = true;
		private RES_LOAD_TYPE curResLoadType = RES_LOAD_TYPE.RESLOAD_FROM_BUNDLE;
		private LOG_TYPE logType = LOG_TYPE.LOG_FILE_AND_CONSOLE;
		private bool logStackTrace = false;
		private bool soundMute = false;
		private int defaultLine = 0;
		private int maxBundleLoadCount = 3;
		private int maxAssetLoadCount = 3;
		private float delayTimeToCreate = 0f;
		private bool showLoadDebugLog = false;
		private bool iPhoneXScreenTest = false;
		private bool forcePhone = false;
		private bool forcePad = false;

		[MenuItem("Tools/Server & Platform Config Editor", false, 10)]
		public static void ShowWindow()
		{
			SecurityConfigEditor window = GetWindow<SecurityConfigEditor>("Server & Platform", true);
			window.minSize = new Vector2(650, 750);
			window.Show();
		}

		private void OnEnable()
		{
			LoadFromCurrentConfig();
		}

		private static string[] SplitCsv(string csv)
		{
			if (string.IsNullOrEmpty(csv)) return new string[0];
			string[] raw = csv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			var list = new System.Collections.Generic.List<string>(raw.Length);
			for (int i = 0; i < raw.Length; i++)
			{
				string item = raw[i].Trim().TrimEnd('/');
				if (item.Length == 0) continue;
				bool exists = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (string.Equals(list[j], item, StringComparison.OrdinalIgnoreCase))
					{
						exists = true;
						break;
					}
				}
				if (!exists) list.Add(item);
			}
			return list.ToArray();
		}

		private static string JoinCsv(string[] items)
		{
			if (items == null || items.Length == 0) return string.Empty;
			return string.Join(", ", items);
		}

		private static string JoinCsvCompact(string[] items)
		{
			if (items == null || items.Length == 0) return string.Empty;
			return string.Join(",", items);
		}

		private static string BuildUrlPreview(string hostOrBase, string path, bool defaultHttps)
		{
			if (!string.IsNullOrEmpty(path))
			{
				string trimmedPath = path.Trim();
				if (trimmedPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
					trimmedPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					return trimmedPath;
				}
			}
			string p = string.IsNullOrEmpty(path) ? string.Empty : (path.Trim().StartsWith("/") ? path.Trim() : "/" + path.Trim());
			if (string.IsNullOrEmpty(hostOrBase)) return p;
			string root = hostOrBase.Trim().TrimEnd('/');
			if (!root.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
				!root.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				root = (defaultHttps ? "https://" : "http://") + root;
			}
			return root + p;
		}

		private static string ExtractUrlPath(string urlOrPath, string fallback)
		{
			if (string.IsNullOrEmpty(urlOrPath)) return fallback;
			string v = urlOrPath.Trim();
			if (v.StartsWith("/")) return v;
			Uri uri;
			if (Uri.TryCreate(v, UriKind.Absolute, out uri))
			{
				return string.IsNullOrEmpty(uri.AbsolutePath) ? fallback : uri.AbsolutePath;
			}
			return fallback;
		}

		private void SyncDerivedUrlsFromChannels()
		{
			string[] apis = SplitCsv(apiDomainsCsv);
			string[] cdns = SplitCsv(cdnDomainsCsv);
			string[] sites = SplitCsv(siteUrlsCsv);
			string[] voices = SplitCsv(voiceUrlsCsv);

			if (apis.Length > 0) apiDomain = apis[0];
			if (cdns.Length > 0) cdnDomain = cdns[0];
			else if (apis.Length > 0) cdnDomain = apis[0];
			cdn2Domain = cdns.Length > 1 ? cdns[1] : cdnDomain;
			if (sites.Length > 0) siteUrl = sites[0];
			if (voices.Length > 0) voiceBaseUrl = voices[0];

			registUrl = BuildUrlPreview(apiDomain, registPath, false);
			loginUrl = BuildUrlPreview(apiDomain, loginPath, false);
			getCodeUrl = BuildUrlPreview(apiDomain, getCodePath, false);
			buyBinUrl = BuildUrlPreview(apiDomain, buyBinPath, false);
			serverInfo297Url = BuildUrlPreview(apiDomain, serverInfo297Path, false);
			translateKeyUrl = BuildUrlPreview(apiDomain, translateKeyPath, false);
			webLoginUrl = BuildUrlPreview(siteUrl, siteWebLoginPath, true);
		}

		private void LoadFromCurrentConfig()
		{
			try
			{
				// 1. Servers & Endpoints from SecurityConfig
				apiDomainsCsv = JoinCsv(SecurityConfig.ApiDomains);
				cdnDomainsCsv = JoinCsv(SecurityConfig.CdnDomains);
				siteUrlsCsv = JoinCsv(SecurityConfig.SiteUrls);
				voiceUrlsCsv = JoinCsv(SecurityConfig.VoiceUrls);

				if (!string.IsNullOrEmpty(SecurityConfig.RegistPath)) registPath = SecurityConfig.RegistPath;
				if (!string.IsNullOrEmpty(SecurityConfig.LoginPath)) loginPath = SecurityConfig.LoginPath;
				if (!string.IsNullOrEmpty(SecurityConfig.GetCodePath)) getCodePath = SecurityConfig.GetCodePath;
				if (!string.IsNullOrEmpty(SecurityConfig.BuyBinPath)) buyBinPath = SecurityConfig.BuyBinPath;
				if (!string.IsNullOrEmpty(SecurityConfig.ServerInfo297Path)) serverInfo297Path = SecurityConfig.ServerInfo297Path;
				if (!string.IsNullOrEmpty(SecurityConfig.TranslateKeyPath)) translateKeyPath = SecurityConfig.TranslateKeyPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteWebLoginPath)) siteWebLoginPath = SecurityConfig.SiteWebLoginPath;

				if (!string.IsNullOrEmpty(SecurityConfig.SiteSsoPath)) siteSsoPath = SecurityConfig.SiteSsoPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteCabinetPath)) siteCabinetPath = SecurityConfig.SiteCabinetPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteBonusesPath)) siteBonusesPath = SecurityConfig.SiteBonusesPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteTopUpPath)) siteTopUpPath = SecurityConfig.SiteTopUpPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteBonusCountPath)) siteBonusCountPath = SecurityConfig.SiteBonusCountPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteVersionPath)) siteVersionPath = SecurityConfig.SiteVersionPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteLoginStartPath)) siteLoginStartPath = SecurityConfig.SiteLoginStartPath;
				if (!string.IsNullOrEmpty(SecurityConfig.SiteLoginPollPath)) siteLoginPollPath = SecurityConfig.SiteLoginPollPath;
				SyncDerivedUrlsFromChannels();

				// 2. Platform & Ports from Platform class
				curPlatform = Platform.CurPlatform;
				gameId = Platform.GameID;
				versionServerPort = string.IsNullOrEmpty(Platform.VersionServerPort) ? "80" : Platform.VersionServerPort;
				updateServerPort = string.IsNullOrEmpty(Platform.UpdateServerPort) ? "80" : Platform.UpdateServerPort;
				secondUpdateServerPort = string.IsNullOrEmpty(Platform.SecondUpdateServerPort) ? "80" : Platform.SecondUpdateServerPort;
				serverListPort = string.IsNullOrEmpty(Platform.ServerListPort) ? "80" : Platform.ServerListPort;

				forceNoSDK = Platform.ForceNoSDK;
				enableUIAdapterOnPC = Platform.EnableUIAdapterOnPC;
				skipUpdate = Platform.SkipUpdate;
				ignoreVersionCheck = Platform.IgnoreVersionCheck;
				skipAccessServerList = Platform.SkipAccessServerList;
				useUDP = Platform.UseUDP;
				enableVoice = Platform.EnableVoice;
				curResLoadType = Platform.CurResLoadType;
				logType = Platform.LogType;
				logStackTrace = Platform.LogStackTrace;
				soundMute = Platform.SoundMute;
				defaultLine = Platform.DefaultLine;
				maxBundleLoadCount = Platform.MaxBundleLoadCount;
				maxAssetLoadCount = Platform.MaxAssetLoadCount;
				delayTimeToCreate = Platform.DelayTimeToCreate;
				showLoadDebugLog = Platform.ShowLoadDebugLog;
				iPhoneXScreenTest = Platform.iPhoneXScreenTest;
				forcePhone = Platform.ForcePhone;
				forcePad = Platform.ForcePad;
				useDebugMode = Platform.UseDebugSet;

				// 3. Versions from UEGame & PlayerSettings
				gameVersion = UEGame.gameVersion;
				bundleVersion = PlayerSettings.bundleVersion;
				androidBundleVersionCode = PlayerSettings.Android.bundleVersionCode;
				iosBuildNumber = PlayerSettings.iOS.buildNumber;
				serverlistVersion = UECheckVersion.SERVERLIST_VERSION;

				// 4. Override with debugconf.txt if it exists
				string debugPath = GetDebugConfPath();
				if (File.Exists(debugPath))
				{
					LoadFromDebugConfFile(debugPath);
				}
				else
				{
					useDebugMode = false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SecurityConfigEditor] Failed to load full config: " + ex.Message);
			}
		}

		private string GetDebugConfPath()
		{
			// Claude: same file the client reads (Platform.DEBUG_CONFIG_FILE = persistentDataPath/debugconf.txt).
			// The old LocalLow/UEGame/Sword and Magic path stopped matching after the company/product rename (PathXG).
			if (!string.IsNullOrEmpty(Platform.DEBUG_CONFIG_FILE))
			{
				return Platform.DEBUG_CONFIG_FILE;
			}
			return Path.Combine(Application.persistentDataPath, "debugconf.txt");
		}

		private void LoadFromDebugConfFile(string path)
		{
			try
			{
				string[] lines = File.ReadAllLines(path, Encoding.UTF8);
				// The client turns debug on for any existing debugconf.txt; a "UseDebugSet:" line can switch it off
				useDebugMode = true;
				bool hasExplicitApiDomains = false;
				bool hasExplicitCdnDomains = false;
				string debugVersionServer = null;
				string debugUpdateServer = null;
				string debugSecondUpdateServer = null;
				foreach (string line in lines)
				{
					if (string.IsNullOrEmpty(line) || !line.Contains(":")) continue;
					int idx = line.IndexOf(':');
					string key = line.Substring(0, idx).Trim();
					string val = line.Substring(idx + 1).Trim().Replace("\"", string.Empty);

					switch (key)
					{
					case "UseDebugSet": bool uds; if (bool.TryParse(val, out uds)) useDebugMode = uds; break;
					case "ShowLoadDebugLog": bool sdl; if (bool.TryParse(val, out sdl)) showLoadDebugLog = sdl; break;
					case "iPhoneXScreenTest": bool ipx; if (bool.TryParse(val, out ipx)) iPhoneXScreenTest = ipx; break;
					case "ForcePhone": bool fph; if (bool.TryParse(val, out fph)) forcePhone = fph; break;
					case "ForcePad": bool fpd; if (bool.TryParse(val, out fpd)) forcePad = fpd; break;
					case "Platform": int p; if (int.TryParse(val, out p)) curPlatform = (PLATFORM_TYPE)p; break;
					case "GameID": int g; if (int.TryParse(val, out g)) gameId = (GAME_ID)g; break;
					case "GameVersion": uint gv; if (uint.TryParse(val, out gv)) gameVersion = gv; break;
					case "SkipUpdate": bool su; if (bool.TryParse(val, out su)) skipUpdate = su; break;
					case "IgnoreVersionCheck": bool iv; if (bool.TryParse(val, out iv)) ignoreVersionCheck = iv; break;
					case "ForceNoSDK": bool fns; if (bool.TryParse(val, out fns)) forceNoSDK = fns; break;
					case "UseUDP": bool udp; if (bool.TryParse(val, out udp)) useUDP = udp; break;
					case "EnableVoice": bool ev; if (bool.TryParse(val, out ev)) enableVoice = ev; break;
					case "CurResLoadType": int rt; if (int.TryParse(val, out rt)) curResLoadType = (RES_LOAD_TYPE)rt; break;
					case "LogType": int lt; if (int.TryParse(val, out lt)) logType = (LOG_TYPE)lt; break;
					case "LogStackTrace": bool lst; if (bool.TryParse(val, out lst)) logStackTrace = lst; break;
					case "SoundMute": bool sm; if (bool.TryParse(val, out sm)) soundMute = sm; break;
					case "DefaultLine": int dl; if (int.TryParse(val, out dl)) defaultLine = dl; break;
					case "MaxBundleLoadCount": int mbc; if (int.TryParse(val, out mbc)) maxBundleLoadCount = mbc; break;
					case "MaxAssetLoadCount": int mac; if (int.TryParse(val, out mac)) maxAssetLoadCount = mac; break;
					case "DelayTimeToCreate": float dtc; if (float.TryParse(val, out dtc)) delayTimeToCreate = dtc; break;
					case "EnableUIAdapterOnPC": bool uia; if (bool.TryParse(val, out uia)) enableUIAdapterOnPC = uia; break;
					case "SkipAccessServerList": bool sas; if (bool.TryParse(val, out sas)) skipAccessServerList = sas; break;
					case "ApiDomains": apiDomainsCsv = JoinCsv(SplitCsv(val)); hasExplicitApiDomains = true; break;
					case "CdnDomains": cdnDomainsCsv = JoinCsv(SplitCsv(val)); hasExplicitCdnDomains = true; break;
					case "SiteUrls": siteUrlsCsv = JoinCsv(SplitCsv(val)); break;
					case "VoiceUrls": voiceUrlsCsv = JoinCsv(SplitCsv(val)); break;
					case "VersionServerUrl": debugVersionServer = val; break;
					case "UpdateServerUrl": debugUpdateServer = val; break;
					case "SecondUpdateServerUrl": debugSecondUpdateServer = val; break;
					case "VersionServerPort": versionServerPort = val; break;
					case "UpdateServerPort": updateServerPort = val; break;
					case "SecondUpdateServerPort": secondUpdateServerPort = val; break;
					case "ServerListPort": serverListPort = val; break;
					}
				}
				if (!hasExplicitApiDomains && !string.IsNullOrEmpty(debugVersionServer))
				{
					apiDomainsCsv = debugVersionServer;
				}
				if (!hasExplicitCdnDomains && !string.IsNullOrEmpty(debugUpdateServer))
				{
					if (!string.IsNullOrEmpty(debugSecondUpdateServer) && !string.Equals(debugUpdateServer, debugSecondUpdateServer, StringComparison.OrdinalIgnoreCase))
					{
						cdnDomainsCsv = debugUpdateServer + ", " + debugSecondUpdateServer;
					}
					else
					{
						cdnDomainsCsv = debugUpdateServer;
					}
				}
				SyncDerivedUrlsFromChannels();
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SecurityConfigEditor] Failed reading debugconf.txt: " + ex.Message);
			}
		}

		private void OnGUI()
		{
			scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

			EditorGUILayout.Space(6);
			DrawHeaderSummary();
			EditorGUILayout.Space(6);

			DrawTabs();
			EditorGUILayout.Space(10);

			switch (currentTab)
			{
			case ConfigTab.Servers:
				DrawServersTab();
				break;
			case ConfigTab.Platform:
				DrawPlatformTab();
				break;
			case ConfigTab.Versions:
				DrawVersionsTab();
				break;
			case ConfigTab.Parameters:
				DrawParametersTab();
				break;
			case ConfigTab.Presets:
				DrawPresetsTab();
				break;
			}

			EditorGUILayout.Space(20);
			DrawBottomActions();
			EditorGUILayout.Space(10);

			EditorGUILayout.EndScrollView();
		}

		private void DrawHeaderSummary()
		{
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);

			EditorGUILayout.BeginHorizontal();
			GUILayout.Label("🛠️ Server & Platform Configuration", EditorStyles.boldLabel);
			GUILayout.FlexibleSpace();
			string statusText = $"Platform: {curPlatform} | GameID: {(int)gameId} | Code Ver: {gameVersion}";
			GUILayout.Label(statusText, EditorStyles.miniBoldLabel);
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.BeginHorizontal();
			GUI.color = new Color(0.7f, 0.9f, 1f);
			GUILayout.Label($"Active Server: {apiDomain} | SkipUpdate: {skipUpdate} | IgnoreVersionCheck: {ignoreVersionCheck} | ForceNoSDK: {forceNoSDK}", EditorStyles.miniLabel);
			GUI.color = Color.white;
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(2);
			DrawDebugModeToggle(false);

			EditorGUILayout.EndVertical();
		}

		private void DrawDebugModeToggle(bool withHelp)
		{
			EditorGUILayout.BeginHorizontal();
			GUI.backgroundColor = useDebugMode ? new Color(1f, 0.55f, 0.35f) : Color.white;
			EditorGUI.BeginChangeCheck();
			bool newDebug = GUILayout.Toggle(useDebugMode,
				new GUIContent(useDebugMode ? "  🐞 Debug режим: УВІМКНЕНО" : "  🐞 Debug режим: вимкнено",
					"Platform.UseDebugSet. Зберігається в debugconf.txt одразу (діє в редакторі та ПК-збірці на цьому комп'ютері)."),
				"Button", GUILayout.Height(22), GUILayout.Width(230));
			if (EditorGUI.EndChangeCheck())
			{
				useDebugMode = newDebug;
				Platform.UseDebugSet = useDebugMode;
				AutoSaveDebugConf();
			}
			GUI.backgroundColor = Color.white;
			GUILayout.Label(useDebugMode ? "` — консоль, F12 — сховати UI, F9 — PK-спостерігач (діє і під час Play)" : "Debug-клавіші та консоль вимкнені", EditorStyles.miniLabel);
			EditorGUILayout.EndHorizontal();

			if (withHelp)
			{
				EditorGUILayout.HelpBox(
					"Debug режим (Platform.UseDebugSet) вмикає в грі:\n" +
					"• ` (тильда) — консоль команд (UEDebugCmd: gs, item, money, speed, id, hp, pos...).\n" +
					"• F12 — сховати/показати весь UI, F11 — підписи над головами, F10 — декалі, F9 — режим PK-спостерігача, F6 — скинути рівень графіки.\n" +
					"• T — сірий ефект «смерті», Space — повідомлення 201, F1–F5 — каст скілів 1–5.\n" +
					"Увага: Space та F1–F5 у Debug можуть заважати ПК-керуванню. Перемикач пише «UseDebugSet: true/false» у debugconf.txt (клієнт читає його в редакторі, Development та ПК-збірках). " +
					"Без debugconf.txt Debug вимкнено.",
					MessageType.None);
			}
		}

		private void DrawTabs()
		{
			string[] tabNames = new string[]
			{
				"🌐 Сервери & URL",
				"📱 Платформа",
				"🔢 Версії",
				"⚙️ Параметри",
				"⚡ Пресети"
			};

			currentTab = (ConfigTab)GUILayout.Toolbar((int)currentTab, tabNames, GUILayout.Height(30));
		}

		// ==========================================
		// TAB 1: SERVERS & URLS
		// ==========================================
		private void DrawServersTab()
		{
			EditorGUILayout.HelpBox(
				"Клієнт гри використовує прямий TCP-сокет (HttpProc.WebClient) для HTTP API запитів.\n" +
				"Для взаємодії з SAM API потрібен порт 80 (або порт без примусового SSL).",
				MessageType.Info);

			EditorGUILayout.Space(6);

			// Named address presets (replaces the old batch generator)
			DrawAddressPresets();

			EditorGUILayout.Space(8);

			// Domains & Failover Channels
			EditorGUILayout.LabelField("Канали та резервні домени (перший = основний)", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			apiDomainsCsv = EditorGUILayout.TextField(new GUIContent("ApiDomains (через кому)", "Список API-доменів для failover (наприклад: api.snmo.fun, api.swordandmagic.online)"), apiDomainsCsv);
			cdnDomainsCsv = EditorGUILayout.TextField(new GUIContent("CdnDomains (через кому)", "Список CDN-доменів для бандлів (наприклад: cdn.snmo.fun, cdn.swordandmagic.online)"), cdnDomainsCsv);
			siteUrlsCsv = EditorGUILayout.TextField(new GUIContent("SiteUrls (через кому)", "Базові URL сайту (наприклад: https://snmo.fun, https://swordandmagic.online)"), siteUrlsCsv);
			voiceUrlsCsv = EditorGUILayout.TextField(new GUIContent("VoiceUrls (через кому)", "URL голосового сервісу (наприклад: http://api.snmo.fun:8080, http://api.swordandmagic.online:8080)"), voiceUrlsCsv);
			SyncDerivedUrlsFromChannels();
			EditorGUILayout.LabelField($"Активні первинні: ApiDomain = {apiDomain}  |  CdnDomain = {cdnDomain}  |  Cdn2Domain = {cdn2Domain}", EditorStyles.miniLabel);
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			// API Paths
			EditorGUILayout.LabelField("API Шляхи (SAM API — комбінуються з активним ApiDomain)", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			registPath = EditorGUILayout.TextField("RegistPath (Реєстрація)", registPath);
			loginPath = EditorGUILayout.TextField("LoginPath (Авторизація)", loginPath);
			getCodePath = EditorGUILayout.TextField("GetCodePath", getCodePath);
			buyBinPath = EditorGUILayout.TextField("BuyBinPath", buyBinPath);
			serverInfo297Path = EditorGUILayout.TextField("ServerInfo297Path", serverInfo297Path);
			translateKeyPath = EditorGUILayout.TextField("TranslateKeyPath (Переклад)", translateKeyPath);
			siteWebLoginPath = EditorGUILayout.TextField("SiteWebLoginPath (Веб-вхід на сайті)", siteWebLoginPath);
			SyncDerivedUrlsFromChannels();
			EditorGUILayout.LabelField($"ServerInfo297Url: {serverInfo297Url}", EditorStyles.miniLabel);
			string s297Warn = CheckServerInfo297Url();
			if (s297Warn != null)
			{
				EditorGUILayout.HelpBox(s297Warn, MessageType.Warning);
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			// Website links of the buttons added to the game
			EditorGUILayout.LabelField("Сайт: посилання кнопок гри", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUILayout.HelpBox($"Активний SiteUrl: {siteUrl} (береться з першого елемента SiteUrls). Нижче — шляхи на сайті (починаються з /). Діє після «Запекти в C# код».", MessageType.None);
			siteSsoPath = EditorGUILayout.TextField(new GUIContent("SiteSsoPath", "Вхід на сайт токеном гри (Кабінет, Бонуси, Поповнити)"), siteSsoPath);
			siteCabinetPath = EditorGUILayout.TextField(new GUIContent("SiteCabinetPath", "Кнопка «Кабінет» (меню героя)"), siteCabinetPath);
			siteBonusesPath = EditorGUILayout.TextField(new GUIContent("SiteBonusesPath", "Кнопка «Бонуси» (головний екран)"), siteBonusesPath);
			siteTopUpPath = EditorGUILayout.TextField(new GUIContent("SiteTopUpPath", "«+» біля монет сайту / не вистачає монет"), siteTopUpPath);
			siteBonusCountPath = EditorGUILayout.TextField(new GUIContent("SiteBonusCountPath", "API: лічильник бонусів і монет"), siteBonusCountPath);
			siteVersionPath = EditorGUILayout.TextField(new GUIContent("SiteVersionPath", "API: перевірка оновлення (іконка Update)"), siteVersionPath);
			siteLoginStartPath = EditorGUILayout.TextField(new GUIContent("SiteLoginStartPath", "API: вхід Google/Telegram — старт"), siteLoginStartPath);
			siteLoginPollPath = EditorGUILayout.TextField(new GUIContent("SiteLoginPollPath", "API: вхід Google/Telegram — очікування"), siteLoginPollPath);
			if (GUILayout.Button("Скинути посилання сайту до стандартних", GUILayout.Height(20)))
			{
				ResetSiteLinks(siteUrl);
				GUI.FocusControl(null);
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			// Server Ports
			EditorGUILayout.LabelField("Порти серверів", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUILayout.BeginHorizontal();
			versionServerPort = EditorGUILayout.TextField("Version Port", versionServerPort);
			updateServerPort = EditorGUILayout.TextField("Update Port", updateServerPort);
			EditorGUILayout.EndHorizontal();
			EditorGUILayout.BeginHorizontal();
			secondUpdateServerPort = EditorGUILayout.TextField("CDN2 Port", secondUpdateServerPort);
			serverListPort = EditorGUILayout.TextField("ServerList Port", serverListPort);
			EditorGUILayout.EndHorizontal();
			EditorGUILayout.EndVertical();
		}

		// ==========================================
		// TAB 2: PLATFORM & GAME ID
		// ==========================================
		private void DrawPlatformTab()
		{
			EditorGUILayout.HelpBox(
				"Platform та GameID визначають тип платформи (ПК, Android, iOS), регіон підключення, " +
				"канал аутентифікації та конфігурацію SDK.",
				MessageType.Info);

			EditorGUILayout.Space(6);

			EditorGUILayout.LabelField("Цільова платформа клієнта (CurPlatform)", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			curPlatform = (PLATFORM_TYPE)EditorGUILayout.EnumPopup("Платформа", curPlatform);
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			EditorGUILayout.LabelField("Ідентифікатор гри (GameID)", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			gameId = (GAME_ID)EditorGUILayout.EnumPopup("Game ID (Регіон/Канал)", gameId);
			int customId = EditorGUILayout.IntField("Числовий GameID", (int)gameId);
			if (customId != (int)gameId)
			{
				gameId = (GAME_ID)customId;
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			EditorGUILayout.LabelField("Аутентифікація та SDK", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			forceNoSDK = EditorGUILayout.Toggle(new GUIContent("ForceNoSDK (Вимкнути сторонні SDK)", "Примусово обходити сторонні SDK. Для ПК клієнта залишайте вимкненим для роботи через samapi/Login.php"), forceNoSDK);
			enableUIAdapterOnPC = EditorGUILayout.Toggle(new GUIContent("EnableUIAdapterOnPC", "Увімкнути ПК адаптер інтерфейсу"), enableUIAdapterOnPC);
			EditorGUILayout.EndVertical();
		}

		// ==========================================
		// TAB 3: VERSIONS
		// ==========================================
		private void DrawVersionsTab()
		{
			EditorGUILayout.HelpBox(
				"gameVersion — версія протоколу клієнта. Вона повинна збігатися або бути >= версії сервера (зазвичай 250).\n" +
				"Якщо увімкнено IgnoreVersionCheck, клієнт пустить у гру навіть при розбіжності версій.",
				MessageType.Info);

			EditorGUILayout.Space(6);

			EditorGUILayout.LabelField("Версії коду та збірки", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);

			EditorGUILayout.BeginHorizontal();
			gameVersion = (uint)EditorGUILayout.IntField(new GUIContent("gameVersion (Протокол клієнта)", "UEGame.gameVersion - версія для перевірки з сервером (250)"), (int)gameVersion);
			if (gameVersion < 250)
			{
				GUI.color = Color.yellow;
				GUILayout.Label("⚠️ < 250 може викликати помилку версії", EditorStyles.miniLabel);
				GUI.color = Color.white;
			}
			EditorGUILayout.EndHorizontal();

			bundleVersion = EditorGUILayout.TextField("Unity App Version (bundleVersion)", bundleVersion);
			androidBundleVersionCode = EditorGUILayout.IntField("Android Bundle Version Code", androidBundleVersionCode);
			iosBuildNumber = EditorGUILayout.TextField("iOS Build Number", iosBuildNumber);
			serverlistVersion = EditorGUILayout.IntField("ServerList Version", serverlistVersion);

			EditorGUILayout.Space(4);
			if (GUILayout.Button($"Синхронізувати всі номери версій на '{gameVersion}'", GUILayout.Height(24)))
			{
				androidBundleVersionCode = (int)gameVersion;
				iosBuildNumber = gameVersion.ToString();
				bundleVersion = $"3.0.{gameVersion}";
			}

			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			EditorGUILayout.LabelField("Політика перевірки та оновлення", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUI.BeginChangeCheck();
			ignoreVersionCheck = EditorGUILayout.Toggle(new GUIContent("IgnoreVersionCheck (Ігнорувати версію)", "Ігнорувати розбіжність між версією сервера та клієнта (CodeVersionError)"), ignoreVersionCheck);
			skipUpdate = EditorGUILayout.Toggle(new GUIContent("SkipUpdate (Пропустити оновлення)", "Пропустити перевірку та завантаження DLC файлів і бандлів з CDN сервера"), skipUpdate);
			if (EditorGUI.EndChangeCheck())
			{
				Platform.IgnoreVersionCheck = ignoreVersionCheck;
				Platform.SkipUpdate = skipUpdate;
				AutoSaveDebugConf();
			}
			EditorGUILayout.HelpBox(skipUpdate 
				? "🟢 SkipUpdate: УВІМКНЕНО — клієнт пропускає екран завантаження DLC і перевірку оновлень, переходячи безпосередньо до ініціалізації гри." 
				: "⚪ SkipUpdate: ВИМКНЕНО — клієнт перевіряє актуальну версію на сервері та завантажує DLC бандли з CDN.", 
				skipUpdate ? MessageType.Info : MessageType.None);
			EditorGUILayout.EndVertical();
		}

		// ==========================================
		// TAB 4: PARAMETERS & FLAGS
		// ==========================================
		private void DrawParametersTab()
		{
			EditorGUILayout.LabelField("Debug режим", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			DrawDebugModeToggle(true);
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			EditorGUILayout.LabelField("Мережа та список серверів", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUI.BeginChangeCheck();
			skipAccessServerList = EditorGUILayout.Toggle(new GUIContent("SkipAccessServerList (Локальний список)", "Не завантажувати serverlist з мережі, а використовувати локальний jymf.txt"), skipAccessServerList);
			useUDP = EditorGUILayout.Toggle("UseUDP", useUDP);
			defaultLine = EditorGUILayout.IntField("DefaultLine (Канал сервера)", defaultLine);
			enableVoice = EditorGUILayout.Toggle("EnableVoice (Голосовий чат)", enableVoice);
			if (EditorGUI.EndChangeCheck())
			{
				Platform.SkipAccessServerList = skipAccessServerList;
				Platform.UseUDP = useUDP;
				Platform.DefaultLine = defaultLine;
				Platform.EnableVoice = enableVoice;
				AutoSaveDebugConf();
			}
			EditorGUILayout.HelpBox(skipAccessServerList 
				? "🟢 SkipAccessServerList: УВІМКНЕНО — клієнт завантажує локальний список серверів (jymf.txt) без звернення до API." 
				: "⚪ SkipAccessServerList: ВИМКНЕНО — клієнт запитує актуальний список серверів через HTTP API.", 
				skipAccessServerList ? MessageType.Info : MessageType.None);
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			EditorGUILayout.LabelField("Завантаження ресурсів (Resource Management)", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			curResLoadType = (RES_LOAD_TYPE)EditorGUILayout.EnumPopup("CurResLoadType", curResLoadType);
			maxBundleLoadCount = EditorGUILayout.IntSlider("MaxBundleLoadCount", maxBundleLoadCount, 1, 10);
			maxAssetLoadCount = EditorGUILayout.IntSlider("MaxAssetLoadCount", maxAssetLoadCount, 1, 10);
			delayTimeToCreate = EditorGUILayout.FloatField("DelayTimeToCreate", delayTimeToCreate);
			showLoadDebugLog = EditorGUILayout.Toggle("ShowLoadDebugLog", showLoadDebugLog);
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			EditorGUILayout.LabelField("Логування та діагностика", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			logType = (LOG_TYPE)EditorGUILayout.EnumPopup("LogType", logType);
			logStackTrace = EditorGUILayout.Toggle("LogStackTrace", logStackTrace);
			soundMute = EditorGUILayout.Toggle("SoundMute (Вимкнути звук)", soundMute);
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(8);

			EditorGUILayout.LabelField("Емуляція екрану (Device Emulation)", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			iPhoneXScreenTest = EditorGUILayout.Toggle("iPhoneXScreenTest", iPhoneXScreenTest);
			forcePhone = EditorGUILayout.Toggle("ForcePhone", forcePhone);
			forcePad = EditorGUILayout.Toggle("ForcePad", forcePad);
			EditorGUILayout.EndVertical();
		}

		// ==========================================
		// TAB 5: PRESETS
		// ==========================================
		private void DrawPresetsTab()
		{
			EditorGUILayout.HelpBox(
				"Оберіть готовий пресет для миттєвого налаштування всіх параметрів під потрібну платформу або сценарій розробки.",
				MessageType.Info);

			EditorGUILayout.Space(6);

			// PC Standalone
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUILayout.LabelField("🖥️ Пресет: Windows PC Standalone", EditorStyles.boldLabel);
			EditorGUILayout.LabelField("Platform: PC (0) | GameID: PC_EXTERNAL_RELEASE (4) | EnableUIAdapter: True | Log: Console+File", EditorStyles.miniLabel);
			if (GUILayout.Button("Застосувати пресет для Windows PC", GUILayout.Height(28)))
			{
				ApplyPresetPC();
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(6);

			// Android SouthEast / Global
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUILayout.LabelField("🤖 Пресет: Android (SouthEast / Global TH)", EditorStyles.boldLabel);
			EditorGUILayout.LabelField("Platform: Android (3) | GameID: SOUTHEAST_ANDROID_TH (21001) | ForceNoSDK: False", EditorStyles.miniLabel);
			if (GUILayout.Button("Застосувати пресет для Android Global", GUILayout.Height(28)))
			{
				ApplyPresetAndroid();
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(6);

			// iOS Official
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUILayout.LabelField("🍎 Пресет: iOS Official (AppStore)", EditorStyles.boldLabel);
			EditorGUILayout.LabelField("Platform: iOS Official (1) | GameID: SOUTHEAST_IOS_EN (20000) | ForceNoSDK: False", EditorStyles.miniLabel);
			if (GUILayout.Button("Застосувати пресет для iOS Official", GUILayout.Height(28)))
			{
				ApplyPresetIOS();
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(6);

			// Russia Android
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUILayout.LabelField("🇷🇺 Пресет: Android (Russia)", EditorStyles.boldLabel);
			EditorGUILayout.LabelField("Platform: Android (3) | GameID: RUSSIA_ANDROID (10001) | ForceNoSDK: False", EditorStyles.miniLabel);
			if (GUILayout.Button("Застосувати пресет для Russia Android", GUILayout.Height(28)))
			{
				ApplyPresetRussia();
			}
			EditorGUILayout.EndVertical();

			EditorGUILayout.Space(6);

			// Dev / Offline Sandbox
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			EditorGUILayout.LabelField("🛠️ Пресет: Local Dev / Offline Sandbox", EditorStyles.boldLabel);
			EditorGUILayout.LabelField("SkipUpdate: True | IgnoreVersionCheck: True | ForceNoSDK: True | Full Logging", EditorStyles.miniLabel);
			if (GUILayout.Button("Застосувати пресет для швидкої розробки (Dev Sandbox)", GUILayout.Height(28)))
			{
				ApplyPresetDevSandbox();
			}
			EditorGUILayout.EndVertical();
		}

		private void ApplyPresetPC()
		{
			curPlatform = PLATFORM_TYPE.PLATFORM_PC;
			gameId = GAME_ID.PC_EXTERNAL_RELEASE;
			forceNoSDK = false;
			enableUIAdapterOnPC = true;
			curResLoadType = RES_LOAD_TYPE.RESLOAD_FROM_BUNDLE;
			logType = LOG_TYPE.LOG_FILE_AND_CONSOLE;
			skipUpdate = false;
			ignoreVersionCheck = false;
			Debug.Log("[SecurityConfigEditor] Applied PC Standalone preset.");
		}

		private void ApplyPresetAndroid()
		{
			curPlatform = PLATFORM_TYPE.PLATFORM_ANDROID;
			gameId = GAME_ID.SOUTHEAST_ANDROID_TH;
			forceNoSDK = false;
			enableUIAdapterOnPC = false;
			curResLoadType = RES_LOAD_TYPE.RESLOAD_FROM_BUNDLE;
			logType = LOG_TYPE.LOG_FILE_AND_CONSOLE;
			Debug.Log("[SecurityConfigEditor] Applied Android Global preset.");
		}

		private void ApplyPresetIOS()
		{
			curPlatform = PLATFORM_TYPE.PLATFORM_IOS_OFFICIAL;
			gameId = GAME_ID.SOUTHEAST_IOS_EN;
			forceNoSDK = false;
			enableUIAdapterOnPC = false;
			curResLoadType = RES_LOAD_TYPE.RESLOAD_FROM_BUNDLE;
			logType = LOG_TYPE.LOG_FILE_AND_CONSOLE;
			Debug.Log("[SecurityConfigEditor] Applied iOS Official preset.");
		}

		private void ApplyPresetRussia()
		{
			curPlatform = PLATFORM_TYPE.PLATFORM_ANDROID;
			gameId = GAME_ID.RUSSIA_ANDROID;
			forceNoSDK = false;
			enableUIAdapterOnPC = false;
			curResLoadType = RES_LOAD_TYPE.RESLOAD_FROM_BUNDLE;
			logType = LOG_TYPE.LOG_FILE_AND_CONSOLE;
			Debug.Log("[SecurityConfigEditor] Applied Russia Android preset.");
		}

		private void ApplyPresetDevSandbox()
		{
			skipUpdate = true;
			ignoreVersionCheck = true;
			forceNoSDK = true;
			logType = LOG_TYPE.LOG_FILE_AND_CONSOLE;
			logStackTrace = true;
			Debug.Log("[SecurityConfigEditor] Applied Dev Sandbox preset.");
		}

		private void ResetSiteLinks(string site)
		{
			siteUrl = string.IsNullOrEmpty(site) ? "https://snmo.fun" : site.TrimEnd('/');
			if (string.IsNullOrEmpty(siteUrlsCsv))
			{
				siteUrlsCsv = "https://snmo.fun, https://swordandmagic.online";
			}
			siteWebLoginPath = "/login";
			siteSsoPath = "/game/sso";
			siteCabinetPath = "/cabinet";
			siteBonusesPath = "/game/bonuses";
			siteTopUpPath = "/topup";
			siteBonusCountPath = "/api/game/bonus-count";
			siteVersionPath = "/api/game/version";
			siteLoginStartPath = "/api/game/login/start";
			siteLoginPollPath = "/api/game/login/poll";
			SyncDerivedUrlsFromChannels();
		}

		// ==========================================
		// ADDRESS PRESETS (Servers & URL tab)
		// ==========================================
		private static string AddressPresetsPath
		{
			get { return Path.Combine(Path.GetDirectoryName(Application.dataPath), ADDRESS_PRESETS_FILE); }
		}

		private void EnsureAddressPresetsLoaded()
		{
			if (addressPresets != null)
			{
				return;
			}
			addressPresets = new AddressPresetList();
			try
			{
				if (File.Exists(AddressPresetsPath))
				{
					AddressPresetList loaded = JsonUtility.FromJson<AddressPresetList>(File.ReadAllText(AddressPresetsPath, Encoding.UTF8));
					if (loaded != null && loaded.presets != null)
					{
						addressPresets = loaded;
					}
				}
				else
				{
					// First run: one preset with the standard snmo.fun addresses
					addressPresets.presets.Add(MakeStandardPreset());
					SaveAddressPresetsFile();
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SecurityConfigEditor] Failed to read address presets: " + ex.Message);
			}
			string last = EditorPrefs.GetString(ADDRESS_PRESET_PREF, string.Empty);
			selectedPresetIndex = addressPresets.presets.FindIndex(p => p != null && p.name == last);
			if (selectedPresetIndex < 0 && addressPresets.presets.Count > 0)
			{
				selectedPresetIndex = 0;
			}
			if (selectedPresetIndex >= 0)
			{
				newPresetName = addressPresets.presets[selectedPresetIndex].name;
			}
		}

		private void SaveAddressPresetsFile()
		{
			try
			{
				File.WriteAllText(AddressPresetsPath, JsonUtility.ToJson(addressPresets, true), new UTF8Encoding(false));
			}
			catch (Exception ex)
			{
				Debug.LogError("[SecurityConfigEditor] Failed to save address presets: " + ex);
			}
		}

		private static AddressPreset MakeStandardPreset()
		{
			return new AddressPreset
			{
				name = "snmo.fun (стандарт)",
				savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
				apiDomains = new[] { "api.snmo.fun", "api.swordandmagic.online" },
				cdnDomains = new[] { "cdn.snmo.fun", "cdn.swordandmagic.online" },
				siteUrls = new[] { "https://snmo.fun", "https://swordandmagic.online" },
				voiceUrls = new[] { "http://api.snmo.fun:8080", "http://api.swordandmagic.online:8080" },
				registPath = "/samapi/regist",
				loginPath = "/samapi/Login",
				getCodePath = "/samapi/Getcode",
				buyBinPath = "/samapi/Buybin",
				serverInfo297Path = "/samapi/serverinfo297",
				translateKeyPath = "/samapi/get_api_key.php",
				siteWebLoginPath = "/login",
				apiDomain = "api.snmo.fun",
				cdnDomain = "cdn.snmo.fun",
				cdn2Domain = "cdn.swordandmagic.online",
				registUrl = "",
				loginUrl = "",
				getCodeUrl = "",
				buyBinUrl = "",
				serverInfo297Url = "http://api.snmo.fun/samapi/serverinfo297",
				voiceBaseUrl = "http://api.snmo.fun:8080",
				translateKeyUrl = "",
				webLoginUrl = "",
				siteUrl = "https://snmo.fun",
				siteSsoPath = "/game/sso",
				siteCabinetPath = "/cabinet",
				siteBonusesPath = "/game/bonuses",
				siteTopUpPath = "/topup",
				siteBonusCountPath = "/api/game/bonus-count",
				siteVersionPath = "/api/game/version",
				siteLoginStartPath = "/api/game/login/start",
				siteLoginPollPath = "/api/game/login/poll",
				versionServerPort = "80",
				updateServerPort = "80",
				secondUpdateServerPort = "80",
				serverListPort = "80"
			};
		}

		private AddressPreset CaptureAddressPreset(string name)
		{
			SyncDerivedUrlsFromChannels();
			return new AddressPreset
			{
				name = name,
				savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
				apiDomains = SplitCsv(apiDomainsCsv),
				cdnDomains = SplitCsv(cdnDomainsCsv),
				siteUrls = SplitCsv(siteUrlsCsv),
				voiceUrls = SplitCsv(voiceUrlsCsv),
				registPath = registPath,
				loginPath = loginPath,
				getCodePath = getCodePath,
				buyBinPath = buyBinPath,
				serverInfo297Path = serverInfo297Path,
				translateKeyPath = translateKeyPath,
				siteWebLoginPath = siteWebLoginPath,
				apiDomain = apiDomain,
				cdnDomain = cdnDomain,
				cdn2Domain = cdn2Domain,
				registUrl = registUrl,
				loginUrl = loginUrl,
				getCodeUrl = getCodeUrl,
				buyBinUrl = buyBinUrl,
				serverInfo297Url = serverInfo297Url,
				voiceBaseUrl = voiceBaseUrl,
				translateKeyUrl = translateKeyUrl,
				webLoginUrl = webLoginUrl,
				siteUrl = siteUrl,
				siteSsoPath = siteSsoPath,
				siteCabinetPath = siteCabinetPath,
				siteBonusesPath = siteBonusesPath,
				siteTopUpPath = siteTopUpPath,
				siteBonusCountPath = siteBonusCountPath,
				siteVersionPath = siteVersionPath,
				siteLoginStartPath = siteLoginStartPath,
				siteLoginPollPath = siteLoginPollPath,
				versionServerPort = versionServerPort,
				updateServerPort = updateServerPort,
				secondUpdateServerPort = secondUpdateServerPort,
				serverListPort = serverListPort
			};
		}

		private static string[] ResolvePresetCdnDomains(AddressPreset p)
		{
			if (p.cdnDomains != null && p.cdnDomains.Length > 0) return p.cdnDomains;
			var list = new System.Collections.Generic.List<string>();
			if (!string.IsNullOrEmpty(p.cdnDomain)) list.Add(p.cdnDomain.Trim());
			if (!string.IsNullOrEmpty(p.cdn2Domain) && !string.Equals(p.cdn2Domain.Trim(), p.cdnDomain != null ? p.cdnDomain.Trim() : string.Empty, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(p.cdn2Domain.Trim());
			}
			return list.ToArray();
		}

		private void ApplyAddressPreset(AddressPreset p)
		{
			// Null/empty fields (older preset files) fall back to legacy single-domain/URL fields
			if (p.apiDomains != null && p.apiDomains.Length > 0)
			{
				apiDomainsCsv = JoinCsv(p.apiDomains);
			}
			else if (!string.IsNullOrEmpty(p.apiDomain))
			{
				apiDomainsCsv = p.apiDomain;
			}

			string[] presetCdns = ResolvePresetCdnDomains(p);
			if (presetCdns.Length > 0)
			{
				cdnDomainsCsv = JoinCsv(presetCdns);
			}

			if (p.siteUrls != null && p.siteUrls.Length > 0)
			{
				siteUrlsCsv = JoinCsv(p.siteUrls);
			}
			else if (!string.IsNullOrEmpty(p.siteUrl))
			{
				siteUrlsCsv = p.siteUrl;
			}

			if (p.voiceUrls != null && p.voiceUrls.Length > 0)
			{
				voiceUrlsCsv = JoinCsv(p.voiceUrls);
			}
			else if (!string.IsNullOrEmpty(p.voiceBaseUrl))
			{
				voiceUrlsCsv = p.voiceBaseUrl;
			}

			registPath = !string.IsNullOrEmpty(p.registPath) ? p.registPath : ExtractUrlPath(p.registUrl, registPath);
			loginPath = !string.IsNullOrEmpty(p.loginPath) ? p.loginPath : ExtractUrlPath(p.loginUrl, loginPath);
			getCodePath = !string.IsNullOrEmpty(p.getCodePath) ? p.getCodePath : ExtractUrlPath(p.getCodeUrl, getCodePath);
			buyBinPath = !string.IsNullOrEmpty(p.buyBinPath) ? p.buyBinPath : ExtractUrlPath(p.buyBinUrl, buyBinPath);
			serverInfo297Path = !string.IsNullOrEmpty(p.serverInfo297Path) ? p.serverInfo297Path : ExtractUrlPath(p.serverInfo297Url, serverInfo297Path);
			translateKeyPath = !string.IsNullOrEmpty(p.translateKeyPath) ? p.translateKeyPath : ExtractUrlPath(p.translateKeyUrl, translateKeyPath);
			siteWebLoginPath = !string.IsNullOrEmpty(p.siteWebLoginPath) ? p.siteWebLoginPath : ExtractUrlPath(p.webLoginUrl, siteWebLoginPath);

			siteSsoPath = p.siteSsoPath ?? siteSsoPath;
			siteCabinetPath = p.siteCabinetPath ?? siteCabinetPath;
			siteBonusesPath = p.siteBonusesPath ?? siteBonusesPath;
			siteTopUpPath = p.siteTopUpPath ?? siteTopUpPath;
			siteBonusCountPath = p.siteBonusCountPath ?? siteBonusCountPath;
			siteVersionPath = p.siteVersionPath ?? siteVersionPath;
			siteLoginStartPath = p.siteLoginStartPath ?? siteLoginStartPath;
			siteLoginPollPath = p.siteLoginPollPath ?? siteLoginPollPath;
			versionServerPort = p.versionServerPort ?? versionServerPort;
			updateServerPort = p.updateServerPort ?? updateServerPort;
			secondUpdateServerPort = p.secondUpdateServerPort ?? secondUpdateServerPort;
			serverListPort = p.serverListPort ?? serverListPort;

			SyncDerivedUrlsFromChannels();
			GUI.FocusControl(null);
			Debug.Log("[SecurityConfigEditor] Loaded address preset: " + p.name);
		}

		// Field-by-field differences between the window and a preset (for the "changed" hint)
		private int CountPresetDifferences(AddressPreset p)
		{
			AddressPreset c = CaptureAddressPreset(p.name);
			string pApis = (p.apiDomains != null && p.apiDomains.Length > 0) ? JoinCsv(p.apiDomains) : p.apiDomain;
			string[] pCdnsArr = ResolvePresetCdnDomains(p);
			string pCdns = pCdnsArr.Length > 0 ? JoinCsv(pCdnsArr) : null;
			string pSites = (p.siteUrls != null && p.siteUrls.Length > 0) ? JoinCsv(p.siteUrls) : p.siteUrl;
			string pVoices = (p.voiceUrls != null && p.voiceUrls.Length > 0) ? JoinCsv(p.voiceUrls) : p.voiceBaseUrl;

			string pRegist = !string.IsNullOrEmpty(p.registPath) ? p.registPath : ExtractUrlPath(p.registUrl, null);
			string pLogin = !string.IsNullOrEmpty(p.loginPath) ? p.loginPath : ExtractUrlPath(p.loginUrl, null);
			string pGetCode = !string.IsNullOrEmpty(p.getCodePath) ? p.getCodePath : ExtractUrlPath(p.getCodeUrl, null);
			string pBuyBin = !string.IsNullOrEmpty(p.buyBinPath) ? p.buyBinPath : ExtractUrlPath(p.buyBinUrl, null);
			string pServerInfo = !string.IsNullOrEmpty(p.serverInfo297Path) ? p.serverInfo297Path : ExtractUrlPath(p.serverInfo297Url, null);
			string pTranslate = !string.IsNullOrEmpty(p.translateKeyPath) ? p.translateKeyPath : ExtractUrlPath(p.translateKeyUrl, null);
			string pWebLogin = !string.IsNullOrEmpty(p.siteWebLoginPath) ? p.siteWebLoginPath : ExtractUrlPath(p.webLoginUrl, null);

			string[] a = { JoinCsv(c.apiDomains), JoinCsv(c.cdnDomains), JoinCsv(c.siteUrls), JoinCsv(c.voiceUrls), c.registPath, c.loginPath, c.getCodePath, c.buyBinPath, c.serverInfo297Path, c.translateKeyPath, c.siteWebLoginPath, c.siteSsoPath, c.siteCabinetPath, c.siteBonusesPath, c.siteTopUpPath, c.siteBonusCountPath, c.siteVersionPath, c.siteLoginStartPath, c.siteLoginPollPath, c.versionServerPort, c.updateServerPort, c.secondUpdateServerPort, c.serverListPort };
			string[] b = { pApis, pCdns, pSites, pVoices, pRegist, pLogin, pGetCode, pBuyBin, pServerInfo, pTranslate, pWebLogin, p.siteSsoPath, p.siteCabinetPath, p.siteBonusesPath, p.siteTopUpPath, p.siteBonusCountPath, p.siteVersionPath, p.siteLoginStartPath, p.siteLoginPollPath, p.versionServerPort, p.updateServerPort, p.secondUpdateServerPort, p.serverListPort };
			int n = 0;
			for (int i = 0; i < a.Length; i++)
			{
				if (b[i] != null && (a[i] ?? string.Empty) != b[i])
				{
					n++;
				}
			}
			return n;
		}

		private void DrawAddressPresets()
		{
			EnsureAddressPresetsLoaded();

			EditorGUILayout.LabelField("Пресети адрес", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);

			System.Collections.Generic.List<AddressPreset> list = addressPresets.presets;
			if (list.Count == 0)
			{
				EditorGUILayout.LabelField("Пресетів ще немає — збережіть поточні адреси нижче.", EditorStyles.miniLabel);
			}
			else
			{
				string[] names = new string[list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					names[i] = string.IsNullOrEmpty(list[i].name) ? ("#" + (i + 1)) : list[i].name;
				}
				if (selectedPresetIndex < 0 || selectedPresetIndex >= list.Count)
				{
					selectedPresetIndex = 0;
				}

				EditorGUILayout.BeginHorizontal();
				EditorGUI.BeginChangeCheck();
				selectedPresetIndex = EditorGUILayout.Popup("Пресет", selectedPresetIndex, names);
				if (EditorGUI.EndChangeCheck())
				{
					newPresetName = list[selectedPresetIndex].name;
				}
				GUI.backgroundColor = new Color(0.3f, 0.85f, 0.4f);
				if (GUILayout.Button("Завантажити", GUILayout.Width(100)))
				{
					ApplyAddressPreset(list[selectedPresetIndex]);
					EditorPrefs.SetString(ADDRESS_PRESET_PREF, list[selectedPresetIndex].name);
				}
				GUI.backgroundColor = Color.white;
				if (GUILayout.Button("Видалити", GUILayout.Width(70)))
				{
					AddressPreset del = list[selectedPresetIndex];
					if (EditorUtility.DisplayDialog("Видалити пресет", "Видалити пресет «" + del.name + "»?", "Видалити", "Скасувати"))
					{
						list.RemoveAt(selectedPresetIndex);
						selectedPresetIndex = Mathf.Clamp(selectedPresetIndex, 0, list.Count - 1);
						SaveAddressPresetsFile();
						GUIUtility.ExitGUI();
					}
				}
				EditorGUILayout.EndHorizontal();

				AddressPreset sel = list[selectedPresetIndex];
				int diff = CountPresetDifferences(sel);
				string info = "Збережено: " + (sel.savedAt ?? "?") + "   |   API: " + sel.apiDomain + "   |   ServerInfo297: " + sel.serverInfo297Url;
				EditorGUILayout.LabelField(info, EditorStyles.miniLabel);
				GUI.color = diff == 0 ? new Color(0.6f, 1f, 0.6f) : new Color(1f, 0.85f, 0.4f);
				EditorGUILayout.LabelField(diff == 0 ? "✔ Поля нижче збігаються з цим пресетом" : ("● Поля нижче відрізняються від пресету: " + diff), EditorStyles.miniBoldLabel);
				GUI.color = Color.white;
			}

			EditorGUILayout.Space(4);
			EditorGUILayout.BeginHorizontal();
			newPresetName = EditorGUILayout.TextField("Назва", newPresetName);
			GUI.enabled = !string.IsNullOrEmpty(newPresetName) && newPresetName.Trim().Length > 0;
			if (GUILayout.Button("Зберегти поточні адреси", GUILayout.Width(174)))
			{
				string presetName = newPresetName.Trim();
				int idx = list.FindIndex(p => p != null && p.name == presetName);
				if (idx < 0 || EditorUtility.DisplayDialog("Перезаписати пресет", "Пресет «" + presetName + "» уже є. Перезаписати його поточними адресами?", "Перезаписати", "Скасувати"))
				{
					AddressPreset np = CaptureAddressPreset(presetName);
					if (idx >= 0)
					{
						list[idx] = np;
					}
					else
					{
						list.Add(np);
						idx = list.Count - 1;
					}
					selectedPresetIndex = idx;
					EditorPrefs.SetString(ADDRESS_PRESET_PREF, presetName);
					SaveAddressPresetsFile();
					Debug.Log("[SecurityConfigEditor] Saved address preset: " + presetName);
				}
				GUIUtility.ExitGUI();
			}
			GUI.enabled = true;
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.LabelField("Пресет зберігає всі адреси цієї вкладки (домени, API, ServerInfo297Url, сайт, порти). Файл: " + ADDRESS_PRESETS_FILE + ". У гру адреси потрапляють лише після «Запекти в C# код».", EditorStyles.wordWrappedMiniLabel);
			EditorGUILayout.EndVertical();
		}

		// Simple sanity check: a wrong ServerInfo297Url makes UESysUtil.IsAllow hide every server cell
		private string CheckServerInfo297Url()
		{
			string u = (serverInfo297Url ?? string.Empty).Trim();
			if (u.Length == 0)
			{
				return "ServerInfo297Url порожній — клієнт не покаже жодного сервера (UESysUtil.IsAllow).";
			}
			Uri uri;
			if (!Uri.TryCreate(u, UriKind.Absolute, out uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
			{
				return "ServerInfo297Url має бути повною адресою http(s)://... — інакше список серверів буде порожній.";
			}
			if (!uri.AbsolutePath.EndsWith("/serverinfo297", StringComparison.OrdinalIgnoreCase))
			{
				return "ServerInfo297Url зазвичай закінчується на /samapi/serverinfo297. Перевірте адресу: з неправильною клієнт ховає всі сервери.";
			}
			if (!string.IsNullOrEmpty(apiDomain) && !string.Equals(uri.Host, apiDomain.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				return "Хост ServerInfo297Url (" + uri.Host + ") не збігається з ApiDomain (" + apiDomain + "). Якщо це не навмисно — виправте.";
			}
			return null;
		}

		// ==========================================
		// BOTTOM ACTION BUTTONS
		// ==========================================
		private void DrawBottomActions()
		{
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);

			EditorGUILayout.BeginHorizontal();

			// 1. Reload
			if (GUILayout.Button("🔄 Перезавантажити", GUILayout.Height(36), GUILayout.Width(130)))
			{
				LoadFromCurrentConfig();
				GUI.FocusControl(null);
			}

			// 2. Instant Debugconf Save
			GUI.backgroundColor = new Color(0.2f, 0.7f, 1f);
			if (GUILayout.Button("💾 Зберегти в debugconf.txt (Миттєво)", GUILayout.Height(36)))
			{
				SaveToDebugConf();
			}

			// 3. Bake to Code & PlayerSettings
			GUI.backgroundColor = new Color(0.9f, 0.7f, 0.2f);
			if (GUILayout.Button("🔨 Запекти в C# код та PlayerSettings", GUILayout.Height(36)))
			{
				BakeToCodeAndSettings();
			}

			GUI.backgroundColor = Color.white;
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.BeginHorizontal();
			string confPath = GetDebugConfPath();
			bool confExists = File.Exists(confPath);
			GUILayout.Label(confExists ? ("debugconf.txt: " + confPath) : "debugconf.txt немає — гра бере запечені в код значення", EditorStyles.miniLabel);
			GUI.enabled = confExists;
			if (GUILayout.Button("Відкрити папку", GUILayout.Width(110)))
			{
				EditorUtility.RevealInFinder(confPath);
			}
			if (GUILayout.Button("Видалити debugconf.txt", GUILayout.Width(150)))
			{
				if (EditorUtility.DisplayDialog("Видалити debugconf.txt", "Видалити " + confPath + "?\nГра (редактор і ПК-збірка на цьому комп'ютері) знову братиме запечені в код значення, Debug режим вимкнеться.", "Видалити", "Скасувати"))
				{
					try
					{
						File.Delete(confPath);
						useDebugMode = false;
						Platform.UseDebugSet = false;
						Debug.Log("[SecurityConfigEditor] Deleted " + confPath);
					}
					catch (Exception ex)
					{
						Debug.LogError("[SecurityConfigEditor] Cannot delete debugconf.txt: " + ex.Message);
					}
				}
				GUIUtility.ExitGUI();
			}
			GUI.enabled = true;
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(4);

			// 4. Master Apply All
			GUI.backgroundColor = new Color(0.3f, 0.85f, 0.4f);
			if (GUILayout.Button("🚀 Застосувати ВСЕ (debugconf.txt + C# Code + PlayerSettings)", GUILayout.Height(38)))
			{
				SaveToDebugConf();
				BakeToCodeAndSettings();
				EditorUtility.DisplayDialog("Успіх", "Всі конфігурації успішно збережені та застосовані (debugconf.txt, C# код та PlayerSettings)!", "OK");
			}
			GUI.backgroundColor = Color.white;

			EditorGUILayout.EndVertical();
		}

		private void AutoSaveDebugConf()
		{
			SaveToDebugConf();
		}

		private void SaveToDebugConf()
		{
			try
			{
				string path = GetDebugConfPath();
				string dir = Path.GetDirectoryName(path);
				if (!Directory.Exists(dir))
				{
					Directory.CreateDirectory(dir);
				}

				StringBuilder sb = new StringBuilder();
				sb.AppendLine($"UseDebugSet: {useDebugMode.ToString().ToLower()}");
				sb.AppendLine($"Platform: {(int)curPlatform}");
				sb.AppendLine($"GameID: {(int)gameId}");
				sb.AppendLine($"GameVersion: {gameVersion}");
				sb.AppendLine($"SkipUpdate: {skipUpdate.ToString().ToLower()}");
				sb.AppendLine($"IgnoreVersionCheck: {ignoreVersionCheck.ToString().ToLower()}");
				sb.AppendLine($"ForceNoSDK: {forceNoSDK.ToString().ToLower()}");
				sb.AppendLine($"UseUDP: {useUDP.ToString().ToLower()}");
				sb.AppendLine($"EnableVoice: {enableVoice.ToString().ToLower()}");
				sb.AppendLine($"CurResLoadType: {(int)curResLoadType}");
				sb.AppendLine($"LogType: {(int)logType}");
				sb.AppendLine($"LogStackTrace: {logStackTrace.ToString().ToLower()}");
				sb.AppendLine($"SoundMute: {soundMute.ToString().ToLower()}");
				sb.AppendLine($"DefaultLine: {defaultLine}");
				sb.AppendLine($"MaxBundleLoadCount: {maxBundleLoadCount}");
				sb.AppendLine($"MaxAssetLoadCount: {maxAssetLoadCount}");
				sb.AppendLine($"DelayTimeToCreate: {delayTimeToCreate.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
				sb.AppendLine($"EnableUIAdapterOnPC: {enableUIAdapterOnPC.ToString().ToLower()}");
				sb.AppendLine($"SkipAccessServerList: {skipAccessServerList.ToString().ToLower()}");
				sb.AppendLine($"iPhoneXScreenTest: {iPhoneXScreenTest.ToString().ToLower()}");
				sb.AppendLine($"ForcePhone: {forcePhone.ToString().ToLower()}");
				sb.AppendLine($"ForcePad: {forcePad.ToString().ToLower()}");
				sb.AppendLine($"ShowLoadDebugLog: {showLoadDebugLog.ToString().ToLower()}");

				SyncDerivedUrlsFromChannels();
				string[] apiArr = SplitCsv(apiDomainsCsv);
				string[] cdnArr = SplitCsv(cdnDomainsCsv);
				string[] siteArr = SplitCsv(siteUrlsCsv);
				string[] voiceArr = SplitCsv(voiceUrlsCsv);

				sb.AppendLine($"ApiDomains: \"{JoinCsvCompact(apiArr)}\"");
				sb.AppendLine($"CdnDomains: \"{JoinCsvCompact(cdnArr)}\"");
				sb.AppendLine($"SiteUrls: \"{JoinCsvCompact(siteArr)}\"");
				sb.AppendLine($"VoiceUrls: \"{JoinCsvCompact(voiceArr)}\"");
				sb.AppendLine($"VersionServerUrl: \"{apiDomain}\"");
				sb.AppendLine($"VersionServerPort: {versionServerPort}");
				sb.AppendLine($"UpdateServerUrl: \"{cdnDomain}\"");
				sb.AppendLine($"UpdateServerPort: {updateServerPort}");
				sb.AppendLine($"SecondUpdateServerUrl: \"{cdn2Domain}\"");
				sb.AppendLine($"SecondUpdateServerPort: {secondUpdateServerPort}");
				sb.AppendLine($"ServerListUrl: \"{apiDomain}\"");
				sb.AppendLine($"ServerListPort: {serverListPort}");
				sb.AppendLine($"SelfAURegisterUrl: \"{registUrl}\"");
				sb.AppendLine($"SelfAULoginUrl: \"{loginUrl}\"");

				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);

				// Ensure local jymf.txt exists in persistentDataPath for offline SkipAccessServerList
				string localJymf = Path.Combine(dir, "jymf.txt");
				string resJymf = Path.Combine(Application.dataPath, "Resources/serverlist/jymf.txt");
				if (File.Exists(resJymf) && (!File.Exists(localJymf) || skipAccessServerList))
				{
					File.Copy(resJymf, localJymf, true);
				}

				// Apply immediately to runtime static memory if editor is running
				Platform.CurPlatform = curPlatform;
				Platform.GameID = gameId;
				Platform.SkipUpdate = skipUpdate;
				Platform.IgnoreVersionCheck = ignoreVersionCheck;
				Platform.ForceNoSDK = forceNoSDK;
				Platform.UseUDP = useUDP;
				Platform.EnableVoice = enableVoice;
				Platform.CurResLoadType = curResLoadType;
				Platform.LogType = logType;
				Platform.LogStackTrace = logStackTrace;
				Platform.SoundMute = soundMute;
				Platform.DefaultLine = defaultLine;
				Platform.MaxBundleLoadCount = maxBundleLoadCount;
				Platform.MaxAssetLoadCount = maxAssetLoadCount;
				Platform.DelayTimeToCreate = delayTimeToCreate;
				Platform.EnableUIAdapterOnPC = enableUIAdapterOnPC;
				Platform.SkipAccessServerList = skipAccessServerList;
				Platform.ApiDomains = apiArr;
				Platform.CdnDomains = cdnArr;
				Platform.SiteUrls = siteArr;
				Platform.VoiceUrls = voiceArr;
				Platform.VersionServerUrl = apiDomain;
				Platform.VersionServerPort = versionServerPort;
				Platform.UpdateServerUrl = cdnDomain;
				Platform.UpdateServerPort = updateServerPort;
				Platform.SecondUpdateServerUrl = cdn2Domain;
				Platform.SecondUpdateServerPort = secondUpdateServerPort;
				Platform.ServerListUrl = apiDomain;
				Platform.ServerListPort = serverListPort;
				Platform.SelfAURegisterUrl = registUrl;
				Platform.SelfAULoginUrl = loginUrl;
				Platform.iPhoneXScreenTest = iPhoneXScreenTest;
				Platform.ForcePhone = forcePhone;
				Platform.ForcePad = forcePad;
				Platform.ShowLoadDebugLog = showLoadDebugLog;
				Platform.UseDebugSet = useDebugMode;
				UEGame.gameVersion = gameVersion;
				ServerChannelManager.ReloadFromConfig();

				Debug.Log($"[SecurityConfigEditor] Successfully saved to {path} and updated in-memory settings!");
			}
			catch (Exception ex)
			{
				Debug.LogError("[SecurityConfigEditor] Error saving debugconf.txt: " + ex);
			}
		}

		private void BakeToCodeAndSettings()
		{
			SaveToSecurityConfigFile();
			BakeToPlatformCode();
			BakeToUEGameCode();
			BakeToPlayerSettings();
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			Debug.Log("[SecurityConfigEditor] Successfully baked configuration to C# code and PlayerSettings!");
		}

		private void SaveToSecurityConfigFile()
		{
			string filePath = Path.Combine(Application.dataPath, "Scripts/Assembly-CSharp/UEPlatform/SecurityConfig.cs");
			if (!File.Exists(filePath))
			{
				Debug.LogError("[SecurityConfigEditor] SecurityConfig.cs not found at: " + filePath);
				return;
			}

			try
			{
				SyncDerivedUrlsFromChannels();
				StringBuilder sb = new StringBuilder();
				sb.AppendLine("using System;");
				sb.AppendLine("using System.Text;");
				sb.AppendLine();
				sb.AppendLine("namespace UEPlatform");
				sb.AppendLine("{");
				sb.AppendLine("\tpublic static class SecurityConfig");
				sb.AppendLine("\t{");
				sb.AppendLine("\t\tprivate static string Decrypt(byte[] data)");
				sb.AppendLine("\t\t{");
				sb.AppendLine("\t\t\tif (data == null || data.Length == 0) return string.Empty;");
				sb.AppendLine("\t\t\tbyte[] res = new byte[data.Length];");
				sb.AppendLine("\t\t\tfor (int i = 0; i < data.Length; i++)");
				sb.AppendLine("\t\t\t{");
				sb.AppendLine("\t\t\t\tres[i] = (byte)(data[i] ^ (byte)(0x5D + (i * 17)));");
				sb.AppendLine("\t\t\t}");
				sb.AppendLine("\t\t\treturn Encoding.UTF8.GetString(res);");
				sb.AppendLine("\t\t}");
				sb.AppendLine();
				sb.AppendLine("\t\tprivate static string[] DecryptArray(byte[][] items)");
				sb.AppendLine("\t\t{");
				sb.AppendLine("\t\t\tif (items == null || items.Length == 0) return new string[0];");
				sb.AppendLine("\t\t\tstring[] res = new string[items.Length];");
				sb.AppendLine("\t\t\tfor (int i = 0; i < items.Length; i++)");
				sb.AppendLine("\t\t\t{");
				sb.AppendLine("\t\t\t\tres[i] = Decrypt(items[i]);");
				sb.AppendLine("\t\t\t}");
				sb.AppendLine("\t\t\treturn res;");
				sb.AppendLine("\t\t}");
				sb.AppendLine();
				sb.AppendLine("\t\t// Host domains & base URLs (first = primary, remaining = ordered backups)");
				AppendEncryptedArrayField(sb, "ApiDomains", SplitCsv(apiDomainsCsv));
				AppendEncryptedArrayField(sb, "CdnDomains", SplitCsv(cdnDomainsCsv));
				AppendEncryptedArrayField(sb, "SiteUrls", SplitCsv(siteUrlsCsv));
				AppendEncryptedArrayField(sb, "VoiceUrls", SplitCsv(voiceUrlsCsv));
				sb.AppendLine();
				sb.AppendLine("\t\t// API paths (combined with active ApiDomain)");
				AppendEncryptedField(sb, "RegistPath", registPath);
				AppendEncryptedField(sb, "LoginPath", loginPath);
				AppendEncryptedField(sb, "GetCodePath", getCodePath);
				AppendEncryptedField(sb, "BuyBinPath", buyBinPath);
				AppendEncryptedField(sb, "ServerInfo297Path", serverInfo297Path);
				AppendEncryptedField(sb, "TranslateKeyPath", translateKeyPath);
				sb.AppendLine();
				sb.AppendLine("\t\t// Website paths (combined with active SiteUrl)");
				AppendEncryptedField(sb, "SiteWebLoginPath", siteWebLoginPath);
				AppendEncryptedField(sb, "SiteSsoPath", siteSsoPath);
				AppendEncryptedField(sb, "SiteCabinetPath", siteCabinetPath);
				AppendEncryptedField(sb, "SiteBonusesPath", siteBonusesPath);
				AppendEncryptedField(sb, "SiteTopUpPath", siteTopUpPath);
				AppendEncryptedField(sb, "SiteBonusCountPath", siteBonusCountPath);
				AppendEncryptedField(sb, "SiteVersionPath", siteVersionPath);
				AppendEncryptedField(sb, "SiteLoginStartPath", siteLoginStartPath);
				AppendEncryptedField(sb, "SiteLoginPollPath", siteLoginPollPath);
				sb.AppendLine();
				sb.AppendLine("\t\t// Backward-compatible accessors resolved against active channels");
				sb.AppendLine("\t\tpublic static string ApiDomain { get { return ServerChannelManager.GetActive(ServerChannelKind.Api); } }");
				sb.AppendLine("\t\tpublic static string CdnDomain { get { return ServerChannelManager.GetActive(ServerChannelKind.Cdn); } }");
				sb.AppendLine("\t\tpublic static string Cdn2Domain { get { return CdnDomains.Length > 1 ? CdnDomains[1] : (CdnDomains.Length > 0 ? CdnDomains[0] : string.Empty); } }");
				sb.AppendLine("\t\tpublic static string SiteUrl { get { return ServerChannelManager.GetActive(ServerChannelKind.Site); } }");
				sb.AppendLine("\t\tpublic static string VoiceBaseUrl { get { return ServerChannelManager.GetActive(ServerChannelKind.Voice); } }");
				sb.AppendLine();
				sb.AppendLine("\t\tpublic static string RegistUrl { get { return ServerChannelManager.BuildApiUrl(RegistPath); } }");
				sb.AppendLine("\t\tpublic static string LoginUrl { get { return ServerChannelManager.BuildApiUrl(LoginPath); } }");
				sb.AppendLine("\t\tpublic static string GetCodeUrl { get { return ServerChannelManager.BuildApiUrl(GetCodePath); } }");
				sb.AppendLine("\t\tpublic static string BuyBinUrl { get { return ServerChannelManager.BuildApiUrl(BuyBinPath); } }");
				sb.AppendLine("\t\tpublic static string ServerInfo297Url { get { return ServerChannelManager.BuildApiUrl(ServerInfo297Path); } }");
				sb.AppendLine("\t\tpublic static string TranslateKeyUrl { get { return ServerChannelManager.BuildApiUrl(TranslateKeyPath); } }");
				sb.AppendLine("\t\tpublic static string WebLoginUrl { get { return ServerChannelManager.BuildSiteUrl(SiteWebLoginPath); } }");
				sb.AppendLine("\t}");
				sb.AppendLine("}");

				File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
			}
			catch (Exception ex)
			{
				Debug.LogError("[SecurityConfigEditor] Error saving SecurityConfig.cs: " + ex);
			}
		}

		private void BakeToPlatformCode()
		{
			string filePath = Path.Combine(Application.dataPath, "Scripts/Assembly-CSharp/UEPlatform/Platform.cs");
			if (!File.Exists(filePath))
			{
				Debug.LogError("[SecurityConfigEditor] Platform.cs not found at: " + filePath);
				return;
			}

			try
			{
				string code = File.ReadAllText(filePath, Encoding.UTF8);

				code = Regex.Replace(code, @"CurPlatform\s*=\s*PLATFORM_TYPE\.[A-Za-z0-9_]+;", $"CurPlatform = PLATFORM_TYPE.{curPlatform};");
				code = Regex.Replace(code, @"GameID\s*=\s*(GAME_ID\.[A-Za-z0-9_]+|\(GAME_ID\)\d+);", $"GameID = (GAME_ID){(int)gameId};");
				code = Regex.Replace(code, @"SkipUpdate\s*=\s*(true|false);", $"SkipUpdate = {skipUpdate.ToString().ToLower()};");
				code = Regex.Replace(code, @"IgnoreVersionCheck\s*=\s*(true|false);", $"IgnoreVersionCheck = {ignoreVersionCheck.ToString().ToLower()};");
				code = Regex.Replace(code, @"ForceNoSDK\s*=\s*(true|false);", $"ForceNoSDK = {forceNoSDK.ToString().ToLower()};");
				code = Regex.Replace(code, @"UseUDP\s*=\s*(true|false);", $"UseUDP = {useUDP.ToString().ToLower()};");
				code = Regex.Replace(code, @"EnableVoice\s*=\s*(true|false);", $"EnableVoice = {enableVoice.ToString().ToLower()};");
				code = Regex.Replace(code, @"EnableUIAdapterOnPC\s*=\s*(true|false);", $"EnableUIAdapterOnPC = {enableUIAdapterOnPC.ToString().ToLower()};");
				code = Regex.Replace(code, @"CurResLoadType\s*=\s*(RES_LOAD_TYPE\.[A-Za-z0-9_]+|\(RES_LOAD_TYPE\)\d+);", $"CurResLoadType = (RES_LOAD_TYPE){(int)curResLoadType};");
				code = Regex.Replace(code, @"DefaultLine\s*=\s*\d+;", $"DefaultLine = {defaultLine};");
				code = Regex.Replace(code, @"MaxBundleLoadCount\s*=\s*\d+;", $"MaxBundleLoadCount = {maxBundleLoadCount};");
				code = Regex.Replace(code, @"MaxAssetLoadCount\s*=\s*\d+;", $"MaxAssetLoadCount = {maxAssetLoadCount};");
				code = Regex.Replace(code, @"DelayTimeToCreate\s*=\s*[\d\.]+f?;", $"DelayTimeToCreate = {delayTimeToCreate.ToString(System.Globalization.CultureInfo.InvariantCulture)}f;");
				code = Regex.Replace(code, @"SkipAccessServerList\s*=\s*(true|false);", $"SkipAccessServerList = {skipAccessServerList.ToString().ToLower()};");
				code = Regex.Replace(code, @"VersionServerPort\s*=\s*""[^""]*"";", $"VersionServerPort = \"{versionServerPort}\";");
				code = Regex.Replace(code, @"UpdateServerPort\s*=\s*""[^""]*"";", $"UpdateServerPort = \"{updateServerPort}\";");
				code = Regex.Replace(code, @"SecondUpdateServerPort\s*=\s*""[^""]*"";", $"SecondUpdateServerPort = \"{secondUpdateServerPort}\";");
				code = Regex.Replace(code, @"ServerListPort\s*=\s*""[^""]*"";", $"ServerListPort = \"{serverListPort}\";");

				File.WriteAllText(filePath, code, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				Debug.LogError("[SecurityConfigEditor] Error baking Platform.cs: " + ex);
			}
		}

		private void BakeToUEGameCode()
		{
			string filePath = Path.Combine(Application.dataPath, "Scripts/Assembly-CSharp/UEGame.cs");
			if (!File.Exists(filePath)) return;

			try
			{
				string code = File.ReadAllText(filePath, Encoding.UTF8);
				code = Regex.Replace(code, @"public\s+(static|const)\s+uint\s+gameVersion\s*=\s*\d+u?;", $"public static uint gameVersion = {gameVersion}u;");
				File.WriteAllText(filePath, code, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				Debug.LogError("[SecurityConfigEditor] Error baking UEGame.cs: " + ex);
			}
		}

		private void BakeToPlayerSettings()
		{
			try
			{
				PlayerSettings.bundleVersion = bundleVersion;
				PlayerSettings.Android.bundleVersionCode = androidBundleVersionCode;
				PlayerSettings.iOS.buildNumber = iosBuildNumber;
			}
			catch (Exception ex)
			{
				Debug.LogError("[SecurityConfigEditor] Error setting PlayerSettings: " + ex);
			}
		}

		private static void AppendEncryptedArrayField(StringBuilder sb, string fieldName, string[] values)
		{
			if (values == null || values.Length == 0)
			{
				sb.AppendLine($"\t\tpublic static readonly string[] {fieldName} = DecryptArray(new byte[0][]);");
				return;
			}
			sb.AppendLine($"\t\tpublic static readonly string[] {fieldName} = DecryptArray(new byte[][]");
			sb.AppendLine("\t\t{");
			for (int i = 0; i < values.Length; i++)
			{
				byte[] enc = Encrypt(values[i]);
				string bytesStr = string.Join(", ", Array.ConvertAll(enc, b => "0x" + b.ToString("X2")));
				string comma = (i + 1 < values.Length) ? "," : string.Empty;
				sb.AppendLine($"\t\t\tnew byte[] {{ {bytesStr} }}{comma}");
			}
			sb.AppendLine("\t\t});");
		}

		private static void AppendEncryptedField(StringBuilder sb, string fieldName, string value)
		{
			byte[] enc = Encrypt(value);
			string bytesStr = string.Join(", ", Array.ConvertAll(enc, b => "0x" + b.ToString("X2")));
			sb.AppendLine($"\t\tpublic static readonly string {fieldName} = Decrypt(new byte[] {{ {bytesStr} }});");
		}

		private static byte[] Encrypt(string input)
		{
			if (string.IsNullOrEmpty(input)) return new byte[0];
			byte[] bytes = Encoding.UTF8.GetBytes(input);
			byte[] result = new byte[bytes.Length];
			for (int i = 0; i < bytes.Length; i++)
			{
				result[i] = (byte)(bytes[i] ^ (byte)(OBFUSCATION_KEY + (i * 17)));
			}
			return result;
		}
	}
}
