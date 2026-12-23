using System;
using System.Collections;
using System.Text;
using LitJson;
using UEEngine;
using UnityEngine;
using UnityEngine.Networking;

// Google / Telegram login through the website (sam_v3, src/Domain/GameLogin.php):
// start -> open the site page in the browser -> poll until the player signs in with Google there.
// The site answers with the same uid + token as samapi/Login.php, so the game server sees a normal login.
public static class GameGoogleLogin
{
	// Website (sam_v3) links of the game buttons. Edited in Tools > Server & Platform Config Editor
	// ("Сайт: посилання кнопок гри"), baked into UEPlatform.SecurityConfig. Empty = these defaults.
	public static string SITE_URL { get { return Cfg(UEPlatform.ServerChannelManager.GetActive(UEPlatform.ServerChannelKind.Site), "https://snmo.fun").TrimEnd('/'); } }

	public static string START_PATH { get { return Cfg(UEPlatform.SecurityConfig.SiteLoginStartPath, "/api/game/login/start"); } }

	public static string POLL_PATH { get { return Cfg(UEPlatform.SecurityConfig.SiteLoginPollPath, "/api/game/login/poll"); } }

	public static string SSO_PATH { get { return Cfg(UEPlatform.SecurityConfig.SiteSsoPath, "/game/sso"); } }

	public static string CABINET_PATH { get { return Cfg(UEPlatform.SecurityConfig.SiteCabinetPath, "/cabinet"); } }

	private static string Cfg(string value, string fallback)
	{
		return string.IsNullOrEmpty(value) ? fallback : value.Trim();
	}

	// Path on the site -> full URL. A full http(s) address is returned as is.
	public static string SiteLink(string path)
	{
		return SiteLink(SITE_URL, path);
	}

	public static string SiteLink(string baseUrl, string path)
	{
		string root = string.IsNullOrEmpty(baseUrl) ? SITE_URL : baseUrl.TrimEnd('/');
		if (string.IsNullOrEmpty(path))
		{
			return root + "/";
		}
		if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return path;
		}
		return root + (path.StartsWith("/") ? path : "/" + path);
	}

	public const float POLL_INTERVAL = 2f;

	public const float MAX_WAIT_SECONDS = 600f;

	public const string PREF_LOGIN_TYPE = "loginType";

	public const string PREF_GOOGLE_UID = "googleUid";

	public const string PREF_GOOGLE_TOKEN = "googleToken";

	public const string LOGIN_TYPE_GOOGLE = "google";

	public const string LOGIN_TYPE_PASSWORD = "password";

	public const string LOGIN_TYPE_TELEGRAM = "telegram";

	public static bool IsSocialType(string loginType)
	{
		return loginType == LOGIN_TYPE_GOOGLE || loginType == LOGIN_TYPE_TELEGRAM;
	}

	public static string ProviderName(string loginType)
	{
		return (loginType == LOGIN_TYPE_TELEGRAM) ? "Telegram" : "Google";
	}

	// done(data, error): data is the parsed JSON answer (also for HTTP errors that carry JSON), error = "network" when there is none.
	public static IEnumerator Post(string path, JsonData body, Action<JsonData, string> done)
	{
		string[] candidates = UEPlatform.ServerChannelManager.IsAbsoluteHttpUrl(path)
			? new[] { string.Empty }
			: UEPlatform.ServerChannelManager.GetCandidates(UEPlatform.ServerChannelKind.Site);
		if (candidates == null || candidates.Length == 0)
		{
			candidates = new[] { SITE_URL };
		}

		byte[] payload = Encoding.UTF8.GetBytes(body.ToJson());
		for (int i = 0; i < candidates.Length; i++)
		{
			string baseUrl = candidates[i];
			string url = string.IsNullOrEmpty(baseUrl) ? path : SiteLink(baseUrl, path);
			using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
			{
				request.uploadHandler = new UploadHandlerRaw(payload);
				request.downloadHandler = new DownloadHandlerBuffer();
				request.SetRequestHeader("Content-Type", "application/json");
				request.SetRequestHeader("Accept", "application/json");
				request.timeout = 10;
				yield return request.SendWebRequest();
				string text = (request.downloadHandler != null) ? request.downloadHandler.text : null;
				JsonData data = null;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						data = JsonMapper.ToObject(text);
					}
					catch (Exception ex)
					{
						UELogMan.LogError("GameGoogleLogin: bad answer from " + url + ": " + ex.Message);
					}
				}
				if (data != null && data.IsObject)
				{
					if (!string.IsNullOrEmpty(baseUrl))
					{
						UEPlatform.ServerChannelManager.MarkSuccess(UEPlatform.ServerChannelKind.Site, baseUrl);
					}
					done(data, null);
					yield break;
				}
				UELogMan.LogError("GameGoogleLogin: no answer from " + url + ", http " + request.responseCode + " " + request.error);
			}
		}
		done(null, "network");
	}

	public static string GetString(JsonData data, string key)
	{
		if (data == null || !data.IsObject || !data.Keys.Contains(key) || data[key] == null)
		{
			return string.Empty;
		}
		return data[key].ToString();
	}

	public static bool GetBool(JsonData data, string key)
	{
		if (data == null || !data.IsObject || !data.Keys.Contains(key) || data[key] == null)
		{
			return false;
		}
		if (data[key].IsBoolean)
		{
			return (bool)data[key];
		}
		string text = data[key].ToString();
		return text == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase);
	}

	// Error code from the site -> text key of LoginScreenText.
	public static string ErrorTextKey(string error)
	{
		switch (error)
		{
		case "disabled":
			return LoginScreenText.GOOGLE_DISABLED;
		case "expired":
		case "used":
		case "not_found":
		case "state":
			return LoginScreenText.GOOGLE_EXPIRED;
		case "email_exists":
			return LoginScreenText.GOOGLE_EMAIL_EXISTS;
		case "blocked":
			return LoginScreenText.GOOGLE_BLOCKED;
		case "cancelled":
			return LoginScreenText.GOOGLE_CANCELLED;
		case "network":
			return LoginScreenText.GOOGLE_NETWORK;
		default:
			return LoginScreenText.GOOGLE_FAILED;
		}
	}
}