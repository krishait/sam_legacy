using System;
using System.Collections.Generic;
using UEEngine;

namespace Update
{
	public class UpdateProgress
	{
		private List<AssetItem> mLstAssetItem = new List<AssetItem>();

		private Dictionary<string, int> mDictAssetIdx = new Dictionary<string, int>();

		public int VerFrom { get; set; }

		public int VerTo { get; set; }

		public void Reset()
		{
			VerFrom = 0;
			VerTo = 0;
			mLstAssetItem.Clear();
			mDictAssetIdx.Clear();
		}

		public bool LoadProgress(string filepath)
		{
			Clear();
			UETextFile uETextFile = new UETextFile();
			if (!uETextFile.OpenRead(filepath))
			{
				return false;
			}
			bool result = true;
			try
			{
				string text = uETextFile.ReadLine();
				if (string.IsNullOrEmpty(text))
				{
					return false;
				}
				string[] array = text.Split(' ');
				if (array.Length != 2)
				{
					return false;
				}
				VerFrom = int.Parse(array[0]);
				VerTo = int.Parse(array[1]);
				char[] separator = new char[1] { ':' };
				text = uETextFile.ReadLine();
				int num = int.Parse(text);
				if (num > 0)
				{
					for (int i = 0; i < num; i++)
					{
						text = uETextFile.ReadLine();
						if (!string.IsNullOrEmpty(text))
						{
							string[] array2 = text.Split(separator);
							if (array2.Length != 2)
							{
								uETextFile.Close();
								Clear();
								return false;
							}
							AssetItem assetItem = new AssetItem();
							assetItem.AssetPath = array2[0];
							assetItem.MD5 = array2[1];
							mLstAssetItem.Add(assetItem);
						}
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

		public bool SaveProgress(string filepath)
		{
			UETextFile uETextFile = new UETextFile();
			if (!uETextFile.OpenWrite(filepath))
			{
				return false;
			}
			uETextFile.WriteLine(VerFrom + " " + VerTo);
			uETextFile.WriteLine(mLstAssetItem.Count.ToString());
			for (int i = 0; i < mLstAssetItem.Count; i++)
			{
				AssetItem assetItem = mLstAssetItem[i];
				if (assetItem != null)
				{
					string format = assetItem.AssetPath + ":" + assetItem.MD5;
					uETextFile.WriteLine(format);
				}
			}
			uETextFile.Close();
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

		public void AddItem(string assetpath, string md5)
		{
			if (!string.IsNullOrEmpty(assetpath))
			{
				AssetItem assetItem = FindItem(assetpath);
				if (assetItem != null)
				{
					assetItem.MD5 = md5;
					return;
				}
				assetItem = new AssetItem();
				assetItem.AssetPath = assetpath;
				assetItem.MD5 = md5;
				mLstAssetItem.Add(assetItem);
				mDictAssetIdx.Add(assetpath, mLstAssetItem.Count - 1);
			}
		}

		public bool IsAssetUpdated(string assetpath, string md5)
		{
			AssetItem assetItem = FindItem(assetpath);
			if (assetItem != null && string.Equals(assetItem.MD5, md5))
			{
				return true;
			}
			return false;
		}

		public void Clear()
		{
			VerFrom = 0;
			VerTo = 0;
			mLstAssetItem.Clear();
			mDictAssetIdx.Clear();
		}
	}
}
