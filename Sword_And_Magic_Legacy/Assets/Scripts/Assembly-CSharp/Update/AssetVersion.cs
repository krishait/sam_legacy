using System;
using System.Collections.Generic;
using System.Text;
using UEEngine;

namespace Update
{
	public class AssetVersion
	{
		private List<AssetItem> mLstAssetItem = new List<AssetItem>();

		private Dictionary<string, int> mDictAssetIdx = new Dictionary<string, int>();

		public int Version { get; set; }

		public int SepVersion { get; set; }

		public bool MandatoryUpdate { get; set; }

		public int TotalSize { get; set; }

		public int AssetNum
		{
			get
			{
				return mLstAssetItem.Count;
			}
		}

		public List<AssetItem> LstAssetItem
		{
			get
			{
				return mLstAssetItem;
			}
			set
			{
				mLstAssetItem = value;
			}
		}

		public AssetVersion()
		{
			Clear();
		}

		public void Clear()
		{
			Version = 0;
			TotalSize = 0;
			MandatoryUpdate = false;
			mLstAssetItem.Clear();
			mDictAssetIdx.Clear();
		}

		public bool LoadVersion(string filepath)
		{
			Clear();
			UETextFile uETextFile = new UETextFile(Encoding.UTF8);
			if (!uETextFile.OpenRead(filepath))
			{
				return false;
			}
			bool result = true;
			try
			{
				string linestr = uETextFile.ReadLine();
				if (!ReadVersionNumber(linestr))
				{
					return false;
				}
				linestr = uETextFile.ReadLine();
				TotalSize = int.Parse(linestr);
				linestr = uETextFile.ReadLine();
				int num = int.Parse(linestr);
				char[] separator = new char[1] { ':' };
				for (int i = 0; i < num; i++)
				{
					linestr = uETextFile.ReadLine();
					if (!string.IsNullOrEmpty(linestr))
					{
						string[] array = linestr.Split(separator);
						if (array.Length != 3)
						{
							UELogMan.LogError("Load version file error: " + filepath);
							uETextFile.Close();
							Clear();
							return false;
						}
						AssetItem assetItem = new AssetItem();
						assetItem.AssetPath = array[0];
						assetItem.Size = int.Parse(array[1]);
						assetItem.MD5 = array[2];
						mLstAssetItem.Add(assetItem);
					}
				}
				for (int j = 0; j < mLstAssetItem.Count; j++)
				{
					AssetItem assetItem2 = mLstAssetItem[j];
					if (assetItem2 != null)
					{
						mDictAssetIdx.Add(assetItem2.AssetPath, j);
					}
				}
			}
			catch (Exception)
			{
				result = false;
			}
			uETextFile.Close();
			return result;
		}

		public bool SaveVersion(string filepath)
		{
			try
			{
				UETextFile uETextFile = new UETextFile(Encoding.UTF8);
				if (!uETextFile.OpenWrite(filepath, OPEN_MODE.OPEN_WRITE_CREATE))
				{
					return false;
				}
				uETextFile.WriteLine(Version.ToString() + ' ' + SepVersion.ToString() + ' ' + MandatoryUpdate.ToString());
				uETextFile.WriteLine(TotalSize.ToString());
				uETextFile.WriteLine(AssetNum.ToString());
				for (int i = 0; i < AssetNum; i++)
				{
					AssetItem assetItem = mLstAssetItem[i];
					if (assetItem != null)
					{
						string format = assetItem.AssetPath + ":" + assetItem.Size + ":" + assetItem.MD5;
						uETextFile.WriteLine(format);
					}
				}
				uETextFile.Close();
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		public AssetItem FindItem(string assetpath)
		{
			int value;
			if (mDictAssetIdx.TryGetValue(assetpath, out value) && value >= 0 && value < mLstAssetItem.Count)
			{
				return mLstAssetItem[value];
			}
			return null;
		}

		public bool LoadVersionForCheck(string filepath)
		{
			Clear();
			UETextFile uETextFile = new UETextFile();
			if (!uETextFile.OpenRead(filepath))
			{
				return false;
			}
			bool flag = true;
			try
			{
				string linestr = uETextFile.ReadLine();
				flag = ReadVersionNumber(linestr);
			}
			catch (Exception)
			{
				flag = false;
			}
			uETextFile.Close();
			return flag;
		}

		public bool LoadVersionFromBytes(byte[] data)
		{
			Clear();
			UETextFile uETextFile = new UETextFile();
			if (!uETextFile.OpenRead(data))
			{
				return false;
			}
			bool result = true;
			try
			{
				string linestr = uETextFile.ReadLine();
				if (!ReadVersionNumber(linestr))
				{
					return false;
				}
				linestr = uETextFile.ReadLine();
				TotalSize = int.Parse(linestr);
				linestr = uETextFile.ReadLine();
				int num = int.Parse(linestr);
				char[] separator = new char[1] { ':' };
				for (int i = 0; i < num; i++)
				{
					linestr = uETextFile.ReadLine();
					if (!string.IsNullOrEmpty(linestr))
					{
						string[] array = linestr.Split(separator);
						if (array.Length != 3)
						{
							UELogMan.LogError("Load version file error: ");
							uETextFile.Close();
							Clear();
							return false;
						}
						AssetItem assetItem = new AssetItem();
						assetItem.AssetPath = array[0];
						assetItem.Size = int.Parse(array[1]);
						assetItem.MD5 = array[2];
						mLstAssetItem.Add(assetItem);
					}
				}
				for (int j = 0; j < mLstAssetItem.Count; j++)
				{
					AssetItem assetItem2 = mLstAssetItem[j];
					if (assetItem2 != null)
					{
						mDictAssetIdx.Add(assetItem2.AssetPath, j);
					}
				}
			}
			catch (Exception)
			{
				result = false;
			}
			uETextFile.Close();
			return result;
		}

		private bool ReadVersionNumber(string linestr)
		{
			if (string.IsNullOrEmpty(linestr))
			{
				return false;
			}
			try
			{
				string[] array = linestr.Split(' ');
				if (array.Length >= 3)
				{
					Version = int.Parse(array[0]);
					SepVersion = int.Parse(array[1]);
					bool result = true;
					if (bool.TryParse(array[2], out result))
					{
						MandatoryUpdate = result;
					}
					else
					{
						UELogMan.LogError("ReadVersionNumber read MandatoryUpdate exception : " + linestr + " MandatoryUpdate:" + MandatoryUpdate);
					}
				}
				else if (array.Length == 2)
				{
					Version = int.Parse(array[0]);
					SepVersion = int.Parse(array[1]);
				}
				else
				{
					if (array.Length != 1)
					{
						return false;
					}
					Version = int.Parse(array[0]);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
			return true;
		}

		public bool IsZero()
		{
			return SepVersion == 0 && Version == 0;
		}

		public static bool IsEqual(AssetVersion ver1, AssetVersion ver2)
		{
			if (ver1.SepVersion == ver2.SepVersion && ver1.Version == ver2.Version)
			{
				return true;
			}
			return false;
		}

		public static bool IsLess(AssetVersion ver1, AssetVersion ver2)
		{
			if (ver1.SepVersion < ver2.SepVersion)
			{
				return true;
			}
			if (ver1.SepVersion == ver2.SepVersion && ver1.Version < ver2.Version)
			{
				return true;
			}
			return false;
		}

		public static bool IsLarge(AssetVersion ver1, AssetVersion ver2)
		{
			if (ver1.SepVersion > ver2.SepVersion)
			{
				return true;
			}
			if (ver1.SepVersion == ver2.SepVersion && ver1.Version > ver2.Version)
			{
				return true;
			}
			return false;
		}

		public static bool IsLargeAndEqual(AssetVersion ver1, AssetVersion ver2)
		{
			if (IsLarge(ver1, ver2) || IsEqual(ver1, ver2))
			{
				return true;
			}
			return false;
		}

		public static bool IsLessAndEqual(AssetVersion ver1, AssetVersion ver2)
		{
			if (IsLess(ver1, ver2) || IsEqual(ver1, ver2))
			{
				return true;
			}
			return false;
		}
	}
}
