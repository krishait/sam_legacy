using System;
using System.IO;
using System.Threading;
using HttpProc;
using UEEngine;

namespace Update
{
	public class Downloader
	{
		private const int NEXT_TRY_SLEEP_CNT = 1000;

		private WebClient mWebClient;

		private string mWorkDirectory = "./";

		private string mTmpDownloadFile;

		public Downloader(string workdir)
		{
			mWebClient = new WebClient();
			mWorkDirectory = workdir;
			mTmpDownloadFile = workdir + "tmpdownload";
		}

		public void Release()
		{
			if (mWebClient != null)
			{
				mWebClient.Cancel();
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

		public bool GetBuyUrl(string url, string fileName, int maxtry = -1, DownloadCallBack callback = null, string md5 = null)
		{
			bool flag = false;
			int num = 0;
			string text = null;
			while (maxtry < 0 || num < maxtry)
			{
				num++;
				if (!flag)
				{
					if (!mWebClient.DownloadFile(url, mTmpDownloadFile, callback))
					{
						Thread.Sleep(1000);
						continue;
					}
					if (!string.IsNullOrEmpty(md5))
					{
						text = null;
						FileStream fileStream = new FileStream(mTmpDownloadFile, FileMode.Open);
						if (fileStream != null)
						{
							text = UESysUtil.GetMD5Str(fileStream);
							fileStream.Close();
							fileStream = null;
						}
						if (md5 != text)
						{
							Thread.Sleep(1000);
							continue;
						}
					}
					flag = true;
				}
				try
				{
					if (File.Exists(fileName))
					{
						File.Delete(fileName);
					}
					File.Move(mTmpDownloadFile, fileName);
				}
				catch (Exception)
				{
					UELogMan.LogError("Cannot Move file from \"" + mTmpDownloadFile + "\" to\"" + fileName + "\"");
					Thread.Sleep(1000);
					continue;
				}
				return true;
			}
			return false;
		}

		public bool GetBuyUrl(string url, out Stream s, int maxtry = -1, DownloadCallBack callback = null, string md5 = null)
		{
			int num = 0;
			string text = null;
			while (maxtry < 0 || num < maxtry)
			{
				num++;
				s = mWebClient.DownloadData(url, callback);
				if (s == null)
				{
					Thread.Sleep(1000);
					continue;
				}
				if (!string.IsNullOrEmpty(md5))
				{
					text = UESysUtil.GetMD5Str(s);
					if (md5 != text)
					{
						Thread.Sleep(1000);
						continue;
					}
				}
				return true;
			}
			s = null;
			return false;
		}
	}
}
