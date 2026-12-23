using System;
using System.IO;
using System.Threading;
using HttpProc;
using UEEngine;
using UEPlatform;

namespace Update
{
	public class UEHttpDownLoadMan
	{
		private const int NEXT_TRY_SLEEP_CNT = 1000;

		private WebClient mWebClient;

		private string mWorkDirectory = "./";

		private string mTmpDownloadFile;

		private UEDownLoadParam mParam;

		private Thread mWebClientThread;

		private object mStateLocker = new object();

		private DateTime mLastDataTime;

		public UEHttpDownLoadMan(string workdir)
		{
			mWorkDirectory = workdir;
			mTmpDownloadFile = workdir + "tmpdownload";
		}

		public void Release()
		{
			Reset();
			if (mWebClient != null)
			{
				mWebClient.Cancel();
				mWebClient = null;
			}
		}

		public void Reset()
		{
			if (mParam != null)
			{
				mParam.Release();
				mParam = null;
			}
		}

		public void SetSpeedLimit(int uploadmax, int downloadmax)
		{
			if (mWebClient != null)
			{
				mWebClient.MaxDownloadSpeed = downloadmax * 1024;
				mWebClient.MaxUploadSpeed = uploadmax * 1024;
			}
		}

		public bool DownLoadSynchronous(UEDownLoadParam param)
		{
			if (param.CandidateUrls != null && param.CandidateUrls.Length > 0)
			{
				int perHostTries = (param.CandidateUrls.Length > 1 && param.MaxTry <= 1) ? 1 : ((param.MaxTry <= 0) ? 1 : Math.Min(param.MaxTry, 2));
				for (int i = 0; i < param.CandidateUrls.Length; i++)
				{
					int statusCode;
					if (TryDownloadSingleUrl(param.CandidateUrls[i], param, perHostTries, out statusCode))
					{
						if (param.FailoverChannel.HasValue && param.CandidateDomains != null && i < param.CandidateDomains.Length)
						{
							ServerChannelManager.MarkSuccess(param.FailoverChannel.Value, param.CandidateDomains[i]);
						}
						return true;
					}
					if (!param.FailoverOnHttp4xx && statusCode >= 400 && statusCode < 500)
					{
						if (param.FailoverChannel.HasValue && param.CandidateDomains != null && i < param.CandidateDomains.Length)
						{
							ServerChannelManager.MarkSuccess(param.FailoverChannel.Value, param.CandidateDomains[i]);
						}
						return false;
					}
				}
				return false;
			}
			int maxTries = (param.MaxTry <= 0) ? 1 : Math.Min(param.MaxTry, 2);
			int singleStatus;
			return TryDownloadSingleUrl(param.URL, param, maxTries, out singleStatus);
		}

		private bool TryDownloadSingleUrl(string url, UEDownLoadParam param, int maxTries, out int statusCode)
		{
			statusCode = 0;
			int num = 0;
			while (num < maxTries)
			{
				num++;
				if (mWebClient == null)
				{
					mWebClient = new WebClient();
				}
				mWebClient.Start(); // Claude: reset cancel flag left by a previous Cancel()/watchdog
				bool ok = mWebClient.DownloadFile(url, mTmpDownloadFile);
				statusCode = mWebClient.StatusCode;
				if (ok)
				{
					if (!string.IsNullOrEmpty(param.MD5))
					{
						string text = null;
						FileStream fileStream = new FileStream(mTmpDownloadFile, FileMode.Open);
						if (fileStream != null)
						{
							text = UESysUtil.GetMD5Str(fileStream);
							fileStream.Close();
						}
						if (param.MD5 != text)
						{
							continue;
						}
					}
					try
					{
						FileInfo fileInfo = new FileInfo(param.FilePathName);
						if (fileInfo.Exists)
						{
							fileInfo.Attributes = FileAttributes.Normal;
							fileInfo.Delete();
						}
						File.Move(mTmpDownloadFile, param.FilePathName);
					}
					catch (Exception)
					{
						UELogMan.LogError("Cannot Move file from \"" + mTmpDownloadFile + "\" to\"" + param.FilePathName + "\"");
						continue;
					}
					return true;
				}
				UELogMan.LogError("DownLoadSynchronous error cant load from url: " + url);
			}
			return false;
		}

		public bool DownLoadAsynchronous(UEDownLoadParam param)
		{
			Reset();
			mParam = param;
			mLastDataTime = DateTime.UtcNow;
			DownloadCallBack originalCallBack = mParam.DownLoadCallBack;
			mParam.DownLoadCallBack = (DownloadArgs e) =>
			{
				mLastDataTime = DateTime.UtcNow;
				if (originalCallBack != null)
				{
					originalCallBack(e);
				}
			};
			return StartWebClient();
		}

		public void Tick()
		{
			if (mParam == null || mParam.LoadState == DOWN_LOAD_STATE.NONE)
			{
				return;
			}
			if (mParam.LoadState == DOWN_LOAD_STATE.LOADING && (DateTime.UtcNow - mLastDataTime).TotalSeconds > 15.0)
			{
				UELogMan.LogError("Download timeout detected! Aborting WebClient to force retry.");
				if (mWebClient != null)
				{
					mWebClient.Abort();
				}
				mLastDataTime = DateTime.UtcNow;
			}
			if (CanCallBack())
			{
				mParam.CallBack();
				mParam.Release();
				mParam = null;
			}
		}

		private bool CanCallBack()
		{
			if (mParam.LoadState != DOWN_LOAD_STATE.SUCCED)
			{
				return mParam.LoadState == DOWN_LOAD_STATE.ERROR;
			}
			return true;
		}

		private bool StartIOSDownLoad()
		{
			if (mParam == null)
			{
				UELogMan.LogError("StartWebClient null == mparam");
				return false;
			}
			mParam.LoadState = DOWN_LOAD_STATE.LOADING;
			UELogMan.LogMsg("StartIOSDownLoad: " + mParam.URL);
			if (!TryDownLoadForIOS())
			{
				mParam.LoadState = DOWN_LOAD_STATE.ERROR;
				return false;
			}
			return true;
		}

		private void OnIOSDownLoaded(bool succed)
		{
			if (mParam == null)
			{
				UELogMan.LogError("OnIOSDownLoaded mParam is null: ");
			}
			else if (mParam.LoadState != DOWN_LOAD_STATE.LOADING)
			{
				UELogMan.LogError(string.Concat("OnIOSDownLoaded LoadState: ", mParam.LoadState, " maxtry: ", mParam.MaxTry));
			}
			else if (succed)
			{
				if (!string.IsNullOrEmpty(mParam.MD5))
				{
					string text = null;
					FileStream fileStream = new FileStream(mTmpDownloadFile, FileMode.Open);
					if (fileStream != null)
					{
						text = UESysUtil.GetMD5Str(fileStream);
						fileStream.Close();
					}
					if (mParam.MD5 != text)
					{
						UELogMan.LogError("OnIOSDownLoaded download file md5 is not match of path: " + mParam.URL + " md5: " + mParam.MD5);
						if (!TryDownLoadForIOS())
						{
							mParam.LoadState = DOWN_LOAD_STATE.ERROR;
						}
						return;
					}
				}
				try
				{
					if (File.Exists(mParam.FilePathName))
					{
						File.Delete(mParam.FilePathName);
					}
					File.Move(mTmpDownloadFile, mParam.FilePathName);
				}
				catch (Exception)
				{
					UELogMan.LogError("OnIOSDownLoaded Cannot Move file from \"" + mTmpDownloadFile + "\" to\"" + mParam.FilePathName + "\"");
					Thread.Sleep(1000);
					if (!TryDownLoadForIOS())
					{
						mParam.LoadState = DOWN_LOAD_STATE.ERROR;
					}
					return;
				}
				mParam.LoadState = DOWN_LOAD_STATE.SUCCED;
			}
			else if (!TryDownLoadForIOS())
			{
				mParam.LoadState = DOWN_LOAD_STATE.ERROR;
			}
		}

		private bool TryDownLoadForIOS()
		{
			if (mParam == null)
			{
				UELogMan.LogError("TryDownLoadForIOS mParam is null: ");
				return false;
			}
			if (mParam.MaxTry < 0 || mParam.TryCount < mParam.MaxTry)
			{
				UELogMan.LogMsg("SDKMan.GetInstance().DownloadAsyn: " + mParam.URL + " try: " + mParam.TryCount + " maxtry: " + mParam.MaxTry);
				mParam.TryCount++;
				UEPlatformUtil.Get().DownloadAsyn(mParam.URL, mTmpDownloadFile, mParam.DownLoadCallBack, OnIOSDownLoaded);
				return true;
			}
			return false;
		}

		private bool StartWebClient()
		{
			if (mParam == null)
			{
				UELogMan.LogError("StartWebClient null == mparam");
				return false;
			}
			mParam.LoadState = DOWN_LOAD_STATE.LOADING;
			if (mWebClient == null)
			{
				mWebClient = new WebClient();
			}
			if (mWebClientThread != null && mWebClientThread.ThreadState == ThreadState.Running)
			{
				mWebClientThread.Abort();
			}
			mWebClientThread = new Thread(WebClientLoadingProc);
			mWebClientThread.Start();
			return true;
		}

		private void WebClientLoadingProc()
		{
			if (mParam == null)
			{
				UELogMan.LogError("WebClientLoadingProc mParam is null: ");
				return;
			}
			if (mParam.LoadState != DOWN_LOAD_STATE.LOADING)
			{
				UELogMan.LogError(string.Concat("WebClientLoadingProc LoadState: ", mParam.LoadState, " maxtry: ", mParam.MaxTry));
				return;
			}
			bool flag = false;
			int num = 0;
			while (mParam.MaxTry < 0 || num < mParam.MaxTry)
			{
				num++;
				if (flag)
				{
					continue;
				}
#if UNITY_EDITOR
				if (ClaudeFaultInjection.DownloadShouldFail())
				{
					UELogMan.LogError("[ClaudeFault] simulated network failure, try " + num + "/" + mParam.MaxTry + ": " + mParam.URL);
					Thread.Sleep(1000);
					continue;
				}
#endif
				// Claude: the watchdog's Abort() sets a sticky cancel flag; without resetting it every
				// later attempt fails instantly and the update never resumes until the game restarts.
				WebClient webClient = mWebClient;
				if (webClient == null)
				{
					break; // released while retrying
				}
				webClient.Start();
				mLastDataTime = DateTime.UtcNow;
				if (webClient.DownloadFile(mParam.URL, mTmpDownloadFile, mParam.DownLoadCallBack))
				{
					if (!string.IsNullOrEmpty(mParam.MD5))
					{
						string text = null;
						FileStream fileStream = new FileStream(mTmpDownloadFile, FileMode.Open);
						if (fileStream != null)
						{
							text = UESysUtil.GetMD5Str(fileStream);
							fileStream.Close();
						}
						if (mParam.MD5 != text)
						{
							UELogMan.LogError("webclient download file md5 is not match of path: " + mParam.URL + " md5: " + mParam.MD5);
							Thread.Sleep(1000);
							continue;
						}
					}
					try
					{
						FileInfo fileInfo = new FileInfo(mParam.FilePathName);
						if (fileInfo.Exists)
						{
							fileInfo.Attributes = FileAttributes.Normal;
							fileInfo.Delete();
						}
						File.Move(mTmpDownloadFile, mParam.FilePathName);
					}
					catch (Exception)
					{
						UELogMan.LogError("Cannot Move file from \"" + mTmpDownloadFile + "\" to\"" + mParam.FilePathName + "\"");
						Thread.Sleep(1000);
						continue;
					}
					lock (mStateLocker)
					{
						mParam.LoadState = DOWN_LOAD_STATE.SUCCED;
					}
					flag = true;
					return;
				}
				UELogMan.LogError("webclient download file error of path: " + mParam.URL + " maxtry: " + mParam.MaxTry);
				Thread.Sleep(1000);
			}
			lock (mStateLocker)
			{
				mParam.LoadState = DOWN_LOAD_STATE.ERROR;
			}
		}
	}
}
