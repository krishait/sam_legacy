using System;
using HttpProc;
using UEPlatform;

namespace Update
{
	public class UEDownLoadParam
	{
		public string URL { get; set; }

		public string FilePathName { get; set; }

		public int MaxTry { get; set; }

		public string MD5 { get; set; }

		public Action<bool> ResultCallBack { get; set; }

		public DownloadCallBack DownLoadCallBack { get; set; }

		public DOWN_LOAD_STATE LoadState { get; set; }

		public int TryCount { get; set; }

		public ServerChannelKind? FailoverChannel { get; set; }

		public string[] CandidateUrls { get; set; }

		public string[] CandidateDomains { get; set; }

		public bool FailoverOnHttp4xx { get; set; }

		public UEDownLoadParam()
		{
			MD5 = null;
			MaxTry = -1;
			FailoverOnHttp4xx = true;
		}

		public void Release()
		{
			LoadState = DOWN_LOAD_STATE.NONE;
			URL = string.Empty;
			FilePathName = string.Empty;
			MaxTry = -1;
			MD5 = null;
			ResultCallBack = null;
			DownLoadCallBack = null;
			FailoverChannel = null;
			CandidateUrls = null;
			CandidateDomains = null;
			FailoverOnHttp4xx = true;
		}

		public void CallBack()
		{
			if (ResultCallBack != null)
			{
				ResultCallBack(LoadState == DOWN_LOAD_STATE.SUCCED);
				ResultCallBack = null;
			}
		}
	}
}
