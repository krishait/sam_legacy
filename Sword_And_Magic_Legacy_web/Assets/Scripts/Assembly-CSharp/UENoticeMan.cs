using System;
using System.Text;
using UEEngine;
using UEPlatform;
using UnityEngine;
using Update;

public class UENoticeMan
{
	private static string NOTICE_LOCAL_DIRECTORY = UEEngineRoot.PersistentDataPath + "/";

	private const string NOTICE_FILE_NAME = "notice";

	private const string RESOURCES_NOTICE_PATHNAME = "ServerList/notice";

	private UEHttpDownLoadMan mDownloader;

	private string mServerPath;

	private string mServerURL;

	public string NoticeContent { get; set; }

	public void Release()
	{
		if (mDownloader != null)
		{
			mDownloader.Release();
			mDownloader = null;
		}
	}

	public void StartLoadNotice()
	{
		NoticeContent = string.Empty;
		if (UEDistrictConf.IsSouthEastMobileControl())
		{
			SetServerListState();
			return;
		}
		if (Platform.GameID == GAME_ID.SPECIAL)
		{
			SetServerListState();
			return;
		}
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
		string path = mServerURL + GetNoticeName();
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(path);
		UELogMan.LogMsg("Get Notice, url=" + localizeFilePath);
		UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();
		uEDownLoadParam.URL = localizeFilePath;
		string relPath = UELanguage.Get().GetLocalizeFilePath(UEUpdate.GetVersionSubPath() + GetNoticeName());
		ServerChannelManager.ConfigureDownloadParam(uEDownLoadParam, ServerChannelKind.Api, UEUpdate.GetServerListPortOrDefault(), relPath, false);
		uEDownLoadParam.FilePathName = mServerPath;
		uEDownLoadParam.MaxTry = 1;
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebGLCoroutines.GetBytes(uEDownLoadParam.CandidateUrls, uEDownLoadParam.CandidateDomains, uEDownLoadParam.FailoverChannel, uEDownLoadParam.FailoverOnHttp4xx, (byte[] bytes, int code) =>
		{
			if (bytes != null && bytes.Length > 0)
			{
				NoticeContent = Encoding.UTF8.GetString(bytes);
				if (!ShowNoticeDlg(SetServerListState))
				{
					SetServerListState();
				}
			}
			else
			{
				LoadNoticeFromResources();
			}
		});
		return;
#else
		mDownloader.DownLoadSynchronous(uEDownLoadParam);
		LoadNoticeData();
#endif
	}

	private void LoadNoticeFromResources()
	{
		TextAsset textAsset = Resources.Load("ServerList/notice") as TextAsset;
		if (null == textAsset)
		{
			SetServerListState();
			return;
		}
		NoticeContent = Encoding.UTF8.GetString(textAsset.bytes);
		if (!ShowNoticeDlg(SetServerListState))
		{
			SetServerListState();
		}
	}

	private void LoadNoticeData()
	{
		if (!ReadNotice())
		{
			LoadNoticeFromResources();
		}
		else if (!ShowNoticeDlg(SetServerListState))
		{
			SetServerListState();
		}
	}

	public bool ShowNoticeDlg(Action callback = null)
	{
		DlgNotice dlgNotice = UEGlobal.GetUIMan().OpenDialog<DlgNotice>();
		if (null == dlgNotice)
		{
			return false;
		}
		return dlgNotice.SetNotice(NoticeContent, callback);
	}

	private void SetServerListState()
	{
		Release();
		UELogin.Get().SetLoginState(2);
	}

	private bool ReadNotice()
	{
		UETextFile uETextFile = new UETextFile(Encoding.UTF8);
		if (!uETextFile.OpenRead(mServerPath))
		{
			uETextFile.Close();
			return false;
		}
		bool result = true;
		try
		{
			NoticeContent = uETextFile.Reader.ReadToEnd();
			return result;
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Load server list error:" + ex.ToString());
			return false;
		}
		finally
		{
			uETextFile.Close();
		}
	}

	private string GetNoticeName()
	{
		return "notice.txt";
	}
}
