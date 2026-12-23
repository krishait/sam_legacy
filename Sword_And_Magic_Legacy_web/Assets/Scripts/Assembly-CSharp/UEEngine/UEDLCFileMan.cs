using System;
using System.IO;
using UnityEngine;
using Update;

namespace UEEngine
{
	public class UEDLCFileMan
	{
		private const string VERSION_NAME = "version.txt";

		private const string VERSION_PATH = "Version/version";

		private AssetVersion mStreamFile;

		private AssetVersion mPersistFile;

		private UEDownLoading mFileDownLoading;

		private DLCFILE_STATE mState;

		public bool IsSmallClient { get; set; }

		public UEDLCFileMan()
		{
			mStreamFile = new AssetVersion();
			mPersistFile = new AssetVersion();
		}

		public bool IsFinished()
		{
			return mState == DLCFILE_STATE.FINISHED;
		}

		public void Update()
		{
			if (mFileDownLoading != null)
			{
				if (mFileDownLoading.CanDestroy())
				{
					mFileDownLoading.Release();
					mFileDownLoading = null;
				}
				mFileDownLoading.Update();
			}
		}

		public bool LoadDLCFile()
		{
			mState = DLCFILE_STATE.BEGIN;
			mPersistFile.LoadVersionForCheck(UEEngineFileUtil.BUNDLE_DIRECTORY + UEUpdate.VersionName);
			TextAsset textAsset = Resources.Load("Version/version") as TextAsset;
			if (null == textAsset)
			{
				Release();
				return true;
			}
			if (!mStreamFile.LoadVersionFromBytes(textAsset.bytes))
			{
				Release();
				return true;
			}
			if (mPersistFile.SepVersion != mStreamFile.SepVersion)
			{
				CopyFile(textAsset.bytes);
			}
			else if (mPersistFile.Version <= 0 || mPersistFile.Version < mStreamFile.Version)
			{
				CopyFile(textAsset.bytes);
			}
			Release();
			return true;
		}

		public bool BeginCheckFile()
		{
			mState = DLCFILE_STATE.BEGIN;
			IsSmallClient = false;
			mPersistFile.LoadVersionForCheck(UEEngineFileUtil.BUNDLE_DIRECTORY + "version.txt");
			mState = DLCFILE_STATE.LOADING;
			UELoadParam param = new UELoadParam
			{
				Name = "version.txt",
				CallAction = OnLoadDLCFile,
				FromStreamingAssets = true
			};
			if (mFileDownLoading == null)
			{
				mFileDownLoading = new UEDownLoading(param);
			}
			if (!mFileDownLoading.BeginLoad())
			{
				Release();
				return true;
			}
			mFileDownLoading.Update();
			return true;
		}

		public void Release()
		{
			mStreamFile.Clear();
			mPersistFile.Clear();
			if (mFileDownLoading != null)
			{
				mFileDownLoading.Release();
				mFileDownLoading = null;
			}
			mState = DLCFILE_STATE.FINISHED;
		}

		private void OnLoadDLCFile(string name, UEDownLoading loading)
		{
			if (loading == null || !loading.IsValid())
			{
				SetIsSmallClient();
				Release();
				return;
			}
			byte[] bytes = loading.GetBytes();
			if (bytes == null)
			{
				SetIsSmallClient();
				Release();
				return;
			}
			if (!mStreamFile.LoadVersionFromBytes(bytes))
			{
				SetIsSmallClient();
				Release();
				return;
			}
			if (AssetVersion.IsLess(mPersistFile, mStreamFile))
			{
				CopyFile(bytes);
			}
			SetIsSmallClient();
			Release();
		}

		private void SetIsSmallClient()
		{
			if (mStreamFile.SepVersion == 0 && mStreamFile.Version == 0)
			{
				IsSmallClient = true;
			}
		}

		private void CleanFile()
		{
			try
			{
				string bUNDLE_DIRECTORY = UEEngineFileUtil.BUNDLE_DIRECTORY;
				bUNDLE_DIRECTORY = Path.GetFullPath(bUNDLE_DIRECTORY);
				DirectoryInfo directoryInfo = new DirectoryInfo(bUNDLE_DIRECTORY);
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
					return;
				}
				directoryInfo.Attributes = FileAttributes.Normal;
				FileInfo[] files = directoryInfo.GetFiles();
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					fileInfo.Attributes = FileAttributes.Normal;
					fileInfo.Delete();
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
		}

		private void CopyFile(byte[] data)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#else
			try
			{
				mPersistFile.Clear();
				CleanFile();
				string filepath = Path.Combine(UEEngineFileUtil.BUNDLE_DIRECTORY, "version.txt");
				mStreamFile.SaveVersion(filepath);
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
#endif
		}
	}
}
