using System;
using System.IO;
using System.Threading;
using UEEngine;
using UEPlatform;
using Update;

public class UECheckVersion
{
	public static int SERVERLIST_VERSION = 1;

	private static string UPDATE_DIRECTORY = UEEngineRoot.PersistentDataPath + "/";

	private UEHttpDownLoadMan mDownloader;

	private Thread mLoadVersionThread;

	private VersionMan mCheckVersionMan;

	private SERVER_LINK_LOAD_TYPE mLoadType;

	private string UpdateDirectory { get; set; }

	private string ServerPathName { get; set; }

	private Action<bool, bool> ActionCallBack { get; set; }

	private bool NeedUpdate { get; set; }

	private bool MandatoryUpdate { get; set; }

	public bool ReturnToFrontDesk { get; set; }

	public UECheckVersion()
	{
		ReturnToFrontDesk = false;
		mCheckVersionMan = new VersionMan();
		UpdateDirectory = UEEngineRoot.PersistentDataPath + "/";
	}

	public void Release()
	{
		UELogMan.LogMsg("check version release  ReturnToFrontDesk:" + ReturnToFrontDesk);
		ActionCallBack = null;
		mLoadType = SERVER_LINK_LOAD_TYPE.FINISHED;
		mCheckVersionMan.Reset();
		Reset();
		string fileName = UpdateDirectory + UEUpdate.VersionName;
		FileInfo fileInfo = new FileInfo(fileName);
		if (fileInfo.Exists)
		{
			fileInfo.Attributes = FileAttributes.Normal;
			fileInfo.Delete();
		}
	}

	public void Reset()
	{
		NeedUpdate = false;
		ReturnToFrontDesk = false;
		MandatoryUpdate = false;
		if (mLoadVersionThread != null && mLoadVersionThread.ThreadState == ThreadState.Running)
		{
			mLoadVersionThread.Abort();
			mLoadVersionThread = null;
		}
		if (mDownloader != null)
		{
			mDownloader.Release();
			mDownloader = null;
		}
	}

	public void Start(Action<bool, bool> action)
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		if (action != null) action(false, false);
		return;
#endif
		if (Platform.SkipUpdate || Platform.GameID == GAME_ID.SPECIAL || UESkipGrabCtrl.Get().SkipGrabFileFromServer)
		{
			UELogMan.LogWarning("begin check version in skipupdate state: skip check!");
			if (action != null) action(false, false);
			return;
		}
		ServerPathName = UEUpdate.GetVersionUpdatePath() + UEUpdate.VersionName;
		ActionCallBack = action;
		BeginCheck();
	}

	protected bool BeginCheck()
	{
		Reset();
		UELogMan.LogMsg("check version BeginCheck ReturnToFrontDesk: " + ReturnToFrontDesk);
		if (mDownloader == null)
		{
			mDownloader = new UEHttpDownLoadMan(UpdateDirectory);
		}
		mLoadType = SERVER_LINK_LOAD_TYPE.LOADING;
		mLoadVersionThread = new Thread(UpdateVersionProc);
		mLoadVersionThread.Start();
		return true;
	}

	public void Tick()
	{
		if (IsEndCheck())
		{
			if (ActionCallBack != null)
			{
				ActionCallBack(NeedUpdate, MandatoryUpdate);
				ActionCallBack = null;
			}
			Release();
		}
	}

	private bool IsEndCheck()
	{
		return mLoadType == SERVER_LINK_LOAD_TYPE.ERROR || mLoadType == SERVER_LINK_LOAD_TYPE.LOADED;
	}

	private void UpdateVersionProc()
	{
		if (!IsEndCheck() && mLoadType != SERVER_LINK_LOAD_TYPE.FINISHED && LoadServerVersion())
		{
			mLoadType = SERVER_LINK_LOAD_TYPE.LOADED;
		}
	}

	private bool LoadServerVersion()
	{
		string filepath = UPDATE_DIRECTORY + "Update/" + UEUpdate.VersionName;
		mCheckVersionMan.Reset();
		mCheckVersionMan.LocalVersion.LoadVersion(filepath);
		string text = UpdateDirectory + UEUpdate.VersionName;
		UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();
		uEDownLoadParam.URL = ServerPathName;
		uEDownLoadParam.FilePathName = text;
		if (!mDownloader.DownLoadSynchronous(uEDownLoadParam))
		{
			mLoadType = SERVER_LINK_LOAD_TYPE.ERROR;
			return false;
		}
		if (!mCheckVersionMan.ServerVersion.LoadVersion(text))
		{
			mLoadType = SERVER_LINK_LOAD_TYPE.ERROR;
			return false;
		}
		MandatoryUpdate = mCheckVersionMan.ServerVersion.MandatoryUpdate;
		mLoadType = SERVER_LINK_LOAD_TYPE.LOADED;
		if (!mCheckVersionMan.IsTheRightPackage())
		{
			NeedUpdate = true;
			MandatoryUpdate = true;
			return true;
		}
		if (!mCheckVersionMan.NeedUpdate())
		{
			return false;
		}
		NeedUpdate = true;
		return true;
	}
}
