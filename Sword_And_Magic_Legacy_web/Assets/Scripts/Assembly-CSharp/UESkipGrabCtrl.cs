using System;
using System.IO;
using System.Text;
using UEEngine;
using UEPlatform;
using Update;

public class UESkipGrabCtrl
{
	private static string SKIP_GRAB_LOCAL_DIRECTORY = UEEngineRoot.PersistentDataPath + "/";

	private const string SKIP_GRAB_FILE_NAME = "skipgrab";

	private const string SKIP_GRAB = "SKIPGRAB_SIX";

	private const string IPV6_SERVER_IP = "IPV6_SERVER_IP";

	private const string IPV6_SERVER_PORT = "IPV6_SERVER_PORT";

	private const string UPDATE_CDN_URL = "UPDATE_CDN_URL";

	private const string UPDATE_CDN_URL_PORT = "UPDATE_CDN_URL_PORT";

	private const string UPDATE_LB_URL = "UPDATE_LB_URL";

	private const string UPDATE_LB_URL_PORT = "UPDATE_LB_URL_PORT";

	private const string UPDATE_FILENAME = "UPDATE_FILENAME";

	private UEHttpDownLoadMan mDownloader;

	public string IPV6ServerIP = string.Empty;

	public int IPV6ServerPort;

	private string mServerPath;

	private string mServerURL;

	private static UESkipGrabCtrl mInstance;

	public bool SkipGrabFileFromServer { get; set; }

	public static UESkipGrabCtrl Get()
	{
		if (mInstance == null)
		{
			mInstance = new UESkipGrabCtrl();
		}
		return mInstance;
	}

	public void Release()
	{
		if (mDownloader != null)
		{
			mDownloader.Release();
			mDownloader = null;
		}
		FileInfo fileInfo = new FileInfo(mServerPath);
		if (fileInfo.Exists)
		{
			fileInfo.Attributes = FileAttributes.Normal;
			fileInfo.Delete();
		}
	}

	public void StartLoadSkipGrabFile()
	{
		ResetInfo();
		if (Platform.GameID == GAME_ID.SPECIAL)
		{
			SkipGrabFileFromServer = true;
			IPV6ServerIP = string.Empty;
			IPV6ServerPort = 0;
			return;
		}
		mServerPath = SKIP_GRAB_LOCAL_DIRECTORY + GetSkipGrabFileName();
		mServerURL = UEUpdate.GetNoticeAndServerListPath();
		if (mDownloader == null)
		{
			mDownloader = new UEHttpDownLoadMan(SKIP_GRAB_LOCAL_DIRECTORY);
		}
		string uRL = mServerURL + GetSkipGrabFileName();
		UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();
		uEDownLoadParam.URL = uRL;
		ServerChannelManager.ConfigureDownloadParam(uEDownLoadParam, ServerChannelKind.Api, UEUpdate.GetServerListPortOrDefault(), UEUpdate.GetVersionSubPath() + GetSkipGrabFileName(), false);
		uEDownLoadParam.FilePathName = mServerPath;
		uEDownLoadParam.MaxTry = 1;
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebGLCoroutines.GetBytes(uEDownLoadParam.CandidateUrls, uEDownLoadParam.CandidateDomains, uEDownLoadParam.FailoverChannel, uEDownLoadParam.FailoverOnHttp4xx, (byte[] bytes, int code) =>
		{
			if (bytes != null && bytes.Length > 0)
			{
				string text = Encoding.UTF8.GetString(bytes).Replace("\0", string.Empty);
				string[] array = text.Split(new string[2] { "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null && array.Length >= 1)
				{
					for (int i = 0; i < array.Length; i++)
					{
						SetSkipGrabInfo(array[i]);
					}
				}
			}
		});
		Release();
#else
		mDownloader.DownLoadSynchronous(uEDownLoadParam);
		LoadSkipGrabFileInfo();
		Release();
#endif
	}

	private void LoadSkipGrabFileInfo()
	{
		try
		{
			if (File.Exists(mServerPath))
			{
				string text = File.ReadAllText(mServerPath).Replace("\0", string.Empty);
				string[] array = text.Split(new string[2] { "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null && array.Length >= 1)
				{
					for (int i = 0; i < array.Length; i++)
					{
						SetSkipGrabInfo(array[i]);
					}
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogException(ex);
		}
	}

	private bool SetSkipGrabInfo(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return false;
		}
		string[] array = line.Split(new string[2] { ":", " : " }, 2, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length <= 1)
		{
			return false;
		}
		string key = array[0].Trim().ToUpperInvariant();
		string value = array[1].Trim();
		switch (key)
		{
		case "SKIPGRAB":
		case "SKIPGRAB_SIX":
			SkipGrabFileFromServer = UEEditTextFile.ParseValueByStr<bool>(value);
			break;
		case "IPV6_SERVER_IP":
			IPV6ServerIP = value;
			break;
		case "IPV6_SERVER_PORT":
			IPV6ServerPort = UEEditTextFile.ParseValueByStr<int>(value);
			break;
		case "UPDATE_CDN_URL":
			Platform.UpdateServerUrl = value;
			Platform.SecondUpdateServerUrl = value;
			ServerChannelManager.PrependRuntimeOverride(ServerChannelKind.Cdn, value);
			break;
		case "UPDATE_CDN_URL_PORT":
			Platform.UpdateServerPort = value;
			break;
		case "UPDATE_LB_URL":
			Platform.VersionServerUrl = value;
			Platform.ServerListUrl = value;
			ServerChannelManager.PrependRuntimeOverride(ServerChannelKind.Api, value);
			break;
		case "UPDATE_LB_URL_PORT":
			Platform.VersionServerPort = value;
			Platform.ServerListPort = value;
			break;
		case "UPDATE_FILENAME":
			Platform.JYMFFileName = value;
			break;
		}
		return true;
	}

	private void ResetInfo()
	{
		SkipGrabFileFromServer = false;
		IPV6ServerIP = string.Empty;
		IPV6ServerPort = 0;
	}

	private string GetSkipGrabFileName()
	{
		return "skipgrab.txt";
	}
}
