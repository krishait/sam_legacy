using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgWebViewTest : DlgPanel
{
	public UIInput UrlInput;

	public DlgButton LoadBtn;

	public DlgButton CallJSBbtn;

	public DlgWebView WebView;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (UrlInput != null)
		{
			UrlInput.value = "http://uniwebview.onevcat.com/demo/index1-1.html";
		}
		if (LoadBtn != null)
		{
			LoadBtn.SetOnClickCallback(OnLoadBtnClickHandler);
		}
		if (CallJSBbtn != null)
		{
			CallJSBbtn.SetOnClickCallback(OnCallJSBtnClickHandler);
		}
		if (WebView != null)
		{
			WebView.RegLoadComplete(OnLoadComplete);
			WebView.RegReceiveMessage(OnReceiveMessage);
			WebView.RegEvaluatingJSFinish(OnEvaluatingJSFinish);
		}
	}

	private void OnLoadBtnClickHandler()
	{
		string text = string.Empty;
		if (UrlInput != null)
		{
			text = UrlInput.value;
		}
		if (WebView != null && !string.IsNullOrEmpty(text))
		{
			WebView.OpenURL(text);
		}
	}

	private void OnCallJSBtnClickHandler()
	{
		if (WebView != null)
		{
			WebView.EvaluatingJavaScript("sample(" + Time.deltaTime + ")");
		}
	}

	private void OnLoadComplete(bool success, string errorMessage)
	{
		UELogMan.LogError("loadResult =" + success + "  erromessage=" + errorMessage);
	}

	private void OnReceiveMessage(WebViewMessage msg)
	{
		UELogMan.LogError("receiveMessage path=" + msg.path);
		UELogMan.LogError("receiveMessage scheme=" + msg.scheme);
		string text = string.Empty;
		Dictionary<string, string>.Enumerator enumerator = msg.args.GetEnumerator();
		while (enumerator.MoveNext())
		{
			text += "[key:]";
			text += enumerator.Current.Key;
			text += "[value:]";
			text += enumerator.Current.Value;
		}
		UELogMan.LogError("receiveMessage args=" + text);
	}

	private void OnEvaluatingJSFinish(string result)
	{
		UELogMan.LogError("OnEvaluationgJSFinish ==" + result);
	}
}
