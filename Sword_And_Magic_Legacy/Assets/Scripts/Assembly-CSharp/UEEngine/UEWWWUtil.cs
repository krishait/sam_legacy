using System.IO;
using UnityEngine;

namespace UEEngine
{
	public class UEWWWUtil
	{
		public static string GetStreamAssetsPathForLoadFromFile()
		{
			string empty = string.Empty;
			if (Application.platform == RuntimePlatform.Android)
			{
				return Application.dataPath + "!assets";
			}
			return Application.streamingAssetsPath;
		}

		public static string GetStreamAssetsPathForWWWLoad()
		{
			string empty = string.Empty;
			if (Application.platform == RuntimePlatform.Android)
			{
				return "jar:file://" + Application.dataPath + "!/assets";
			}
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return "file://" + Application.dataPath + "/Raw";
			}
			return "file:///" + Application.dataPath + "/StreamingAssets";
		}

		public static string GetBundleFilePathForLoadFromFile(string name, bool instream = false)
		{
			string empty = string.Empty;
			if (!instream)
			{
				empty = UEEngineFileUtil.BUNDLE_DIRECTORY + name;
				empty = Path.GetFullPath(empty);
				FileInfo fileInfo = new FileInfo(empty);
				if (!fileInfo.Exists)
				{
					instream = true;
				}
			}
			if (instream)
			{
				return GetStreamAssetsPathForLoadFromFile() + "/" + name;
			}
			return UEEngineFileUtil.BUNDLE_DIRECTORY + name;
		}

		public static string GetBundleFilePathForWWWLoad(string name, bool instream = false)
		{
			string empty = string.Empty;
			if (instream)
			{
				return GetStreamAssetsPathForWWWLoad() + "/" + name;
			}
			empty = UEEngineFileUtil.BUNDLE_DIRECTORY + name;
			empty = Path.GetFullPath(empty);
			FileInfo fileInfo = new FileInfo(empty);
			if (!fileInfo.Exists)
			{
				instream = true;
			}
			if (instream)
			{
				return GetStreamAssetsPathForWWWLoad() + "/" + name;
			}
			return "file:///" + UEEngineFileUtil.BUNDLE_DIRECTORY + name;
		}

		public static WWW CreateWWW(string name, bool instream = false)
		{
			return new WWW(GetBundleFilePathForWWWLoad(name, instream));
		}
	}
}
