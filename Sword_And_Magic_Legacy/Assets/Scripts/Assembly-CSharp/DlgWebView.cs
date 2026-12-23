using UEEngine;
using UnityEngine;

public class DlgWebView : DlgObject
{
	public UIWidget viewTopLeft;

	public UIWidget viewBottomRight;

	public GameObject WebViewGameObject;

	private UniWebView WebView;

	private WVReceiveDelegate mReceiveCallBack;

	private WVLoadComplete mLoadCompleteCallBack;

	private WVEvaluatingJSFinish mEvaluationgJSFinishCallBack;

	private bool mLoadComplete;

	private bool mShowImmediatly;

	public string api_url_topup = string.Empty;

	protected override void Awake()
	{
		base.Awake();
		if (WebViewGameObject != null)
		{
			WebView = WebViewGameObject.GetComponent<UniWebView>();
			if (WebView == null)
			{
				WebView = WebViewGameObject.AddComponent<UniWebView>();
			}
			if (WebView != null)
			{
				WebView.backButtonEnable = false;
			}
		}
	}

	protected override void Start()
	{
		base.Start();
	}

	public void RegReceiveMessage(WVReceiveDelegate receiveBack)
	{
		mReceiveCallBack = receiveBack;
		if (WebView != null)
		{
			WebView.OnReceivedMessage -= OnReceivedMessage;
			WebView.OnReceivedMessage += OnReceivedMessage;
		}
	}

	private void OnReceivedMessage(UniWebView webView, UniWebViewMessage message)
	{
		if (mReceiveCallBack != null)
		{
			WebViewMessage msg = new WebViewMessage
			{
				scheme = message.scheme,
				path = message.path,
				args = message.args
			};
			mReceiveCallBack(msg);
		}
	}

	public void RegLoadComplete(WVLoadComplete loadComplete)
	{
		mLoadCompleteCallBack = loadComplete;
		if (WebView != null)
		{
			WebView.OnLoadComplete -= OnLoadComplete;
			WebView.OnLoadComplete += OnLoadComplete;
		}
	}

	private void OnLoadComplete(UniWebView webView, bool success, string errorMessage)
	{
		UELogMan.LogMsg("OnLoadComplete success: " + success + " errorMessage: " + errorMessage);
		if (mLoadCompleteCallBack != null)
		{
			mLoadCompleteCallBack(success, errorMessage);
		}
		mLoadComplete = true;
		if (IsShow())
		{
			webView.Show();
		}
	}

	public void RegEvaluatingJSFinish(WVEvaluatingJSFinish jsFinish)
	{
		mEvaluationgJSFinishCallBack = jsFinish;
		if (WebView != null)
		{
			WebView.OnEvalJavaScriptFinished -= OnEvaluatingJSFinish;
			WebView.OnEvalJavaScriptFinished += OnEvaluatingJSFinish;
		}
	}

	private void OnEvaluatingJSFinish(UniWebView webView, string result)
	{
		if (mEvaluationgJSFinishCallBack != null)
		{
			mEvaluationgJSFinishCallBack(result);
		}
	}

	public void OpenURL(string url, bool showImmediatly = true)
	{
		UELogMan.LogMsg("DlgWebView OpenURL : " + url + " showImmediatly: " + showImmediatly);
		if (WebView != null)
		{
			SetWebViewWidget();
			WebView.url = url;
			WebView.autoShowWhenLoadComplete = false;
			WebView.Load();
			mShowImmediatly = showImmediatly;
			if (mShowImmediatly)
			{
				WebView.Show();
			}
		}
	}

	public void EvaluatingJavaScript(string function)
	{
		if (WebView != null)
		{
			WebView.EvaluatingJavaScript(function);
		}
	}

	public void GoBack()
	{
		if (WebView != null)
		{
			WebView.GoBack();
		}
	}

	public void GoForward()
	{
		if (WebView != null)
		{
			WebView.GoForward();
		}
	}

	private void SetWebViewWidget()
	{
		int top;
		int left;
		int bottom;
		int right;
		GetWebViewInset(viewTopLeft, viewBottomRight, out top, out left, out bottom, out right);
		float resolutionScale = UEMainFrame.Get().ResolutionScale;
		top = (int)((float)top / resolutionScale);
		left = (int)((float)left / resolutionScale);
		bottom = (int)((float)bottom / resolutionScale);
		right = (int)((float)right / resolutionScale);
		UELogMan.LogMsg("SetWebViewWidget top: " + top + " left: " + left + " bottom: " + bottom + " right: " + right);
		WebView.insets = new UniWebViewEdgeInsets(UniWebViewHelper.ConvertPixelToPoint(top, false), UniWebViewHelper.ConvertPixelToPoint(left, true), UniWebViewHelper.ConvertPixelToPoint(bottom, false), UniWebViewHelper.ConvertPixelToPoint(right, true));
	}

	private void GetWebViewInset(UIWidget topLeftObj, UIWidget bottomRightObj, out int top, out int left, out int bottom, out int right)
	{
		top = 0;
		left = 0;
		bottom = 0;
		right = 0;
		Camera camera2D = DlgRoot.Instance.Camera2D;
		int height = Screen.height;
		int width = Screen.width;
		UELogMan.LogMsg("GetWebViewInset begin : screenheigh: " + height + " screenWidth: " + width);
		if (topLeftObj != null)
		{
			Vector3 vector = camera2D.WorldToScreenPoint(topLeftObj.transform.position);
			top = height - (int)vector.y;
			left = Mathf.CeilToInt(vector.x);
			UELogMan.LogMsg(string.Concat("GetWebViewInset topLeftObj : tlpos: ", vector, " top: ", top, " left: ", left, " topleftobj: ", topLeftObj.transform.position, " topLeftObj.localSize: ", topLeftObj.localSize));
		}
		if (bottomRightObj != null)
		{
			Vector3 vector2 = camera2D.WorldToScreenPoint(bottomRightObj.transform.position);
			bottom = Mathf.CeilToInt(vector2.y);
			right = width - (int)vector2.x;
			UELogMan.LogMsg(string.Concat("GetWebViewInset bottomRightObj : brpos: ", vector2, " bottom: ", bottom, " right: ", right, " bottomRightObj: ", bottomRightObj.transform.position, " bottomRightObj.localSize: ", bottomRightObj.localSize));
		}
	}

	public override void Hide()
	{
		base.Hide();
		if (WebView != null)
		{
			WebView.Hide();
		}
	}

	public override bool Show()
	{
		bool result = base.Show();
		if (WebView != null && (mShowImmediatly || mLoadComplete))
		{
			WebView.Show();
		}
		return result;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (WebView != null)
		{
			WebView.Hide();
			Object.Destroy(WebView);
			WebView.OnReceivedMessage -= OnReceivedMessage;
			WebView.OnLoadComplete -= OnLoadComplete;
			WebView.OnEvalJavaScriptFinished -= OnEvaluatingJSFinish;
			WebView = null;
		}
	}

	public void OpenURL_new(string url, bool showImmediatly = true)
	{
		UELogMan.LogMsg("DlgWebView OpenURL : " + url + " showImmediatly: " + showImmediatly);
		SetWebViewWidget();
		WebView.url = url;
		WebView.autoShowWhenLoadComplete = true;
		WebView.Load();
		mShowImmediatly = showImmediatly;
		if (mShowImmediatly)
		{
			WebView.Show();
		}
	}
}
