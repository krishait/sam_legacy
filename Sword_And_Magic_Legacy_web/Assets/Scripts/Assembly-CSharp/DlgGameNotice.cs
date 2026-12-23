using System;
using System.Text;
using UEEngine;
using UEPlatform;
using UnityEngine;
using Update;

public class DlgGameNotice : DlgPanel
{
	public DlgScrollTextView Notice;

	private Action mOnClickCallBack;

	private string NoticeContent;

	private string NOTICE_LOCAL_DIRECTORY;

	private const string RESOURCES_NOTICE_PATHNAME = "ServerList/notice";

	private const string NOTICE_FILE_NAME = "notice";

	private UEHttpDownLoadMan mDownloader;

	private string mServerPath;

	private string mServerURL;

	public override void OnInit()
	{
		base.OnInit();
		NOTICE_LOCAL_DIRECTORY = UEEngineRoot.PersistentDataPath + "/";
		UENoticeMan noticeMan = UELogin.Get().NoticeMan;
		if (noticeMan != null)
		{
			if (string.IsNullOrEmpty(noticeMan.NoticeContent))
			{
				ReadNotice();
				noticeMan.NoticeContent = NoticeContent;
			}
			else
			{
				NoticeContent = noticeMan.NoticeContent;
			}
			SetNotice(NoticeContent);
		}
	}

	public bool SetNotice(string notice, Action callback = null)
	{
		if (null == Notice)
		{
			return false;
		}
		mOnClickCallBack = callback;
		if (Notice != null)
		{
			Notice.SetText(notice);
		}
		Show();
		return true;
	}

	private void OnClick()
	{
		if (mOnClickCallBack != null)
		{
			mOnClickCallBack();
		}
		Hide();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mOnClickCallBack = null;
	}

	private void ReadNotice()
	{
		NoticeContent = string.Empty;
		if (UESkipGrabCtrl.Get().SkipGrabFileFromServer)
		{
			LoadNoticeFromResources();
			return;
		}
		mServerPath = NOTICE_LOCAL_DIRECTORY + GetNoticeName();
		mServerURL = UEUpdate.GetNoticeAndServerListPath();
		if (mDownloader == null)
		{
			mDownloader = new UEHttpDownLoadMan(NOTICE_LOCAL_DIRECTORY);
		}
		string path = mServerURL + "notice.txt";
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(path);
		UELogMan.LogMsg("Get Notice, url=" + localizeFilePath);
		UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();
		uEDownLoadParam.URL = localizeFilePath;
		string relPath = UELanguage.Get().GetLocalizeFilePath(UEUpdate.GetVersionSubPath() + "notice.txt");
		ServerChannelManager.ConfigureDownloadParam(uEDownLoadParam, ServerChannelKind.Api, UEUpdate.GetServerListPortOrDefault(), relPath, false);
		uEDownLoadParam.FilePathName = mServerPath;
		uEDownLoadParam.MaxTry = 1;
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebGLCoroutines.GetBytes(uEDownLoadParam.CandidateUrls, uEDownLoadParam.CandidateDomains, uEDownLoadParam.FailoverChannel, uEDownLoadParam.FailoverOnHttp4xx, (byte[] bytes, int code) =>
		{
			if (bytes != null && bytes.Length > 0)
			{
				NoticeContent = Encoding.UTF8.GetString(bytes);
			}
			else
			{
				LoadNoticeFromResources();
			}
		});
		return;
#else
		mDownloader.DownLoadSynchronous(uEDownLoadParam);
		UETextFile uETextFile = new UETextFile(Encoding.UTF8);
		if (!uETextFile.OpenRead(mServerPath))
		{
			uETextFile.Close();
			return;
		}
		try
		{
			NoticeContent = uETextFile.Reader.ReadToEnd();
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Load server list error:" + ex.ToString());
		}
		finally
		{
			uETextFile.Close();
		}
#endif
	}

	private void LoadNoticeFromResources()
	{
		TextAsset textAsset = Resources.Load("ServerList/notice") as TextAsset;
		if (!(null == textAsset))
		{
			NoticeContent = Encoding.UTF8.GetString(textAsset.bytes);
		}
	}

	private string GetNoticeName()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(UELanguage.Get().GetCurLanguage().ToString());
		stringBuilder.Append("_");
		stringBuilder.Append("notice");
		stringBuilder.Append(".txt");
		return stringBuilder.ToString();
	}
}
