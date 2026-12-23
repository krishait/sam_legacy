using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace UEPlatform
{
	public class SamWebGLCoroutines : MonoBehaviour
	{
		private static SamWebGLCoroutines sInstance;

		private static SamWebGLCoroutines EnsureInstance()
		{
			if (sInstance == null)
			{
				GameObject go = new GameObject("SamWebGLCoroutines");
				DontDestroyOnLoad(go);
				sInstance = go.AddComponent<SamWebGLCoroutines>();
			}
			return sInstance;
		}

		public static Coroutine Run(IEnumerator routine)
		{
			return EnsureInstance().StartCoroutine(routine);
		}

		public static void GetBytes(string[] urls, string[] domains, ServerChannelKind? failoverChannel, bool failoverOnHttp4xx, Action<byte[], int> onDone)
		{
			Run(GetBytesRoutine(urls, domains, failoverChannel, failoverOnHttp4xx, onDone));
		}

		private static IEnumerator GetBytesRoutine(string[] urls, string[] domains, ServerChannelKind? failoverChannel, bool failoverOnHttp4xx, Action<byte[], int> onDone)
		{
			int lastCode = 0;
			if (urls != null)
			{
				for (int i = 0; i < urls.Length; i++)
				{
					string url = urls[i];
					if (string.IsNullOrEmpty(url)) continue;
					using (UnityWebRequest uwr = UnityWebRequest.Get(url))
					{
						uwr.timeout = 10;
						yield return uwr.SendWebRequest();
						lastCode = (int)uwr.responseCode;
						if (uwr.result == UnityWebRequest.Result.Success && uwr.downloadHandler != null && uwr.downloadHandler.data != null)
						{
							if (failoverChannel.HasValue && domains != null && i < domains.Length)
							{
								ServerChannelManager.MarkSuccess(failoverChannel.Value, domains[i]);
							}
							if (onDone != null) onDone(uwr.downloadHandler.data, lastCode);
							yield break;
						}
						if (!failoverOnHttp4xx && lastCode >= 400 && lastCode < 500)
						{
							if (failoverChannel.HasValue && domains != null && i < domains.Length)
							{
								ServerChannelManager.MarkSuccess(failoverChannel.Value, domains[i]);
							}
							break;
						}
					}
				}
			}
			if (onDone != null) onDone(null, lastCode);
		}

		public static void PostJson(string[] urls, string[] domains, ServerChannelKind? failoverChannel, string postData, Action<int, string> onDone)
		{
			Run(PostJsonRoutine(urls, domains, failoverChannel, postData, onDone));
		}

		private static IEnumerator PostJsonRoutine(string[] urls, string[] domains, ServerChannelKind? failoverChannel, string postData, Action<int, string> onDone)
		{
			int lastCode = 0;
			string lastText = string.Empty;
			byte[] payload = Encoding.UTF8.GetBytes(postData ?? string.Empty);
			if (urls != null)
			{
				for (int i = 0; i < urls.Length; i++)
				{
					string url = urls[i];
					if (string.IsNullOrEmpty(url)) continue;
					using (UnityWebRequest uwr = new UnityWebRequest(url, "POST"))
					{
						uwr.uploadHandler = new UploadHandlerRaw(payload);
						uwr.downloadHandler = new DownloadHandlerBuffer();
						uwr.SetRequestHeader("Content-Type", "application/json");
						uwr.SetRequestHeader("Accept", "application/json");
						uwr.timeout = 10;
						yield return uwr.SendWebRequest();
						lastCode = (int)uwr.responseCode;
						lastText = (uwr.downloadHandler != null && uwr.downloadHandler.text != null) ? uwr.downloadHandler.text : string.Empty;
						if (uwr.result == UnityWebRequest.Result.Success && lastCode == 200)
						{
							if (failoverChannel.HasValue && domains != null && i < domains.Length)
							{
								ServerChannelManager.MarkSuccess(failoverChannel.Value, domains[i]);
							}
							if (onDone != null) onDone(lastCode, lastText);
							yield break;
						}
					}
				}
			}
			if (onDone != null) onDone(lastCode, lastText);
		}
	}
}
