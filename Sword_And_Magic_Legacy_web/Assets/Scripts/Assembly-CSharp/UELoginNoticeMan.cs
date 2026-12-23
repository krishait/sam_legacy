using System;
using System.Text;
using UEEngine;
using UEPlatform;
using UnityEngine;
using Update;

public class UELoginNoticeMan
{
	private static string NOTICE_LOCAL_DIRECTORY = UEEngineRoot.PersistentDataPath + "/";

	private const string NOTICE_FILE_NAME = "loginnotice";

	private const string LOCAL_NOTICE_SHOW_VERSION = "showlocalversion";

	private const string LOCAL_NOTICE_NOTICE = "localnotice";

	private const string LOAD_SERVERLIST_FROM_LOCAL = "loadserverlistfromlocal";

	private const string RESOURCES_LOGIN_NOTICE_PATHNAME = "ServerList/loginnotice";

	private UEHttpDownLoadMan mDownloader;

	private string mServerPath;

	private string mServerURL;

	public string NoticeContent { get; set; }

	public bool CanShowLocalVersion { get; set; }

	public string SevVersion { get; set; }

	public void Release()
	{
		if (mDownloader != null)
		{
			mDownloader.Release();
			mDownloader = null;
		}
	}

	public void Reset()
	{
		NoticeContent = string.Empty;
		CanShowLocalVersion = false;
		SevVersion = string.Empty;
	}

	public void StartLoadLoginNotice()
	{
		Reset();
		if (Platform.GameID == GAME_ID.SPECIAL)
		{
			return;
		}
		if (UESkipGrabCtrl.Get().SkipGrabFileFromServer)
		{
			LoadLoginNoticeFromRes();
			return;
		}
		mServerPath = NOTICE_LOCAL_DIRECTORY + GetLoginNoticeName();
		mServerURL = UEUpdate.GetNoticeAndServerListPath();
		if (mDownloader == null)
		{
			mDownloader = new UEHttpDownLoadMan(NOTICE_LOCAL_DIRECTORY);
		}
		string path = mServerURL + GetLoginNoticeName();
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(path);
		UELogMan.LogMsg("Get Notice, url=" + localizeFilePath);
		UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();
		uEDownLoadParam.URL = localizeFilePath;
		string relPath = UELanguage.Get().GetLocalizeFilePath(UEUpdate.GetVersionSubPath() + GetLoginNoticeName());
		ServerChannelManager.ConfigureDownloadParam(uEDownLoadParam, ServerChannelKind.Api, UEUpdate.GetServerListPortOrDefault(), relPath, false);
		uEDownLoadParam.FilePathName = mServerPath;
		uEDownLoadParam.MaxTry = 1;
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebGLCoroutines.GetBytes(uEDownLoadParam.CandidateUrls, uEDownLoadParam.CandidateDomains, uEDownLoadParam.FailoverChannel, uEDownLoadParam.FailoverOnHttp4xx, (byte[] bytes, int code) =>
		{
			if (bytes != null && bytes.Length > 0)
			{
				string raw = Encoding.UTF8.GetString(bytes);
				if (!string.IsNullOrEmpty(raw) && LoadLoginNoticeFileInfo(raw))
				{
					ShowNoticeDlg();
					return;
				}
			}
			if (LoadLoginNoticeFromRes())
			{
				ShowNoticeDlg();
			}
		});
		return;
#else
		mDownloader.DownLoadSynchronous(uEDownLoadParam);
		LoadLoginNoticeData();
#endif
	}

	private void LoadLoginNoticeData()
	{
		if (ReadNotice() || LoadLoginNoticeFromRes())
		{
			ShowNoticeDlg();
		}
	}

	public void ShowNoticeDlg()
	{
		DlgLogin dialog = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
		if (!(null == dialog))
		{
			dialog.SetLocalVersionAndLoginNotice();
		}
	}

	private bool LoadLoginNoticeFromRes()
	{
		TextAsset textAsset = Resources.Load("ServerList/loginnotice") as TextAsset;
		if (null == textAsset)
		{
			return false;
		}
		return LoadLoginNoticeFileInfo(Encoding.UTF8.GetString(textAsset.bytes));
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
			LoadLoginNoticeFileInfo(uETextFile.Reader.ReadToEnd());
			return result;
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Load login notice error:" + ex.ToString());
			return false;
		}
		finally
		{
			uETextFile.Close();
		}
	}

	private bool LoadLoginNoticeFileInfo(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return false;
		}
		content = content.TrimStart('\uFEFF');
		string[] array = content.Split(new string[2] { "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length < 1)
		{
			return false;
		}
		bool parsedAny = false;
		bool inLocalNotice = false;
		for (int i = 0; i < array.Length; i++)
		{
			string line = array[i];
			if (string.IsNullOrEmpty(line))
			{
				continue;
			}
			int colonIdx = line.IndexOf(':');
			if (colonIdx > 0)
			{
				string key = line.Substring(0, colonIdx).Trim();
				string val = line.Substring(colonIdx + 1).Trim();
				if (key == LOCAL_NOTICE_SHOW_VERSION)
				{
					CanShowLocalVersion = UEEditTextFile.ParseValueByStr<bool>(val);
					inLocalNotice = false;
					parsedAny = true;
					continue;
				}
				if (key == LOCAL_NOTICE_NOTICE)
				{
					NoticeContent = val;
					inLocalNotice = true;
					parsedAny = true;
					continue;
				}
			}
			if (inLocalNotice)
			{
				NoticeContent = string.IsNullOrEmpty(NoticeContent) ? line : (NoticeContent + "\n" + line);
			}
		}
		return parsedAny;
	}

	private void SetNoticeState()
	{
		Release();
		UELogin.Get().SetLoginState(1);
	}

	private string GetLoginNoticeName()
	{
		return "loginnotice.txt";
	}

	public string GetVersionFromLocal(bool onlyVersionStr = false)
	{
		AssetVersion assetVersion = new AssetVersion();
		string text = string.Empty;
		if (assetVersion.LoadVersionForCheck(UEEngineFileUtil.BUNDLE_DIRECTORY + UEUpdate.VersionName))
		{
			text = assetVersion.SepVersion + "." + assetVersion.Version;
			SevVersion = string.Format(UEGlobal.GetString("LOCAL_VERSION"), text);
		}
		if (onlyVersionStr)
		{
			return text;
		}
		return SevVersion;
	}
}
