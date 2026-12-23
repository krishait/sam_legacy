using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// In-game web pages (sam_v3 site: cabinet, shop, top-up, news ...).
//   SamWebView.Open("https://snmo.fun/...")     any URL
//   SamWebView.OpenSite("/cabinet")             path on the site (GameGoogleLogin.SITE_URL)
// Android: native window over the game (Assets/Plugins/Android/SamWebView.java).
// Windows (PC build and editor): Microsoft Edge in app mode (own window, no address bar,
// own profile in %LOCALAPPDATA%\SwordAndMagic\WebView); without Edge: default browser.
// Other platforms: default browser.
// Page -> game: JavaScript SamGame.postMessage("text") / SamGame.close() or link samgame://...
// (Android only). Messages arrive in OnMessage on the Unity main thread.
public static class SamWebView
{
	public const string ANDROID_CLASS = "fun.snmo.samwebview.SamWebView";

	public static event Action<string> OnMessage;

	public static event Action<string> OnLoaded;

	public static event Action<string> OnError;

	public static event Action OnClosed;

	private static bool _open;

	public static bool IsOpen
	{
		get
		{
			return _open;
		}
	}

	public static void OpenSite(string path, string title = null)
	{
		if (string.IsNullOrEmpty(path))
		{
			path = "/";
		}
		if (!path.StartsWith("/"))
		{
			path = "/" + path;
		}
		Open(GameGoogleLogin.SiteLink(path), title);
	}

	public static void Open(string url, string title = null)
	{
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		Debug.Log("SamWebView.Open " + url.Split('?')[0]); // no query: it can hold the login token
#if UNITY_ANDROID && !UNITY_EDITOR
		if (OpenAndroid(url, title))
		{
			return;
		}
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
		if (OpenEdgeApp(url))
		{
			return;
		}
#endif
		Application.OpenURL(url);
	}

	public static void Close()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			using (AndroidJavaClass cls = new AndroidJavaClass(ANDROID_CLASS))
			{
				cls.CallStatic("close");
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("SamWebView.Close: " + e.Message);
		}
#endif
	}

	// Runs JavaScript in the open page (Android only).
	public static void EvalJS(string js)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		if (!_open || string.IsNullOrEmpty(js))
		{
			return;
		}
		try
		{
			using (AndroidJavaClass cls = new AndroidJavaClass(ANDROID_CLASS))
			{
				cls.CallStatic("evaluateJavascript", js);
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("SamWebView.EvalJS: " + e.Message);
		}
#endif
	}

	// Forgets the site login inside the game webview (Android: cookies; Windows: Edge profile is kept).
	public static void ClearCookies()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			using (AndroidJavaClass cls = new AndroidJavaClass(ANDROID_CLASS))
			{
				cls.CallStatic("clearCookies");
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("SamWebView.ClearCookies: " + e.Message);
		}
#endif
	}

	private static void Dispatch(string type, string data)
	{
		try
		{
			switch (type)
			{
			case "opened":
				_open = true;
				break;
			case "loaded":
				if (OnLoaded != null)
				{
					OnLoaded(data);
				}
				break;
			case "error":
				Debug.LogWarning("SamWebView error: " + data);
				if (OnError != null)
				{
					OnError(data);
				}
				break;
			case "message":
				Debug.Log("SamWebView message: " + data);
				if (OnMessage != null)
				{
					OnMessage(data);
				}
				break;
			case "closed":
				_open = false;
				if (OnClosed != null)
				{
					OnClosed();
				}
				break;
			}
		}
		catch (Exception e)
		{
			Debug.LogException(e);
		}
	}

#if UNITY_ANDROID && !UNITY_EDITOR
	private static bool OpenAndroid(string url, string title)
	{
		try
		{
			Pump.Ensure();
			using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
			using (AndroidJavaClass cls = new AndroidJavaClass(ANDROID_CLASS))
			{
				cls.CallStatic("open", activity, url, title ?? string.Empty, new JavaListener());
			}
			return true;
		}
		catch (Exception e)
		{
			Debug.LogWarning("SamWebView: native webview failed, using browser: " + e.Message);
			return false;
		}
	}

	// Called by Java on the Android UI / JavaScript thread: queue for the Unity main thread.
	private class JavaListener : AndroidJavaProxy
	{
		public JavaListener()
			: base(ANDROID_CLASS + "$Listener")
		{
		}

		public void onEvent(string type, string data)
		{
			Pump.Enqueue(type, data);
		}
	}

	private class Pump : MonoBehaviour
	{
		private static Pump _instance;

		private static readonly Queue<KeyValuePair<string, string>> _queue = new Queue<KeyValuePair<string, string>>();

		public static void Ensure()
		{
			if (_instance == null)
			{
				GameObject go = new GameObject("SamWebViewPump");
				UnityEngine.Object.DontDestroyOnLoad(go);
				_instance = go.AddComponent<Pump>();
			}
		}

		public static void Enqueue(string type, string data)
		{
			lock (_queue)
			{
				_queue.Enqueue(new KeyValuePair<string, string>(type, data));
			}
		}

		private void Update()
		{
			while (true)
			{
				KeyValuePair<string, string> item;
				lock (_queue)
				{
					if (_queue.Count == 0)
					{
						return;
					}
					item = _queue.Dequeue();
				}
				Dispatch(item.Key, item.Value);
			}
		}
	}
#endif

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
	private static string FindEdge()
	{
		string[] roots = new string[3]
		{
			Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
			Environment.GetEnvironmentVariable("ProgramFiles"),
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
		};
		foreach (string root in roots)
		{
			if (string.IsNullOrEmpty(root))
			{
				continue;
			}
			string path = Path.Combine(root, "Microsoft\\Edge\\Application\\msedge.exe");
			if (File.Exists(path))
			{
				return path;
			}
		}
		return null;
	}

	private static bool OpenEdgeApp(string url)
	{
		try
		{
			string edge = FindEdge();
			if (edge == null)
			{
				return false;
			}
			string profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SwordAndMagic\\WebView");
			Directory.CreateDirectory(profile);
			int w = Mathf.Clamp(Screen.currentResolution.width * 2 / 3, 800, 1400);
			int h = Mathf.Clamp(Screen.currentResolution.height * 3 / 4, 600, 1000);
			int x = Mathf.Max(0, (Screen.currentResolution.width - w) / 2);
			int y = Mathf.Max(0, (Screen.currentResolution.height - h) / 2);
			System.Diagnostics.ProcessStartInfo info = new System.Diagnostics.ProcessStartInfo();
			info.FileName = edge;
			info.Arguments = string.Format("--app=\"{0}\" --user-data-dir=\"{1}\" --window-size={2},{3} --window-position={4},{5} --no-first-run --no-default-browser-check --disable-features=msEdgeSidebarV2", url.Replace("\"", "%22"), profile, w, h, x, y);
			info.UseShellExecute = false;
			System.Diagnostics.Process.Start(info);
			return true;
		}
		catch (Exception e)
		{
			Debug.LogWarning("SamWebView: Edge failed, using browser: " + e.Message);
			return false;
		}
	}
#endif
}
