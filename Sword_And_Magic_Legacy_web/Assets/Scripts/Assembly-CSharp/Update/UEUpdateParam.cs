using System;

namespace Update
{
	public class UEUpdateParam
	{
		public string DownLoadFullPath { get; set; }

		public string DownLoadUrl { get; set; }

		public UPDATE_LOADING_STATE LoadingState { get; set; }

		public int LoadedSize { get; set; }

		public AssetItem DownLoadItem { get; set; }

		public bool CanDownLoad { get; set; }

		public Action<bool> DownLoadCallBack { get; set; }

		public bool SetDownLoadUrl(string path)
		{
			if (DownLoadItem == null)
			{
				return false;
			}
			DownLoadUrl = path + DownLoadItem.AssetPath;
			return true;
		}

		public void Reset()
		{
			DownLoadItem = null;
			DownLoadFullPath = string.Empty;
			DownLoadUrl = string.Empty;
			LoadingState = UPDATE_LOADING_STATE.NONE;
			LoadedSize = 0;
		}
	}
}
