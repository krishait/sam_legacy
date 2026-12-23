using System.Collections.Generic;
using UEEngine;

public class DlgLineNoticePage : DlgPanel
{
	public DlgButton PageDownBtn;

	public DlgButton PageUpBtn;

	public DlgCheckBox NotShowCheckBox;

	public UILabel PageLabel;

	public DlgWebView WebView;

	private int mCurPage;

	private List<string> mUrlList = new List<string>();

	public override void OnInit()
	{
		base.OnInit();
		if (PageDownBtn != null)
		{
			PageDownBtn.SetOnClickCallback(OnClickPageDown);
		}
		if (PageUpBtn != null)
		{
			PageUpBtn.SetOnClickCallback(OnClickPageUp);
			PageUpBtn.gameObject.SetActive(false);
		}
		if (null != NotShowCheckBox)
		{
			NotShowCheckBox.SetOnCheckCallback(OnCheckHidePageNotice);
		}
		if (UEDistrictConf.IsSouthEastMobileControl())
		{
			mUrlList.Clear();
			mCurPage = 0;
			List<PageNoticeInfo> noticePage = SDKMan.GetInstance().NoticePage;
			if (noticePage == null)
			{
				PageLabel.text = string.Empty;
				UpdateButton();
				UELogMan.LogError("DlgLineNoticePage get noticepage error is null!");
				return;
			}
			for (int i = 0; i < noticePage.Count; i++)
			{
				UELogMan.LogMsg("DlgLineNoticePage get contenturl index: " + i + " url:" + noticePage[i].ContentUrl);
				mUrlList.Add(noticePage[i].ContentUrl);
			}
			if (PageLabel != null && mUrlList.Count > 0)
			{
				PageLabel.text = string.Format("1/{0}", mUrlList.Count);
			}
			if (WebView != null && mUrlList.Count > 0)
			{
				WebView.OpenURL(mUrlList[0]);
			}
		}
		UpdateButton();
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

	public void OnClickPageDown()
	{
		if (mCurPage < mUrlList.Count - 1)
		{
			mCurPage++;
			WebView.OpenURL(mUrlList[mCurPage]);
			PageLabel.text = string.Format("{0}/{1}", mCurPage + 1, mUrlList.Count);
			UpdateButton();
		}
	}

	public void OnClickPageUp()
	{
		if (mCurPage > 0)
		{
			mCurPage--;
			WebView.OpenURL(mUrlList[mCurPage]);
			PageLabel.text = string.Format("{0}/{1}", mCurPage + 1, mUrlList.Count);
			UpdateButton();
		}
	}

	private void OnCheckHidePageNotice(bool bchecked)
	{
		UEPageNoticeUtil.SetCanShowPageNotice(!bchecked);
	}

	private void UpdateButton()
	{
		if (mUrlList.Count <= 1)
		{
			PageUpBtn.Hide();
			PageDownBtn.Hide();
			return;
		}
		if (mCurPage <= 0)
		{
			PageUpBtn.Hide();
		}
		else
		{
			PageUpBtn.Show();
		}
		if (mCurPage >= mUrlList.Count - 1)
		{
			PageDownBtn.Hide();
		}
		else
		{
			PageDownBtn.Show();
		}
	}
}
