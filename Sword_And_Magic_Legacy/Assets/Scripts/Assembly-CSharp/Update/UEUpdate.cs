using System;

using System.Collections.Generic;

using System.IO;

using HttpProc;

using UEEngine;

using UEPlatform;

using UnityEngine;



namespace Update

{

	public class UEUpdate

	{

		private const float MIN_CHANGE_SHOW_TEXT = 3f;



		private const int MAX_SHOW_TEXT_COUNT = 15;



		public static string HTTP_STR;



		public static string HTTPS_STR;



		public static string VERSION_SERVER_URL;



		public static string VERSION_SERVER_PORT;



		public static string BUNDLE_SERVER_URL;



		public static string BUNDLE_SERVER_PORT;



		public static string SECOND_BUNDLE_SERVER_URL;



		public static string SECOND_BUNDLE_SERVER_PORT;



		public static string GameName;



		public static string VersionName;



		public static string LanguageFileName;



		private static string UPDATE_DIRECTORY;



		private static string LOCAL_VERSION_FILE;



		private static string UPDATE_PROGRESS_FILE;



		private static string DEBUG_CONFIG_FILE;



		private static string TMP_FILE;



		private static UEUpdate mInstance;



		private StringsMap mTextMap;



		private string mBundleServerPath;



		private string mVersionServerPath;



		private string[] mVersionCandidateDomains;



		private int mVersionCandidateOffset;



		private string mVersionAttemptDomain;



		private string[] mBundleCandidateDomains;



		private int mBundleCandidateOffset;



		private string mBundleAttemptDomain;



		private bool mUpdateServerValid;



		private UPDATE_ERR mUpdateError;



		public DlgUpdate.InfoParam mDlgInfoParam;



		private int mCompletedFileSize;



		private UEHttpDownLoadMan mFileDownLoadMan;



		private UpdateProgress mUpdateProg;



		private VersionMan mCheckVersionMan;



		private UEDLCFileMan mFileMan;



		private UESignature mSign;



		private float mShowTime = -1f;



		private UPDATE_STATE mUpdateState = UPDATE_STATE.STATE_ASK_PERMIT;



		private string mCurDownloadingFile;



		private UEUpdateParam mUpdateParam;



		public DlgUpdate UpdateDialog { get; private set; }



		public DlgSelectLanguage SelectLanguageDialog { get; private set; }



		public bool UpdateStarted { get; set; }



		public UEUpdate()

		{
#if !UNITY_WEBGL || UNITY_EDITOR
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(UPDATE_DIRECTORY);

				if (!directoryInfo.Exists)

				{

					directoryInfo.Create();

				}

				else

				{

					directoryInfo.Attributes = FileAttributes.Normal;

				}
			}
			catch {}
#endif

			mDlgInfoParam = new DlgUpdate.InfoParam();

			mUpdateProg = new UpdateProgress();

			mCheckVersionMan = new VersionMan();

			mUpdateParam = new UEUpdateParam();

		}



		public static UEUpdate Get()

		{

			if (mInstance == null)

			{

				mInstance = new UEUpdate();

			}

			return mInstance;

		}



		public string GetText(string key)

		{

			if (mTextMap == null)

			{

				return string.Empty;

			}

			return mTextMap.GetString(key);

		}



		private bool GetUpdateServer()

		{

			mVersionServerPath = GetVersionUpdatePath();

			mUpdateServerValid = true;

			return true;

		}



		public bool StartUpdate()

		{

			if (Platform.SkipUpdate)

			{

				UELogMan.LogMsg("[UEUpdate] Platform.SkipUpdate is TRUE: skipping all update downloads and jumping directly to game init.");

				UpdateStarted = true;

				SetUpdateState(UPDATE_STATE.STATE_FINISHED);

				UEMainFrame.Get().StartInit();

				return true;

			}

			if (mFileDownLoadMan == null)

			{

				mFileDownLoadMan = new UEHttpDownLoadMan(UPDATE_DIRECTORY);

			}

			UpdateStarted = true;

			SetUpdateState(UPDATE_STATE.STATE_ASK_PERMIT);

			return true;

		}



		private void SetDataBreakPoint(string key, string data)

		{

			mDlgInfoParam.BreakPointKey = key;

			mDlgInfoParam.BreakPointData = data;

		}



		public void EndUpdate()

		{

			mUpdateParam.Reset();

			if (mFileDownLoadMan != null)

			{

				mFileDownLoadMan.Release();

				mFileDownLoadMan = null;

			}

			if (mFileMan != null)

			{

				mFileMan.Release();

			}

			UpdateStarted = false;

			mShowTime = -1f;

			if (mSign != null)

			{

				mSign.Release();

				mSign = null;

			}

			if (null != SelectLanguageDialog)

			{

				SelectLanguageDialog.Destroy();

				SelectLanguageDialog = null;

			}

			if (null != UpdateDialog)

			{

				UpdateDialog.Destroy();

				UpdateDialog = null;

			}

			mCheckVersionMan.Reset();

			mDlgInfoParam = null;

			mUpdateProg.Reset();

			mInstance = null;

		}



		public void Tick(uint deltime)

		{

			if (mUpdateState == UPDATE_STATE.STATE_ASK_PERMIT)

			{

				if (UEDistrictConf.IsNeedToAskPermit() && UEGlobal.IsUseChannelSDK() && !SDKMan.GetInstance().isRightPermit)

				{

					return;

				}

				SetUpdateState(UPDATE_STATE.STATE_SELECT_LANGUAGE);

				SetSelectLanguage();

			}

			if (mUpdateState == UPDATE_STATE.STATE_SELECT_LANGUAGE)

			{

				return;

			}

			SetShowText();

			if (UpdateDialog != null && mDlgInfoParam != null)

			{

				UpdateDialog.SetInfoParam(mDlgInfoParam);

			}

			if (mFileMan != null)

			{

				mFileMan.Update();

				if (!mFileMan.IsFinished())

				{

					return;

				}

				bool flag = true;

				if (UESkipGrabCtrl.Get().SkipGrabFileFromServer && !mFileMan.IsSmallClient)

				{

					flag = false;

					mDlgInfoParam.Session = UpdateSession.Login;

				}

				if (flag)

				{

					SetUpdateState(UPDATE_STATE.STATE_CHECK_VERSION);

				}

				mFileMan = null;

			}

			if (mUpdateState != UPDATE_STATE.STATE_CHECK_SKIP_GRAB && mUpdateState != UPDATE_STATE.STATE_FINISHED)

			{

				if (mFileDownLoadMan != null)

				{

					mFileDownLoadMan.Tick();

				}

				TickStateVersionCheck();

				TickStateNoneWifiAsk();

				TickStateBundleUpdate();

			}

		}



		private bool TickStateVersionCheck()

		{

			if (mUpdateState != UPDATE_STATE.STATE_CHECK_VERSION)

			{

				return false;

			}

			if (mUpdateParam.LoadingState == UPDATE_LOADING_STATE.SUCCED)

			{

				SetUpdateState(UPDATE_STATE.STATE_NON_WIFI_ASK);

				return true;

			}

			if (mUpdateParam.LoadingState == UPDATE_LOADING_STATE.JUMP_TO_LOGIN)

			{

				SetUpdateState(UPDATE_STATE.STATE_FINISHED);

				return true;

			}

			return false;

		}



		private bool TickStateNoneWifiAsk()

		{

			if (mUpdateState != UPDATE_STATE.STATE_NON_WIFI_ASK)

			{

				return false;

			}

			if (mUpdateParam.LoadingState == UPDATE_LOADING_STATE.SUCCED)

			{

				if (UEDistrictConf.IsJapanBreakPoint() && UEGlobal.IsUseChannelSDK())

				{

					if (SDKMan.GetInstance().isSDKInitOver)

					{

						UELogMan.LogError("Report DownLoad Finsh Confirm!");

						SDKMan.GetInstance().isNeedToReportDownLoadConfirm = false;

						UEJapanUtil.ReportDownLoadConfirm();

					}

					else

					{

						UELogMan.LogError("isNeedToReportDownLoadConfirm = true");

						SDKMan.GetInstance().isNeedToReportDownLoadConfirm = true;

					}

				}

				SetUpdateState(UPDATE_STATE.STATE_DOWNLOAD_BUNDLE);

				return true;

			}

			return false;

		}



		private bool TickStateBundleUpdate()

		{

			if (mUpdateState != UPDATE_STATE.STATE_DOWNLOAD_BUNDLE)

			{

				return false;

			}

			if (mUpdateParam.CanDownLoad)

			{

				DownLoadOneBundle(mUpdateParam.DownLoadCallBack);

				return false;

			}

			if (mUpdateParam.LoadingState == UPDATE_LOADING_STATE.SUCCED)

			{

				SetUpdateState(UPDATE_STATE.STATE_FINISHED);

				if (UEDistrictConf.IsJapanBreakPoint() && UEGlobal.IsUseChannelSDK())

				{

					if (SDKMan.GetInstance().isSDKInitOver)

					{

						UELogMan.LogError("Report DownLoad Finsh Event!");

						SDKMan.GetInstance().isNeedToReportDownLoadFinish = false;

						UEJapanUtil.ReportDownLoadFinish();

					}

					else

					{

						UELogMan.LogError("isNeedToReportDownLoadFinish = true");

						SDKMan.GetInstance().isNeedToReportDownLoadFinish = true;

					}

				}

				return true;

			}

			return false;

		}



		public void SetUpdateState(UPDATE_STATE state)

		{

			UPDATE_STATE uPDATE_STATE = mUpdateState;

			if (uPDATE_STATE != state)

			{

				mUpdateState = state;

				if (mUpdateState == UPDATE_STATE.STATE_CHECK_SKIP_GRAB)

				{

					SetCheckSkipGrabState();

				}

				else if (mUpdateState == UPDATE_STATE.STATE_CHECK_VERSION)

				{

					SetLoadVersionState();

				}

				else if (mUpdateState == UPDATE_STATE.STATE_NON_WIFI_ASK)

				{

					SetNoWifiAskState();

				}

				else if (mUpdateState == UPDATE_STATE.STATE_DOWNLOAD_BUNDLE)

				{

					SetLoadBundleState();

				}

				else if (mUpdateState == UPDATE_STATE.STATE_FINISHED)

				{

					SetUpdateFinishedState();

					SDKMan.GetInstance().LineSequentialEvent("CDN_DOWNLOAD_E", "INFLOW_SEQUENTIAL");

				}

			}

		}



		private void SetSelectLanguage()

		{

			if (Platform.SkipUpdate)

			{

				SetUpdateState(UPDATE_STATE.STATE_CHECK_SKIP_GRAB);

				return;

			}

			if (UEDistrictConf.IsMultiLanguage())

			{

				if (UELanguage.Get().GetCurLanguage() == LANGUAGE.def)

				{

					UEHttpDownLoadMan uEHttpDownLoadMan = new UEHttpDownLoadMan(UEEngineRoot.PersistentDataPath + "/");

					UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();

					string text = UEEngineRoot.PersistentDataPath + "/" + LanguageFileName;

					File.Delete(text);

					uEDownLoadParam.URL = GetVersionServerUrl() + "/" + GetLanguageFileName();

					ServerChannelManager.ConfigureDownloadParam(uEDownLoadParam, ServerChannelKind.Api, GetVersionPortOrDefault(), GetLanguageFileName(), true);

					uEDownLoadParam.FilePathName = text;

					uEDownLoadParam.MaxTry = 3;

					uEHttpDownLoadMan.DownLoadSynchronous(uEDownLoadParam);

					if (UELanguage.Get().LoadSupportLanguageList(text) && UELanguage.Get().GetSupportLanguages() != null && UELanguage.Get().GetSupportLanguages().Count > 0)

					{

						if (UELanguage.Get().GetSupportLanguages().Count > 1)

						{

							SelectLanguageDialog = DlgPanel.CreateFromResource<DlgSelectLanguage>("Update/DlgSelectLanguage");

							if (SelectLanguageDialog != null)

							{

								SelectLanguageDialog.Show();

							}

						}

						else

						{

							UELanguage.Get().SetCurLanguage(UELanguage.Get().GetSupportLanguages()[0]);

							SetUpdateState(UPDATE_STATE.STATE_CHECK_SKIP_GRAB);

						}

					}

					else

					{

						SetUpdateState(UPDATE_STATE.STATE_CHECK_SKIP_GRAB);

					}

				}

				else

				{

					SetUpdateState(UPDATE_STATE.STATE_CHECK_SKIP_GRAB);

				}

			}

			else

			{

				UELanguage.Get().SetCurLanguage(LANGUAGE.def);

				SetUpdateState(UPDATE_STATE.STATE_CHECK_SKIP_GRAB);

			}

		}



		private void SetCheckSkipGrabState()

		{

			SDKMan.GetInstance().SetTridentUILanguage();

			mDlgInfoParam.Session = UpdateSession.Connecting;

			mUpdateError = UPDATE_ERR.ERR_OK;

			SetDataBreakPoint("Game_Before_Update", string.Empty);

			SDKMan.GetInstance().LineSequentialEvent("CDN_DOWNLOAD_S", "INFLOW_SEQUENTIAL");

			mTextMap = new StringsMap();

			string localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Update/UpdateText");

			if (!mTextMap.LoadFromResource(localizeFilePath))

			{

				UELogMan.LogError("Load update text error: path=" + localizeFilePath);

			}

			UpdateDialog = DlgPanel.CreateFromResource<DlgUpdate>("Update/DlgUpdate");

			SetMessageBoxButtonText();

			UESkipGrabCtrl.Get().StartLoadSkipGrabFile();

			if (UpdateDialog == null)

			{

				return;

			}

			UpdateDialog.Show();

			if (!IsMemeryEnough())

			{

				Get().ShowMemeryErr();

				return;

			}

			if (Platform.SkipUpdate || Platform.GameID == GAME_ID.SPECIAL)

			{

				mDlgInfoParam.Session = UpdateSession.Login;

				SetUpdateState(UPDATE_STATE.STATE_FINISHED);

				UEMainFrame.Get().StartInit();

				return;

			}

			if (mSign == null)

			{

				mSign = new UESignature();

			}

			mUpdateServerValid = GetUpdateServer();

			if (!mUpdateServerValid)

			{

				if (mUpdateError == UPDATE_ERR.ERR_OK)

				{

					mUpdateError = UPDATE_ERR.ERR_SERVER_INVALID;

				}

				SetUpdateInfo(false);

			}

			else

			{

				if (mFileMan == null)

				{

					mFileMan = new UEDLCFileMan();

				}

				mFileMan.BeginCheckFile();

			}

		}



		private void SetLoadVersionState()

		{

			mVersionCandidateDomains = ServerChannelManager.GetCandidates(ServerChannelKind.Api);

			mVersionCandidateOffset = 0;

			mDlgInfoParam.BottomNotice = string.Empty;

			StartVersionDownloadAttempt();

		}



		private void StartVersionDownloadAttempt()

		{

			mUpdateParam.Reset();

			mUpdateParam.LoadingState = UPDATE_LOADING_STATE.LOADING;

			mDlgInfoParam.CenterNotice = GetText("LINK_SERVER");

			string uRL;

			if (mVersionCandidateDomains != null && mVersionCandidateDomains.Length > 0)

			{

				mVersionAttemptDomain = mVersionCandidateDomains[mVersionCandidateOffset % mVersionCandidateDomains.Length];

				uRL = HTTP_STR + AssembleURLAndPort(mVersionAttemptDomain, GetVersionPortOrDefault()) + "/" + GetVersionFileName() + "/" + VersionName;

			}

			else

			{

				mVersionAttemptDomain = string.Empty;

				uRL = mVersionServerPath + VersionName;

			}

			UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();

			uEDownLoadParam.URL = uRL;

			uEDownLoadParam.FilePathName = TMP_FILE;

			uEDownLoadParam.ResultCallBack = OnLoadVersion;

			uEDownLoadParam.MaxTry = (mVersionCandidateDomains != null && mVersionCandidateDomains.Length > 1) ? 1 : 2;

			uEDownLoadParam.MD5 = null;

			if (!mFileDownLoadMan.DownLoadAsynchronous(uEDownLoadParam))

			{

				mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

			}

		}



		private void SetNoWifiAskState()

		{

			mUpdateParam.Reset();

			mUpdateParam.LoadingState = UPDATE_LOADING_STATE.LOADING;

			mDlgInfoParam.CenterNotice = string.Empty;

			mDlgInfoParam.Session = UpdateSession.Updating;

			mDlgInfoParam.LocalVersion = mCheckVersionMan.LocalVersion.Version;

			mDlgInfoParam.ServerVersion = mCheckVersionMan.ServerVersion.Version;

			mDlgInfoParam.LocalSepVersion = mCheckVersionMan.LocalVersion.SepVersion;

			mDlgInfoParam.ServerSepVersion = mCheckVersionMan.ServerVersion.SepVersion;

			int numbytes = mCheckVersionMan.DownloadSize - mCompletedFileSize;

			string sizeString = DlgUpdate.GetSizeString(numbytes);

			string message = string.Format(GetText("UPDATE_MESSAGE"), sizeString);

			SetMessageBoxInfo("UPDATE_TITLE", message, UPDATE_MESSAGE_TYPE.UPDATE_HINT, DlgUpdateMsgBox.MB_STYLE.YES_NO, "UPDATE_EMOTION", OnClickNoneWifiUpdate);

		}



		private void SetLoadBundleState()

		{

			mUpdateParam.Reset();

			mUpdateParam.LoadingState = UPDATE_LOADING_STATE.LOADING;

			mDlgInfoParam.MessageType = UPDATE_MESSAGE_TYPE.UPDATE_NONE;

			mDlgInfoParam.ShowMessage = false;

			mDlgInfoParam.CenterNotice = string.Empty;

			mBundleCandidateDomains = GetBundleCandidateList();

			mBundleCandidateOffset = 0;

			mBundleServerPath = GetBundleUpdatePathForOffset(0);

			mUpdateError = UPDATE_ERR.ERR_OK;

			mDlgInfoParam.TotalSize = mCheckVersionMan.DownloadSize;

			string text = null;

			for (int i = 0; i < mCheckVersionMan.LstDelete.Count; i++)

			{

				AssetItem assetItem = mCheckVersionMan.LstDelete[i];

				try

				{

					text = UPDATE_DIRECTORY + assetItem.AssetPath;

					File.Delete(text);

				}

				catch (Exception)

				{

					UELogMan.LogError("delete file error: " + text);

				}

			}

			mUpdateProg.LoadProgress(UPDATE_PROGRESS_FILE);

			mUpdateParam.DownLoadItem = GetDownLoadAssetItem();

			if (mUpdateParam.DownLoadItem == null)

			{

				SetDownLoadBundleEnd();

			}

			else if (!mUpdateParam.SetDownLoadUrl(mBundleServerPath))

			{

				mUpdateError = UPDATE_ERR.ERR_DOWNLOAD_FAILED;

				mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

			}

			else

			{

				mUpdateParam.DownLoadFullPath = UPDATE_DIRECTORY + mUpdateParam.DownLoadItem.AssetPath;

				mDlgInfoParam.BottomNotice = string.Empty;

				DownLoadOneBundle(OnBundleLoadedInFirstTry);

			}

		}



		private void SetUpdateFinishedState()

		{

			mUpdateParam.Reset();

			if (mUpdateError != UPDATE_ERR.ERR_OK)

			{

				SetDataBreakPoint("Game_Update_Failed", mUpdateError.ToString());

			}

		}



		private void OnLoadVersion(bool succed)

		{

			if (!succed)

			{

				if (mVersionCandidateDomains != null && mVersionCandidateDomains.Length > 0)

				{

					string failedDomain = mVersionAttemptDomain;

					mVersionCandidateOffset++;

					if (mVersionCandidateOffset >= mVersionCandidateDomains.Length)

					{

						mVersionCandidateOffset = 0;

						mDlgInfoParam.BottomNotice = GetText("UPDATE_POOR_NETWORK");

					}

					UELogMan.LogWarning("Update version check: server '" + failedDomain + "' failed, switching to next API server");

					StartVersionDownloadAttempt();

					return;

				}

				mUpdateError = UPDATE_ERR.ERR_GET_ADDR;

				mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

				return;

			}

			if (!string.IsNullOrEmpty(mVersionAttemptDomain))

			{

				ServerChannelManager.MarkSuccess(ServerChannelKind.Api, mVersionAttemptDomain);

				mVersionServerPath = GetVersionUpdatePath();

			}

			mDlgInfoParam.BottomNotice = string.Empty;

			mUpdateError = UPDATE_ERR.ERR_OK;

			mCheckVersionMan.Reset();

			if (!CheckVersionAccordingToServerVersion())

			{

				bool updateInfo = false;

				if (mUpdateError == UPDATE_ERR.ERR_OK)

				{

					mDlgInfoParam.Session = UpdateSession.Login;

					updateInfo = true;

					SetDataBreakPoint("Game_Donot_Need_Update", string.Empty);

					mUpdateParam.LoadingState = UPDATE_LOADING_STATE.JUMP_TO_LOGIN;

				}

				else

				{

					SetDataBreakPoint("Game_Update_Check_Version_Error", mUpdateError.ToString());

					mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

				}

				SetUpdateInfo(updateInfo);

			}

			else

			{

				CalcDownLoadedSize();

				SetDataBreakPoint("Game_Need_Update", mCheckVersionMan.DownloadSize.ToString());

				mUpdateParam.LoadingState = UPDATE_LOADING_STATE.SUCCED;

			}

		}



		private bool CheckVersionAccordingToServerVersion()

		{

			mUpdateError = VerifyServerVersionFile();

			if (mUpdateError != UPDATE_ERR.ERR_OK)

			{

				return false;

			}

			if (!mCheckVersionMan.LoadServerVersionAccordingToFilePath(TMP_FILE))

			{

				mUpdateError = UPDATE_ERR.ERR_CANNOT_ACCESS;

				return false;

			}

			mCheckVersionMan.LoadLocalVersionAccordingToFilePath(LOCAL_VERSION_FILE);

			if (!mCheckVersionMan.IsTheRightPackage())

			{

				mUpdateError = UPDATE_ERR.ERR_PACKAGE;

				return false;

			}

			return mCheckVersionMan.CalcVersionDiff();

		}



		private UPDATE_ERR VerifyServerVersionFile()

		{

			if (!mSign.VerifyInThread(TMP_FILE))

			{

				return UPDATE_ERR.ERR_VERIFY_VERSION;

			}

			return UPDATE_ERR.ERR_OK;

		}



		private void CalcDownLoadedSize()

		{

			if (!mUpdateProg.LoadProgress(UPDATE_PROGRESS_FILE))

			{

				return;

			}

			mCompletedFileSize = 0;

			for (int i = 0; i < mCheckVersionMan.LstDownload.Count; i++)

			{

				AssetItem assetItem = mCheckVersionMan.LstDownload[i];

				if (mUpdateProg.IsAssetUpdated(assetItem.AssetPath, assetItem.MD5))

				{

					mCompletedFileSize += assetItem.Size;

				}

			}

			mUpdateProg.Clear();

			mDlgInfoParam.CurrentSize = mCompletedFileSize;

			mDlgInfoParam.TotalSize = mCheckVersionMan.DownloadSize;

		}



		private void SetDownLoadBundleEnd()

		{

			mDlgInfoParam.LocalVersion = mCheckVersionMan.ServerVersion.Version;

			mDlgInfoParam.LocalSepVersion = mCheckVersionMan.ServerVersion.SepVersion;

			if (!mCheckVersionMan.ServerVersion.SaveVersion(LOCAL_VERSION_FILE))

			{

				UELogMan.LogError("Save New Version Error!");

			}

			mUpdateProg.Clear();

			FileInfo fileInfo = new FileInfo(UPDATE_PROGRESS_FILE);

			if (fileInfo.Exists)

			{

				fileInfo.Attributes = FileAttributes.Normal;

				fileInfo.Delete();

			}

			SetUpdateInfo(true);

			if (mUpdateError != UPDATE_ERR.ERR_OK)

			{

				SetDataBreakPoint("Game_Update_Failed", mUpdateError.ToString());

			}

			mUpdateParam.LoadingState = UPDATE_LOADING_STATE.SUCCED;

		}



		private void DownLoadOneBundle(Action<bool> callback)

		{

			mUpdateParam.CanDownLoad = false;

			if (mUpdateParam.DownLoadItem == null)

			{

				mUpdateError = UPDATE_ERR.ERR_DOWNLOAD_FAILED;

				mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

				return;

			}

			UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();

			uEDownLoadParam.URL = mUpdateParam.DownLoadUrl;

			uEDownLoadParam.FilePathName = mUpdateParam.DownLoadFullPath;

			uEDownLoadParam.ResultCallBack = callback;

			uEDownLoadParam.MaxTry = (mBundleCandidateDomains != null && mBundleCandidateDomains.Length > 1) ? 2 : 5;

			uEDownLoadParam.MD5 = mUpdateParam.DownLoadItem.MD5;

			uEDownLoadParam.DownLoadCallBack = DownloadCallback;

			mFileDownLoadMan.DownLoadAsynchronous(uEDownLoadParam);

		}



		private void OnBundleLoadedInFirstTry(bool succed)

		{

			if (succed)

			{

				if (!string.IsNullOrEmpty(mBundleAttemptDomain))

				{

					ServerChannelManager.MarkSuccess(ServerChannelKind.Cdn, mBundleAttemptDomain);

					mBundleCandidateDomains = GetBundleCandidateList();

					mBundleCandidateOffset = 0;

					mBundleServerPath = GetBundleUpdatePathForOffset(0);

				}

				mDlgInfoParam.BottomNotice = string.Empty;

				if (SetUpdateProgAndParam(OnBundleLoadedInFirstTry))

				{

					mUpdateParam.CanDownLoad = true;

				}

			}

			else

			{

				if (mBundleCandidateDomains == null || mBundleCandidateDomains.Length == 0)

				{

					mUpdateError = UPDATE_ERR.ERR_DOWNLOAD_FAILED;

					mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

					return;

				}

				string prevDomain = mBundleAttemptDomain;

				mBundleCandidateOffset++;

				if (mBundleCandidateOffset >= mBundleCandidateDomains.Length)

				{

					mBundleCandidateOffset = 0;

					mDlgInfoParam.BottomNotice = GetText("UPDATE_POOR_NETWORK");

				}

				string nextUrl = GetBundleUpdatePathForOffset(mBundleCandidateOffset);

				if (LogDownloadFallback("server '" + prevDomain + "' failed, switching to '" + mBundleAttemptDomain + "'") && !mUpdateParam.SetDownLoadUrl(nextUrl))

				{

					mUpdateError = UPDATE_ERR.ERR_DOWNLOAD_FAILED;

					mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

				}

				else

				{

					mUpdateParam.DownLoadCallBack = OnBundleLoadedInFirstTry;

					mUpdateParam.CanDownLoad = true;

				}

			}

		}



		private void OnBundleLoadedInSecondTry(bool succed)

		{

			OnBundleLoadedInFirstTry(succed);

		}



		private bool LogDownloadFallback(string reason)

		{

			UELogMan.LogWarning("Update download: " + reason + " (file: " + ((mUpdateParam.DownLoadItem == null) ? "null" : mUpdateParam.DownLoadItem.AssetPath) + ")");

			return true;

		}



		private bool SetUpdateProgAndParam(Action<bool> downloadcallback)

		{

			if (mUpdateParam.DownLoadItem != null)

			{

				mCompletedFileSize += mUpdateParam.DownLoadItem.Size;

				mUpdateProg.AddItem(mUpdateParam.DownLoadItem.AssetPath, mUpdateParam.DownLoadItem.MD5);

				mUpdateProg.VerFrom = mCheckVersionMan.LocalVersion.Version;

				mUpdateProg.VerTo = mCheckVersionMan.ServerVersion.Version;

				mUpdateProg.SaveProgress(UPDATE_PROGRESS_FILE);

			}

			mUpdateParam.DownLoadItem = GetDownLoadAssetItem();

			if (mUpdateParam.DownLoadItem == null)

			{

				SetDownLoadBundleEnd();

				return false;

			}

			if (!mUpdateParam.SetDownLoadUrl(mBundleServerPath))

			{

				mUpdateError = UPDATE_ERR.ERR_DOWNLOAD_FAILED;

				mUpdateParam.LoadingState = UPDATE_LOADING_STATE.ERROR;

				return false;

			}

			mUpdateParam.DownLoadFullPath = UPDATE_DIRECTORY + mUpdateParam.DownLoadItem.AssetPath;

			mUpdateParam.DownLoadCallBack = downloadcallback;

			return true;

		}



		private AssetItem GetDownLoadAssetItem()

		{

			AssetItem nextAssetItem = mCheckVersionMan.GetNextAssetItem(mUpdateParam.DownLoadItem);

			if (nextAssetItem == null)

			{

				return nextAssetItem;

			}

			while (mUpdateProg.IsAssetUpdated(nextAssetItem.AssetPath, nextAssetItem.MD5))

			{

				nextAssetItem = mCheckVersionMan.GetNextAssetItem(nextAssetItem);

				if (nextAssetItem == null)

				{

					break;

				}

			}

			return nextAssetItem;

		}



		private void OnClickNoneWifiUpdate(DlgUpdateMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)

		{

			if (whickBtn == DlgUpdateMsgBox.MB_BUTTON.OK)

			{

				mUpdateParam.LoadingState = UPDATE_LOADING_STATE.SUCCED;

			}

			else

			{

				SetMessageBoxInfo("UPDATE_TITLE", GetText("UPDATE_MESSAGE2"), UPDATE_MESSAGE_TYPE.UPDATE_HINT, DlgUpdateMsgBox.MB_STYLE.OK, "UPDATE_EMOTION", OnClickBackToDownLoad);

			}

		}



		private void OnClickBackToDownLoad(DlgUpdateMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)

		{

			if (whickBtn == DlgUpdateMsgBox.MB_BUTTON.OK)

			{

				int numbytes = mCheckVersionMan.DownloadSize - mCompletedFileSize;

				string sizeString = DlgUpdate.GetSizeString(numbytes);

				string message = string.Format(GetText("UPDATE_MESSAGE"), sizeString);

				SetMessageBoxInfo("UPDATE_TITLE", message, UPDATE_MESSAGE_TYPE.UPDATE_HINT, DlgUpdateMsgBox.MB_STYLE.YES_NO, "UPDATE_EMOTION", OnClickNoneWifiUpdate);

			}

		}



		public void ShowInitResErr()

		{

			SetMessageBoxInfo("ERR_HINT", GetText("ERR_INIT_RES"), UPDATE_MESSAGE_TYPE.UPDATE_ERROR, DlgUpdateMsgBox.MB_STYLE.OK, "ERR_EMOTION", OnClickInResErr);

		}



		public void ShowInitGameErr()

		{

			SetMessageBoxInfo("ERR_HINT", GetText("ERR_INIT_GAME"), UPDATE_MESSAGE_TYPE.UPDATE_ERROR, DlgUpdateMsgBox.MB_STYLE.OK, "ERR_EMOTION", OnClickInGameErr);

		}



		public void ShowMemeryErr()

		{

			SetMessageBoxInfo("ERR_MEMERY_TITLE", GetText("ERR_MEMERY"), UPDATE_MESSAGE_TYPE.UPDATE_ERROR, DlgUpdateMsgBox.MB_STYLE.OK, "ERR_EMOTION", OnClickInGameErr);

		}



		private void OnClickInResErr(DlgUpdateMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)

		{

			Application.Quit();

		}



		private void OnClickInGameErr(DlgUpdateMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)

		{

			Application.Quit();

		}



		private void DownloadCallback(DownloadArgs e)

		{

			if (mDlgInfoParam != null)

			{

				switch (e.state)

				{

				case WORK_STATE.DEFAULT:

					break;

				case WORK_STATE.START:

					mDlgInfoParam.CurrentSize = mCompletedFileSize;

					break;

				case WORK_STATE.WORKING:

					mDlgInfoParam.CurrentSize += e.curReceivedBytes;

					break;

				case WORK_STATE.DONE:

					break;

				case WORK_STATE.CANCELED:

				case WORK_STATE.RET_ERROR:

				case WORK_STATE.NET_ERROR:

					break;

				}

			}

		}



		private void SetUpdateInfo(bool updated)

		{

			if (mUpdateError == UPDATE_ERR.ERR_OK)

			{

				mDlgInfoParam.Session = UpdateSession.Login;

				mDlgInfoParam.CenterNotice = GetText("INIT_RESOURCES");

				mDlgInfoParam.TotalSize = 0;

			}

			else if (mUpdateError == UPDATE_ERR.ERR_SERVER_INVALID)

			{

				mDlgInfoParam.Session = UpdateSession.Login;

				mDlgInfoParam.CenterNotice = GetText("INIT_RESOURCES");

				mDlgInfoParam.TotalSize = 0;

				SetMessageBoxInfo("ERR_UPDATE_HINT", GetText(mUpdateError.ToString()), UPDATE_MESSAGE_TYPE.UPDATE_ERROR, DlgUpdateMsgBox.MB_STYLE.OK, "ERR_EMOTION", OnClickErrMessage);

			}

			else

			{

				SetMessageBoxInfo("ERR_UPDATE_HINT", GetText(mUpdateError.ToString()), UPDATE_MESSAGE_TYPE.UPDATE_ERROR, DlgUpdateMsgBox.MB_STYLE.OK, "ERR_EMOTION", OnClickErrMessage);

			}

		}



		private void SetMessageBoxInfo(string title, string message, UPDATE_MESSAGE_TYPE type, DlgUpdateMsgBox.MB_STYLE boxtype, string emotion, DlgUpdateMsgBox.DelegateMsgBox callback)

		{

			mDlgInfoParam.ShowMessage = true;

			mDlgInfoParam.MessageTitle = GetText(title);

			mDlgInfoParam.MStyle = boxtype;

			mDlgInfoParam.MessageType = type;

			mDlgInfoParam.MessageTest = message;

			string text = GetText(emotion);

			if (text != null)

			{

				mDlgInfoParam.Info1 = text.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);

			}

			mDlgInfoParam.Delegate = callback;

		}



		private void OnClickErrMessage(DlgUpdateMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)

		{

			Application.Quit();

		}



		private bool IsMemeryEnough()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return true;
#else
			if (SystemInfo.systemMemorySize < 700)
			{
				UELogMan.LogError("all mem : " + SystemInfo.systemMemorySize + " use: " + UEPlatformUtil.Get().GetUnUsedMemery());
				return false;
			}
			UELogMan.LogMsg("all mem : " + SystemInfo.systemMemorySize + " use: " + UEPlatformUtil.Get().GetUnUsedMemery());
			return true;
#endif
		}



		public static string GetVersionUpdatePath()

		{

			string versionServerUrl = GetVersionServerUrl();

			string versionFileName = GetVersionFileName();

			return versionServerUrl + "/" + versionFileName + "/";

		}



		public static string GetNoticeAndServerListPath()

		{

			string serverListUrl = GetServerListUrl();

			string versionFileName = GetVersionFileName();

			return serverListUrl + "/" + versionFileName + "/";

		}



		private string GetBundleUpdatePath()

		{

			string bundleServerUrl = GetBundleServerUrl();

			string bundleFileName = GetBundleFileName();

			return bundleServerUrl + "/" + bundleFileName + "/";

		}



		private string GetSecondBundleUpdatePath()

		{

			string secondBundleServerUrl = GetSecondBundleServerUrl();

			string bundleFileName = GetBundleFileName();

			return secondBundleServerUrl + "/" + bundleFileName + "/";

		}



		public static string GetVersionSubPath()

		{

			return GetVersionFileName() + "/";

		}



		public static string GetVersionPortOrDefault()

		{

			return string.IsNullOrEmpty(Platform.VersionServerPort) ? VERSION_SERVER_PORT : Platform.VersionServerPort;

		}



		public static string GetServerListPortOrDefault()

		{

			return string.IsNullOrEmpty(Platform.ServerListPort) ? VERSION_SERVER_PORT : Platform.ServerListPort;

		}



		private string[] GetBundleCandidateList()

		{

			string[] cdn = ServerChannelManager.GetCandidates(ServerChannelKind.Cdn);

			if (cdn != null && cdn.Length > 0)

			{

				return cdn;

			}

			return ServerChannelManager.GetCandidates(ServerChannelKind.Api);

		}



		private string GetBundleUpdatePathForOffset(int offset)

		{

			string bundleFileName = GetBundleFileName();

			if (mBundleCandidateDomains != null && mBundleCandidateDomains.Length > 0)

			{

				mBundleAttemptDomain = mBundleCandidateDomains[offset % mBundleCandidateDomains.Length];

				string port = (offset == 0)

					? (string.IsNullOrEmpty(Platform.UpdateServerPort) ? BUNDLE_SERVER_PORT : Platform.UpdateServerPort)

					: (string.IsNullOrEmpty(Platform.SecondUpdateServerPort) ? SECOND_BUNDLE_SERVER_PORT : Platform.SecondUpdateServerPort);

				return HTTP_STR + AssembleURLAndPort(mBundleAttemptDomain, port) + "/" + bundleFileName + "/";

			}

			mBundleAttemptDomain = string.Empty;

			return GetBundleUpdatePath();

		}



		private static string GetVersionServerUrl()

		{

			string url = ServerChannelManager.GetActive(ServerChannelKind.Api);

			if (string.IsNullOrEmpty(url))

			{

				url = string.IsNullOrEmpty(Platform.VersionServerUrl) ? VERSION_SERVER_URL : Platform.VersionServerUrl;

			}

			string port = GetVersionPortOrDefault();

			return HTTP_STR + AssembleURLAndPort(url, port);

		}



		private static string GetServerListUrl()

		{

			string url = ServerChannelManager.GetActive(ServerChannelKind.Api);

			if (string.IsNullOrEmpty(url))

			{

				url = string.IsNullOrEmpty(Platform.ServerListUrl) ? VERSION_SERVER_URL : Platform.ServerListUrl;

			}

			string port = GetServerListPortOrDefault();

			return HTTP_STR + AssembleURLAndPort(url, port);

		}



		private static string GetBundleServerUrl()

		{

			string url = ServerChannelManager.GetActive(ServerChannelKind.Cdn);

			if (string.IsNullOrEmpty(url))

			{

				url = string.IsNullOrEmpty(Platform.UpdateServerUrl) ? BUNDLE_SERVER_URL : Platform.UpdateServerUrl;

			}

			string port = string.IsNullOrEmpty(Platform.UpdateServerPort) ? BUNDLE_SERVER_PORT : Platform.UpdateServerPort;

			return HTTP_STR + AssembleURLAndPort(url, port);

		}



		private static string GetSecondBundleServerUrl()

		{

			string[] cands = ServerChannelManager.GetCandidates(ServerChannelKind.Cdn);

			string url = (cands != null && cands.Length > 1) ? cands[1] : ((cands != null && cands.Length > 0) ? cands[0] : (string.IsNullOrEmpty(Platform.SecondUpdateServerUrl) ? SECOND_BUNDLE_SERVER_URL : Platform.SecondUpdateServerUrl));

			string port = string.IsNullOrEmpty(Platform.SecondUpdateServerPort) ? SECOND_BUNDLE_SERVER_PORT : Platform.SecondUpdateServerPort;

			return HTTP_STR + AssembleURLAndPort(url, port);

		}



		private static string AssembleURLAndPort(string url, string port)

		{

			int num = url.IndexOf("/");

			if (num == -1)

			{

				return (url.IndexOf(":") != -1) ? url : (url + ":" + port);

			}

			string text = string.Empty;

			string text2 = string.Empty;

			try

			{

				text = url.Substring(num);

				text2 = url.Remove(num);

			}

			catch (Exception ex)

			{

				UELogMan.LogException(ex);

			}

			finally

			{

			}

			return (text2.IndexOf(":") != -1) ? (text2 + text) : (text2 + ":" + port + text);

		}



		private static string GetHttpsUrl(string defineurl, string defineport)

		{

			if (Platform.UseDebugSet || string.IsNullOrEmpty(defineurl) || string.IsNullOrEmpty(defineport))

			{

				return string.Empty;

			}

			return HTTPS_STR + defineurl + ":" + defineport;

		}



		private static string GetVersionFileName()

		{

			string text = GameName;

			if (!string.IsNullOrEmpty(Platform.JYMFFileName))

			{

				text = Platform.JYMFFileName;

			}

			return text + "/" + GetGameIDByChannel();

		}



		private static string GetLanguageFileName()

		{

			string text = GameName;

			if (!string.IsNullOrEmpty(Platform.JYMFFileName))

			{

				text = Platform.JYMFFileName;

			}

			return text + "/" + GetGameIDByChannel() + "/" + LanguageFileName;

		}



		private string GetBundleFileName()

		{

			string text = GameName;

			if (!string.IsNullOrEmpty(Platform.JYMFFileName))

			{

				text = Platform.JYMFFileName;

			}

			return text + "/" + GetGameIDByChannel() + "_" + mCheckVersionMan.ServerVersion.Version;

		}



		private void SetShowText()

		{

			// With Platform.SkipUpdate the update dialog is never created (StartUpdate returns early),
			// but Tick still runs in UPDATE/GAMEINIT states: nothing to show, so skip.
			if (UpdateDialog == null || mDlgInfoParam == null)
			{
				return;
			}

			if (mShowTime == -1f)

			{

				mShowTime = Time.realtimeSinceStartup;

				mDlgInfoParam.ShowText = GetShowText();

			}

			float num = Time.realtimeSinceStartup - mShowTime;

			if (mDlgInfoParam.Session == UpdateSession.Updating)
			{
				if (num < UpdateDialog.MinUpdateChangeTime || mDlgInfoParam == null)
				{
					return;
				}
			}
			else if (num < UpdateDialog.MinChangeTime || mDlgInfoParam == null)
			{
				return;
			}

			mDlgInfoParam.ShowText = GetShowText();

			mShowTime = Time.realtimeSinceStartup;

		}



		private string GetShowText()

		{

			int num = UnityEngine.Random.Range(1, 16);

			string key = "SHOW_TEXT" + num;

			return GetText(key);

		}



		private static string GetGameIDByChannel()

		{

			int gameID = (int)Platform.GameID;

			string text = gameID.ToString();

			if (UEGlobal.IsUseChannelSDK())

			{

				string gameID2 = SDKMan.GetInstance().GetGameID();

				if (!string.IsNullOrEmpty(gameID2))

				{

					text = gameID2;

				}

			}

			return text + "_" + 250u;

		}



		private void SetMessageBoxButtonText()

		{

			mDlgInfoParam.ButtonOK = GetText("ButtonOK");

			mDlgInfoParam.ButtonYes = GetText("ButtonYes");

			mDlgInfoParam.ButtonNO = GetText("ButtonNO");

			mDlgInfoParam.ButtonCancel = GetText("ButtonCancel");

			mDlgInfoParam.ButtonOKCenter = GetText("ButtonOKCenter");

		}



		public static bool IsCurrentNetworkWiFi()

		{

			if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)

			{

				return true;

			}

			return false;

		}



		// Fills the supported language list when the update flow skipped the language step

		// (the language was already chosen on an earlier launch). Used by the login screen button.

		public static bool EnsureSupportLanguages()

		{

			if (!UEDistrictConf.IsMultiLanguage())

			{

				return false;

			}

			List<LANGUAGE> languages = UELanguage.Get().GetSupportLanguages();

			if (languages == null || languages.Count == 0)

			{

				UELanguage.Get().LoadSupportLanguageList(UEEngineRoot.PersistentDataPath + "/" + LanguageFileName);

				languages = UELanguage.Get().GetSupportLanguages();

			}

			return languages != null && languages.Count > 1;

		}



		static UEUpdate()

		{

			HTTP_STR = "http://";

			HTTPS_STR = "http://";

			VERSION_SERVER_URL = UEPlatform.SecurityConfig.Cdn2Domain;

			VERSION_SERVER_PORT = "80";

			BUNDLE_SERVER_URL = UEPlatform.SecurityConfig.Cdn2Domain;

			BUNDLE_SERVER_PORT = "80";

			SECOND_BUNDLE_SERVER_URL = UEPlatform.SecurityConfig.Cdn2Domain;

			SECOND_BUNDLE_SERVER_PORT = "80";

			GameName = "jymf";

			VersionName = "version.txt";

			LanguageFileName = "language.txt";

			UPDATE_DIRECTORY = UEEngineRoot.PersistentDataPath + "/Update/";

			LOCAL_VERSION_FILE = UPDATE_DIRECTORY + "version.txt";

			UPDATE_PROGRESS_FILE = UPDATE_DIRECTORY + "progress.txt";

			DEBUG_CONFIG_FILE = UEEngineRoot.PersistentDataPath + "/debugconf.txt";

			TMP_FILE = UPDATE_DIRECTORY + "tmpfile";

		}

	}

}
