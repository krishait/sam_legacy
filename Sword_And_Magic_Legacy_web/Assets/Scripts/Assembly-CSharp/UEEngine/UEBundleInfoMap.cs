using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace UEEngine
{
	public class UEBundleInfoMap
	{
		public static string BUNDLE_INFO_NAME = "BundleInfo.bytes";

		private List<UEBundle> mLstBundle = new List<UEBundle>();

		private Dictionary<string, UEBundle> mDicAssetName = new Dictionary<string, UEBundle>(StringComparer.OrdinalIgnoreCase);

		public uint Version { get; set; }

		public void Release()
		{
			for (int i = 0; i < mLstBundle.Count; i++)
			{
				mLstBundle[i].Release();
			}
			mLstBundle.Clear();
			mDicAssetName.Clear();
			Version = 0u;
		}

		public bool LoadDLCFileFromStreaming()
		{
			string path = UEEngineFileUtil.BUNDLE_STREAMING_DIRECTORY + BUNDLE_INFO_NAME;
			if (!File.Exists(path))
			{
				return false;
			}
			return LoadFromPath(path);
		}

		public bool LoadDLCFileFromPersist()
		{
			string path = UEEngineFileUtil.BUNDLE_DIRECTORY + BUNDLE_INFO_NAME;
			if (!File.Exists(path))
			{
				return false;
			}
			return LoadFromPath(path);
		}

		public bool SaveDLCFile()
		{
			string path = UEEngineFileUtil.BUNDLE_DIRECTORY + BUNDLE_INFO_NAME;
			return SaveToPath(path, Version);
		}

		public bool LoadFromBytes(byte[] bytes, bool binary = true)
		{
			if (bytes == null)
			{
				return false;
			}
			bool flag = true;
			if (!binary)
			{
				UETextFile uETextFile = new UETextFile(Encoding.Unicode);
				if (!uETextFile.OpenRead(bytes))
				{
					uETextFile.Close();
					return false;
				}
				flag = LoadText(uETextFile);
				uETextFile.Close();
			}
			else
			{
				UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
				if (!uEBinaryFile.OpenRead(bytes))
				{
					uEBinaryFile.Close();
					return false;
				}
				flag = LoadBinary(uEBinaryFile);
				uEBinaryFile.Close();
			}
			return flag;
		}

		public bool LoadFromPath(string path, bool binary = true)
		{
			if (!binary)
			{
				UETextFile uETextFile = new UETextFile(Encoding.Unicode);
				if (!uETextFile.OpenRead(path))
				{
					uETextFile.Close();
					return false;
				}
				bool result = LoadText(uETextFile);
				uETextFile.Close();
				return result;
			}
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenRead(path))
			{
				uEBinaryFile.Close();
				return false;
			}
			bool result2 = LoadBinary(uEBinaryFile);
			uEBinaryFile.Close();
			return result2;
		}

		public bool SaveToPath(string path, uint bundleid, bool binary = true)
		{
			if (!binary)
			{
				UETextFile uETextFile = new UETextFile(Encoding.Unicode);
				if (!uETextFile.OpenWrite(path, OPEN_MODE.OPEN_WRITE_CREATE))
				{
					uETextFile.Close();
					return false;
				}
				bool result = SaveText(uETextFile, bundleid);
				uETextFile.Close();
				return result;
			}
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenWrite(path, OPEN_MODE.OPEN_WRITE_CREATE))
			{
				uEBinaryFile.Close();
				return false;
			}
			bool result2 = SaveBinary(uEBinaryFile, bundleid);
			uEBinaryFile.Close();
			return result2;
		}

		protected bool LoadBinary(UEBinaryFile fs)
		{
			if (fs == null)
			{
				return false;
			}
			UnLoadBundleMap();
			try
			{
				Version = fs.Reader.ReadUInt32();
				int num = fs.Reader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					UEBundle uEBundle = new UEBundle(string.Empty);
					if (uEBundle.Load(fs, Version))
					{
						mLstBundle.Add(uEBundle);
						uEBundle.AddAssetDic(mDicAssetName);
						continue;
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
				return false;
			}
			return true;
		}

		public bool Equal(UEBundleInfoMap uim)
		{
			if (mLstBundle.Count != uim.mLstBundle.Count)
			{
				return false;
			}
			for (int i = 0; i < mLstBundle.Count; i++)
			{
				if (!mLstBundle[i].Equal(uim.mLstBundle[i]))
				{
					return false;
				}
			}
			return true;
		}

		protected bool SaveBinary(UEBinaryFile fs, uint version)
		{
			if (fs == null)
			{
				return false;
			}
			fs.Writer.Write(version);
			int count = mLstBundle.Count;
			fs.Writer.Write(count);
			bool result = true;
			for (int i = 0; i < count; i++)
			{
				if (!mLstBundle[i].Save(fs))
				{
					result = false;
				}
			}
			return result;
		}

		protected bool LoadText(UETextFile fs)
		{
			if (fs == null)
			{
				return false;
			}
			UnLoadBundleMap();
			Version = uint.Parse(fs.Reader.ReadLine());
			int num = int.Parse(fs.Reader.ReadLine());
			for (int i = 0; i < num; i++)
			{
				UEBundle uEBundle = new UEBundle(string.Empty);
				if (uEBundle.LoadText(fs, Version))
				{
					mLstBundle.Add(uEBundle);
					uEBundle.AddAssetDic(mDicAssetName);
				}
			}
			return true;
		}

		protected bool SaveText(UETextFile fs, uint version)
		{
			if (fs == null)
			{
				return false;
			}
			fs.Writer.WriteLine(version);
			int count = mLstBundle.Count;
			fs.Writer.WriteLine(count);
			bool result = true;
			for (int i = 0; i < count; i++)
			{
				if (!mLstBundle[i].SaveText(fs))
				{
					result = false;
				}
			}
			return result;
		}

		public void UnLoadBundleMap()
		{
			mLstBundle.Clear();
			mDicAssetName.Clear();
		}

		public UEBundle RegisterBundleName(string assetname, string bundlename)
		{
			UEBundle uEBundle = GetBundle(bundlename);
			if (uEBundle == null)
			{
				uEBundle = new UEBundle(bundlename);
				mLstBundle.Add(uEBundle);
				uEBundle.AddAssetDic(mDicAssetName);
			}
			uEBundle.AddFile(assetname);
			return uEBundle;
		}

		internal void UnRegisterByBundleName(string bundleName)
		{
			for (int i = 0; i < mLstBundle.Count; i++)
			{
				if (mLstBundle[i].BundleName == bundleName)
				{
					mLstBundle.RemoveAt(i);
					break;
				}
			}
		}

		internal UEBundle GetBundle(string bundlename)
		{
			for (int i = 0; i < mLstBundle.Count; i++)
			{
				if (mLstBundle[i].BundleName == bundlename)
				{
					return mLstBundle[i];
				}
			}
			return null;
		}

		internal bool HasAsset(string assetname)
		{
			return mDicAssetName.ContainsKey(assetname);
		}

		public UEBundle GetBundleByAssetName(string assetname)
		{
			UEBundle value = null;
			mDicAssetName.TryGetValue(assetname, out value);
			return value;
		}

		internal void RemoveBundle(UEBundle bundle)
		{
			mLstBundle.Remove(bundle);
		}

		internal string GetBundleName(string assetname)
		{
			for (int i = 0; i < mLstBundle.Count; i++)
			{
				if (mLstBundle[i].HasAsset(assetname))
				{
					return mLstBundle[i].BundleName;
				}
			}
			return string.Empty;
		}

		internal int GetCount()
		{
			return mLstBundle.Count;
		}

		public List<UEBundle> GetNotUnloadBundle()
		{
			List<UEBundle> list = new List<UEBundle>();
			for (int i = 0; i < mLstBundle.Count; i++)
			{
				if (mLstBundle[i].Bundle != null)
				{
					list.Add(mLstBundle[i]);
				}
			}
			return list;
		}

		internal UEBundle GetBundleByIndex(int index)
		{
			if (index < 0 || index >= mLstBundle.Count)
			{
				return null;
			}
			return mLstBundle[index];
		}
	}
}
