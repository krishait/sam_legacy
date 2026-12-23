using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class UniWebView : MonoBehaviour
{
	public delegate void LoadCompleteDelegate(UniWebView webView, bool success, string errorMessage);

	public delegate void LoadBeginDelegate(UniWebView webView, string loadingUrl);

	public delegate void ReceivedMessageDelegate(UniWebView webView, UniWebViewMessage message);

	public delegate void EvalJavaScriptFinishedDelegate(UniWebView webView, string result);

	public delegate bool WebViewShouldCloseDelegate(UniWebView webView);

	public delegate void ReceivedKeyCodeDelegate(UniWebView webView, int keyCode);

	public delegate UniWebViewEdgeInsets InsetsForScreenOreitationDelegate(UniWebView webView, UniWebViewOrientation orientation);

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private LoadCompleteDelegate OnLoadComplete__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private LoadBeginDelegate OnLoadBegin__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ReceivedMessageDelegate OnReceivedMessage__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private EvalJavaScriptFinishedDelegate OnEvalJavaScriptFinished__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private WebViewShouldCloseDelegate OnWebViewShouldClose__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ReceivedKeyCodeDelegate OnReceivedKeyCode__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private InsetsForScreenOreitationDelegate InsetsForScreenOreitation__BackingField;

	[SerializeField]
	private UniWebViewEdgeInsets _insets = new UniWebViewEdgeInsets(0, 0, 0, 0);

	public string url;

	public bool loadOnStart;

	public bool autoShowWhenLoadComplete;

	private bool _backButtonEnable = true;

	private bool _bouncesEnable;

	private bool _zoomEnable;

	private string _currentGUID;

	private int _lastScreenHeight;

	public bool toolBarShow;

	private Rect _webViewRect;

	private Texture2D _texture;

	private string _inputString;

	private int _webViewId;

	private bool _hidden;

	public UniWebViewEdgeInsets insets
	{
		get
		{
			return _insets;
		}
		set
		{
			if (_insets != value)
			{
				ForceUpdateInsetsInternal(value);
			}
		}
	}

	public string currentUrl
	{
		get
		{
			return UniWebViewPlugin.GetCurrentUrl(base.gameObject.name);
		}
	}

	public bool backButtonEnable
	{
		get
		{
			return _backButtonEnable;
		}
		set
		{
			if (_backButtonEnable != value)
			{
				_backButtonEnable = value;
				UniWebViewPlugin.SetBackButtonEnable(base.gameObject.name, _backButtonEnable);
			}
		}
	}

	public bool bouncesEnable
	{
		get
		{
			return _bouncesEnable;
		}
		set
		{
			if (_bouncesEnable != value)
			{
				_bouncesEnable = value;
				UniWebViewPlugin.SetBounces(base.gameObject.name, _bouncesEnable);
			}
		}
	}

	public bool zoomEnable
	{
		get
		{
			return _zoomEnable;
		}
		set
		{
			if (_zoomEnable != value)
			{
				_zoomEnable = value;
				UniWebViewPlugin.SetZoomEnable(base.gameObject.name, _zoomEnable);
			}
		}
	}

	public string userAgent
	{
		get
		{
			return UniWebViewPlugin.GetUserAgent(base.gameObject.name);
		}
	}

	public event LoadCompleteDelegate OnLoadComplete
	{
		add
		{
			LoadCompleteDelegate loadCompleteDelegate = OnLoadComplete__BackingField;
			LoadCompleteDelegate loadCompleteDelegate2;
			do
			{
				loadCompleteDelegate2 = loadCompleteDelegate;
				loadCompleteDelegate = Interlocked.CompareExchange(ref OnLoadComplete__BackingField, (LoadCompleteDelegate)Delegate.Combine(loadCompleteDelegate2, value), loadCompleteDelegate);
			}
			while ((object)loadCompleteDelegate != loadCompleteDelegate2);
		}
		remove
		{
			LoadCompleteDelegate loadCompleteDelegate = OnLoadComplete__BackingField;
			LoadCompleteDelegate loadCompleteDelegate2;
			do
			{
				loadCompleteDelegate2 = loadCompleteDelegate;
				loadCompleteDelegate = Interlocked.CompareExchange(ref OnLoadComplete__BackingField, (LoadCompleteDelegate)Delegate.Remove(loadCompleteDelegate2, value), loadCompleteDelegate);
			}
			while ((object)loadCompleteDelegate != loadCompleteDelegate2);
		}
	}

	public event LoadBeginDelegate OnLoadBegin
	{
		add
		{
			LoadBeginDelegate loadBeginDelegate = OnLoadBegin__BackingField;
			LoadBeginDelegate loadBeginDelegate2;
			do
			{
				loadBeginDelegate2 = loadBeginDelegate;
				loadBeginDelegate = Interlocked.CompareExchange(ref OnLoadBegin__BackingField, (LoadBeginDelegate)Delegate.Combine(loadBeginDelegate2, value), loadBeginDelegate);
			}
			while ((object)loadBeginDelegate != loadBeginDelegate2);
		}
		remove
		{
			LoadBeginDelegate loadBeginDelegate = OnLoadBegin__BackingField;
			LoadBeginDelegate loadBeginDelegate2;
			do
			{
				loadBeginDelegate2 = loadBeginDelegate;
				loadBeginDelegate = Interlocked.CompareExchange(ref OnLoadBegin__BackingField, (LoadBeginDelegate)Delegate.Remove(loadBeginDelegate2, value), loadBeginDelegate);
			}
			while ((object)loadBeginDelegate != loadBeginDelegate2);
		}
	}

	public event ReceivedMessageDelegate OnReceivedMessage
	{
		add
		{
			ReceivedMessageDelegate receivedMessageDelegate = OnReceivedMessage__BackingField;
			ReceivedMessageDelegate receivedMessageDelegate2;
			do
			{
				receivedMessageDelegate2 = receivedMessageDelegate;
				receivedMessageDelegate = Interlocked.CompareExchange(ref OnReceivedMessage__BackingField, (ReceivedMessageDelegate)Delegate.Combine(receivedMessageDelegate2, value), receivedMessageDelegate);
			}
			while ((object)receivedMessageDelegate != receivedMessageDelegate2);
		}
		remove
		{
			ReceivedMessageDelegate receivedMessageDelegate = OnReceivedMessage__BackingField;
			ReceivedMessageDelegate receivedMessageDelegate2;
			do
			{
				receivedMessageDelegate2 = receivedMessageDelegate;
				receivedMessageDelegate = Interlocked.CompareExchange(ref OnReceivedMessage__BackingField, (ReceivedMessageDelegate)Delegate.Remove(receivedMessageDelegate2, value), receivedMessageDelegate);
			}
			while ((object)receivedMessageDelegate != receivedMessageDelegate2);
		}
	}

	public event EvalJavaScriptFinishedDelegate OnEvalJavaScriptFinished
	{
		add
		{
			EvalJavaScriptFinishedDelegate evalJavaScriptFinishedDelegate = OnEvalJavaScriptFinished__BackingField;
			EvalJavaScriptFinishedDelegate evalJavaScriptFinishedDelegate2;
			do
			{
				evalJavaScriptFinishedDelegate2 = evalJavaScriptFinishedDelegate;
				evalJavaScriptFinishedDelegate = Interlocked.CompareExchange(ref OnEvalJavaScriptFinished__BackingField, (EvalJavaScriptFinishedDelegate)Delegate.Combine(evalJavaScriptFinishedDelegate2, value), evalJavaScriptFinishedDelegate);
			}
			while ((object)evalJavaScriptFinishedDelegate != evalJavaScriptFinishedDelegate2);
		}
		remove
		{
			EvalJavaScriptFinishedDelegate evalJavaScriptFinishedDelegate = OnEvalJavaScriptFinished__BackingField;
			EvalJavaScriptFinishedDelegate evalJavaScriptFinishedDelegate2;
			do
			{
				evalJavaScriptFinishedDelegate2 = evalJavaScriptFinishedDelegate;
				evalJavaScriptFinishedDelegate = Interlocked.CompareExchange(ref OnEvalJavaScriptFinished__BackingField, (EvalJavaScriptFinishedDelegate)Delegate.Remove(evalJavaScriptFinishedDelegate2, value), evalJavaScriptFinishedDelegate);
			}
			while ((object)evalJavaScriptFinishedDelegate != evalJavaScriptFinishedDelegate2);
		}
	}

	public event WebViewShouldCloseDelegate OnWebViewShouldClose
	{
		add
		{
			WebViewShouldCloseDelegate webViewShouldCloseDelegate = OnWebViewShouldClose__BackingField;
			WebViewShouldCloseDelegate webViewShouldCloseDelegate2;
			do
			{
				webViewShouldCloseDelegate2 = webViewShouldCloseDelegate;
				webViewShouldCloseDelegate = Interlocked.CompareExchange(ref OnWebViewShouldClose__BackingField, (WebViewShouldCloseDelegate)Delegate.Combine(webViewShouldCloseDelegate2, value), webViewShouldCloseDelegate);
			}
			while ((object)webViewShouldCloseDelegate != webViewShouldCloseDelegate2);
		}
		remove
		{
			WebViewShouldCloseDelegate webViewShouldCloseDelegate = OnWebViewShouldClose__BackingField;
			WebViewShouldCloseDelegate webViewShouldCloseDelegate2;
			do
			{
				webViewShouldCloseDelegate2 = webViewShouldCloseDelegate;
				webViewShouldCloseDelegate = Interlocked.CompareExchange(ref OnWebViewShouldClose__BackingField, (WebViewShouldCloseDelegate)Delegate.Remove(webViewShouldCloseDelegate2, value), webViewShouldCloseDelegate);
			}
			while ((object)webViewShouldCloseDelegate != webViewShouldCloseDelegate2);
		}
	}

	public event ReceivedKeyCodeDelegate OnReceivedKeyCode
	{
		add
		{
			ReceivedKeyCodeDelegate receivedKeyCodeDelegate = OnReceivedKeyCode__BackingField;
			ReceivedKeyCodeDelegate receivedKeyCodeDelegate2;
			do
			{
				receivedKeyCodeDelegate2 = receivedKeyCodeDelegate;
				receivedKeyCodeDelegate = Interlocked.CompareExchange(ref OnReceivedKeyCode__BackingField, (ReceivedKeyCodeDelegate)Delegate.Combine(receivedKeyCodeDelegate2, value), receivedKeyCodeDelegate);
			}
			while ((object)receivedKeyCodeDelegate != receivedKeyCodeDelegate2);
		}
		remove
		{
			ReceivedKeyCodeDelegate receivedKeyCodeDelegate = OnReceivedKeyCode__BackingField;
			ReceivedKeyCodeDelegate receivedKeyCodeDelegate2;
			do
			{
				receivedKeyCodeDelegate2 = receivedKeyCodeDelegate;
				receivedKeyCodeDelegate = Interlocked.CompareExchange(ref OnReceivedKeyCode__BackingField, (ReceivedKeyCodeDelegate)Delegate.Remove(receivedKeyCodeDelegate2, value), receivedKeyCodeDelegate);
			}
			while ((object)receivedKeyCodeDelegate != receivedKeyCodeDelegate2);
		}
	}

	public event InsetsForScreenOreitationDelegate InsetsForScreenOreitation
	{
		add
		{
			InsetsForScreenOreitationDelegate insetsForScreenOreitationDelegate = InsetsForScreenOreitation__BackingField;
			InsetsForScreenOreitationDelegate insetsForScreenOreitationDelegate2;
			do
			{
				insetsForScreenOreitationDelegate2 = insetsForScreenOreitationDelegate;
				insetsForScreenOreitationDelegate = Interlocked.CompareExchange(ref InsetsForScreenOreitation__BackingField, (InsetsForScreenOreitationDelegate)Delegate.Combine(insetsForScreenOreitationDelegate2, value), insetsForScreenOreitationDelegate);
			}
			while ((object)insetsForScreenOreitationDelegate != insetsForScreenOreitationDelegate2);
		}
		remove
		{
			InsetsForScreenOreitationDelegate insetsForScreenOreitationDelegate = InsetsForScreenOreitation__BackingField;
			InsetsForScreenOreitationDelegate insetsForScreenOreitationDelegate2;
			do
			{
				insetsForScreenOreitationDelegate2 = insetsForScreenOreitationDelegate;
				insetsForScreenOreitationDelegate = Interlocked.CompareExchange(ref InsetsForScreenOreitation__BackingField, (InsetsForScreenOreitationDelegate)Delegate.Remove(insetsForScreenOreitationDelegate2, value), insetsForScreenOreitationDelegate);
			}
			while ((object)insetsForScreenOreitationDelegate != insetsForScreenOreitationDelegate2);
		}
	}

	private void ForceUpdateInsetsInternal(UniWebViewEdgeInsets insets)
	{
		_insets = insets;
		UniWebViewPlugin.ChangeSize(base.gameObject.name, this.insets.top, this.insets.left, this.insets.bottom, this.insets.right);
	}

	public static void SetUserAgent(string value)
	{
		UniWebViewPlugin.SetUserAgent(value);
	}

	public static void ResetUserAgent()
	{
		UniWebViewPlugin.SetUserAgent(null);
	}

	public void Load()
	{
		string text = ((!string.IsNullOrEmpty(url)) ? url.Trim() : "about:blank");
		UniWebViewPlugin.Load(base.gameObject.name, text);
	}

	public void Load(string aUrl)
	{
		url = aUrl;
		Load();
	}

	public void LoadHTMLString(string htmlString, string baseUrl)
	{
		UniWebViewPlugin.LoadHTMLString(base.gameObject.name, htmlString, baseUrl);
	}

	public void Reload()
	{
		UniWebViewPlugin.Reload(base.gameObject.name);
	}

	public void Stop()
	{
		UniWebViewPlugin.Stop(base.gameObject.name);
	}

	public void Show()
	{
		_lastScreenHeight = UniWebViewHelper.screenHeight;
		ResizeInternal();
		UniWebViewPlugin.Show(base.gameObject.name);
	}

	public void EvaluatingJavaScript(string javaScript)
	{
		UniWebViewPlugin.EvaluatingJavaScript(base.gameObject.name, javaScript);
	}

	public void AddJavaScript(string javaScript)
	{
		UniWebViewPlugin.AddJavaScript(base.gameObject.name, javaScript);
	}

	public void Hide()
	{
		UniWebViewPlugin.Dismiss(base.gameObject.name);
	}

	public void CleanCache()
	{
		UniWebViewPlugin.CleanCache(base.gameObject.name);
	}

	public void CleanCookie(string key = null)
	{
		UniWebViewPlugin.CleanCookie(base.gameObject.name, key);
	}

	public void SetTransparentBackground(bool transparent = true)
	{
		UniWebViewPlugin.TransparentBackground(base.gameObject.name, transparent);
	}

	public void ShowToolBar(bool animate)
	{
	}

	public void HideToolBar(bool animate)
	{
	}

	public void SetShowSpinnerWhenLoading(bool show)
	{
		UniWebViewPlugin.SetSpinnerShowWhenLoading(base.gameObject.name, show);
	}

	public void SetSpinnerLabelText(string text)
	{
		UniWebViewPlugin.SetSpinnerText(base.gameObject.name, text);
	}

	public void SetUseWideViewPort(bool use)
	{
		UniWebViewPlugin.SetUseWideViewPort(base.gameObject.name, use);
	}

	public void SetUseLoadWithOverviewMode(bool use)
	{
		UniWebViewPlugin.SetUseLoadWithOverviewMode(base.gameObject.name, use);
	}

	public void GoBack()
	{
		UniWebViewPlugin.GoBack(base.gameObject.name);
	}

	public void GoForward()
	{
		UniWebViewPlugin.GoForward(base.gameObject.name);
	}

	public void AddUrlScheme(string scheme)
	{
		UniWebViewPlugin.AddUrlScheme(base.gameObject.name, scheme);
	}

	public void RemoveUrlScheme(string scheme)
	{
		UniWebViewPlugin.RemoveUrlScheme(base.gameObject.name, scheme);
	}

	private bool OrientationChanged()
	{
		int screenHeight = UniWebViewHelper.screenHeight;
		if (_lastScreenHeight != screenHeight)
		{
			_lastScreenHeight = screenHeight;
			return true;
		}
		return false;
	}

	private void ResizeInternal()
	{
		int screenHeight = UniWebViewHelper.screenHeight;
		int screenWidth = UniWebViewHelper.screenWidth;
		UniWebViewEdgeInsets uniWebViewEdgeInsets = insets;
		if (InsetsForScreenOreitation__BackingField != null)
		{
			UniWebViewOrientation orientation = ((screenHeight < screenWidth) ? UniWebViewOrientation.LandScape : UniWebViewOrientation.Portrait);
			uniWebViewEdgeInsets = InsetsForScreenOreitation__BackingField(this, orientation);
		}
		ForceUpdateInsetsInternal(uniWebViewEdgeInsets);
	}

	private void LoadComplete(string message)
	{
		bool flag = string.Equals(message, string.Empty);
		bool flag2 = OnLoadComplete__BackingField != null;
		if (flag)
		{
			if (flag2)
			{
				OnLoadComplete__BackingField(this, true, null);
			}
			if (autoShowWhenLoadComplete)
			{
				Show();
			}
			return;
		}
		UnityEngine.Debug.LogWarning("Web page load failed: " + base.gameObject.name + "; url: " + url + "; error:" + message);
		if (flag2)
		{
			OnLoadComplete__BackingField(this, false, message);
		}
	}

	private void LoadBegin(string url)
	{
		UnityEngine.Debug.Log("Begin to load: " + url);
		if (OnLoadBegin__BackingField != null)
		{
			OnLoadBegin__BackingField(this, url);
		}
	}

	private void ReceivedMessage(string rawMessage)
	{
		UniWebViewMessage message = new UniWebViewMessage(rawMessage);
		if (OnReceivedMessage__BackingField != null)
		{
			OnReceivedMessage__BackingField(this, message);
		}
	}

	private void WebViewDone(string message)
	{
		bool flag = true;
		if (OnWebViewShouldClose__BackingField != null)
		{
			flag = OnWebViewShouldClose__BackingField(this);
		}
		if (flag)
		{
			Hide();
			UnityEngine.Object.Destroy(this);
		}
	}

	private void WebViewKeyDown(string message)
	{
		int keyCode = Convert.ToInt32(message);
		if (OnReceivedKeyCode__BackingField != null)
		{
			OnReceivedKeyCode__BackingField(this, keyCode);
		}
	}

	private void EvalJavaScriptFinished(string result)
	{
		if (OnEvalJavaScriptFinished__BackingField != null)
		{
			OnEvalJavaScriptFinished__BackingField(this, result);
		}
	}

	private IEnumerator LoadFromJarPackage(string jarFilePath)
	{
		WWW stream = new WWW(jarFilePath);
		yield return stream;
		if (stream.error != null)
		{
			if (OnLoadComplete__BackingField != null)
			{
				OnLoadComplete__BackingField(this, false, stream.error);
			}
		}
		else
		{
			LoadHTMLString(stream.text, string.Empty);
		}
	}

	private void Awake()
	{
		_currentGUID = Guid.NewGuid().ToString();
		base.gameObject.name = base.gameObject.name + _currentGUID;
		UniWebViewPlugin.Init(base.gameObject.name, insets.top, insets.left, insets.bottom, insets.right);
		_lastScreenHeight = UniWebViewHelper.screenHeight;
	}

	private void Start()
	{
		if (loadOnStart)
		{
			Load();
		}
	}

	private void OnDestroy()
	{
		UniWebViewPlugin.Destroy(base.gameObject.name);
		base.gameObject.name = base.gameObject.name.Replace(_currentGUID, string.Empty);
	}

	private void Update()
	{
		if (OrientationChanged())
		{
			ResizeInternal();
		}
	}
}
