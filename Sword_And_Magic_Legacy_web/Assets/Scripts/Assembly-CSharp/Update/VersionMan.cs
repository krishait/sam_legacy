using System.Collections.Generic;

namespace Update
{
	public class VersionMan
	{
		private AssetVersion mLocalVersion = new AssetVersion();

		private AssetVersion mServerVersion = new AssetVersion();

		private AssetVersion mSeparateVersion = new AssetVersion();

		private List<AssetItem> mLstDownload = new List<AssetItem>();

		private List<AssetItem> mLstDelete = new List<AssetItem>();

		public AssetVersion LocalVersion
		{
			get
			{
				return mLocalVersion;
			}
		}

		public AssetVersion ServerVersion
		{
			get
			{
				return mServerVersion;
			}
		}

		public int DownloadSize { get; set; }

		public List<AssetItem> LstDownload
		{
			get
			{
				return mLstDownload;
			}
		}

		public List<AssetItem> LstDelete
		{
			get
			{
				return mLstDelete;
			}
		}

		public VersionMan()
		{
			Reset();
		}

		public void Reset()
		{
			LocalVersion.Clear();
			ServerVersion.Clear();
			DownloadSize = 0;
			mLstDownload.Clear();
			mLstDelete.Clear();
		}

		public AssetItem GetNextAssetItem(AssetItem item)
		{
			if (LstDownload == null || LstDownload.Count == 0)
			{
				return null;
			}
			if (item == null)
			{
				return LstDownload[0];
			}
			int num = LstDownload.IndexOf(item);
			if (num == -1)
			{
				return null;
			}
			if (num + 1 >= LstDownload.Count)
			{
				return null;
			}
			return LstDownload[num + 1];
		}

		public bool LoadLocalVersionAccordingToFilePath(string localfilepath)
		{
			return mLocalVersion.LoadVersion(localfilepath);
		}

		public bool LoadServerVersionAccordingToFilePath(string localfilepath)
		{
			return mServerVersion.LoadVersion(localfilepath);
		}

		public bool IsTheRightPackage()
		{
			return 250L >= (long)mServerVersion.SepVersion;
		}

		public bool NeedUpdate()
		{
			return AssetVersion.IsLess(mLocalVersion, mServerVersion);
		}

		public bool CalcVersionDiff()
		{
			if (AssetVersion.IsLargeAndEqual(mLocalVersion, mServerVersion))
			{
				return false;
			}
			DownloadSize = 0;
			mLstDownload.Clear();
			mLstDelete.Clear();
			if (LocalVersion.Version == 0)
			{
				mLstDownload = ServerVersion.LstAssetItem;
				DownloadSize = ServerVersion.TotalSize;
				return true;
			}
			for (int i = 0; i < ServerVersion.AssetNum; i++)
			{
				AssetItem assetItem = ServerVersion.LstAssetItem[i];
				if (assetItem != null)
				{
					AssetItem assetItem2 = LocalVersion.FindItem(assetItem.AssetPath);
					if (assetItem2 == null || assetItem2.MD5 != assetItem.MD5)
					{
						mLstDownload.Add(assetItem);
						DownloadSize += assetItem.Size;
					}
				}
			}
			for (int j = 0; j < LocalVersion.AssetNum; j++)
			{
				AssetItem assetItem3 = LocalVersion.LstAssetItem[j];
				if (assetItem3 != null)
				{
					AssetItem assetItem4 = ServerVersion.FindItem(assetItem3.AssetPath);
					if (assetItem4 == null)
					{
						mLstDelete.Add(assetItem3);
					}
				}
			}
			return true;
		}
	}
}
