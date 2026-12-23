public class DlgJapanNoticePage : DlgPanel
{
	public DlgWebView WebView;

	public override void OnInit()
	{
		base.OnInit();
	}

	public void OpenUrl(string url)
	{
		if (WebView != null && !string.IsNullOrEmpty(url))
		{
			WebView.OpenURL(url);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (null != WebView && !WebView.IsShow())
		{
			WebView.Show();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (null != WebView)
		{
			WebView.Hide();
		}
	}
}
