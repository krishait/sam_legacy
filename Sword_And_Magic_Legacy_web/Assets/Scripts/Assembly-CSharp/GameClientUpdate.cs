using System;
using System.Collections;
using LitJson;
using UEEngine;
using UnityEngine;
using UnityEngine.Networking;

// Client update check for the "Update" icon on the login screen.
// The site (sam_v3, GET /api/game/version) returns the newest client per platform:
// {"ok":true,"android":{"version":"3.0.2","url":"/assets/download/android/sam3.0.2.apk","play":""},"windows":{...}}
// The installed version is Application.version (Player Settings -> Version).
public static class GameClientUpdate
{
	public static string VERSION_PATH { get { string v = UEPlatform.SecurityConfig.SiteVersionPath; return string.IsNullOrEmpty(v) ? "/api/game/version" : v.Trim(); } }

	public class Info
	{
		public string Version = string.Empty;

		public string Url = string.Empty;

		public bool IsNewer;
	}

	public static string Platform
	{
		get
		{
			return (Application.platform == RuntimePlatform.Android) ? "android" : "windows";
		}
	}

	public static string CurrentVersion
	{
		get
		{
			return Application.version;
		}
	}

	// done(info): null when the site could not be reached or answered badly.
	public static IEnumerator Check(Action<Info> done)
	{
		if (Application.platform == RuntimePlatform.WebGLPlayer)
		{
			if (done != null) done(null);
			yield break;
		}
		Info info = null;
		string[] candidates = UEPlatform.ServerChannelManager.IsAbsoluteHttpUrl(VERSION_PATH)
			? new[] { string.Empty }
			: UEPlatform.ServerChannelManager.GetCandidates(UEPlatform.ServerChannelKind.Site);
		if (candidates == null || candidates.Length == 0)
		{
			candidates = new[] { GameGoogleLogin.SITE_URL };
		}

		for (int i = 0; i < candidates.Length; i++)
		{
			string baseUrl = candidates[i];
			string url = string.IsNullOrEmpty(baseUrl) ? VERSION_PATH : GameGoogleLogin.SiteLink(baseUrl, VERSION_PATH);
			using (UnityWebRequest request = UnityWebRequest.Get(url))
			{
				request.SetRequestHeader("Accept", "application/json");
				request.timeout = 10;
				yield return request.SendWebRequest();
				string text = (request.downloadHandler != null) ? request.downloadHandler.text : null;
				try
				{
					if (request.result == UnityWebRequest.Result.Success && !string.IsNullOrEmpty(text))
					{
						JsonData data = JsonMapper.ToObject(text);
						if (data != null && data.IsObject && data.Keys.Contains(Platform) && data[Platform] != null && data[Platform].IsObject)
						{
							JsonData p = data[Platform];
							info = new Info();
							info.Version = GameGoogleLogin.GetString(p, "version").Trim();
							info.Url = GameGoogleLogin.GetString(p, "url").Trim();
							// Android: the APK from the site; Google Play only when there is no APK.
							if (info.Url == string.Empty)
							{
								info.Url = GameGoogleLogin.GetString(p, "play").Trim();
							}
							string activeSite = string.IsNullOrEmpty(baseUrl) ? GameGoogleLogin.SITE_URL : baseUrl.TrimEnd('/');
							if (info.Url.StartsWith("/"))
							{
								info.Url = activeSite + info.Url;
							}
							info.IsNewer = info.Version != string.Empty && CompareVersions(info.Version, CurrentVersion) > 0;
							if (!string.IsNullOrEmpty(baseUrl))
							{
								UEPlatform.ServerChannelManager.MarkSuccess(UEPlatform.ServerChannelKind.Site, baseUrl);
							}
							done(info);
							yield break;
						}
					}
				}
				catch (Exception ex)
				{
					UELogMan.LogError("GameClientUpdate: bad answer from " + url + ": " + ex.Message);
					info = null;
				}
				UELogMan.LogError("GameClientUpdate: check failed on " + url + ", http " + request.responseCode + " " + request.error);
			}
		}
		done(null);
	}

	// "3.0.10" > "3.0.2"; missing parts count as 0, non-numeric parts are ignored.
	public static int CompareVersions(string a, string b)
	{
		string[] pa = (a ?? string.Empty).Split('.');
		string[] pb = (b ?? string.Empty).Split('.');
		int n = Math.Max(pa.Length, pb.Length);
		for (int i = 0; i < n; i++)
		{
			int va = (i < pa.Length) ? ParsePart(pa[i]) : 0;
			int vb = (i < pb.Length) ? ParsePart(pb[i]) : 0;
			if (va != vb)
			{
				return (va > vb) ? 1 : -1;
			}
		}
		return 0;
	}

	private static int ParsePart(string s)
	{
		int value = 0;
		for (int i = 0; i < s.Length && char.IsDigit(s[i]); i++)
		{
			value = value * 10 + (s[i] - '0');
		}
		return value;
	}
}