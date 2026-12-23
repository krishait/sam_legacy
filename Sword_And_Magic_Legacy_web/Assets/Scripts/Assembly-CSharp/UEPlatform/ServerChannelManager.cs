using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using UEEngine;
using Update;

namespace UEPlatform
{
	public enum ServerChannelKind
	{
		Api,
		Cdn,
		Site,
		Voice
	}

	public static class ServerChannelManager
	{
		private static readonly object sLock = new object();
		private static readonly Dictionary<ServerChannelKind, List<string>> sChannels = new Dictionary<ServerChannelKind, List<string>>();
		private static readonly Dictionary<ServerChannelKind, string> sActive = new Dictionary<ServerChannelKind, string>();
		private static bool sInitialized;

		static ServerChannelManager()
		{
			ReloadFromConfig();
		}

		public static void ReloadFromConfig()
		{
			lock (sLock)
			{
				SetChannel(ServerChannelKind.Api, MergeLists(Platform.ApiDomains, SecurityConfig.ApiDomains));
				SetChannel(ServerChannelKind.Cdn, MergeLists(Platform.CdnDomains, SecurityConfig.CdnDomains));
				SetChannel(ServerChannelKind.Site, MergeLists(Platform.SiteUrls, SecurityConfig.SiteUrls));
#if UNITY_WEBGL && !UNITY_EDITOR
				List<string> webVoice = new List<string>();
				try
				{
					string abs = UnityEngine.Application.absoluteURL;
					if (!string.IsNullOrEmpty(abs))
					{
						Uri uri;
						if (Uri.TryCreate(abs, UriKind.Absolute, out uri) && (uri.Scheme == "http" || uri.Scheme == "https"))
						{
							AddRangeUnique(webVoice, new string[] { uri.GetLeftPart(UriPartial.Authority).TrimEnd('/') + "/voice" });
						}
					}
				}
				catch { }
				AddRangeUnique(webVoice, new string[] { "https://api.snmo.fun/voice" });
				SetChannel(ServerChannelKind.Voice, webVoice);
#else
				SetChannel(ServerChannelKind.Voice, MergeLists(Platform.VoiceUrls, SecurityConfig.VoiceUrls));
#endif
				sInitialized = true;
			}
		}

		private static List<string> MergeLists(string[] primary, string[] fallback)
		{
			List<string> list = new List<string>();
			AddRangeUnique(list, primary);
			AddRangeUnique(list, fallback);
			return list;
		}

		private static void AddRangeUnique(List<string> dst, string[] src)
		{
			if (src == null) return;
			for (int i = 0; i < src.Length; i++)
			{
				string item = NormalizeCandidate(src[i]);
				if (!string.IsNullOrEmpty(item) && !ContainsIgnoreCase(dst, item))
				{
					dst.Add(item);
				}
			}
		}

		private static bool ContainsIgnoreCase(List<string> list, string item)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (string.Equals(list[i], item, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		private static string NormalizeCandidate(string value)
		{
			if (string.IsNullOrEmpty(value)) return string.Empty;
			return value.Trim().TrimEnd('/');
		}

		private static void SetChannel(ServerChannelKind kind, List<string> list)
		{
			sChannels[kind] = list;
			string cur;
			if (!sActive.TryGetValue(kind, out cur) || string.IsNullOrEmpty(cur) || !ContainsIgnoreCase(list, cur))
			{
				sActive[kind] = list.Count > 0 ? list[0] : string.Empty;
			}
		}

		private static void EnsureInitialized()
		{
			if (!sInitialized)
			{
				ReloadFromConfig();
			}
		}

		public static void PrependRuntimeOverride(ServerChannelKind kind, string value)
		{
			string norm = NormalizeCandidate(value);
			if (string.IsNullOrEmpty(norm)) return;
			lock (sLock)
			{
				EnsureInitialized();
				List<string> list;
				if (!sChannels.TryGetValue(kind, out list) || list == null)
				{
					list = new List<string>();
					sChannels[kind] = list;
				}
				for (int i = list.Count - 1; i >= 0; i--)
				{
					if (string.Equals(list[i], norm, StringComparison.OrdinalIgnoreCase))
					{
						list.RemoveAt(i);
					}
				}
				list.Insert(0, norm);
				sActive[kind] = norm;
			}
		}

		public static string GetActive(ServerChannelKind kind)
		{
			lock (sLock)
			{
				EnsureInitialized();
				string val;
				if (sActive.TryGetValue(kind, out val) && !string.IsNullOrEmpty(val))
				{
					return val;
				}
				List<string> list;
				if (sChannels.TryGetValue(kind, out list) && list != null && list.Count > 0)
				{
					return list[0];
				}
				return string.Empty;
			}
		}

		public static string[] GetCandidates(ServerChannelKind kind)
		{
			lock (sLock)
			{
				EnsureInitialized();
				List<string> list;
				if (!sChannels.TryGetValue(kind, out list) || list == null || list.Count == 0)
				{
					return new string[0];
				}
				string active = GetActive(kind);
				List<string> ordered = new List<string>(list.Count);
				if (!string.IsNullOrEmpty(active))
				{
					ordered.Add(active);
				}
				for (int i = 0; i < list.Count; i++)
				{
					if (!string.Equals(list[i], active, StringComparison.OrdinalIgnoreCase))
					{
						ordered.Add(list[i]);
					}
				}
				return ordered.ToArray();
			}
		}

		public static void MarkSuccess(ServerChannelKind kind, string domainOrUrl)
		{
			string norm = NormalizeCandidate(domainOrUrl);
			if (string.IsNullOrEmpty(norm)) return;
			lock (sLock)
			{
				EnsureInitialized();
				sActive[kind] = norm;
			}
		}

		public static bool IsAbsoluteHttpUrl(string value)
		{
			if (string.IsNullOrEmpty(value)) return false;
			string v = value.Trim();
			return v.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || v.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
		}

		private static bool ShouldUseHttpsOnWebGL()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			string abs = UnityEngine.Application.absoluteURL;
			return !string.IsNullOrEmpty(abs) && abs.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
#else
			return false;
#endif
		}

		public static string NormalizeUrlForCurrentScheme(string url)
		{
			if (string.IsNullOrEmpty(url)) return url;
			if (ShouldUseHttpsOnWebGL() && url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
			{
				url = "https://" + url.Substring("http://".Length);
				if (url.Contains(":80/")) url = url.Replace(":80/", "/");
				else if (url.EndsWith(":80")) url = url.Substring(0, url.Length - 3);
			}
			return url;
		}

		public static string BuildApiUrl(string path)
		{
			return BuildApiUrl(GetActive(ServerChannelKind.Api), path);
		}

		public static string BuildApiUrl(string domainOrBase, string path)
		{
			if (IsAbsoluteHttpUrl(path)) return NormalizeUrlForCurrentScheme(path.Trim());
			string p = string.IsNullOrEmpty(path) ? string.Empty : (path.StartsWith("/") ? path : "/" + path);
			if (string.IsNullOrEmpty(domainOrBase)) return p;
			string root = domainOrBase.Trim().TrimEnd('/');
			if (!IsAbsoluteHttpUrl(root))
			{
				root = (ShouldUseHttpsOnWebGL() ? "https://" : "http://") + root;
			}
			return NormalizeUrlForCurrentScheme(root) + p;
		}

		public static string BuildSiteUrl(string path)
		{
			if (IsAbsoluteHttpUrl(path)) return path.Trim();
			string root = GetActive(ServerChannelKind.Site);
			if (string.IsNullOrEmpty(root)) root = "https://snmo.fun";
			root = root.Trim().TrimEnd('/');
			if (!IsAbsoluteHttpUrl(root))
			{
				root = "https://" + root;
			}
			if (string.IsNullOrEmpty(path)) return root + "/";
			return root + (path.StartsWith("/") ? path : "/" + path);
		}

		public static string[] GetApiHttpUrls(string pathOrUrl)
		{
			if (IsAbsoluteHttpUrl(pathOrUrl))
			{
				return new string[] { pathOrUrl.Trim() };
			}
			string[] cands = GetCandidates(ServerChannelKind.Api);
			if (cands == null || cands.Length == 0)
			{
				return new string[0];
			}
			string[] urls = new string[cands.Length];
			for (int i = 0; i < cands.Length; i++)
			{
				urls[i] = BuildApiUrl(cands[i], pathOrUrl);
			}
			return urls;
		}

		public static void ConfigureDownloadParam(UEDownLoadParam param, ServerChannelKind kind, string port, string relativePath, bool failoverOnHttp4xx)
		{
			if (param == null) return;
			param.FailoverChannel = kind;
			param.FailoverOnHttp4xx = failoverOnHttp4xx;
			string[] cands = GetCandidates(kind);
			if (cands == null || cands.Length == 0)
			{
				param.CandidateDomains = new string[0];
				param.CandidateUrls = string.IsNullOrEmpty(param.URL) ? new string[0] : new string[] { param.URL };
				return;
			}
			param.CandidateDomains = cands;
			param.CandidateUrls = new string[cands.Length];
			string rel = string.IsNullOrEmpty(relativePath) ? string.Empty : relativePath.TrimStart('/');
			for (int i = 0; i < cands.Length; i++)
			{
				string host = cands[i];
				string hostWithPort = host;
				bool useHttps = ShouldUseHttpsOnWebGL();
				if (!IsAbsoluteHttpUrl(host))
				{
					if (!string.IsNullOrEmpty(port) && port != "80" && !(useHttps && port == "443") && !host.Contains(":"))
					{
						hostWithPort = host + ":" + port;
					}
					hostWithPort = (useHttps ? "https://" : "http://") + hostWithPort;
				}
				param.CandidateUrls[i] = NormalizeUrlForCurrentScheme(hostWithPort).TrimEnd('/') + "/" + rel;
			}
			if (string.IsNullOrEmpty(param.URL) && param.CandidateUrls.Length > 0)
			{
				param.URL = param.CandidateUrls[0];
			}
		}

		public static void PostApiJsonAsync(string path, string postData, Action<int, string> onDone, string overrideUrl = null)
		{
			if (!string.IsNullOrEmpty(overrideUrl))
			{
				SamWebGLCoroutines.PostJson(new string[] { overrideUrl }, null, null, postData, onDone);
				return;
			}
			if (IsAbsoluteHttpUrl(path))
			{
				SamWebGLCoroutines.PostJson(new string[] { path }, null, null, postData, onDone);
				return;
			}
			string[] cands = GetCandidates(ServerChannelKind.Api);
			string[] urls = GetApiHttpUrls(path);
			SamWebGLCoroutines.PostJson(urls, cands, ServerChannelKind.Api, postData, onDone);
		}

		public static string PostApiJson(string path, string postData, out int statusCode, string overrideUrl = null)
		{
			statusCode = 0;
			if (!string.IsNullOrEmpty(overrideUrl))
			{
				return SendHttpPost(overrideUrl, postData, out statusCode);
			}
			if (IsAbsoluteHttpUrl(path))
			{
				return SendHttpPost(path, postData, out statusCode);
			}
			string[] cands = GetCandidates(ServerChannelKind.Api);
			if (cands == null || cands.Length == 0)
			{
				return string.Empty;
			}
			string lastResponse = string.Empty;
			for (int i = 0; i < cands.Length; i++)
			{
				string url = BuildApiUrl(cands[i], path);
				int code;
				string resp = SendHttpPost(url, postData, out code);
				if (code == 200)
				{
					statusCode = code;
					MarkSuccess(ServerChannelKind.Api, cands[i]);
					return resp;
				}
				statusCode = code;
				lastResponse = resp;
			}
			return lastResponse;
		}

		private static string SendHttpPost(string url, string postData, out int statusCode)
		{
			statusCode = 0;
			try
			{
				byte[] bytes = Encoding.UTF8.GetBytes(postData ?? string.Empty);
				HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
				req.Method = "POST";
				req.ContentType = "application/json";
				req.Timeout = 10000;
				req.ReadWriteTimeout = 10000;
				req.ContentLength = bytes.Length;
				using (Stream reqStream = req.GetRequestStream())
				{
					reqStream.Write(bytes, 0, bytes.Length);
				}
				using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
				{
					statusCode = (int)resp.StatusCode;
					using (StreamReader reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
					{
						return reader.ReadToEnd();
					}
				}
			}
			catch (WebException ex)
			{
				HttpWebResponse errResp = ex.Response as HttpWebResponse;
				if (errResp != null)
				{
					statusCode = (int)errResp.StatusCode;
					try
					{
						using (StreamReader reader = new StreamReader(errResp.GetResponseStream(), Encoding.UTF8))
						{
							return reader.ReadToEnd();
						}
					}
					catch { }
				}
				UELogMan.LogError("ServerChannelManager.PostApiJson error (" + url + "): " + ex.Message);
				return string.Empty;
			}
			catch (Exception ex)
			{
				UELogMan.LogError("ServerChannelManager.PostApiJson error (" + url + "): " + ex.Message);
				return string.Empty;
			}
		}
	}
}
